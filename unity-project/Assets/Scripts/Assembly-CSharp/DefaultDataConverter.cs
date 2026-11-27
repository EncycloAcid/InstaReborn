using System.Reflection;

public class DefaultDataConverter
{
	public static T ToData<T, U>(T data, U obj)
	{
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			data.GetType().GetField(fieldInfo.Name).SetValue(data, obj.GetType().GetField(fieldInfo.Name).GetValue(obj));
		}
		return data;
	}

	public static T ToData<T, U>(T data, U obj, string skip)
	{
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!(fieldInfo.Name == skip))
			{
				object value = obj.GetType().GetField(fieldInfo.Name).GetValue(obj);
				data.GetType().GetField(fieldInfo.Name).SetValue(data, value);
			}
		}
		return data;
	}

	public static void FromData<T, U>(T data, U obj)
	{
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			obj.GetType().GetField(fieldInfo.Name).SetValue(obj, data.GetType().GetField(fieldInfo.Name).GetValue(data));
		}
	}

	public static void FromData<T, U>(T data, U obj, string skip)
	{
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!(fieldInfo.Name == skip))
			{
				object value = data.GetType().GetField(fieldInfo.Name).GetValue(data);
				obj.GetType().GetField(fieldInfo.Name).SetValue(obj, value);
			}
		}
	}

	public static U FromDataStruct<T, U>(T data, U obj)
	{
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			object value = data.GetType().GetField(fieldInfo.Name).GetValue(data);
			object obj2 = obj;
			obj2.GetType().GetField(fieldInfo.Name).SetValue(obj2, value);
			obj = (U)obj2;
		}
		return obj;
	}

	public static U FromDataStruct<T, U>(T data, U obj, string skip)
	{
		FieldInfo[] fields = data.GetType().GetFields();
		object obj2 = obj;
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!(fieldInfo.Name == skip))
			{
				object value = data.GetType().GetField(fieldInfo.Name).GetValue(data);
				obj2.GetType().GetField(fieldInfo.Name).SetValue(obj2, value);
				obj = (U)obj2;
			}
		}
		return obj;
	}
}
