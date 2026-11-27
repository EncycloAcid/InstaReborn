using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace UIWidgets
{
	public static class Extensions
	{
		public static void ForEach<T>(this IEnumerable<T> enumerable, Action<T, int> handler)
		{
			int num = 0;
			foreach (T item in enumerable)
			{
				handler(item, num);
				num++;
			}
		}

		public static void ForEach<T>(this IEnumerable<T> enumerable, Action<T> handler)
		{
			foreach (T item in enumerable)
			{
				handler(item);
			}
		}

		public static ObservableList<T> ToObservableList<T>(this IEnumerable<T> enumerable, bool observeItems = true)
		{
			return new ObservableList<T>(enumerable, observeItems);
		}

		public static float SumFloat(this IList<float> list)
		{
			float num = 0f;
			for (int i = 0; i < list.Count; i++)
			{
				num += list[i];
			}
			return num;
		}

		public static float SumFloat(this IEnumerable<float> list)
		{
			float num = 0f;
			foreach (float item in list)
			{
				num += item;
			}
			return num;
		}

		public static float SumFloat<T>(this IList<T> list, Func<T, float> calculate)
		{
			float num = 0f;
			for (int i = 0; i < list.Count; i++)
			{
				num += calculate(list[i]);
			}
			return num;
		}

		public static float SumFloat<T>(this IEnumerable<T> list, Func<T, float> calculate)
		{
			float num = 0f;
			foreach (T item in list)
			{
				num += calculate(item);
			}
			return num;
		}

		public static List<TOutput> Convert<TInput, TOutput>(this List<TInput> input, Converter<TInput, TOutput> converter)
		{
			return input.ConvertAll(converter);
		}

		public static List<TreeNode<T>> GetAllSubNodes<T>(this ObservableList<TreeNode<T>> nodes)
		{
			List<TreeNode<T>> list = new List<TreeNode<T>>();
			foreach (TreeNode<T> item in (IEnumerable<TreeNode<T>>)nodes)
			{
				GetSubNodes(item.Nodes, list);
			}
			return list;
		}

		public static void GetSubNodes<T>(ObservableList<TreeNode<T>> nodes, List<TreeNode<T>> subnodes)
		{
			if (nodes == null)
			{
				return;
			}
			foreach (TreeNode<T> item in (IEnumerable<TreeNode<T>>)nodes)
			{
				subnodes.Add(item);
				GetSubNodes(item.Nodes, subnodes);
			}
		}

		public static string ToString<T>(this IList<T> list, string format) where T : IFormattable
		{
			return list.ToString(format, CultureInfo.CurrentCulture);
		}

		public static string ToString<T>(this IList<T> list, string format, IFormatProvider formatProvider) where T : IFormattable
		{
			if (list.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.Append(string.Format(format, list[i], formatProvider));
			}
			return stringBuilder.ToString();
		}

		public static string ToString<T>(this IList<T> list, string format, object arg1, IFormatProvider formatProvider) where T : IFormattable
		{
			if (list.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.Append(string.Format(format, list[i], arg1, formatProvider));
			}
			return stringBuilder.ToString();
		}
	}
}
