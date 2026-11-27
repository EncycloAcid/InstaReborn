using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/ListViewIcons Drag Support")]
	[RequireComponent(typeof(ListViewIconsItemComponent))]
	public class ListViewIconsDragSupport : ListViewCustomDragSupport<ListViewIcons, ListViewIconsItemComponent, ListViewIconsItemDescription>
	{
		protected override ListViewIconsItemDescription GetData(ListViewIconsItemComponent component)
		{
			return component.Item;
		}

		protected override void SetDragInfoData(ListViewIconsItemDescription data)
		{
			DragInfo.SetData(data);
		}
	}
}
