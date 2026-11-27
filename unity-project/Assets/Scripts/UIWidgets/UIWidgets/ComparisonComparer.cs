using System;
using System.Collections.Generic;

namespace UIWidgets
{
	public class ComparisonComparer<T> : IComparer<T>
	{
		private readonly Comparison<T> comparison;

		public ComparisonComparer(Comparison<T> newComparison)
		{
			if (newComparison == null)
			{
				throw new ArgumentNullException("newComparison");
			}
			comparison = newComparison;
		}

		public int Compare(T x, T y)
		{
			return comparison(x, y);
		}
	}
}
