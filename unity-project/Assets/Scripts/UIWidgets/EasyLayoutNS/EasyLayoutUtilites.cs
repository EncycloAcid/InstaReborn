using System.Collections.Generic;
using UnityEngine;

namespace EasyLayoutNS
{
	public static class EasyLayoutUtilites
	{
		public static int MaxCount(List<List<LayoutElementInfo>> group)
		{
			int num = 0;
			foreach (List<LayoutElementInfo> item in group)
			{
				num = Mathf.Max(num, item.Count);
			}
			return num;
		}

		public static List<List<T>> Transpose<T>(List<List<T>> group)
		{
			List<List<T>> list = new List<List<T>>();
			for (int i = 0; i < group.Count; i++)
			{
				for (int j = 0; j < group[i].Count; j++)
				{
					if (list.Count <= j)
					{
						list.Add(new List<T>());
					}
					list[j].Add(group[i][j]);
				}
			}
			return list;
		}

		public static float ScaledWidth(RectTransform ui)
		{
			return ui.rect.width * ui.localScale.x;
		}

		public static float ScaledHeight(RectTransform ui)
		{
			return ui.rect.height * ui.localScale.y;
		}
	}
}
