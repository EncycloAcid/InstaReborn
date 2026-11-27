using System.Collections.Generic;
using UnityEngine;

namespace EasyLayoutNS
{
	public struct Size
	{
		public float Min;

		public float Preferred;

		public float Flexible;

		public override int GetHashCode()
		{
			return Min.GetHashCode() ^ Preferred.GetHashCode() ^ Flexible.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is Size))
			{
				return false;
			}
			return Equals((Size)obj);
		}

		public bool Equals(Size other)
		{
			if (Min != other.Min)
			{
				return false;
			}
			if (Preferred != other.Preferred)
			{
				return false;
			}
			return Flexible == other.Flexible;
		}

		public static bool operator ==(Size size1, Size size2)
		{
			return size1.Equals(size2);
		}

		public static bool operator !=(Size size1, Size size2)
		{
			return !size1.Equals(size2);
		}

		public static Size MaxWidths(List<LayoutElementInfo> elems)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			foreach (LayoutElementInfo elem in elems)
			{
				num = Mathf.Max(num, elem.MinWidth);
				num2 = Mathf.Max(num2, elem.PreferredWidth);
				num3 = Mathf.Max(num3, elem.FlexibleWidth);
			}
			return new Size
			{
				Min = num,
				Preferred = num2,
				Flexible = num3
			};
		}

		public static Size MaxHeights(List<LayoutElementInfo> elems)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			foreach (LayoutElementInfo elem in elems)
			{
				num = Mathf.Max(num, elem.MinHeight);
				num2 = Mathf.Max(num2, elem.PreferredHeight);
				num3 = Mathf.Max(num3, elem.FlexibleHeight);
			}
			return new Size
			{
				Min = num,
				Preferred = num2,
				Flexible = num3
			};
		}
	}
}
