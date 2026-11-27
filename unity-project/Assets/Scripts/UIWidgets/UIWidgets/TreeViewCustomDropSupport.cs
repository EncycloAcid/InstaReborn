using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class TreeViewCustomDropSupport<TTreeView, TTreeViewComponent, TTreeViewItem> : MonoBehaviour, IDropSupport<TreeNode<TTreeViewItem>>, IDropSupport<TTreeViewItem> where TTreeView : TreeViewCustom<TTreeViewComponent, TTreeViewItem> where TTreeViewComponent : TreeViewComponentBase<TTreeViewItem>
	{
		private TTreeView source;

		public TTreeView Source
		{
			get
			{
				if (source == null)
				{
					source = GetComponent<TTreeView>();
				}
				return source;
			}
		}

		public bool CanReceiveDrop(TreeNode<TTreeViewItem> data, PointerEventData eventData)
		{
			TTreeView val = Source;
			int result;
			if (val.Nodes != null)
			{
				TTreeView val2 = Source;
				result = ((!val2.Nodes.Contains(data)) ? 1 : 0);
			}
			else
			{
				result = 1;
			}
			return (byte)result != 0;
		}

		public void Drop(TreeNode<TTreeViewItem> data, PointerEventData eventData)
		{
			TTreeView val = Source;
			if (val.Nodes == null)
			{
				TTreeView val2 = Source;
				val2.Nodes = new ObservableList<TreeNode<TTreeViewItem>>();
			}
			TTreeView val3 = Source;
			val3.Nodes.Add(data);
		}

		public void DropCanceled(TreeNode<TTreeViewItem> data, PointerEventData eventData)
		{
		}

		public bool CanReceiveDrop(TTreeViewItem data, PointerEventData eventData)
		{
			return true;
		}

		public void Drop(TTreeViewItem data, PointerEventData eventData)
		{
			TTreeView val = Source;
			if (val.Nodes == null)
			{
				TTreeView val2 = Source;
				val2.Nodes = new ObservableList<TreeNode<TTreeViewItem>>();
			}
			TreeNode<TTreeViewItem> item = new TreeNode<TTreeViewItem>(data, null, true);
			TTreeView val3 = Source;
			val3.Nodes.Add(item);
		}

		public void DropCanceled(TTreeViewItem data, PointerEventData eventData)
		{
		}
	}
}
