using System;
using System.Collections.Generic;
using System.Linq;

namespace UIWidgets
{
	public class ListViewIcons : ListViewCustom<ListViewIconsItemComponent, ListViewIconsItemDescription>
	{
		[NonSerialized]
		private bool isListViewIconsInited;

		protected Comparison<ListViewIconsItemDescription> ItemsComparison = (ListViewIconsItemDescription x, ListViewIconsItemDescription y) => (x.LocalizedName ?? x.Name).CompareTo(y.LocalizedName ?? y.Name);

		public override void Init()
		{
			if (isListViewIconsInited)
			{
				return;
			}
			isListViewIconsInited = true;
			base.Init();
			base.SortFunc = (IEnumerable<ListViewIconsItemDescription> list) => list.OrderBy((ListViewIconsItemDescription item) => item.LocalizedName ?? item.Name);
		}
	}
}
