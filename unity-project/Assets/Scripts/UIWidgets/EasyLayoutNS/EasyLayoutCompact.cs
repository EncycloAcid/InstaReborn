using System.Collections.Generic;

namespace EasyLayoutNS
{
	public static class EasyLayoutCompact
	{
		public static void Group(List<LayoutElementInfo> elements, float baseLength, EasyLayout layout, List<List<LayoutElementInfo>> resultedGroup)
		{
			if (elements.Count != 0)
			{
				if (layout.Stacking == Stackings.Horizontal)
				{
					GroupHorizontal(elements, baseLength, layout, resultedGroup);
				}
				else
				{
					GroupVertical(elements, baseLength, layout, resultedGroup);
				}
				int count = resultedGroup.Count;
				int num = EasyLayoutUtilites.MaxCount(resultedGroup);
				if (layout.CompactConstraint == CompactConstraints.MaxRowCount && count > layout.ConstraintCount)
				{
					resultedGroup.Clear();
					EasyLayoutGrid.GroupByRows(elements, layout, resultedGroup);
				}
				else if (layout.CompactConstraint == CompactConstraints.MaxColumnCount && num > layout.ConstraintCount)
				{
					resultedGroup.Clear();
					EasyLayoutGrid.GroupByColumns(elements, layout, resultedGroup);
				}
			}
		}

		private static void GroupHorizontal(List<LayoutElementInfo> elements, float baseLength, EasyLayout layout, List<List<LayoutElementInfo>> resultedGroup)
		{
			float num = baseLength;
			float x = layout.Spacing.x;
			List<LayoutElementInfo> list = new List<LayoutElementInfo>();
			resultedGroup.Add(list);
			foreach (LayoutElementInfo element in elements)
			{
				if (list.Count == 0)
				{
					num -= element.Size;
					list.Add(element);
					continue;
				}
				if (num >= element.Size + x)
				{
					num -= element.Size + x;
					list.Add(element);
					continue;
				}
				num = baseLength - element.Size;
				list = new List<LayoutElementInfo>();
				resultedGroup.Add(list);
				list.Add(element);
			}
		}

		private static void GroupVertical(List<LayoutElementInfo> elements, float baseLength, EasyLayout layout, List<List<LayoutElementInfo>> group)
		{
			float num = baseLength;
			float y = layout.Spacing.y;
			int num2 = 0;
			group.Add(new List<LayoutElementInfo>());
			foreach (LayoutElementInfo element in elements)
			{
				if (group[num2].Count == 0)
				{
					num -= element.Size;
					group[num2].Add(element);
				}
				else if (num >= element.Size + y)
				{
					num -= element.Size + y;
					num2++;
					if (group.Count == num2)
					{
						group.Add(new List<LayoutElementInfo>());
					}
					group[num2].Add(element);
				}
				else
				{
					num = baseLength - element.Size;
					group[0].Add(element);
					num2 = 0;
				}
			}
		}
	}
}
