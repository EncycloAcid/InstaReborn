using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TreeView Drop Support")]
	[RequireComponent(typeof(TreeView))]
	public class TreeViewDropSupport : TreeViewCustomDropSupport<TreeView, TreeViewComponent, TreeViewItem>, IDropSupport<ListViewIconsItemDescription>
	{
		public bool CanReceiveDrop(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			return true;
		}

		public void Drop(ListViewIconsItemDescription data, PointerEventData eventData)
		{
			if (base.Source.Nodes == null)
			{
				base.Source.Nodes = new ObservableList<TreeNode<TreeViewItem>>();
			}
			TreeViewItem treeViewItem = new TreeViewItem(data.Name, data.Icon);
			treeViewItem.LocalizedName = data.LocalizedName;
			treeViewItem.Value = data.Value;
			TreeViewItem nodeItem = treeViewItem;
			TreeNode<TreeViewItem> item = new TreeNode<TreeViewItem>(nodeItem, null, true);
			base.Source.Nodes.Add(item);
		}

		public void DropCanceled(ListViewIconsItemDescription data, PointerEventData eventData)
		{
		}
	}
}
