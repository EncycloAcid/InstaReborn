using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;

// JSON for save games. Unity's JsonUtility can't store this game's saves: people point at each other
// (partners, parents, children) and are shared between lists. This serialises the same fields
// BinaryFormatter did (every instance field of [Serializable] types, minus [NonSerialized] ones and
// Unity object references) and keeps the object graph: an object seen again is written as
// {"$ref":n}. Enums are stored by name, so reordering an enum doesn't corrupt saves.
public static class SaveJson
{
	private const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

	private static readonly Dictionary<Type, FieldInfo[]> fieldCache = new Dictionary<Type, FieldInfo[]>();

	// ---------- Writing ----------

	public static string Serialize(object root)
	{
		Writer w = new Writer();
		w.Value(root, root != null ? root.GetType() : typeof(object));
		return w.sb.ToString();
	}

	private sealed class RefComparer : IEqualityComparer<object>
	{
		public new bool Equals(object a, object b) { return ReferenceEquals(a, b); }
		public int GetHashCode(object o) { return RuntimeHelpers.GetHashCode(o); }
	}

	private sealed class Writer
	{
		public readonly StringBuilder sb = new StringBuilder(1 << 16);
		private readonly Dictionary<object, int> ids = new Dictionary<object, int>(new RefComparer());

		public void Value(object v, Type declared)
		{
			if (v == null || v is UnityEngine.Object || v is Delegate)
			{
				sb.Append("null");
				return;
			}
			Type t = v.GetType();
			if (v is string s) { Str(s); return; }
			if (v is bool b) { sb.Append(b ? "true" : "false"); return; }
			if (t.IsEnum) { Str(v.ToString()); return; }
			if (v is float f) { sb.Append(f.ToString("R", CultureInfo.InvariantCulture)); return; }
			if (v is double d) { sb.Append(d.ToString("R", CultureInfo.InvariantCulture)); return; }
			if (v is decimal m) { sb.Append(m.ToString(CultureInfo.InvariantCulture)); return; }
			if (v is char c) { Str(c.ToString()); return; }
			if (t.IsPrimitive) { sb.Append(Convert.ToString(v, CultureInfo.InvariantCulture)); return; }
			if (v is DateTime dt) { sb.Append(dt.ToBinary().ToString(CultureInfo.InvariantCulture)); return; }
			if (v is Array arr)
			{
				Seq(arr, t.GetElementType());
				return;
			}
			if (v is IList list && t.IsGenericType)
			{
				Seq(list, t.GetGenericArguments()[0]);
				return;
			}
			if (v is IDictionary)
			{
				throw new NotSupportedException("dictionaries are not supported (" + t.FullName + ")");
			}
			Obj(v, t, declared);
		}

		private void Seq(IEnumerable items, Type elementType)
		{
			sb.Append('[');
			bool first = true;
			foreach (object item in items)
			{
				if (!first) sb.Append(',');
				first = false;
				Value(item, elementType);
			}
			sb.Append(']');
		}

		private void Obj(object v, Type t, Type declared)
		{
			sb.Append('{');
			bool first = true;
			if (!t.IsValueType)
			{
				int id;
				if (ids.TryGetValue(v, out id))
				{
					sb.Append("\"$ref\":").Append(id).Append('}');
					return;
				}
				id = ids.Count + 1;
				ids[v] = id;
				sb.Append("\"$id\":").Append(id);
				first = false;
			}
			if (t != declared)
			{
				if (!first) sb.Append(',');
				sb.Append("\"$type\":");
				Str(t.FullName);
				first = false;
			}
			foreach (FieldInfo field in Fields(t))
			{
				if (!first) sb.Append(',');
				first = false;
				Str(field.Name);
				sb.Append(':');
				Value(field.GetValue(v), field.FieldType);
			}
			sb.Append('}');
		}

		private void Str(string s)
		{
			sb.Append('"');
			foreach (char ch in s)
			{
				switch (ch)
				{
				case '"': sb.Append("\\\""); break;
				case '\\': sb.Append("\\\\"); break;
				case '\n': sb.Append("\\n"); break;
				case '\r': sb.Append("\\r"); break;
				case '\t': sb.Append("\\t"); break;
				default:
					if (ch < 0x20) sb.Append("\\u").Append(((int)ch).ToString("x4"));
					else sb.Append(ch);
					break;
				}
			}
			sb.Append('"');
		}
	}

