using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public class TreeNode<TItem> : IObservable, INotifyPropertyChanged
	{
		public bool PauseObservation;

		[SerializeField]
		private bool isVisible = true;

		[SerializeField]
		private bool isExpanded;

		[SerializeField]
		private TItem item;

		[SerializeField]
		private ObservableList<TreeNode<TItem>> nodes;

		public int UsedNodesCount;

		private WeakReference parent;

		public int Index = -1;

		public bool IsVisible
		{
			get
			{
				return isVisible;
			}
			set
			{
				if (isVisible != value)
				{
					isVisible = value;
					Changed("IsVisible");
				}
			}
		}

		public bool IsExpanded
		{
			get
			{
				return isExpanded;
			}
			set
			{
				if (isExpanded != value)
				{
					isExpanded = value;
					Changed("IsExpanded");
				}
			}
		}

		public TItem Item
		{
			get
			{
				return item;
			}
			set
			{
				item = value;
				Changed("Item");
			}
		}

		public ObservableList<TreeNode<TItem>> Nodes
		{
			get
			{
				return nodes;
			}
			set
			{
				if (nodes != null)
				{
					nodes.OnChange -= Changed;
					nodes.OnCollectionChange -= CollectionChanged;
					nodes.ForEach(delegate(TreeNode<TItem> x)
					{
						x.parent = null;
					});
				}
				nodes = value;
				if (nodes != null)
				{
					CollectionChanged();
					nodes.OnChange += Changed;
					nodes.OnCollectionChange += CollectionChanged;
				}
				Changed("Nodes");
			}
		}

		public int TotalNodesCount
		{
			get
			{
				if (nodes == null)
				{
					return 1;
				}
				return nodes.Sum((TreeNode<TItem> x) => x.TotalNodesCount) + 1;
			}
		}

		public int AllUsedNodesCount
		{
			get
			{
				if (!isVisible)
				{
					return 0;
				}
				if (!isExpanded)
				{
					return UsedNodesCount;
				}
				if (nodes == null)
				{
					return UsedNodesCount;
				}
				return nodes.Sum((TreeNode<TItem> x) => x.AllUsedNodesCount) + UsedNodesCount;
			}
		}

		public TreeNode<TItem> Parent
		{
			get
			{
				if (parent != null && parent.IsAlive)
				{
					return parent.Target as TreeNode<TItem>;
				}
				return null;
			}
			set
			{
				SetParentValue(value);
			}
		}

		public List<TreeNode<TItem>> Path
		{
			get
			{
				List<TreeNode<TItem>> list = new List<TreeNode<TItem>>();
				TreeNode<TItem> treeNode = Parent;
				while (treeNode != null)
				{
					list.Add(treeNode);
					treeNode = treeNode.Parent;
				}
				int num = list.Count - 1;
				if (num >= 0 && list[num].Item == null)
				{
					list.RemoveAt(num);
				}
				return list;
			}
		}

		public TreeNode<TItem> RootNode
		{
			get
			{
				TreeNode<TItem> treeNode = Parent;
				while (treeNode != null && !(treeNode.Parent == null))
				{
					treeNode = treeNode.Parent;
				}
				return treeNode;
			}
		}

		public event OnChange OnChange = delegate
		{
		};

		public event PropertyChangedEventHandler PropertyChanged = delegate
		{
		};

		public TreeNode(TItem nodeItem, ObservableList<TreeNode<TItem>> nodeNodes = null, bool nodeIsExpanded = false, bool nodeIsVisible = true)
		{
			item = nodeItem;
			nodes = nodeNodes;
			isExpanded = nodeIsExpanded;
			isVisible = nodeIsVisible;
			if (nodes != null)
			{
				nodes.OnChange += Changed;
				nodes.OnCollectionChange += CollectionChanged;
				CollectionChanged();
			}
		}

		public TreeNode(TreeNodeSerialized<TItem> node, List<TreeNodeSerialized<TItem>> serializedNodes)
		{
			PauseObservation = node.PauseObservation;
			isVisible = node.IsVisible;
			isExpanded = node.IsExpanded;
			item = node.Item;
			nodes = new ObservableList<TreeNode<TItem>>();
			for (int num = 0; num < node.SubNodesCount; num++)
			{
				nodes.Add(new TreeNode<TItem>(serializedNodes[node.FirstSubNodeIndex + num], serializedNodes));
			}
			nodes.OnChange += Changed;
			nodes.OnCollectionChange += CollectionChanged;
		}

		public bool IsParentOfNode(TreeNode<TItem> node)
		{
			TreeNode<TItem> treeNode = node.Parent;
			while (treeNode != null)
			{
				if (treeNode == this)
				{
					return true;
				}
				treeNode = treeNode.Parent;
			}
			return false;
		}

		public bool CanBeParent(TreeNode<TItem> newParent)
		{
			if (this == newParent)
			{
				return false;
			}
			return !IsParentOfNode(newParent);
		}

		private void SetParentValue(TreeNode<TItem> newParent)
		{
			TreeNode<TItem> treeNode = ((parent == null || !parent.IsAlive) ? null : (parent.Target as TreeNode<TItem>));
			if (treeNode == newParent)
			{
				return;
			}
			if (newParent != null)
			{
				if (newParent == this)
				{
					throw new ArgumentException("Node cannot be own parent.");
				}
				if (IsParentOfNode(newParent))
				{
					throw new ArgumentException("Own child node cannot be parent node.");
				}
			}
			if (treeNode != null)
			{
				treeNode.nodes.OnCollectionChange -= treeNode.CollectionChanged;
				treeNode.nodes.Remove(this);
				treeNode.nodes.OnCollectionChange += treeNode.CollectionChanged;
			}
			if (newParent != null)
			{
				parent = new WeakReference(newParent);
				if (newParent.nodes == null)
				{
					newParent.nodes = new ObservableList<TreeNode<TItem>>();
					newParent.nodes.OnChange += newParent.Changed;
					newParent.nodes.OnCollectionChange += newParent.CollectionChanged;
				}
				newParent.nodes.OnCollectionChange -= newParent.CollectionChanged;
				newParent.nodes.Add(this);
				newParent.nodes.OnCollectionChange += newParent.CollectionChanged;
			}
			else
			{
				parent = null;
			}
		}

		private void CollectionChanged()
		{
			if (nodes == null || nodes.Count == 0)
			{
				return;
			}
			nodes.BeginUpdate();
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)nodes)
			{
				TreeNode<TItem> treeNode = item.Parent;
				if (!(treeNode != this))
				{
					continue;
				}
				if (treeNode != null && treeNode.Nodes != null)
				{
					if (object.ReferenceEquals(nodes, treeNode.Nodes))
					{
						treeNode.Nodes = new ObservableList<TreeNode<TItem>>();
					}
					else
					{
						treeNode.Nodes.Remove(item);
					}
				}
				item.parent = new WeakReference(this);
			}
			nodes.EndUpdate();
		}

		private void Changed()
		{
			Changed("Nodes");
		}

		private void Changed(string propertyName)
		{
			if (!PauseObservation)
			{
				this.OnChange();
				this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		public void RemoveFromTree()
		{
			Parent = null;
		}

		public override bool Equals(object obj)
		{
			TreeNode<TItem> treeNode = obj as TreeNode<TItem>;
			if (treeNode == null)
			{
				return this == null;
			}
			if (this == null)
			{
				return false;
			}
			ref TItem reference = ref item;
			object obj2 = treeNode.item;
			return reference.Equals(obj2);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public static bool operator ==(TreeNode<TItem> a, TreeNode<TItem> b)
		{
			bool flag = object.ReferenceEquals(null, a);
			bool flag2 = object.ReferenceEquals(null, b);
			if (flag && flag2)
			{
				return true;
			}
			if (flag != flag2)
			{
				return false;
			}
			bool flag3 = object.ReferenceEquals(null, a.item);
			bool flag4 = object.ReferenceEquals(null, b.item);
			if (flag3 && flag4)
			{
				return true;
			}
			if (flag3 != flag4)
			{
				return false;
			}
			ref TItem reference = ref a.item;
			object obj = b.item;
			return reference.Equals(obj);
		}

		public static bool operator !=(TreeNode<TItem> a, TreeNode<TItem> b)
		{
			bool flag = object.ReferenceEquals(null, a);
			bool flag2 = object.ReferenceEquals(null, b);
			if (flag && flag2)
			{
				return false;
			}
			if (flag != flag2)
			{
				return true;
			}
			bool flag3 = object.ReferenceEquals(null, a.item);
			bool flag4 = object.ReferenceEquals(null, b.item);
			if (flag3 && flag4)
			{
				return false;
			}
			if (flag3 != flag4)
			{
				return true;
			}
			ref TItem reference = ref a.item;
			object obj = b.item;
			return !reference.Equals(obj);
		}

		public static List<TreeNodeSerialized<TItem>> Serialize(ObservableList<TreeNode<TItem>> nodes)
		{
			if (nodes == null)
			{
				return null;
			}
			List<TreeNodeSerialized<TItem>> list = new List<TreeNodeSerialized<TItem>>();
			Serialize(nodes, list, 0);
			return list;
		}

		protected static List<TreeNodeSerialized<TItem>> Serialize(ObservableList<TreeNode<TItem>> nodes, List<TreeNodeSerialized<TItem>> serializedNodes, int depth)
		{
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)nodes)
			{
				serializedNodes.Add(new TreeNodeSerialized<TItem>(item, serializedNodes.Count + 1, depth));
				if (item.Nodes != null)
				{
					Serialize(item.Nodes, serializedNodes, depth + 1);
				}
			}
			return serializedNodes;
		}

		public static ObservableList<TreeNode<TItem>> Deserialize(List<TreeNodeSerialized<TItem>> serializedNodes)
		{
			if (serializedNodes == null)
			{
				return null;
			}
			ObservableList<TreeNode<TItem>> observableList = new ObservableList<TreeNode<TItem>>();
			foreach (TreeNodeSerialized<TItem> serializedNode in serializedNodes)
			{
				if (serializedNode.Depth == 0)
				{
					observableList.Add(new TreeNode<TItem>(serializedNode, serializedNodes));
				}
			}
			return observableList;
		}
	}
}
