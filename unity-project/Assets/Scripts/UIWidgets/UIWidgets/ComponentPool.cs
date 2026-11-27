using System;
using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	public class ComponentPool<T> : MonoBehaviour where T : MonoBehaviour
	{
		protected static Stack<T> Cache = new Stack<T>();

		public T Instance()
		{
			T val;
			if (Cache.Count > 0)
			{
				val = Cache.Pop();
				if (val == null)
				{
					return Instance();
				}
			}
			else
			{
				val = UnityEngine.Object.Instantiate(this) as T;
			}
			val.transform.SetParent(base.transform.parent, false);
			val.gameObject.SetActive(true);
			return val;
		}

		public T Instance(Transform parent)
		{
			T result = Instance();
			result.transform.SetParent(parent, false);
			return result;
		}

		public void Free()
		{
			Cache.Push(this as T);
			base.gameObject.SetActive(false);
		}

		public void Free(Transform parent)
		{
			Free();
			base.transform.SetParent(parent, false);
		}

		public void ForEachCache(Action<T> action)
		{
			Cache.ForEach(action);
		}
	}
}
