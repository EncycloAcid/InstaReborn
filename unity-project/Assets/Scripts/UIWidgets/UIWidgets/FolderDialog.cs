using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class FolderDialog : Picker<string, FolderDialog>
	{
		[SerializeField]
		public DirectoryTreeView DirectoryTreeView;

		[SerializeField]
		public Button OkButton;

		public override void BeforeOpen(string defaultValue)
		{
			DirectoryTreeView.SelectDirectory(defaultValue);
			DirectoryTreeView.NodeSelected.AddListener(NodeChanged);
			DirectoryTreeView.NodeDeselected.AddListener(NodeChanged);
			OkButton.onClick.AddListener(OkClick);
			NodeChanged(null);
		}

		protected virtual void NodeChanged(TreeNode<FileSystemEntry> node)
		{
			OkButton.interactable = DirectoryTreeView.SelectedNode != null;
		}

		public void OkClick()
		{
			TreeNode<FileSystemEntry> selectedNode = DirectoryTreeView.SelectedNode;
			if (!(selectedNode == null))
			{
				Selected(selectedNode.Item.FullName);
			}
		}

		public override void BeforeClose()
		{
			DirectoryTreeView.NodeSelected.RemoveListener(NodeChanged);
			DirectoryTreeView.NodeDeselected.RemoveListener(NodeChanged);
			OkButton.onClick.RemoveListener(OkClick);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			DirectoryTreeView.SetStyle(style);
			style.Dialog.Button.ApplyTo(OkButton.gameObject);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			return true;
		}
	}
}
