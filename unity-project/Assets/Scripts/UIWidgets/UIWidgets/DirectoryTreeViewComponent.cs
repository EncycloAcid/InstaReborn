using UnityEngine;

namespace UIWidgets
{
	public class DirectoryTreeViewComponent : TreeViewComponentBase<FileSystemEntry>
	{
		[HideInInspector]
		public FileSystemEntry Item;

		public override void SetData(TreeNode<FileSystemEntry> node, int depth)
		{
			base.Node = node;
			base.SetData(base.Node, depth);
			UpdateView();
		}

		protected virtual void UpdateView()
		{
			Text.text = base.Node.Item.DisplayName;
		}
	}
}
