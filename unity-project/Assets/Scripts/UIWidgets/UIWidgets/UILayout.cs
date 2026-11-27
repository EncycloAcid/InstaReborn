using System;
using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public class UILayout
	{
		[SerializeField]
		public string Name;

		[SerializeField]
		public Vector2 AspectRatio;

		[SerializeField]
		public float MaxDisplaySize;

		[SerializeField]
		[HideInInspector]
		public List<UIPosition> Positions = new List<UIPosition>();

		public void Save(List<RectTransform> objects)
		{
			Positions = objects.Convert(SavePosition);
		}

		protected static UIPosition SavePosition(RectTransform obj)
		{
			if (obj == null)
			{
				return null;
			}
			UIPosition uIPosition = new UIPosition();
			uIPosition.Object = obj;
			uIPosition.Active = obj.gameObject.activeSelf;
			uIPosition.Position = obj.localPosition;
			uIPosition.AnchorMax = obj.anchorMax;
			uIPosition.AnchorMin = obj.anchorMin;
			uIPosition.SizeDelta = obj.sizeDelta;
			uIPosition.Pivot = obj.pivot;
			uIPosition.Rotation = obj.localRotation.eulerAngles;
			uIPosition.Scale = obj.localScale;
			return uIPosition;
		}

		public void Load()
		{
			Positions.ForEach(Load);
		}

		private static void Load(UIPosition position)
		{
			if (position != null && !(position.Object == null))
			{
				RectTransform rectTransform = position.Object;
				rectTransform.gameObject.SetActive(position.Active);
				rectTransform.localPosition = position.Position;
				rectTransform.anchorMax = position.AnchorMax;
				rectTransform.anchorMin = position.AnchorMin;
				rectTransform.sizeDelta = position.SizeDelta;
				rectTransform.pivot = position.Pivot;
				rectTransform.localRotation = Quaternion.Euler(position.Rotation);
				rectTransform.localScale = position.Scale;
				rectTransform.localPosition = position.Position;
			}
		}
	}
}
