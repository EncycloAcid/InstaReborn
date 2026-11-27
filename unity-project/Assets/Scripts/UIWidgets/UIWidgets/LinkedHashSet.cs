using System;
using System.Collections;
using System.Collections.Generic;

namespace UIWidgets
{
	public sealed class LinkedHashSet<T> : ICollection<T>, IEnumerable, IEnumerable<T>
	{
		private readonly LinkedList<T> list;

		private readonly Dictionary<T, LinkedListNode<T>> dict;

		public int Count
		{
			get
			{
				return dict.Count;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public LinkedHashSet()
		{
			list = new LinkedList<T>();
			dict = new Dictionary<T, LinkedListNode<T>>();
		}

		public LinkedHashSet(IEnumerable<T> source)
		{
			list = new LinkedList<T>();
			dict = new Dictionary<T, LinkedListNode<T>>();
			source.ForEach(Add);
		}

		public List<T> Items()
		{
			return new List<T>(list);
		}

		public T First()
		{
			return list.First.Value;
		}

		public T Last()
		{
			return list.Last.Value;
		}

		public int RemoveWhere(Predicate<T> match)
		{
			int num = 0;
			List<T> list = new List<T>(dict.Keys);
			foreach (T item in list)
			{
				if (match(item))
				{
					Remove(item);
					num++;
				}
			}
			return num;
		}

		public void Add(T item)
		{
			if (!dict.ContainsKey(item))
			{
				list.AddLast(item);
				dict.Add(item, list.Last);
			}
		}

		public void Clear()
		{
			dict.Clear();
			list.Clear();
		}

		public bool Contains(T item)
		{
			return dict.ContainsKey(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			list.CopyTo(array, arrayIndex);
		}

		public bool Remove(T item)
		{
			if (dict.ContainsKey(item))
			{
				list.Remove(dict[item]);
				dict.Remove(item);
				return true;
			}
			return false;
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return list.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)list).GetEnumerator();
		}
	}
}
