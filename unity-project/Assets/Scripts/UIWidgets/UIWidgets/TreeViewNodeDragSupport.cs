using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TreeView Node Drag Support")]
	[RequireComponent(typeof(TreeViewComponent))]
	public class TreeViewNodeDragSupport : TreeViewCustomNodeDragSupport<TreeViewComponent, ListViewIconsItemComponent, TreeViewItem>
	{
	}
}
