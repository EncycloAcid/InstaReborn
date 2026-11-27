using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class TreeViewCustomNodeDropSupport<TTreeView, TTreeViewComponent, TTreeViewItem> : MonoBehaviour, IDropSupport<TreeNode<TTreeViewItem>>, IDropSupport<TTreeViewItem> where TTreeView : TreeViewCustom<TTreeViewComponent, TTreeViewItem> where TTreeViewComponent : TreeViewComponentBase<TTreeViewItem>
	{
		private TTreeViewComponent source;

		public TTreeViewComponent Source
		{
			get
			{
				if (source == null)
				{
					source = GetComponent<TTreeViewComponent>();
				}
				return source;
			}
		}

		public bool CanReceiveDrop(TreeNode<TTreeViewItem> data, PointerEventData eventData)
		{
			TTreeViewComponent val = Source;
			return data.CanBeParent(val.Node);
		}

		public void Drop(TreeNode<TTreeViewItem> data, PointerEventData eventData)
		{
			TTreeView val = Source.Owner as TTreeView;
			val.Nodes.BeginUpdate();
			TTreeViewComponent val2 = Source;
			val2.Node.IsExpanded = true;
			TTreeViewComponent val3 = Source;
			data.Parent = val3.Node;
			val.Nodes.EndUpdate();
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
			TTreeViewComponent val = Source;
			TreeNode<TTreeViewItem> node = val.Node;
			if (node.Nodes == null)
			{
				node.Nodes = new ObservableList<TreeNode<TTreeViewItem>>();
			}
			TreeNode<TTreeViewItem> item = new TreeNode<TTreeViewItem>(data, null, true);
			node.Nodes.Add(item);
		}

		public void DropCanceled(TTreeViewItem data, PointerEventData eventData)
		{
		}
	}
}
