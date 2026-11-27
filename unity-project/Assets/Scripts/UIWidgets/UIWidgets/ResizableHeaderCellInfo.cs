using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[Serializable]
	public class ResizableHeaderCellInfo
	{
		public RectTransform Rect;

		public LayoutElement LayoutElement;

		public int Position;

		public float Width
		{
			get
			{
				return Rect.rect.width;
			}
		}

		public bool ActiveSelf
		{
			get
			{
				return Rect.gameObject.activeSelf;
			}
		}
	}
}