	// All serialisable instance fields of a type and its bases. A base-class field hidden by a
	// same-named derived field is keyed "Base.Name".
	private static FieldInfo[] Fields(Type t)
	{
		FieldInfo[] cached;
		if (fieldCache.TryGetValue(t, out cached))
		{
			return cached;
		}
		List<FieldInfo> list = new List<FieldInfo>();
		for (Type cur = t; cur != null && cur != typeof(object) && cur != typeof(ValueType); cur = cur.BaseType)
		{
			foreach (FieldInfo f in cur.GetFields(FieldFlags))
			{
				if (f.IsNotSerialized || f.IsLiteral || f.IsInitOnly && f.IsStatic)
				{
					continue;
				}
				if (typeof(UnityEngine.Object).IsAssignableFrom(f.FieldType) || typeof(Delegate).IsAssignableFrom(f.FieldType))
				{
					continue;
				}
				list.Add(f);
			}
		}
		// Duplicate names (private base fields): keep the most-derived one under the plain name.
		HashSet<string> seen = new HashSet<string>();
		List<FieldInfo> unique = new List<FieldInfo>();
		foreach (FieldInfo f in list)
		{
			if (seen.Add(f.Name))
			{
				unique.Add(f);
			}
		}
		cached = unique.ToArray();
		fieldCache[t] = cached;
		return cached;
	}

	// ---------- Reading ----------

	public static T Deserialize<T>(string json)
	{
		object tree = new Parser(json).Parse();
		Reader r = new Reader();
		return (T)r.Build(tree, typeof(T));
	}

	private sealed class Reader
	{
		private readonly Dictionary<long, object> refs = new Dictionary<long, object>();

		public object Build(object node, Type type)
		{
			if (node == null)
			{
				return type.IsValueType ? Activator.CreateInstance(type) : null;
			}
			Type nullable = Nullable.GetUnderlyingType(type);
			if (nullable != null)
			{
				type = nullable;
			}
			if (type == typeof(string)) return node as string ?? Convert.ToString(node, CultureInfo.InvariantCulture);
			if (type.IsEnum)
			{
				string name = node as string;
				return name != null ? Enum.Parse(type, name) : Enum.ToObject(type, Convert.ToInt64(node, CultureInfo.InvariantCulture));
			}
			if (type == typeof(bool)) return Convert.ToBoolean(node, CultureInfo.InvariantCulture);
			if (type == typeof(char)) { string cs = node as string; return string.IsNullOrEmpty(cs) ? '\0' : cs[0]; }
			if (type == typeof(DateTime)) return DateTime.FromBinary(Convert.ToInt64(node, CultureInfo.InvariantCulture));
			if (type.IsPrimitive || type == typeof(decimal)) return Convert.ChangeType(node, type, CultureInfo.InvariantCulture);
			if (type.IsArray)
			{
				List<object> items = node as List<object> ?? new List<object>();
				Type et = type.GetElementType();
				Array arr = Array.CreateInstance(et, items.Count);
				for (int i = 0; i < items.Count; i++) arr.SetValue(Build(items[i], et), i);
				return arr;
			}
			if (typeof(IList).IsAssignableFrom(type) && type.IsGenericType)
			{
				List<object> items = node as List<object> ?? new List<object>();
				Type et = type.GetGenericArguments()[0];
				IList list = (IList)Activator.CreateInstance(type);
				foreach (object item in items) list.Add(Build(item, et));
				return list;
			}
			Dictionary<string, object> obj = node as Dictionary<string, object>;
			if (obj == null)
			{
				return type.IsValueType ? Activator.CreateInstance(type) : null;
			}
			object refId;
			if (obj.TryGetValue("$ref", out refId))
			{
				object existing;
				return refs.TryGetValue(Convert.ToInt64(refId, CultureInfo.InvariantCulture), out existing) ? existing : null;
			}
			object typeName;
			if (obj.TryGetValue("$type", out typeName))
			{
				Type actual = FindType(typeName as string);
				if (actual != null && type.IsAssignableFrom(actual))
				{
					type = actual;
				}
			}
			object instance = Create(type);
			object id;
			if (!type.IsValueType && obj.TryGetValue("$id", out id))
			{
				refs[Convert.ToInt64(id, CultureInfo.InvariantCulture)] = instance; // before fields: cycles resolve to it
			}
			foreach (FieldInfo field in Fields(type))
			{
				object value;
				if (obj.TryGetValue(field.Name, out value))
				{
					field.SetValue(instance, Build(value, field.FieldType));
				}
			}
			return instance;
		}

