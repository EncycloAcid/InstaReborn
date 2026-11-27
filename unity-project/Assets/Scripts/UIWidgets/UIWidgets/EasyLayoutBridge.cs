using EasyLayoutNS;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class EasyLayoutBridge : ILayoutBridge
	{
		private bool isHorizontal;

		private EasyLayout Layout;

		private RectTransform DefaultItem;

		private ContentSizeFitter fitter;

		public bool IsHorizontal
		{
			get
			{
				return isHorizontal;
			}
			set
			{
				isHorizontal = value;
				UpdateDirection();
			}
		}

		public bool UpdateContentSizeFitter { get; set; }

		public EasyLayoutBridge(EasyLayout layout, RectTransform defaultItem, bool updateContentSizeFitter = true)
		{
			Layout = layout;
			DefaultItem = defaultItem;
			UpdateContentSizeFitter = updateContentSizeFitter;
			fitter = Layout.GetComponent<ContentSizeFitter>();
		}

		private void UpdateDirection()
		{
			Layout.Stacking = (isHorizontal ? Stackings.Vertical : Stackings.Horizontal);
			if (UpdateContentSizeFitter && fitter != null)
			{
				fitter.horizontalFit = (IsHorizontal ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained);
				fitter.verticalFit = ((!IsHorizontal) ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained);
			}
			if (Layout.LayoutType == LayoutTypes.Grid && Layout.GridConstraint != GridConstraints.Flexible)
			{
				Layout.GridConstraint = ((!isHorizontal) ? GridConstraints.FixedColumnCount : GridConstraints.FixedRowCount);
			}
			RectTransform rectTransform = Layout.transform as RectTransform;
			rectTransform.pivot = new Vector2(0f, 1f);
			if (isHorizontal)
			{
				rectTransform.anchorMin = new Vector2(0f, 0f);
				rectTransform.anchorMax = new Vector2(0f, 1f);
			}
			else
			{
				rectTransform.anchorMin = new Vector2(0f, 1f);
				rectTransform.anchorMax = new Vector2(1f, 1f);
			}
			rectTransform.sizeDelta = new Vector2(0f, 0f);
		}

		public void UpdateLayout()
		{
			Layout.UpdateLayout();
			if (fitter != null)
			{
				fitter.SetLayoutHorizontal();
				fitter.SetLayoutVertical();
			}
		}

		public void SetFiller(float first, float last)
		{
			Padding paddingInner = ((!IsHorizontal) ? new Padding(0f, 0f, first, last) : new Padding(first, last, 0f, 0f));
			Layout.PaddingInner = paddingInner;
		}

		public Vector2 GetItemSize()
		{
			Rect rect = DefaultItem.rect;
			float x = Mathf.Max(rect.width, LayoutUtility.GetPreferredWidth(DefaultItem));
			float y = Mathf.Max(rect.height, LayoutUtility.GetPreferredHeight(DefaultItem));
			return new Vector2(x, y);
		}

		public float GetMargin()
		{
			return (!IsHorizontal) ? Layout.GetMarginTop() : Layout.GetMarginLeft();
		}

		public float GetFullMargin()
		{
			return (!IsHorizontal) ? GetFullMarginY() : GetFullMarginX();
		}

		public float GetFullMarginX()
		{
			return Layout.GetMarginLeft() + Layout.GetMarginRight();
		}

		public float GetFullMarginY()
		{
			return Layout.GetMarginTop() + Layout.GetMarginBottom();
		}

		public Vector4 GetMarginSize()
		{
			return new Vector4(Layout.GetMarginLeft(), Layout.GetMarginRight(), Layout.GetMarginTop(), Layout.GetMarginBottom());
		}

		public float GetSpacing()
		{
			return (!IsHorizontal) ? Layout.Spacing.y : Layout.Spacing.x;
		}

		public float GetSpacingX()
		{
			return Layout.Spacing.x;
		}

		public float GetSpacingY()
		{
			return Layout.Spacing.y;
		}

		public int ColumnsConstraint(int columns)
		{
			if (Layout.LayoutType == LayoutTypes.Compact)
			{
				if (Layout.CompactConstraint == CompactConstraints.MaxColumnCount)
				{
					int a = Mathf.Max(1, Layout.CompactConstraintCount);
					return Mathf.Min(a, columns);
				}
			}
			else if (Layout.LayoutType == LayoutTypes.Grid && Layout.GridConstraint == GridConstraints.FixedColumnCount)
			{
				return Mathf.Max(1, Layout.GridConstraintCount);
			}
			return columns;
		}

		public int RowsConstraint(int rows)
		{
			if (Layout.LayoutType == LayoutTypes.Compact)
			{
				if (Layout.CompactConstraint == CompactConstraints.MaxRowCount)
				{
					int a = Mathf.Max(1, Layout.CompactConstraintCount);
					return Mathf.Min(a, rows);
				}
			}
			else if (Layout.LayoutType == LayoutTypes.Grid && Layout.GridConstraint == GridConstraints.FixedRowCount)
			{
				return Mathf.Max(1, Layout.GridConstraintCount);
			}
			return rows;
		}
	}
}
