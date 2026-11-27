using System.Collections.Generic;
using UnityEngine;

namespace EasyLayoutNS
{
	public static class EasyLayoutGrid
	{
		private static int GetMaxColumnsCount(List<LayoutElementInfo> uiElements, float baseLength, EasyLayout layout, int maxColumns)
		{
			float num = baseLength;
			float num2 = ((layout.Stacking != Stackings.Horizontal) ? layout.Spacing.y : layout.Spacing.x);
			bool flag = false;
			int num3 = maxColumns;
			int num4 = 0;
			for (int i = 0; i < uiElements.Count; i++)
			{
				if (num4 == maxColumns)
				{
					flag = true;
					num3 = Mathf.Min(num3, num4);
					num4 = 1;
					num = baseLength - uiElements[i].Size;
				}
				else if (num4 == 0)
				{
					num4 = 1;
					num = baseLength - uiElements[i].Size;
				}
				else if (num >= uiElements[i].Size + num2)
				{
					num -= uiElements[i].Size + num2;
					num4++;
				}
				else
				{
					flag = true;
					num3 = Mathf.Min(num3, num4);
					num4 = 1;
					num = baseLength - uiElements[i].Size;
				}
			}
			if (!flag)
			{
				num3 = num4;
			}
			return num3;
		}

		private static void GroupByColumnsVertical(List<LayoutElementInfo> uiElements, int maxColumns, List<List<LayoutElementInfo>> resultedGroup)
		{
			int num = 0;
			for (int i = 0; i < maxColumns; i++)
			{
				int num2 = Mathf.CeilToInt((float)(uiElements.Count - num) / (float)(maxColumns - i));
				for (int j = 0; j < num2; j++)
				{
					if (j == resultedGroup.Count)
					{
						resultedGroup.Add(new List<LayoutElementInfo>());
					}
					resultedGroup[j].Add(uiElements[num]);
					num++;
				}
			}
		}

		private static void GroupByColumnsHorizontal(List<LayoutElementInfo> uiElements, int maxColumns, List<List<LayoutElementInfo>> resultedGroup)
		{
			for (int i = 0; i < uiElements.Count; i += maxColumns)
			{
				resultedGroup.Add(uiElements.GetRange(i, Mathf.Min(maxColumns, uiElements.Count - i)));
			}
		}

		private static void GroupByRowsVertical(List<LayoutElementInfo> uiElements, int maxRows, List<List<LayoutElementInfo>> resultedGroup)
		{
			for (int i = 0; i < uiElements.Count; i++)
			{
				int num = i % maxRows;
				if (resultedGroup.Count == num)
				{
					resultedGroup.Add(new List<LayoutElementInfo>());
				}
				resultedGroup[num].Add(uiElements[i]);
			}
		}

		private static void GroupByRowsHorizontal(List<LayoutElementInfo> uiElements, int maxRows, List<List<LayoutElementInfo>> resultedGroup)
		{
			int num = 0;
			for (int i = 0; i < maxRows; i++)
			{
				resultedGroup.Add(new List<LayoutElementInfo>());
				int num2 = Mathf.CeilToInt((float)(uiElements.Count - num) / (float)(maxRows - i));
				for (int j = 0; j < num2; j++)
				{
					resultedGroup[i].Add(uiElements[num]);
					num++;
				}
			}
		}

		public static void GroupByColumns(List<LayoutElementInfo> uiElements, EasyLayout layout, List<List<LayoutElementInfo>> resultedGroup)
		{
			if (layout.Stacking == Stackings.Horizontal)
			{
				GroupByColumnsHorizontal(uiElements, layout.ConstraintCount, resultedGroup);
			}
			else
			{
				GroupByColumnsVertical(uiElements, layout.ConstraintCount, resultedGroup);
			}
		}

		public static void GroupByRows(List<LayoutElementInfo> uiElements, EasyLayout layout, List<List<LayoutElementInfo>> resultedGroup)
		{
			if (layout.Stacking == Stackings.Horizontal)
			{
				GroupByRowsHorizontal(uiElements, layout.ConstraintCount, resultedGroup);
			}
			else
			{
				GroupByRowsVertical(uiElements, layout.ConstraintCount, resultedGroup);
			}
		}

		public static void Group(List<LayoutElementInfo> uiElements, float baseLength, EasyLayout layout, List<List<LayoutElementInfo>> resultedGroup)
		{
			if (layout.GridConstraint == GridConstraints.Flexible)
			{
				GroupFlexible(uiElements, baseLength, layout, resultedGroup);
			}
			else if (layout.GridConstraint == GridConstraints.FixedRowCount)
			{
				GroupByRows(uiElements, layout, resultedGroup);
			}
			else if (layout.GridConstraint == GridConstraints.FixedColumnCount)
			{
				GroupByColumns(uiElements, layout, resultedGroup);
			}
		}

		public static void GroupFlexible(List<LayoutElementInfo> uiElements, float baseLength, EasyLayout layout, List<List<LayoutElementInfo>> resultedGroup)
		{
			int num = 999999;
			while (true)
			{
				int maxColumnsCount = GetMaxColumnsCount(uiElements, baseLength, layout, num);
				if (num == maxColumnsCount || maxColumnsCount == 1)
				{
					break;
				}
				num = maxColumnsCount;
			}
			if (layout.Stacking == Stackings.Horizontal)
			{
				GroupByColumnsHorizontal(uiElements, num, resultedGroup);
			}
			else
			{
				GroupByRowsVertical(uiElements, num, resultedGroup);
			}
		}
	}
}
