using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UIWidgets
{
	public class ListViewCustomDropSupport<TListView, TComponent, TItem> : MonoBehaviour, IDropSupport<TItem>, IStylable, IDropSupport<TreeNode<TItem>> where TListView : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		private TListView listView;

		[SerializeField]
		public ListViewDropIndicator DropIndicator;

		[SerializeField]
		[FormerlySerializedAs("DeleteDroppedNode")]
		[FormerlySerializedAs("DeleteTreeNodeAfterDrop")]
		public bool DeleteNodeAfterDrop = true;

		public TListView ListView
		{
			get
			{
				if (listView == null)
				{
					listView = GetComponent<TListView>();
				}
				return listView;
			}
		}

		public bool CanReceiveDrop(TItem data, PointerEventData eventData)
		{
			TListView val = ListView;
			int nearestIndex = val.GetNearestIndex(eventData);
			ShowDropIndicator(nearestIndex);
			return true;
		}

		public void Drop(TItem data, PointerEventData eventData)
		{
			TListView val = ListView;
			int nearestIndex = val.GetNearestIndex(eventData);
			AddItem(data, nearestIndex);
			HideDropIndicator();
		}

		public void DropCanceled(TItem data, PointerEventData eventData)
		{
			HideDropIndicator();
		}

		public bool CanReceiveDrop(TreeNode<TItem> data, PointerEventData eventData)
		{
			if (data.Nodes != null && data.Nodes.Count > 0)
			{
				return false;
			}
			TListView val = ListView;
			int nearestIndex = val.GetNearestIndex(eventData);
			ShowDropIndicator(nearestIndex);
			return true;
		}

		public void Drop(TreeNode<TItem> data, PointerEventData eventData)
		{
			TListView val = ListView;
			int nearestIndex = val.GetNearestIndex(eventData);
			AddItem(data.Item, nearestIndex);
			HideDropIndicator();
			if (DeleteNodeAfterDrop)
			{
				data.Parent = null;
			}
		}

		public void DropCanceled(TreeNode<TItem> data, PointerEventData eventData)
		{
			HideDropIndicator();
		}

		protected virtual void ShowDropIndicator(int index)
		{
			if (DropIndicator != null)
			{
				DropIndicator.Show(index, ListView);
			}
		}

		protected virtual void HideDropIndicator()
		{
			if (DropIndicator != null)
			{
				DropIndicator.Hide();
			}
		}

		protected virtual void AddItem(TItem item, int index)
		{
			int num = index;
			TListView val = ListView;
			if (num > val.DataSource.Count)
			{
				TListView val2 = ListView;
				index = val2.DataSource.Count;
			}
			if (index == -1)
			{
				TListView val3 = ListView;
				val3.DataSource.Add(item);
			}
			else
			{
				TListView val4 = ListView;
				val4.DataSource.Insert(index, item);
			}
		}

		public virtual bool SetStyle(Style style)
		{
			if (DropIndicator != null)
			{
				DropIndicator.SetStyle(style);
			}
			return true;
		}
	}
}
