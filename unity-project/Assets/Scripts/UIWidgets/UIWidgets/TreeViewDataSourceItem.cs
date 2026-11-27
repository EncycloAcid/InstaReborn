using System;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public class TreeViewDataSourceItem
	{
		[SerializeField]
		public int Depth;

		[SerializeField]
		public bool IsVisible = true;

		[SerializeField]
		public bool IsExpanded;

		[SerializeField]
		public Sprite Icon;

		[SerializeField]
		public string Name;

		[SerializeField]
		public int Value;

		[SerializeField]
		public object Tag;
	}
}
