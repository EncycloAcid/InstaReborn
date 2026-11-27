using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TreeView Node Drop Support")]
	[RequireComponent(typeof(TreeViewComponent))]
	public class TreeViewNodeDropSupport : TreeViewCustomNodeDropSupport<TreeView, TreeViewComponent, TreeViewItem>, IDropSupport<ListViewIconsItemDescription>
	{
		public bool CanReceiveDrop(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			return true;
		}

		public void Drop(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			TreeNode<TreeViewItem> node = base.Source.Node;
			if (node.Nodes == null)
			{
				node.Nodes = new ObservableList<TreeNode<TreeViewItem>>();
			}
			TreeViewItem treeViewItem = new TreeViewItem(data.Name);
			treeViewItem.LocalizedName = data.LocalizedName;
			treeViewItem.Icon = data.Icon;
			treeViewItem.Value = data.Value;
			TreeViewItem nodeItem = treeViewItem;
			TreeNode<TreeViewItem> item = new TreeNode<TreeViewItem>(nodeItem);
			node.Nodes.Add(item);
		}

		public void DropCanceled(ListViewIconsItemDescription data, PointerEventData eventData)
		{
		}
	}
}
