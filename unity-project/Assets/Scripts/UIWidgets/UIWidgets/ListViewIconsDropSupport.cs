using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewIcons Drop Support")]
	[RequireComponent(typeof(ListViewIcons))]
	public class ListViewIconsDropSupport : ListViewCustomDropSupport<ListViewIcons, ListViewIconsItemComponent, ListViewIconsItemDescription>, IDropSupport<TreeNode<TreeViewItem>>
	{
		public bool CanReceiveDrop(TreeNode<TreeViewItem> data, PointerEventData eventData)
		{
			bool flag = data.Nodes == null || data.Nodes.Count == 0;
			if (flag)
			{
				int nearestIndex = base.ListView.GetNearestIndex(eventData);
				ShowDropIndicator(nearestIndex);
			}
			return flag;
		}

		public void Drop(TreeNode<TreeViewItem> data, PointerEventData eventData)
		{
			int nearestIndex = base.ListView.GetNearestIndex(eventData);
			ListViewIconsItemDescription listViewIconsItemDescription = new ListViewIconsItemDescription();
			listViewIconsItemDescription.Name = data.Item.Name;
			listViewIconsItemDescription.LocalizedName = data.Item.LocalizedName;
			listViewIconsItemDescription.Icon = data.Item.Icon;
			listViewIconsItemDescription.Value = data.Item.Value;
			ListViewIconsItemDescription item = listViewIconsItemDescription;
			AddItem(item, nearestIndex);
			if (DeleteNodeAfterDrop)
			{
				data.Parent = null;
			}
			HideDropIndicator();
		}

		public void DropCanceled(TreeNode<TreeViewItem> data, PointerEventData eventData)
		{
			HideDropIndicator();
		}
	}
}
