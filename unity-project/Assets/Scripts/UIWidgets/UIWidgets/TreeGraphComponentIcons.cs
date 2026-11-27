using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TreeGraphComponentIcons : TreeGraphComponent<TreeViewItem>
	{
		[SerializeField]
		public Text Name;

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[1] { Name };
			}
		}

		public override void SetData(TreeNode<TreeViewItem> node)
		{
			Node = node;
			Name.text = node.Item.LocalizedName ?? node.Item.Name;
			base.name = node.Item.Name;
		}
	}
}
