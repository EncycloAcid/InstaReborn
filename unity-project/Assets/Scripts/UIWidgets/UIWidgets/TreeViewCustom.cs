using System;
using System.Collections.Generic;
using System.Linq;
using EasyLayoutNS;
using UIWidgets.Attributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TreeViewCustom<TComponent, TItem> : ListViewCustom<TComponent, ListNode<TItem>> where TComponent : TreeViewComponentBase<TItem>
	{
		[Serializable]
		public class NodeEvent : UnityEvent<TreeNode<TItem>>
		{
		}

		[SerializeField]
		private ObservableList<TreeNode<TItem>> nodes;

		public NodeEvent NodeToggle = new NodeEvent();

		[DataBindEvent(new string[] { "SelectedNode", "SelectedNodes" })]
		public NodeEvent NodeSelected = new NodeEvent();

		[DataBindEvent(new string[] { "SelectedNode", "SelectedNodes" })]
		public NodeEvent NodeDeselected = new NodeEvent();

		protected HashSet<TreeNode<TItem>> selectedNodes = new HashSet<TreeNode<TItem>>();

		[SerializeField]
		private bool deselectCollapsedNodes = true;

		protected ObservableList<ListNode<TItem>> NodesList = new ObservableList<ListNode<TItem>>();

		[NonSerialized]
		private bool isTreeViewCustomInited;

		private TreeNode<TItem> rootNode;

		[DataBindField]
		public virtual ObservableList<TreeNode<TItem>> Nodes
		{
			get
			{
				return nodes;
			}
			set
			{
				if (!isTreeViewCustomInited)
				{
					Init();
				}
				if (nodes != null)
				{
					nodes.OnChange -= NodesChanged;
					nodes.ForEach((TreeNode<TItem> x) =>
					{
						x.Parent = null;
					});
				}
				nodes = value;
				RootNode.Nodes = value;
				SetScrollValue(0f);
				Refresh();
				if (nodes != null)
				{
					nodes.OnChange += NodesChanged;
				}
			}
		}

		[DataBindField]
		public TreeNode<TItem> SelectedNode
		{
			get
			{
				return selectedNodes.LastOrDefault();
			}
		}

		[DataBindField]
		public List<TreeNode<TItem>> SelectedNodes
		{
			get
			{
				return selectedNodes.ToList();
			}
			set
			{
				selectedNodes.Clear();
				base.SelectedIndices = Nodes2Indices(value);
			}
		}

		public bool DeselectCollapsedNodes
		{
			get
			{
				return deselectCollapsedNodes;
			}
			set
			{
				deselectCollapsedNodes = value;
				if (!value)
				{
					return;
				}
				selectedNodes.Clear();
				foreach (ListNode<TItem> selectedItem in base.SelectedItems)
				{
					selectedNodes.Add(selectedItem.Node);
				}
			}
		}

		protected TreeNode<TItem> RootNode
		{
			get
			{
				return rootNode;
			}
		}

		public override bool LoopedListAvailable
		{
			get
			{
				return false;
			}
		}

		public override void Init()
		{
			if (!isTreeViewCustomInited)
			{
				isTreeViewCustomInited = true;
				listType = ListViewType.ListViewWithFixedSize;
				rootNode = new TreeNode<TItem>(default(TItem));
				setContentSizeFitter = false;
				base.Init();
				Refresh();
				KeepSelection = true;
				DataSource = NodesList;
			}
		}

		protected override ListViewTypeBase GetRenderer(ListViewType type)
		{
			switch (type)
			{
			case ListViewType.ListViewWithFixedSize:
				return new ListViewTypeFixed(this);
			case ListViewType.ListViewWithVariableSize:
				return new ListViewTypeSize(this);
			case ListViewType.TileViewWithFixedSize:
				throw new NotSupportedException("ListViewType.TileViewWithFixedSize unsupported for TreeView");
			case ListViewType.TileViewWithVariableSize:
				throw new NotSupportedException("ListViewType.TileViewWithVariableSize unsupported for TreeView");
			default:
				throw new NotSupportedException("Unknown ListView type: " + type);
			}
		}

		protected override void SetDirection(ListViewDirection newDirection, bool isInited = true)
		{
			direction = newDirection;
			(Container as RectTransform).anchoredPosition = Vector2.zero;
			if (CanOptimize() && layout is EasyLayout)
			{
				base.LayoutBridge.IsHorizontal = IsHorizontal();
				if (isInited)
				{
					CalculateMaxVisibleItems();
				}
			}
			if (isInited)
			{
				UpdateView();
			}
		}

		protected override bool CanOptimize()
		{
			bool flag = scrollRect != null;
			LayoutGroup layoutGroup = ((!(Container != null)) ? null : ((!(layout != null)) ? Container.GetComponent<LayoutGroup>() : layout));
			bool flag2 = layoutGroup is EasyLayout;
			return flag && flag2;
		}

		protected virtual int Nodes2List(IObservableList<TreeNode<TItem>> sourceNodes, int depth, ObservableList<ListNode<TItem>> list)
		{
			int num = 0;
			foreach (TreeNode<TItem> sourceNode in sourceNodes)
			{
				if (!sourceNode.IsVisible)
				{
					sourceNode.Index = -1;
					ResetNodesIndex(sourceNode.Nodes);
					continue;
				}
				list.Add(new ListNode<TItem>(sourceNode, depth));
				sourceNode.Index = list.Count - 1;
				if (sourceNode.IsExpanded && sourceNode.Nodes != null && sourceNode.Nodes.Count > 0)
				{
					int usedNodesCount = Nodes2List(sourceNode.Nodes, depth + 1, list);
					sourceNode.UsedNodesCount = usedNodesCount;
				}
				else
				{
					ResetNodesIndex(sourceNode.Nodes);
					sourceNode.UsedNodesCount = 0;
				}
				num++;
			}
			return num;
		}

		protected virtual void ResetNodesIndex(IObservableList<TreeNode<TItem>> sourceNodes)
		{
			if (sourceNodes == null)
			{
				return;
			}
			foreach (TreeNode<TItem> sourceNode in sourceNodes)
			{
				sourceNode.Index = -1;
				ResetNodesIndex(sourceNode.Nodes);
			}
		}

		protected void OnToggleNode(int index)
		{
			ToggleNode(index);
			NodeToggle.Invoke(NodesList[index].Node);
		}

		public virtual void ExpandParentNodes(TreeNode<TItem> node)
		{
			foreach (TreeNode<TItem> item in node.Path)
			{
				item.IsExpanded = true;
			}
		}

		public virtual void CollapseParentNodes(TreeNode<TItem> node)
		{
			foreach (TreeNode<TItem> item in node.Path)
			{
				item.IsExpanded = false;
			}
		}

		public void SelectNode(TreeNode<TItem> node)
		{
			if (IsNodeInTree(node))
			{
				int num = Node2Index(node);
				if (IsValid(num))
				{
					Select(num);
				}
				else if (num == -1 && !DeselectCollapsedNodes)
				{
					selectedNodes.Add(node);
				}
			}
		}

		public void SelectNodeWithSubnodes(TreeNode<TItem> node)
		{
			if (!IsNodeInTree(node))
			{
				return;
			}
			Queue<TreeNode<TItem>> queue = new Queue<TreeNode<TItem>>();
			queue.Enqueue(node);
			while (queue.Count > 0)
			{
				TreeNode<TItem> treeNode = queue.Dequeue();
				int num = Node2Index(treeNode);
				if (num != -1)
				{
					Select(num);
					if (treeNode.Nodes != null)
					{
						treeNode.Nodes.ForEach(queue.Enqueue);
					}
				}
				else if (!DeselectCollapsedNodes)
				{
					selectedNodes.Add(treeNode);
					if (treeNode.Nodes != null)
					{
						treeNode.Nodes.ForEach(queue.Enqueue);
					}
				}
			}
		}

		public void DeselectNode(TreeNode<TItem> node)
		{
			if (IsNodeInTree(node))
			{
				int num = Node2Index(node);
				if (IsValid(num))
				{
					Deselect(num);
				}
				else if (num == -1 && !DeselectCollapsedNodes)
				{
					selectedNodes.Remove(node);
				}
			}
		}

		public void DeselectNodeWithSubnodes(TreeNode<TItem> node)
		{
			if (!IsNodeInTree(node))
			{
				return;
			}
			Queue<TreeNode<TItem>> queue = new Queue<TreeNode<TItem>>();
			queue.Enqueue(node);
			while (queue.Count > 0)
			{
				TreeNode<TItem> treeNode = queue.Dequeue();
				int num = Node2Index(treeNode);
				if (num != -1)
				{
					Deselect(num);
					if (treeNode.Nodes != null)
					{
						treeNode.Nodes.ForEach(queue.Enqueue);
					}
				}
				else if (!DeselectCollapsedNodes)
				{
					selectedNodes.Remove(treeNode);
					if (treeNode.Nodes != null)
					{
						treeNode.Nodes.ForEach(queue.Enqueue);
					}
				}
			}
		}

		protected override void InvokeSelect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			TreeNode<TItem> node = NodesList[index].Node;
			selectedNodes.Add(node);
			base.InvokeSelect(index);
			NodeSelected.Invoke(node);
		}

		protected override void InvokeDeselect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			TreeNode<TItem> node = NodesList[index].Node;
			if (DeselectCollapsedNodes || !IsNodeInTree(node) || Node2Index(node) != -1)
			{
				selectedNodes.Remove(node);
			}
			base.InvokeDeselect(index);
			NodeDeselected.Invoke(node);
		}

		protected override List<int> RecalculateSelectedIndices(ObservableList<ListNode<TItem>> newItems)
		{
			if (DeselectCollapsedNodes)
			{
				return base.RecalculateSelectedIndices(newItems);
			}
			return (from x in selectedNodes
				select newItems.FindIndex((ListNode<TItem> l) => l.Node == x) into x
				where x != -1
				select x).ToList();
		}

		public bool IsNodeInTree(TreeNode<TItem> node)
		{
			return object.ReferenceEquals(RootNode, node.RootNode);
		}

		protected virtual void ToggleNode(int index)
		{
			ListNode<TItem> listNode = NodesList[index];
			listNode.Node.IsExpanded = !listNode.Node.IsExpanded;
		}

		protected List<int> Nodes2Indices(IEnumerable<TreeNode<TItem>> targetNodes)
		{
			return (from x in targetNodes.Where(IsNodeInTree).Select(Node2Index)
				where x != -1
				select x).ToList();
		}

		public int Node2Index(TreeNode<TItem> node)
		{
			return node.Index;
		}

		protected virtual void NodesChanged()
		{
			Refresh();
		}

		public virtual void Refresh()
		{
			if (nodes == null)
			{
				NodesList.Clear();
				return;
			}
			NodesList.BeginUpdate();
			List<TreeNode<TItem>> targetNodes = SelectedNodes;
			NodesList.Clear();
			Nodes2List(nodes, 0, NodesList);
			SilentDeselect(base.SelectedIndices);
			List<int> indixes = Nodes2Indices(targetNodes);
			SilentSelect(indixes);
			NodesList.EndUpdate();
			if (!DeselectCollapsedNodes)
			{
				return;
			}
			selectedNodes.Clear();
			foreach (ListNode<TItem> selectedItem in base.SelectedItems)
			{
				selectedNodes.Add(selectedItem.Node);
			}
		}

		public override void Clear()
		{
			nodes.Clear();
			SetScrollValue(0f);
		}

		[Obsolete("Not supported for TreeView", true)]
		public virtual int Add(TItem item)
		{
			return -1;
		}

		[Obsolete("Not supported for TreeView", true)]
		public virtual int Remove(TItem item)
		{
			return -1;
		}

		public override void Remove(int index)
		{
			throw new NotSupportedException("Not supported for TreeView.");
		}

		[Obsolete("Not supported for TreeView", true)]
		public virtual int Set(TItem item, bool allowDuplicate = true)
		{
			return -1;
		}

		public bool Remove(Predicate<TreeNode<TItem>> match)
		{
			int num = nodes.FindIndex(match);
			if (num != -1)
			{
				nodes.RemoveAt(num);
				return true;
			}
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)nodes)
			{
				if (item.Nodes == null || !Remove(item.Nodes, match))
				{
					continue;
				}
				return true;
			}
			return false;
		}

		private static bool Remove(ObservableList<TreeNode<TItem>> nodes, Predicate<TreeNode<TItem>> match)
		{
			int num = nodes.FindIndex(match);
			if (num != -1)
			{
				nodes.RemoveAt(num);
				return true;
			}
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)nodes)
			{
				if (item.Nodes == null || !Remove(item.Nodes, match))
				{
					continue;
				}
				return true;
			}
			return false;
		}

		protected override void RemoveCallback(ListViewItem item)
		{
			(item as TreeViewComponentBase<TItem>).ToggleEvent.RemoveListener(OnToggleNode);
			base.RemoveCallback(item);
		}

		protected override void AddCallback(ListViewItem item)
		{
			(item as TreeViewComponentBase<TItem>).ToggleEvent.AddListener(OnToggleNode);
			base.AddCallback(item);
		}
	}
}
