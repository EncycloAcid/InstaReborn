using System.Collections.Generic;
using UnityEngine;

namespace EasyLayoutNS
{
	public class EasyLayoutPositioner
	{
		protected EasyLayout Layout;

		private static readonly List<Vector2> GroupPositions = new List<Vector2>
		{
			new Vector2(0f, 1f),
			new Vector2(0.5f, 1f),
			new Vector2(1f, 1f),
			new Vector2(0f, 0.5f),
			new Vector2(0.5f, 0.5f),
			new Vector2(1f, 0.5f),
			new Vector2(0f, 0f),
			new Vector2(0.5f, 0f),
			new Vector2(1f, 0f)
		};

		private static readonly List<float> RowAligns = new List<float> { 0f, 0.5f, 1f };

		private static readonly List<float> InnerAligns = new List<float> { 0f, 0.5f, 1f };

		private List<float> RowsWidths = new List<float>();

		private List<float> MaxColumnsWidths = new List<float>();

		private List<float> ColumnsHeights = new List<float>();

		private List<float> MaxRowsHeights = new List<float>();

		private LayoutElementInfo element;

		public EasyLayoutPositioner(EasyLayout layout)
		{
			Layout = layout;
		}

		private void GetRowsWidths(List<List<LayoutElementInfo>> group)
		{
			RowsWidths.Clear();
			foreach (List<LayoutElementInfo> item in group)
			{
				float num = item.SumFloat((LayoutElementInfo x) => x.Width);
				RowsWidths.Add(num + (float)(item.Count - 1) * Layout.Spacing.x);
			}
		}

		private void GetMaxColumnsWidths(List<List<LayoutElementInfo>> group)
		{
			MaxColumnsWidths.Clear();
			for (int i = 0; i < group.Count; i++)
			{
				for (int j = 0; j < group[i].Count; j++)
				{
					if (MaxColumnsWidths.Count == j)
					{
						MaxColumnsWidths.Add(0f);
					}
					MaxColumnsWidths[j] = Mathf.Max(MaxColumnsWidths[j], group[i][j].Width);
				}
			}
		}

		private void GetColumnsHeights(List<List<LayoutElementInfo>> group)
		{
			ColumnsHeights.Clear();
			for (int i = 0; i < group.Count; i++)
			{
				float num = 0f;
				for (int j = 0; j < group[i].Count; j++)
				{
					num += group[i][j].Height;
				}
				ColumnsHeights.Add(num + (float)(group[i].Count - 1) * Layout.Spacing.y);
			}
		}

		private static float GetMaxRowHeight(List<LayoutElementInfo> row)
		{
			float num = 0f;
			for (int i = 0; i < row.Count; i++)
			{
				num = Mathf.Max(num, row[i].Height);
			}
			return num;
		}

		private void GetMaxRowsHeights(List<List<LayoutElementInfo>> group)
		{
			MaxRowsHeights.Clear();
			for (int i = 0; i < group.Count; i++)
			{
				MaxRowsHeights.Add(GetMaxRowHeight(group[i]));
			}
		}

		private static Vector2 GetMaxCellSize(List<LayoutElementInfo> row)
		{
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < row.Count; i++)
			{
				num = Mathf.Max(num, row[i].Width);
				num2 = Mathf.Max(num2, row[i].Height);
			}
			return new Vector2(num, num2);
		}

		private Vector2 GetAlignByWidth(LayoutElementInfo ui, float maxWidth, Vector2 cellMaxSize, float emptyWidth)
		{
			if (Layout.LayoutType == LayoutTypes.Compact)
			{
				return new Vector2(emptyWidth * RowAligns[(int)Layout.RowAlign], (cellMaxSize.y - ui.Height) * InnerAligns[(int)Layout.InnerAlign]);
			}
			Vector2 vector = GroupPositions[(int)Layout.CellAlign];
			return new Vector2((maxWidth - ui.Width) * vector.x, (cellMaxSize.y - ui.Height) * (1f - vector.y));
		}

