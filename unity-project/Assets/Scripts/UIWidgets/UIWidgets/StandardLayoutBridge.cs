using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class StandardLayoutBridge : ILayoutBridge
	{
		private bool isHorizontal;

		private HorizontalOrVerticalLayoutGroup Layout;

		private RectTransform DefaultItem;

		private LayoutElement FirstFiller;

		private LayoutElement LastFiller;

		private ContentSizeFitter fitter;

		public bool IsHorizontal
		{
			get
			{
				return isHorizontal;
			}
			set
			{
				throw new NotSupportedException("HorizontalLayoutGroup Or VerticalLayoutGroup direction cannot be change in runtime.");
			}
		}

		public bool UpdateContentSizeFitter { get; set; }

		public StandardLayoutBridge(HorizontalOrVerticalLayoutGroup layout, RectTransform defaultItem, bool updateContentSizeFitter = true)
		{
			LayoutUtilites.UpdateLayout(layout);
			Layout = layout;
			DefaultItem = defaultItem;
			UpdateContentSizeFitter = updateContentSizeFitter;
			isHorizontal = layout is HorizontalLayoutGroup;
			GameObject gameObject = new GameObject("FirstFiller");
			RectTransform orAddComponent = Utilites.GetOrAddComponent<RectTransform>(gameObject);
			orAddComponent.SetParent(Layout.transform, false);
			orAddComponent.localScale = Vector3.one;
			FirstFiller = gameObject.AddComponent<LayoutElement>();
			GameObject gameObject2 = new GameObject("LastFiller");
			RectTransform orAddComponent2 = Utilites.GetOrAddComponent<RectTransform>(gameObject2);
			orAddComponent2.SetParent(Layout.transform, false);
			orAddComponent2.localScale = Vector3.one;
			LastFiller = gameObject2.AddComponent<LayoutElement>();
			Vector2 itemSize = GetItemSize();
			if (IsHorizontal)
			{
				orAddComponent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, itemSize.y);
				orAddComponent2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, itemSize.y);
			}
			else
			{
				orAddComponent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, itemSize.x);
				orAddComponent2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, itemSize.x);
			}
			fitter = Layout.GetComponent<ContentSizeFitter>();
		}

		public void UpdateLayout()
		{
			LayoutUtilites.UpdateLayout(Layout);
			if (fitter != null)
			{
				fitter.SetLayoutHorizontal();
				fitter.SetLayoutVertical();
			}
		}

		public void SetFiller(float first, float last)
		{
			if (FirstFiller != null)
			{
				if (first == 0f)
				{
					FirstFiller.gameObject.SetActive(false);
				}
				else
				{
					FirstFiller.gameObject.SetActive(true);
					FirstFiller.transform.SetAsFirstSibling();
					if (IsHorizontal)
					{
						FirstFiller.preferredWidth = first - Layout.spacing;
					}
					else
					{
						FirstFiller.preferredHeight = first - Layout.spacing;
					}
				}
			}
			if (!(LastFiller != null))
			{
				return;
			}
			if (last == 0f)
			{
				LastFiller.gameObject.SetActive(false);
				return;
			}
			LastFiller.gameObject.SetActive(true);
			if (IsHorizontal)
			{
				LastFiller.preferredWidth = last - Layout.spacing;
			}
			else
			{
				LastFiller.preferredHeight = last - Layout.spacing;
			}
			LastFiller.transform.SetAsLastSibling();
		}

		public Vector2 GetItemSize()
		{
			return new Vector2(LayoutUtility.GetPreferredWidth(DefaultItem), LayoutUtility.GetPreferredHeight(DefaultItem));
		}

		public float GetMargin()
		{
			return (!IsHorizontal) ? Layout.padding.top : Layout.padding.left;
		}

		public float GetFullMargin()
		{
			return (!IsHorizontal) ? GetFullMarginY() : GetFullMarginX();
		}

		public float GetFullMarginX()
		{
			return Layout.padding.horizontal;
		}

		public float GetFullMarginY()
		{
			return Layout.padding.vertical;
		}

		public Vector4 GetMarginSize()
		{
			return new Vector4(Layout.padding.left, Layout.padding.right, Layout.padding.top, Layout.padding.bottom);
		}

		public float GetSpacing()
		{
			return Layout.spacing;
		}

		public float GetSpacingX()
		{
			return (!IsHorizontal) ? 0f : Layout.spacing;
		}

		public float GetSpacingY()
		{
			return (!IsHorizontal) ? Layout.spacing : 0f;
		}

		public int ColumnsConstraint(int columns)
		{
			return (!IsHorizontal) ? 1 : columns;
		}

		public int RowsConstraint(int rows)
		{
			return IsHorizontal ? 1 : rows;
		}
	}
}
