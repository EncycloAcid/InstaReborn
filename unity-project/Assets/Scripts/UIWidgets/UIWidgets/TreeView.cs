namespace UIWidgets
{
	public class TreeView : TreeViewCustom<TreeViewComponent, TreeViewItem>
	{
		public TreeViewNodeEvent NodeToggleProxy = new TreeViewNodeEvent();

		private bool isInited;

		public override void Init()
		{
			if (!isInited)
			{
				isInited = true;
				base.Init();
				NodeToggle.AddListener(NodeToggleProxy.Invoke);
			}
		}
	}
}
