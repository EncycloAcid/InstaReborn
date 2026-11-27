using System;
using UnityEngine.Events;

namespace UIWidgets
{
	[Serializable]
	public class TreeViewNodeEvent : UnityEvent<TreeNode<TreeViewItem>>
	{
	}
}
