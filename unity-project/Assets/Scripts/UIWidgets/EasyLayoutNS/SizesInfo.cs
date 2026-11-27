using System.Collections.Generic;

namespace EasyLayoutNS
{
	public struct SizesInfo
	{
		public float TotalMin;

		public float TotalPreferred;

		public float TotalFlexible;

		public Size[] Sizes;

		public override int GetHashCode()
		{
			return TotalMin.GetHashCode() ^ TotalPreferred.GetHashCode() ^ TotalFlexible.GetHashCode() ^ Sizes.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is SizesInfo))
			{
				return false;
			}
			return Equals((SizesInfo)obj);
		}

		public bool Equals(SizesInfo other)
		{
			if (TotalMin != other.TotalMin)
			{
				return false;
			}
			if (TotalPreferred != other.TotalPreferred)
			{
				return false;
			}
			if (TotalFlexible != other.TotalFlexible)
			{
				return false;
			}
			return Sizes == other.Sizes;
		}

		public static bool operator ==(SizesInfo sizesInfo1, SizesInfo sizesInfo2)
		{
			return sizesInfo1.Equals(sizesInfo2);
		}

		public static bool operator !=(SizesInfo sizesInfo1, SizesInfo sizesInfo2)
		{
			return !sizesInfo1.Equals(sizesInfo2);
		}

		public static SizesInfo GetSizesInfo(Size[] sizes)
		{
			SizesInfo result = new SizesInfo
			{
				Sizes = sizes
			};
			for (int i = 0; i < sizes.Length; i++)
			{
				result.TotalMin += sizes[i].Min;
				result.TotalPreferred += sizes[i].Preferred;
				result.TotalFlexible += sizes[i].Flexible;
			}
			if (result.TotalFlexible == 0f)
			{
				for (int j = 0; j < sizes.Length; j++)
				{
					sizes[j].Flexible = 1f;
				}
				result.TotalFlexible += sizes.Length;
			}
			return result;
		}

		public static SizesInfo GetWidths(List<LayoutElementInfo> elems)
		{
			Size[] array = new Size[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = new Size
				{
					Min = elems[i].MinWidth,
					Preferred = elems[i].PreferredWidth,
					Flexible = elems[i].FlexibleWidth
				};
			}
			return GetSizesInfo(array);
		}

		public static SizesInfo GetHeights(List<LayoutElementInfo> elems)
		{
			Size[] array = new Size[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = new Size
				{
					Min = elems[i].MinHeight,
					Preferred = elems[i].PreferredHeight,
					Flexible = elems[i].FlexibleHeight
				};
			}
			return GetSizesInfo(array);
		}

		public static SizesInfo GetWidths(List<List<LayoutElementInfo>> elems)
		{
			Size[] array = new Size[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = Size.MaxWidths(elems[i]);
			}
			return GetSizesInfo(array);
		}

		public static SizesInfo GetHeights(List<List<LayoutElementInfo>> elems)
		{
			Size[] array = new Size[elems.Count];
			for (int i = 0; i < elems.Count; i++)
			{
				array[i] = Size.MaxHeights(elems[i]);
			}
			return GetSizesInfo(array);
		}
	}
}
