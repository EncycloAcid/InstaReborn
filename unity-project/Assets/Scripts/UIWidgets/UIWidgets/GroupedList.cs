using System;
using System.Collections.Generic;
using System.Linq;

namespace UIWidgets
{
	public abstract class GroupedList<T>
	{
		protected Dictionary<T, List<T>> GroupsWithItems = new Dictionary<T, List<T>>();

		public Comparison<T> GroupComparison;

		public ObservableList<T> Data;

		private bool inUpdate;

		private bool isChanged;

		protected abstract T GetGroup(T item);

		public void Add(T item)
		{
			T key = GetGroup(item);
			if (!GroupsWithItems.ContainsKey(key))
			{
				GroupsWithItems.Add(key, new List<T>());
			}
			GroupsWithItems[key].Add(item);
			Update();
		}

		public bool Remove(T item)
		{
			T key = GetGroup(item);
			if (!GroupsWithItems.ContainsKey(key))
			{
				return false;
			}
			GroupsWithItems[key].Remove(item);
			if (GroupsWithItems[key].Count == 0)
			{
				GroupsWithItems.Remove(key);
			}
			Update();
			return true;
		}

		public void Clear()
		{
			GroupsWithItems.Clear();
			Update();
		}

		public void Update()
		{
			if (inUpdate)
			{
				isChanged = true;
			}
			else if (Data != null)
			{
				Data.BeginUpdate();
				Data.Clear();
				List<T> list = GroupsWithItems.Keys.ToList();
				if (GroupComparison != null)
				{
					list.Sort(GroupComparison);
				}
				list.ForEach((T group) =>
				{
					Data.Add(group);
					Data.AddRange(GroupsWithItems[group]);
				});
				Data.EndUpdate();
			}
		}

		public void BeginUpdate()
		{
			inUpdate = true;
		}

		public void EndUpdate()
		{
			inUpdate = false;
			if (isChanged)
			{
				isChanged = false;
				Update();
			}
		}
	}
}
