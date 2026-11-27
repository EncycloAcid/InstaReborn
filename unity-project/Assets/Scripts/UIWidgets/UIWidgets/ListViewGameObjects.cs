using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	[Obsolete("Outdated. Replaced with ListViewCustom. It's provide better interface and usability.")]
	public class ListViewGameObjects : ListViewBase
	{
		[SerializeField]
		private List<GameObject> objects = new List<GameObject>();

		public Func<IEnumerable<GameObject>, IEnumerable<GameObject>> SortFunc;

		public ListViewGameObjectsEvent OnSelectObject = new ListViewGameObjectsEvent();

		public ListViewGameObjectsEvent OnDeselectObject = new ListViewGameObjectsEvent();

		public ListViewGameObjectsEvent OnPointerEnterObject = new ListViewGameObjectsEvent();

		public ListViewGameObjectsEvent OnPointerExitObject = new ListViewGameObjectsEvent();

		[NonSerialized]
		private bool isListViewGameObjectsInited;

		public List<GameObject> Objects
		{
			get
			{
				return new List<GameObject>(objects);
			}
			protected set
			{
				UpdateItems(value);
			}
		}

		public override void Init()
		{
			if (!isListViewGameObjectsInited)
			{
				isListViewGameObjectsInited = true;
				base.Init();
				DestroyGameObjects = true;
				UpdateItems();
				OnSelect.AddListener(OnSelectCallback);
				OnDeselect.AddListener(OnDeselectCallback);
			}
		}

		private void OnSelectCallback(int index, ListViewItem item)
		{
			OnSelectObject.Invoke(index, objects[index]);
		}

		private void OnDeselectCallback(int index, ListViewItem item)
		{
			OnDeselectObject.Invoke(index, objects[index]);
		}

		private void OnPointerEnterCallback(ListViewItem item)
		{
			OnPointerEnterObject.Invoke(item.Index, objects[item.Index]);
		}

		private void OnPointerExitCallback(ListViewItem item)
		{
			OnPointerExitObject.Invoke(item.Index, objects[item.Index]);
		}

		public override void UpdateItems()
		{
			UpdateItems(objects);
		}

		public virtual int Add(GameObject item)
		{
			List<GameObject> list = Objects;
			list.Add(item);
			UpdateItems(list);
			return objects.IndexOf(item);
		}

		public virtual int Remove(GameObject item)
		{
			int num = objects.IndexOf(item);
			if (num == -1)
			{
				return num;
			}
			List<GameObject> list = Objects;
			list.Remove(item);
			UpdateItems(list);
			return num;
		}

		private void RemoveCallback(ListViewItem item)
		{
			if (!(item == null))
			{
				item.onPointerEnterItem.RemoveListener(OnPointerEnterCallback);
				item.onPointerExitItem.RemoveListener(OnPointerExitCallback);
			}
		}

		private void RemoveCallbacks()
		{
			base.Items.ForEach(RemoveCallback);
		}

		private void AddCallbacks()
		{
			base.Items.ForEach(AddCallback);
		}

		private void AddCallback(ListViewItem item)
		{
			item.onPointerEnterItem.AddListener(OnPointerEnterCallback);
			item.onPointerExitItem.AddListener(OnPointerExitCallback);
		}

		private List<GameObject> SortItems(IEnumerable<GameObject> newItems)
		{
			IEnumerable<GameObject> enumerable = newItems;
			if (SortFunc != null)
			{
				enumerable = SortFunc(enumerable);
			}
			return enumerable.ToList();
		}

		public override void Clear()
		{
			if (DestroyGameObjects)
			{
				objects.ForEach((GameObject x) =>
				{
					UnityEngine.Object.Destroy(x);
				});
			}
			UpdateItems(new List<GameObject>());
		}

		private void UpdateItems(List<GameObject> newItems)
		{
			RemoveCallbacks();
			newItems = SortItems(newItems);
			List<int> second = (from x in base.SelectedIndices
				select (objects.Count <= x) ? (-1) : newItems.IndexOf(objects[x]) into x
				where x != -1
				select x).ToList();
			base.SelectedIndices.Except(second).ForEach(base.Deselect);
			objects = newItems;
			base.Items = newItems.Convert(Utilites.GetOrAddComponent<ListViewItem>);
			base.SelectedIndices = second;
			AddCallbacks();
		}

		protected override void OnDestroy()
		{
			OnSelect.RemoveListener(OnSelectCallback);
			OnDeselect.RemoveListener(OnDeselectCallback);
			RemoveCallbacks();
			base.OnDestroy();
		}
	}
}