		private static object Create(Type type)
		{
			if (type.IsValueType)
			{
				return Activator.CreateInstance(type);
			}
			try
			{
				return Activator.CreateInstance(type, true); // runs field initialisers, so new fields get defaults
			}
			catch (MissingMethodException)
			{
				return FormatterServices.GetUninitializedObject(type);
			}
		}

		private static Type FindType(string name)
		{
			if (string.IsNullOrEmpty(name)) return null;
			Type t = Type.GetType(name);
			if (t != null) return t;
			foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
			{
				t = a.GetType(name);
				if (t != null) return t;
			}
			return null;
		}
	}

	// Minimal JSON parser: objects -> Dictionary<string, object>, arrays -> List<object>,
	// numbers -> long or double, plus string, bool and null.
	private sealed class Parser
	{
		private readonly string s;
		private int i;

		public Parser(string json) { s = json; }

		public object Parse()
		{
			object v = Value();
			Ws();
			if (i != s.Length) throw new FormatException("trailing data at " + i);
			return v;
		}

		private void Ws()
		{
			while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
		}

		private object Value()
		{
			Ws();
			if (i >= s.Length) throw new FormatException("unexpected end");
			char c = s[i];
			if (c == '{') return Obj();
			if (c == '[') return Arr();
			if (c == '"') return Str();
			if (c == 't' && Match("true")) return true;
			if (c == 'f' && Match("false")) return false;
			if (c == 'n' && Match("null")) return null;
			return Num();
		}

		private bool Match(string word)
		{
			if (string.CompareOrdinal(s, i, word, 0, word.Length) != 0) throw new FormatException("bad token at " + i);
			i += word.Length;
			return true;
		}

		private Dictionary<string, object> Obj()
		{
			Dictionary<string, object> d = new Dictionary<string, object>();
			i++;
			Ws();
			if (s[i] == '}') { i++; return d; }
			while (true)
			{
				Ws();
				string key = Str();
				Ws();
				if (s[i++] != ':') throw new FormatException("expected : at " + (i - 1));
				d[key] = Value();
				Ws();
				char c = s[i++];
				if (c == '}') return d;
				if (c != ',') throw new FormatException("expected , at " + (i - 1));
			}
		}

		private List<object> Arr()
		{
			List<object> l = new List<object>();
			i++;
			Ws();
			if (s[i] == ']') { i++; return l; }
			while (true)
			{
				l.Add(Value());
				Ws();
				char c = s[i++];
				if (c == ']') return l;
				if (c != ',') throw new FormatException("expected , at " + (i - 1));
			}
		}

		private string Str()
		{
			if (s[i] != '"') throw new FormatException("expected string at " + i);
			i++;
			StringBuilder sb = new StringBuilder();
			while (true)
			{
				char c = s[i++];
				if (c == '"') return sb.ToString();
				if (c != '\\') { sb.Append(c); continue; }
				char e = s[i++];
				switch (e)
				{
				case 'n': sb.Append('\n'); break;
				case 'r': sb.Append('\r'); break;
				case 't': sb.Append('\t'); break;
				case 'b': sb.Append('\b'); break;
				case 'f': sb.Append('\f'); break;
				case 'u': sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16)); i += 4; break;
				default: sb.Append(e); break;
				}
			}
		}

		private object Num()
		{
			int start = i;
			while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
			string tok = s.Substring(start, i - start);
			if (tok.Length == 0) throw new FormatException("bad value at " + start);
			long l;
			if (tok.IndexOfAny(new[] { '.', 'e', 'E' }) < 0 && long.TryParse(tok, NumberStyles.Integer, CultureInfo.InvariantCulture, out l)) return l;
			return double.Parse(tok, NumberStyles.Float, CultureInfo.InvariantCulture);
		}
	}
}
