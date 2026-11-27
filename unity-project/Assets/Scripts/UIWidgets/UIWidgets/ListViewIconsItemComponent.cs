using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewIconsItemComponent : ListViewItem, IResizableItem, IViewData<ListViewIconsItemDescription>, IViewData<TreeViewItem>
	{
		[SerializeField]
		public Image Icon;

		[SerializeField]
		public Text Text;

		public bool SetNativeSize = true;

		public GameObject[] ObjectsToResize
		{
			get
			{
				return new GameObject[2]
				{
					Icon.transform.parent.gameObject,
					Text.gameObject
				};
			}
		}

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[1] { Text };
			}
		}

		public ListViewIconsItemDescription Item { get; protected set; }

		public virtual void SetData(ListViewIconsItemDescription item)
		{
			Item = item;
			base.name = ((item != null) ? item.Name : "DefaultItem (Clone)");
			if (Item == null)
			{
				if (Icon != null)
				{
					Icon.sprite = null;
				}
				Text.text = string.Empty;
			}
			else
			{
				if (Icon != null)
				{
					Icon.sprite = Item.Icon;
				}
				Text.text = Item.LocalizedName ?? Item.Name;
			}
			if (SetNativeSize && Icon != null)
			{
				Icon.SetNativeSize();
			}
			if (Icon != null)
			{
				Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
			}
		}

		public virtual void SetData(TreeViewItem item)
		{
			SetData(new ListViewIconsItemDescription
			{
				Name = item.Name,
				LocalizedName = item.LocalizedName,
				Icon = item.Icon,
				Value = item.Value
			});
		}

		public override void MovedToCache()
		{
			if (Icon != null)
			{
				Icon.sprite = null;
			}
		}
	}
}
