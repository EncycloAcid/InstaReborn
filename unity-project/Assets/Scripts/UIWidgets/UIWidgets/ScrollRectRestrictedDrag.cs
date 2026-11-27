using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ScrollRectRestrictedDrag : ScrollRect
	{
		public Vector2 MaxDrag = Vector2.zero;

		protected Vector2 CursorStartPosition = Vector2.zero;

		public override void OnBeginDrag(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left && IsActive())
			{
				CursorStartPosition = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(base.viewRect, eventData.position, eventData.pressEventCamera, out CursorStartPosition);
				base.OnBeginDrag(eventData);
			}
		}

		public override void OnDrag(PointerEventData eventData)
		{
			Vector2 localPoint;
			if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(base.viewRect, eventData.position, eventData.pressEventCamera, out localPoint))
			{
				return;
			}
			if (MaxDrag != Vector2.zero)
			{
				Vector2 vector = localPoint - CursorStartPosition;
				Vector2 zero = Vector2.zero;
				if (MaxDrag.x > 0f && Mathf.Abs(vector.x) > MaxDrag.x && base.horizontal)
				{
					zero.x = ((!(vector.x > 0f)) ? (0f - (MaxDrag.x + vector.x)) : (MaxDrag.x - vector.x));
				}
				if (MaxDrag.y > 0f && Mathf.Abs(vector.y) > MaxDrag.y && base.vertical)
				{
					zero.y = ((!(vector.y > 0f)) ? (0f - (MaxDrag.y + vector.y)) : (MaxDrag.y - vector.y));
				}
				Vector3 worldPoint;
				RectTransformUtility.ScreenPointToWorldPointInRectangle(base.viewRect, eventData.position, eventData.pressEventCamera, out worldPoint);
				eventData.position = RectTransformUtility.WorldToScreenPoint(worldPoint: new Vector3(worldPoint.x + zero.x, worldPoint.y + zero.y), cam: eventData.pressEventCamera);
			}
			base.OnDrag(eventData);
		}
	}
}
