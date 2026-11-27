using System;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public class TreeNodeSerialized<TItem>
	{
		[SerializeField]
		public bool PauseObservation;

		[SerializeField]
		public bool IsVisible;

		[SerializeField]
		public bool IsExpanded;

		[SerializeField]
		public TItem Item;

		public int SubNodesCount;

		public int FirstSubNodeIndex;

		public int Depth;

		public TreeNodeSerialized(TreeNode<TItem> node, int firstSubNodeIndex, int depth)
		{
			PauseObservation = node.PauseObservation;
			IsVisible = node.IsVisible;
			IsExpanded = node.IsExpanded;
			Item = node.Item;
			SubNodesCount = ((node.Nodes != null) ? node.Nodes.Count : 0);
			FirstSubNodeIndex = firstSubNodeIndex;
			Depth = depth;
		}
	}
}
