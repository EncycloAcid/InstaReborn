using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(ListViewBase))]
	public class TileViewScrollRectFitter : MonoBehaviour
	{
		private ListViewBase tileView;

		private bool isInited;

		protected Vector2 BaseSizeDelta;

		protected ResizeListener ResizeListener;

		public ListViewBase TileView
		{
			get
			{
				if (tileView == null)
				{
					tileView = GetComponent<ListViewBase>();
				}
				return tileView;
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				ScrollRect scrollRect = TileView.GetScrollRect();
				if (scrollRect != null)
				{
					ResizeListener = Utilites.GetOrAddComponent<ResizeListener>(scrollRect);
					BaseSizeDelta = (scrollRect.transform as RectTransform).sizeDelta;
					ApplyFitter();
				}
			}
		}

		protected void ResizeListenerOn()
		{
			ResizeListener.OnResize.AddListener(ApplyFitter);
		}

		protected void ResizeListenerOff()
		{
			ResizeListener.OnResize.RemoveListener(ApplyFitter);
		}

		public virtual void ApplyFitter()
		{
			ResizeListenerOff();
			float itemSpacingX = TileView.GetItemSpacingX();
			float itemSpacingY = TileView.GetItemSpacingY();
			ScrollRect scrollRect = TileView.GetScrollRect();
			RectTransform rectTransform = scrollRect.transform as RectTransform;
			Vector2 size = rectTransform.rect.size;
			Vector4 layoutMargin = TileView.GetLayoutMargin();
			size += BaseSizeDelta - rectTransform.sizeDelta;
			size.x -= layoutMargin.x + layoutMargin.y;
			size.y -= layoutMargin.z + layoutMargin.w;
			float defaultItemWidth = TileView.GetDefaultItemWidth();
			int num = Mathf.Max(1, Mathf.FloorToInt((size.x + itemSpacingX) / (defaultItemWidth + itemSpacingX)));
			float num2 = (float)num * (defaultItemWidth + itemSpacingX) - itemSpacingX + layoutMargin.x + layoutMargin.y;
			if (size.x != num2)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2);
			}
			float defaultItemHeight = TileView.GetDefaultItemHeight();
			int num3 = Mathf.Max(1, Mathf.FloorToInt((size.y + itemSpacingY) / (defaultItemHeight + itemSpacingY)));
			float num4 = (float)num3 * (defaultItemHeight + itemSpacingY) - itemSpacingY + layoutMargin.z;
			if (size.y != num4)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num4);
			}
			ResizeListenerOn();
		}

		public virtual void OnDestroy()
		{
			if (ResizeListener != null)
			{
				ResizeListenerOff();
			}
		}
	}
}
