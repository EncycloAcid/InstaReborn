using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/TreeView DataSource")]
	[RequireComponent(typeof(TreeView))]
	public class TreeViewDataSource : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		protected List<TreeViewDataSourceItem> Data = new List<TreeViewDataSourceItem>();

		private bool isInited;

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				SetDataSource();
			}
		}

		public virtual void SetDataSource()
		{
			TreeView component = GetComponent<TreeView>();
			component.Init();
			ObservableList<TreeNode<TreeViewItem>> nodes = new ObservableList<TreeNode<TreeViewItem>>();
			List2Tree(nodes);
			component.Nodes = nodes;
		}

		public virtual void List2Tree(ObservableList<TreeNode<TreeViewItem>> nodes)
		{
			TreeNode<TreeViewItem> treeNode = null;
			for (int i = 0; i < Data.Count; i++)
			{
				TreeViewDataSourceItem treeViewDataSourceItem = Data[i];
				treeViewDataSourceItem.IsVisible = true;
				if (treeViewDataSourceItem.Depth == 0)
				{
					treeNode = Item2Node(treeViewDataSourceItem);
					nodes.Add(treeNode);
				}
				else if (treeViewDataSourceItem.Depth == Data[i - 1].Depth + 1)
				{
					TreeNode<TreeViewItem> treeNode2 = Item2Node(treeViewDataSourceItem);
					treeNode.Nodes.Add(treeNode2);
					treeNode = treeNode2;
				}
				else if (treeViewDataSourceItem.Depth <= Data[i - 1].Depth)
				{
					int num = Data[i - 1].Depth + 1 - treeViewDataSourceItem.Depth;
					for (int j = 0; j < num; j++)
					{
						treeNode = treeNode.Parent;
					}
					TreeNode<TreeViewItem> treeNode3 = Item2Node(treeViewDataSourceItem);
					treeNode.Nodes.Add(treeNode3);
					treeNode = treeNode3;
				}
			}
		}

		protected virtual TreeNode<TreeViewItem> Item2Node(TreeViewDataSourceItem item)
		{
			TreeViewItem treeViewItem = new TreeViewItem(item.Name, item.Icon);
			treeViewItem.Value = item.Value;
			treeViewItem.Tag = item.Tag;
			return new TreeNode<TreeViewItem>(treeViewItem, new ObservableList<TreeNode<TreeViewItem>>(), item.IsExpanded, item.IsVisible);
		}
	}
}
