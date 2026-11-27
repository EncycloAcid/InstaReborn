using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	public abstract class BaseDragSupport : MonoBehaviour
	{
		protected static Dictionary<Transform, RectTransform> DragPoints = new Dictionary<Transform, RectTransform>();

		private Transform canvasTransform;

		protected Transform CanvasTransform
		{
			get
			{
				if (canvasTransform == null)
				{
					canvasTransform = Utilites.FindTopmostCanvas(base.transform);
				}
				return canvasTransform;
			}
		}

		public RectTransform DragPoint
		{
			get
			{
				if (!DragPoints.ContainsKey(CanvasTransform) || DragPoints[CanvasTransform] == null)
				{
					GameObject gameObject = new GameObject("DragPoint");
					RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
					rectTransform.SetParent(CanvasTransform, false);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
					DragPoints[CanvasTransform] = rectTransform;
				}
				return DragPoints[CanvasTransform];
			}
		}
	}
}
