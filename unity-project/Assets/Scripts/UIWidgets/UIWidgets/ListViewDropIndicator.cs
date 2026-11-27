using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewDropIndicator : MonoBehaviour, IStylable
	{
		private LayoutElement layoutElement;

		public LayoutElement LayoutElement
		{
			get
			{
				if (layoutElement == null)
				{
					layoutElement = Utilites.GetOrAddComponent<LayoutElement>(this);
				}
				return layoutElement;
			}
		}

		public virtual void Show(int index, ListViewBase listView)
		{
			if (index == -1)
			{
				Hide();
				return;
			}
			float size = ((!listView.IsHorizontal()) ? listView.GetDefaultItemWidth() : listView.GetDefaultItemHeight());
			float itemPosition = listView.GetItemPosition(index);
			Vector2 anchoredPosition = ((!listView.IsHorizontal()) ? new Vector2(0f, 0f - itemPosition) : new Vector2(itemPosition, 0f));
			RectTransform rectTransform = base.transform as RectTransform;
			if (listView.IsHorizontal())
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 2f);
			}
			else
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 2f);
			}
			int itemsPerBlock = listView.GetItemsPerBlock();
			if (itemsPerBlock == 1)
			{
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				if (listView.IsHorizontal())
				{
					rectTransform.anchorMin = new Vector2(0f, 0.5f);
					rectTransform.anchorMax = new Vector2(0f, 0.5f);
				}
				else
				{
					rectTransform.anchorMin = new Vector2(0.5f, 1f);
					rectTransform.anchorMax = new Vector2(0.5f, 1f);
				}
			}
			else
			{
				int num = index % itemsPerBlock;
				if (listView.IsHorizontal())
				{
					rectTransform.pivot = new Vector2(0f, 1f);
					rectTransform.anchorMin = new Vector2(0f, 1f);
					rectTransform.anchorMax = new Vector2(0f, 1f);
					anchoredPosition.y = (float)(-num) * (listView.GetDefaultItemHeight() + listView.GetItemSpacingY());
				}
				else
				{
					rectTransform.pivot = new Vector2(0f, 0f);
					rectTransform.anchorMin = new Vector2(0f, 1f);
					rectTransform.anchorMax = new Vector2(0f, 1f);
					anchoredPosition.x = (float)num * (listView.GetDefaultItemWidth() + listView.GetItemSpacingX());
				}
			}
			rectTransform.anchoredPosition = anchoredPosition;
			rectTransform.SetParent(listView.Container, false);
			rectTransform.SetAsLastSibling();
			LayoutElement.ignoreLayout = true;
			base.gameObject.SetActive(true);
		}

		public virtual void Hide()
		{
			base.gameObject.SetActive(false);
		}

		public virtual bool SetStyle(Style style)
		{
			Image component = GetComponent<Image>();
			if (component != null)
			{
				component.color = style.Collections.DefaultColor;
			}
			return true;
		}
	}
}
