using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class PickerTreeViewCustom<TTreeView, TTreeViewComponent, TValue, TNode, TPicker> : Picker<TNode, TPicker> where TTreeView : TreeViewCustom<TTreeViewComponent, TValue> where TTreeViewComponent : TreeViewComponentBase<TValue> where TNode : TreeNode<TValue> where TPicker : Picker<TNode, TPicker>
	{
		[SerializeField]
		public TTreeView TreeView;

		[SerializeField]
		public Button OkButton;

		public override void BeforeOpen(TNode defaultValue)
		{
			TreeView.SelectedIndex = TreeView.DataSource.FindIndex((ListNode<TValue> x) => x.Node.Equals(defaultValue));
			TreeView.NodeSelected.AddListener(NodeChanged);
			TreeView.NodeDeselected.AddListener(NodeChanged);
			OkButton.onClick.AddListener(OkClick);
			NodeChanged(null);
		}

		protected virtual void NodeChanged(TreeNode<TValue> node)
		{
			OkButton.interactable = TreeView.SelectedNode != null;
		}

		public void OkClick()
		{
			TreeNode<TValue> selectedNode = TreeView.SelectedNode;
			if (!(selectedNode == null))
			{
				Selected(selectedNode as TNode);
			}
		}

		public override void BeforeClose()
		{
			TreeView.NodeSelected.RemoveListener(NodeChanged);
			TreeView.NodeDeselected.RemoveListener(NodeChanged);
			OkButton.onClick.RemoveListener(OkClick);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			TreeView.SetStyle(style);
			style.Dialog.Button.ApplyTo(OkButton.gameObject);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			return true;
		}
	}
}
