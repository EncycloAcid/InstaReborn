using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyLayoutNS
{
	public class EasyLayoutResizer
	{
		protected EasyLayout Layout;

		public DrivenRectTransformTracker PropertiesTracker;

		private float maxWidth = -1f;

		private float maxHeight = -1f;

		public EasyLayoutResizer(EasyLayout layout)
		{
			Layout = layout;
		}

		public void Clear()
		{
			PropertiesTracker.Clear();
		}

		public void ResizeElements(List<LayoutElementInfo> elements)
		{
			Clear();
			if ((Layout.ChildrenWidth == ChildrenSize.DoNothing && Layout.ChildrenHeight == ChildrenSize.DoNothing) || elements == null || elements.Count == 0)
			{
				return;
			}
			SetMaxSize(elements);
			foreach (LayoutElementInfo element in elements)
			{
				ResizeElement(element);
			}
		}

		private void SetMaxSize(List<LayoutElementInfo> elements)
		{
			float num = -1f;
			float num2 = -1f;
			foreach (LayoutElementInfo element in elements)
			{
				num = Mathf.Max(num, element.PreferredWidth);
				num2 = Mathf.Max(num2, element.PreferredHeight);
			}
			maxWidth = ((Layout.ChildrenWidth != ChildrenSize.SetMaxFromPreferred) ? (-1f) : num);
			maxHeight = ((Layout.ChildrenHeight != ChildrenSize.SetMaxFromPreferred) ? (-1f) : num2);
		}

		private void ResizeElement(LayoutElementInfo element)
		{
			if (Layout.ChildrenWidth != ChildrenSize.DoNothing)
			{
				element.NewWidth = ((maxWidth == -1f) ? element.PreferredWidth : maxWidth);
			}
			if (Layout.ChildrenHeight != ChildrenSize.DoNothing)
			{
				element.NewHeight = ((maxHeight == -1f) ? element.PreferredHeight : maxHeight);
			}
		}

		private void ShrinkOnOverflow(List<List<LayoutElementInfo>> group, Vector2 size)
		{
			if (group.Count == 0)
			{
				return;
			}
			int num = group.Count - 1;
			int num2 = EasyLayoutUtilites.MaxCount(group) - 1;
			Vector2 requiredSize = new Vector2(size.x - Layout.Spacing.x * (float)num2, size.y - Layout.Spacing.y * (float)num);
			Vector2 currentSize = new Vector2(Layout.UISize.x - Layout.Spacing.x * (float)num2, Layout.UISize.y - Layout.Spacing.y * (float)num);
			float shrinkScale = GetShrinkScale(requiredSize, currentSize);
			foreach (List<LayoutElementInfo> item in group)
			{
				foreach (LayoutElementInfo item2 in item)
				{
					item2.NewWidth = item2.Width * shrinkScale;
					item2.NewHeight = item2.Height * shrinkScale;
				}
			}
		}

		public void ResizeGroup(List<List<LayoutElementInfo>> group)
		{
			RectTransform rectTransform = Layout.transform as RectTransform;
			float x = rectTransform.rect.width - (Layout.GetMarginLeft() + Layout.GetMarginRight()) - (Layout.PaddingInner.Left + Layout.PaddingInner.Right);
			float y = rectTransform.rect.height - (Layout.GetMarginTop() + Layout.GetMarginBottom()) - (Layout.PaddingInner.Top + Layout.PaddingInner.Bottom);
			Vector2 size = new Vector2(x, y);
			if (Layout.ChildrenWidth == ChildrenSize.ShrinkOnOverflow && Layout.ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
			{
				ShrinkOnOverflow(group, size);
			}
			else if (Layout.LayoutType == LayoutTypes.Grid)
			{
				if (Layout.ChildrenWidth == ChildrenSize.FitContainer)
				{
					ResizeColumnWidthToFit(size.x, group);
				}
				else if (Layout.ChildrenWidth == ChildrenSize.ShrinkOnOverflow)
				{
					ShrinkColumnWidthToFit(size.x, group);
				}
				if (Layout.ChildrenHeight == ChildrenSize.FitContainer)
				{
					ResizeRowHeightToFit(size.y, group);
				}
				else if (Layout.ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
				{
					ShrinkRowHeightToFit(size.y, group);
				}
			}
			else if (Layout.Stacking == Stackings.Horizontal)
			{
				if (Layout.ChildrenWidth == ChildrenSize.FitContainer)
				{
					ResizeWidthToFit(size.x, group);
				}
				else if (Layout.ChildrenWidth == ChildrenSize.ShrinkOnOverflow)
				{
					ShrinkWidthToFit(size.x, group);
				}
				if (Layout.ChildrenHeight == ChildrenSize.FitContainer)
				{
					ResizeRowHeightToFit(size.y, group);
				}
				else if (Layout.ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
				{
					ShrinkRowHeightToFit(size.y, group);
				}
			}
			else
			{
				if (Layout.ChildrenWidth == ChildrenSize.FitContainer)
				{
					ResizeColumnWidthToFit(size.x, group);
				}
				else if (Layout.ChildrenWidth == ChildrenSize.ShrinkOnOverflow)
				{
					ShrinkColumnWidthToFit(size.x, group);
				}
				if (Layout.ChildrenHeight == ChildrenSize.FitContainer)
				{
					ResizeHeightToFit(size.y, group);
				}
				else if (Layout.ChildrenHeight == ChildrenSize.ShrinkOnOverflow)
				{
					ShrinkHeightToFit(size.y, group);
				}
			}
		}

		private static float GetShrinkScale(Vector2 requiredSize, Vector2 currentSize)
		{
			float num = requiredSize.x / currentSize.x;
			if (num > 1f || currentSize.y * num > requiredSize.y)
			{
				return Math.Min(1f, requiredSize.y / currentSize.y);
			}
			return Math.Min(1f, num);
		}

		private static void ResizeToFit(float size, List<LayoutElementInfo> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? SizesInfo.GetHeights(elems) : SizesInfo.GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
			float t = 0f;
			if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
			{
				t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
			}
			for (int i = 0; i < elems.Count; i++)
			{
				float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
				elems[i].SetSize(axis, size2);
			}
		}

		private static void ShrinkToFit(float size, List<LayoutElementInfo> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? SizesInfo.GetHeights(elems) : SizesInfo.GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			if (!(num > 0f))
			{
				float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
				float t = 0f;
				if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
				{
					t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
				}
				for (int i = 0; i < elems.Count; i++)
				{
					float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
					elems[i].SetSize(axis, size2);
				}
			}
		}

		private void ResizeHeightToFit(float height, List<List<LayoutElementInfo>> group)
		{
			List<List<LayoutElementInfo>> list = EasyLayoutUtilites.Transpose(group);
			for (int i = 0; i < list.Count; i++)
			{
				ResizeToFit(height, list[i], Layout.Spacing.y, RectTransform.Axis.Vertical);
			}
		}

		private void ShrinkHeightToFit(float height, List<List<LayoutElementInfo>> group)
		{
			List<List<LayoutElementInfo>> list = EasyLayoutUtilites.Transpose(group);
			for (int i = 0; i < list.Count; i++)
			{
				ShrinkToFit(height, list[i], Layout.Spacing.y, RectTransform.Axis.Vertical);
			}
		}

		private void ResizeWidthToFit(float width, List<List<LayoutElementInfo>> group)
		{
			for (int i = 0; i < group.Count; i++)
			{
				ResizeToFit(width, group[i], Layout.Spacing.x, RectTransform.Axis.Horizontal);
			}
		}

		private void ShrinkWidthToFit(float width, List<List<LayoutElementInfo>> group)
		{
			for (int i = 0; i < group.Count; i++)
			{
				ShrinkToFit(width, group[i], Layout.Spacing.x, RectTransform.Axis.Horizontal);
			}
		}

		private void ShrinkRowHeightToFit(float height, List<List<LayoutElementInfo>> group)
		{
			ShrinkToFit(height, group, Layout.Spacing.y, RectTransform.Axis.Vertical);
		}

		private void ResizeRowHeightToFit(float height, List<List<LayoutElementInfo>> group)
		{
			ResizeToFit(height, group, Layout.Spacing.y, RectTransform.Axis.Vertical);
		}

		private void ShrinkColumnWidthToFit(float width, List<List<LayoutElementInfo>> group)
		{
			List<List<LayoutElementInfo>> elems = EasyLayoutUtilites.Transpose(group);
			ShrinkToFit(width, elems, Layout.Spacing.x, RectTransform.Axis.Horizontal);
		}

		private void ResizeColumnWidthToFit(float width, List<List<LayoutElementInfo>> group)
		{
			List<List<LayoutElementInfo>> elems = EasyLayoutUtilites.Transpose(group);
			ResizeToFit(width, elems, Layout.Spacing.x, RectTransform.Axis.Horizontal);
		}

		private static void ShrinkToFit(float size, List<List<LayoutElementInfo>> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? SizesInfo.GetHeights(elems) : SizesInfo.GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			if (num > 0f)
			{
				return;
			}
			float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
			float t = 0f;
			if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
			{
				t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
			}
			for (int i = 0; i < elems.Count; i++)
			{
				float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
				for (int j = 0; j < elems[i].Count; j++)
				{
					elems[i][j].SetSize(axis, size2);
				}
			}
		}

		private static void ResizeToFit(float size, List<List<LayoutElementInfo>> elems, float spacing, RectTransform.Axis axis)
		{
			SizesInfo sizesInfo = ((axis != RectTransform.Axis.Horizontal) ? SizesInfo.GetHeights(elems) : SizesInfo.GetWidths(elems));
			float num = size - sizesInfo.TotalPreferred - (float)(elems.Count - 1) * spacing;
			float num2 = Mathf.Max(0f, num / sizesInfo.TotalFlexible);
			float t = 0f;
			if (sizesInfo.TotalMin != sizesInfo.TotalPreferred)
			{
				t = Mathf.Clamp01((size - sizesInfo.TotalMin - (float)(elems.Count - 1) * spacing) / (sizesInfo.TotalPreferred - sizesInfo.TotalMin));
			}
			for (int i = 0; i < elems.Count; i++)
			{
				float size2 = Mathf.Lerp(sizesInfo.Sizes[i].Min, sizesInfo.Sizes[i].Preferred, t) + num2 * sizesInfo.Sizes[i].Flexible;
				for (int j = 0; j < elems[i].Count; j++)
				{
					elems[i][j].SetSize(axis, size2);
				}
			}
		}
	}
}
