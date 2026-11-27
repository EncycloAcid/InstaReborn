using System;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public class UIPosition
	{
		[SerializeField]
		public RectTransform Object;

		[SerializeField]
		public bool Active;

		[SerializeField]
		public Vector3 Position;

		[SerializeField]
		public Vector2 AnchorMax;

		[SerializeField]
		public Vector2 AnchorMin;

		[SerializeField]
		public Vector2 SizeDelta;

		[SerializeField]
		public Vector2 Pivot;

		[SerializeField]
		public Vector3 Rotation;

		[SerializeField]
		public Vector3 Scale;
	}
}