		private Vector2 GetAlignByHeight(LayoutElementInfo ui, float maxHeight, Vector2 cellMaxSize, float emptyHeight)
		{
			if (Layout.LayoutType == LayoutTypes.Compact)
			{
				return new Vector2((cellMaxSize.x - ui.Width) * InnerAligns[(int)Layout.InnerAlign], emptyHeight * RowAligns[(int)Layout.RowAlign]);
			}
			Vector2 vector = GroupPositions[(int)Layout.CellAlign];
			return new Vector2((cellMaxSize.x - ui.Width) * (1f - vector.x), (maxHeight - ui.Height) * vector.y);
		}

		private Vector2 GetStartPosition()
		{
			RectTransform rectTransform = Layout.transform as RectTransform;
			Vector2 vector = GroupPositions[(int)Layout.GroupPosition];
			Vector2 result = new Vector2(rectTransform.rect.width * (vector.x - rectTransform.pivot.x), rectTransform.rect.height * (vector.y - rectTransform.pivot.y));
			result.x -= vector.x * Layout.UISize.x;
			result.y += (1f - vector.y) * Layout.UISize.y;
			result.x += Layout.GetMarginLeft() * ((1f - vector.x) * 2f - 1f);
			result.y += Layout.GetMarginTop() * ((1f - vector.y) * 2f - 1f);
			result.x += Layout.PaddingInner.Left;
			result.y -= Layout.PaddingInner.Top;
			return result;
		}

		public void SetPositions(List<List<LayoutElementInfo>> group)
		{
			if (Layout.Stacking == Stackings.Horizontal)
			{
				SetPositionsHorizontal(group);
			}
			else
			{
				SetPositionsVertical(group);
			}
		}

		private void SetPositionsHorizontal(List<List<LayoutElementInfo>> group)
		{
			Vector2 startPosition = GetStartPosition();
			Vector2 position = startPosition;
			float x = Layout.UISize.x;
			GetRowsWidths(group);
			GetMaxColumnsWidths(group);
			Vector2 vector = new Vector2(0f, 0f);
			for (int i = 0; i < group.Count; i++)
			{
				Vector2 maxCellSize = GetMaxCellSize(group[i]);
				for (int j = 0; j < group[i].Count; j++)
				{
					element = group[i][j];
					vector = GetAlignByWidth(element, MaxColumnsWidths[j], maxCellSize, x - RowsWidths[i]);
					Vector2 uIPosition = GetUIPosition(element, position, vector);
					if (element.Rect.localPosition.x != uIPosition.x || element.Rect.localPosition.y != uIPosition.y)
					{
						element.Rect.localPosition = uIPosition;
					}
					position.x += ((Layout.LayoutType != LayoutTypes.Compact) ? MaxColumnsWidths[j] : element.Width) + Layout.Spacing.x;
				}
				position.x = startPosition.x;
				position.y -= maxCellSize.y + Layout.Spacing.y;
			}
		}

		private void SetPositionsVertical(List<List<LayoutElementInfo>> group)
		{
			Vector2 startPosition = GetStartPosition();
			Vector2 position = startPosition;
			float y = Layout.UISize.y;
			GetMaxRowsHeights(group);
			group = EasyLayoutUtilites.Transpose(group);
			GetColumnsHeights(group);
			Vector2 vector = new Vector2(0f, 0f);
			for (int i = 0; i < group.Count; i++)
			{
				Vector2 maxCellSize = GetMaxCellSize(group[i]);
				for (int j = 0; j < group[i].Count; j++)
				{
					element = group[i][j];
					vector = GetAlignByHeight(element, MaxRowsHeights[j], maxCellSize, y - ColumnsHeights[i]);
					Vector2 uIPosition = GetUIPosition(element, position, vector);
					if (element.Rect.localPosition.x != uIPosition.x || element.Rect.localPosition.y != uIPosition.y)
					{
						element.Rect.localPosition = uIPosition;
					}
					position.y -= ((Layout.LayoutType != LayoutTypes.Compact) ? MaxRowsHeights[j] : element.Height) + Layout.Spacing.y;
				}
				position.y = startPosition.y;
				position.x += maxCellSize.x + Layout.Spacing.x;
			}
		}

		private static Vector2 GetUIPosition(LayoutElementInfo ui, Vector2 position, Vector2 align)
		{
			float num = ui.Width * ui.Rect.pivot.x;
			float num2 = ui.Height * ui.Rect.pivot.y;
			float x = position.x + num + align.x;
			float y = position.y - ui.Height + num2 - align.y;
			return new Vector2(x, y);
		}
	}
}
