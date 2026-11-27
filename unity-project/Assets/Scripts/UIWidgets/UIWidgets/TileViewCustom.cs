namespace UIWidgets
{
	public class TileViewCustom<TComponent, TItem> : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		private bool isTileViewCustomInited;

		public override void Init()
		{
			if (!isTileViewCustomInited)
			{
				isTileViewCustomInited = true;
				listType = ListViewType.TileViewWithFixedSize;
				base.Init();
			}
		}
	}
}
