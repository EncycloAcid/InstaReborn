namespace UIWidgets
{
	public class ListViewCustomSize<TComponent, TItem> : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		private bool isListViewCustomSizeInited;

		public override void Init()
		{
			if (!isListViewCustomSizeInited)
			{
				isListViewCustomSizeInited = true;
				listType = ListViewType.ListViewWithVariableSize;
				base.Init();
			}
		}
	}
}
