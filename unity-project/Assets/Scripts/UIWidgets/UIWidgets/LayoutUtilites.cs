using System;
using EasyLayoutNS;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public static class LayoutUtilites
	{
		public static void UpdateLayout(LayoutGroup layout)
		{
			if (!(layout == null))
			{
				layout.CalculateLayoutInputHorizontal();
				layout.SetLayoutHorizontal();
				layout.CalculateLayoutInputVertical();
				layout.SetLayoutVertical();
			}
		}

		public static void UpdateLayoutsRecursive(Component component)
		{
			LayoutGroup[] componentsInChildren = component.GetComponentsInChildren<LayoutGroup>();
			Array.Reverse(componentsInChildren);
			componentsInChildren.ForEach(UpdateLayout);
			UpdateLayout(component.GetComponent<LayoutGroup>());
		}

		public static void SetPaddingLeft(LayoutGroup layout, float size)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				horizontalOrVerticalLayoutGroup.padding.left = Mathf.RoundToInt(size);
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				Padding paddingInner = easyLayout.PaddingInner;
				paddingInner.Left = size;
				easyLayout.PaddingInner = paddingInner;
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static void SetPaddingRight(LayoutGroup layout, float size)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				horizontalOrVerticalLayoutGroup.padding.right = Mathf.RoundToInt(size);
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				Padding paddingInner = easyLayout.PaddingInner;
				paddingInner.Right = size;
				easyLayout.PaddingInner = paddingInner;
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static void SetPaddingTop(LayoutGroup layout, float size)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				horizontalOrVerticalLayoutGroup.padding.top = Mathf.RoundToInt(size);
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				Padding paddingInner = easyLayout.PaddingInner;
				paddingInner.Top = size;
				easyLayout.PaddingInner = paddingInner;
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static void SetPaddingBottom(LayoutGroup layout, float size)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				horizontalOrVerticalLayoutGroup.padding.bottom = Mathf.RoundToInt(size);
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				Padding paddingInner = easyLayout.PaddingInner;
				paddingInner.Bottom = size;
				easyLayout.PaddingInner = paddingInner;
				LayoutRebuilder.MarkLayoutForRebuild(layout.transform as RectTransform);
				return;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static float GetPaddingLeft(LayoutGroup layout)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				return horizontalOrVerticalLayoutGroup.padding.left;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				return easyLayout.PaddingInner.Left;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static float GetPaddingRight(LayoutGroup layout)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				return horizontalOrVerticalLayoutGroup.padding.right;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				return easyLayout.PaddingInner.Right;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static float GetPaddingTop(LayoutGroup layout)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				return horizontalOrVerticalLayoutGroup.padding.top;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				return easyLayout.PaddingInner.Top;
			}
			throw new ArgumentException("Unsupported layout type.");
		}

		public static float GetPaddingBottom(LayoutGroup layout)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = layout as HorizontalOrVerticalLayoutGroup;
			if (horizontalOrVerticalLayoutGroup != null)
			{
				return horizontalOrVerticalLayoutGroup.padding.bottom;
			}
			EasyLayout easyLayout = layout as EasyLayout;
			if (easyLayout != null)
			{
				return easyLayout.PaddingInner.Bottom;
			}
			throw new ArgumentException("Unsupported layout type.");
		}
	}
}
