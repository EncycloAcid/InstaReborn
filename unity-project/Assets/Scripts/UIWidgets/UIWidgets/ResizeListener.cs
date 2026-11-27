using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UIWidgets
{
	public class ResizeListener : UIBehaviour
	{
		private RectTransform rectTransform;

		public UnityEvent OnResize = new UnityEvent();

		private Rect oldRect;

		public RectTransform RectTransform
		{
			get
			{
				if (rectTransform == null)
				{
					rectTransform = base.transform as RectTransform;
				}
				return rectTransform;
			}
		}

		protected override void OnRectTransformDimensionsChange()
		{
			if (IsActive())
			{
				Rect rect = RectTransform.rect;
				if (!oldRect.Equals(rect))
				{
					oldRect = rect;
					OnResize.Invoke();
				}
			}
		}

		public void OnResizeInvoke()
		{
			OnResize.Invoke();
		}
	}
}
