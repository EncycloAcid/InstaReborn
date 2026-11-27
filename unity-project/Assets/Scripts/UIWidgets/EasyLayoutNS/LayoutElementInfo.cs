using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EasyLayoutNS
{
	public class LayoutElementInfo
	{
		protected EasyLayoutResizer Resizer;

		protected EasyLayout Layout;

		protected Vector3 Scale;

		protected bool ChangedWidth;

		protected bool ChangedHeight;

		protected float newWidth;

		protected float newHeight;

		protected List<ILayoutElement> LayoutElements = new List<ILayoutElement>();

		public RectTransform Rect { get; protected set; }

		public float Width { get; protected set; }

		public float Height { get; protected set; }

		public float Size
		{
			get
			{
				return (Layout.Stacking != Stackings.Horizontal) ? Height : Width;
			}
		}

		public float MinWidth { get; protected set; }

		public float MinHeight { get; protected set; }

		public float PreferredWidth { get; protected set; }

		public float PreferredHeight { get; protected set; }

		public float FlexibleWidth { get; protected set; }

		public float FlexibleHeight { get; protected set; }

		public float NewWidth
		{
			get
			{
				return newWidth;
			}
			set
			{
				newWidth = value;
				Width = value * Scale.x;
				ChangedWidth = true;
			}
		}

		public float NewHeight
		{
			get
			{
				return newHeight;
			}
			set
			{
				newHeight = value;
				Height = value * Scale.y;
				ChangedHeight = true;
			}
		}

		public void SetElement(RectTransform rectTransform, EasyLayoutResizer resizer, EasyLayout layout)
		{
			Rect = rectTransform;
			Resizer = resizer;
			Layout = layout;
			Scale = rectTransform.localScale;
			Width = rectTransform.rect.width * Scale.x;
			Height = rectTransform.rect.height * Scale.y;
			if (Layout.ChildrenWidth != ChildrenSize.DoNothing || Layout.ChildrenHeight != ChildrenSize.DoNothing)
			{
				RefreshLayoutElements();
			}
			if (Layout.ChildrenWidth != ChildrenSize.DoNothing)
			{
				Size widthValues = GetWidthValues();
				MinWidth = widthValues.Min;
				PreferredWidth = widthValues.Preferred;
				FlexibleWidth = widthValues.Flexible;
			}
			else
			{
				MinWidth = 0f;
				PreferredWidth = 0f;
				FlexibleWidth = 0f;
			}
			if (Layout.ChildrenHeight != ChildrenSize.DoNothing)
			{
				Size heightValues = GetHeightValues();
				MinHeight = heightValues.Min;
				PreferredHeight = heightValues.Preferred;
				FlexibleHeight = heightValues.Flexible;
			}
			else
			{
				MinHeight = 0f;
				PreferredHeight = 0f;
				FlexibleHeight = 0f;
			}
			newWidth = 0f;
			newHeight = 0f;
			ChangedWidth = false;
			ChangedHeight = false;
		}

		protected Size GetWidthValues()
		{
			if (Rect == null)
			{
				return default(Size);
			}
			if (Rect.gameObject.activeInHierarchy)
			{
				return new Size
				{
					Min = Mathf.Max(0f, LayoutUtility.GetMinWidth(Rect)),
					Preferred = Mathf.Max(0f, LayoutUtility.GetPreferredWidth(Rect)),
					Flexible = Mathf.Max(0f, LayoutUtility.GetFlexibleWidth(Rect))
				};
			}
			return GetLayoutWidths();
		}

		protected Size GetHeightValues()
		{
			if (Rect == null)
			{
				return default(Size);
			}
			if (Rect.gameObject.activeInHierarchy)
			{
				return new Size
				{
					Min = Mathf.Max(0f, LayoutUtility.GetMinHeight(Rect)),
					Preferred = Mathf.Max(0f, LayoutUtility.GetPreferredHeight(Rect)),
					Flexible = Mathf.Max(0f, LayoutUtility.GetFlexibleHeight(Rect))
				};
			}
			return GetLayoutHeights();
		}

		public void SetSize(RectTransform.Axis axis, float size)
		{
			if (axis == RectTransform.Axis.Horizontal)
			{
				NewWidth = size;
			}
			else
			{
				NewHeight = size;
			}
		}

		public void ApplyResize()
		{
			DrivenTransformProperties drivenTransformProperties = DrivenTransformProperties.AnchoredPosition3D;
			if (ChangedWidth)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaX;
				Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NewWidth);
			}
			if (ChangedHeight)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaY;
				Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, NewHeight);
			}
			if (ChangedWidth || ChangedHeight)
			{
				Resizer.PropertiesTracker.Add(Layout, Rect, drivenTransformProperties);
			}
		}

		protected Size GetLayoutWidths()
		{
			int num = MaxPriority(LayoutElements);
			Size result = default(Size);
			foreach (ILayoutElement layoutElement in LayoutElements)
			{
				if (layoutElement.layoutPriority == num)
				{
					result.Min = Mathf.Max(result.Min, layoutElement.minWidth);
					result.Preferred = Mathf.Max(result.Preferred, Mathf.Max(layoutElement.preferredWidth, layoutElement.minWidth));
					result.Flexible = Mathf.Max(result.Flexible, layoutElement.flexibleWidth);
				}
			}
			return result;
		}

		protected void RefreshLayoutElements()
		{
			LayoutElements.Clear();
			Rect.GetComponents(LayoutElements);
		}

		protected Size GetLayoutHeights()
		{
			int num = MaxPriority(LayoutElements);
			Size result = default(Size);
			foreach (ILayoutElement layoutElement in LayoutElements)
			{
				if (layoutElement.layoutPriority == num)
				{
					result.Min = Mathf.Max(result.Min, layoutElement.minHeight);
					result.Preferred = Mathf.Max(result.Preferred, Mathf.Max(layoutElement.preferredHeight, layoutElement.minHeight));
					result.Flexible = Mathf.Max(result.Flexible, layoutElement.flexibleHeight);
				}
			}
			return result;
		}

		protected static int MaxPriority(List<ILayoutElement> elements)
		{
			if (elements.Count == 0)
			{
				return 0;
			}
			int num = elements[0].layoutPriority;
			for (int i = 1; i < elements.Count; i++)
			{
				num = Mathf.Max(num, elements[i].layoutPriority);
			}
			return num;
		}
	}
}
