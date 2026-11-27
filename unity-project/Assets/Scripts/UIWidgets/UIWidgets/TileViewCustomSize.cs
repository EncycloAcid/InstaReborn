namespace UIWidgets
{
	public class TileViewCustomSize<TComponent, TItem> : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		private bool isTileViewCustomSizeInited;

		public override void Init()
		{
			if (!isTileViewCustomSizeInited)
			{
				isTileViewCustomSizeInited = true;
				listType = ListViewType.TileViewWithVariableSize;
				base.Init();
			}
		}
	}
}
