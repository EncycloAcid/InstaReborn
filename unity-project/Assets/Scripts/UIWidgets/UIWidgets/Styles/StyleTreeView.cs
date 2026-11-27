using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleTreeView : IStyleDefaultValues
	{
		[SerializeField]
		public int PaddingPerLevel = 30;

		[SerializeField]
		public StyleImage Toggle;

		[SerializeField]
		public NodeToggle OnNodeExpand;

		[SerializeField]
		public bool AnimateArrow;

		[SerializeField]
		public Sprite NodeOpened;

		[SerializeField]
		public Sprite NodeClosed;
	}
}
