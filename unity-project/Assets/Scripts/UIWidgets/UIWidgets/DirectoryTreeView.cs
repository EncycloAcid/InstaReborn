using System.Collections.Generic;
using System.IO;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class DirectoryTreeView : TreeViewCustom<DirectoryTreeViewComponent, FileSystemEntry>
	{
		[SerializeField]
		protected string rootDirectory = string.Empty;

		[SerializeField]
		public IOExceptionsView ExceptionsView;

		private bool isInited;

		public string RootDirectory
		{
			get
			{
				return rootDirectory;
			}
			set
			{
				SetRootDirectory(value);
			}
		}

		public override void Init()
		{
			if (!isInited)
			{
				isInited = true;
				base.Init();
				SetRootDirectory(rootDirectory);
			}
		}

		protected virtual void SetRootDirectory(string root)
		{
			rootDirectory = root;
			if (string.IsNullOrEmpty(root))
			{
				ObservableList<TreeNode<FileSystemEntry>> drives = GetDrives();
				LoadNodes(drives);
				Nodes = drives;
			}
			else
			{
				ObservableList<TreeNode<FileSystemEntry>> directoriesNodes = GetDirectoriesNodes(root);
				LoadNodes(directoriesNodes);
				Nodes = directoriesNodes;
			}
		}

		protected static List<string> GetPaths(string directory)
		{
			List<string> list = new List<string>();
			string text = directory;
			do
			{
				list.Add(text);
				text = Path.GetDirectoryName(text);
			}
			while (!string.IsNullOrEmpty(text));
			return list;
		}

		public virtual TreeNode<FileSystemEntry> GetNodeByPath(string directory)
		{
			if (!Directory.Exists(directory))
			{
				return null;
			}
			List<string> paths = GetPaths(directory);
			ObservableList<TreeNode<FileSystemEntry>> observableList = Nodes;
			TreeNode<FileSystemEntry> treeNode;
			do
			{
				treeNode = observableList.Find((TreeNode<FileSystemEntry> x) => paths.Contains(x.Item.FullName));
				if (treeNode == null)
				{
					return null;
				}
				paths.Remove(treeNode.Item.FullName);
				if (treeNode.Nodes == null)
				{
					treeNode.Nodes = GetDirectoriesNodes(treeNode.Item.FullName);
				}
				observableList = treeNode.Nodes;
			}
			while (directory != treeNode.Item.FullName);
			return treeNode;
		}

		public virtual bool SelectDirectory(string directory)
		{
			TreeNode<FileSystemEntry> nodeByPath = GetNodeByPath(directory);
			if (nodeByPath == null)
			{
				return false;
			}
			TreeNode<FileSystemEntry> parent = nodeByPath.Parent;
			while (parent != null)
			{
				parent.IsExpanded = true;
				parent = parent.Parent;
			}
			SelectNode(nodeByPath);
			ScrollTo(Node2Index(nodeByPath));
			return true;
		}

		protected override void ToggleNode(int index)
		{
			ListNode<FileSystemEntry> listNode = NodesList[index];
			listNode.Node.PauseObservation = true;
			listNode.Node.IsExpanded = !listNode.Node.IsExpanded;
			listNode.Node.PauseObservation = false;
			ObservableList<TreeNode<FileSystemEntry>> observableList = listNode.Node.Nodes;
			observableList.BeginUpdate();
			observableList.CollectionChanged();
			LoadNodes(observableList);
			observableList.EndUpdate();
		}

		public virtual ObservableList<TreeNode<FileSystemEntry>> GetDrives()
		{
			ObservableList<TreeNode<FileSystemEntry>> nodes = new ObservableList<TreeNode<FileSystemEntry>>();
			ExceptionsView.Execute(() =>
			{
				string[] logicalDrives = Directory.GetLogicalDrives();
				logicalDrives.ForEach((string drive) =>
				{
					FileSystemEntry nodeItem = new FileSystemEntry(drive, drive, false);
					nodes.Add(new TreeNode<FileSystemEntry>(nodeItem));
				});
			});
			return nodes;
		}

		public virtual void LoadNodes(ObservableList<TreeNode<FileSystemEntry>> nodes)
		{
			nodes.BeginUpdate();
			try
			{
				nodes.ForEach(LoadNode);
			}
			finally
			{
				nodes.EndUpdate();
			}
		}

		public virtual ObservableList<TreeNode<FileSystemEntry>> GetDirectoriesNodes(string path)
		{
			ObservableList<TreeNode<FileSystemEntry>> nodes = new ObservableList<TreeNode<FileSystemEntry>>();
			ExceptionsView.Execute(() =>
			{
				string[] directories = Directory.GetDirectories(path);
				directories.ForEach((string directory) =>
				{
					FileSystemEntry nodeItem = new FileSystemEntry(directory, Path.GetFileName(directory), false);
					nodes.Add(new TreeNode<FileSystemEntry>(nodeItem));
				});
			});
			ExceptionsView.CurrentError = null;
			return nodes;
		}

		public virtual void LoadNode(TreeNode<FileSystemEntry> node)
		{
			if (node.Nodes == null)
			{
				node.Nodes = GetDirectoriesNodes(node.Item.FullName);
			}
		}

		public override bool SetStyle(Style style)
		{
			if (ExceptionsView != null)
			{
				ExceptionsView.SetStyle(style);
			}
			return base.SetStyle(style);
		}
	}
}
