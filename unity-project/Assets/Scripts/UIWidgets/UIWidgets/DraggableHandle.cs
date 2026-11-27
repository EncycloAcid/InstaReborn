using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class DraggableHandle : MonoBehaviour, IDragHandler, IInitializePotentialDragHandler, IBeginDragHandler, IEndDragHandler, IEventSystemHandler
	{
		protected Draggable Draggable;

		protected RectTransform DragRect;

		protected Canvas Canvas;

		protected RectTransform CanvasRect;

		protected IEnumerator Animation;

		public void Drag(RectTransform newDragRect)
		{
			DragRect = newDragRect;
			Draggable = DragRect.GetComponent<Draggable>();
		}

		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			CanvasRect = Utilites.FindTopmostCanvas(base.transform) as RectTransform;
			Canvas = CanvasRect.GetComponent<Canvas>();
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!eventData.used)
			{
				eventData.Use();
				if (Canvas == null)
				{
					throw new MissingComponentException(base.gameObject.name + " not in Canvas hierarchy.");
				}
				Vector2 localPoint;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(DragRect, eventData.position, eventData.pressEventCamera, out localPoint);
				Vector2 localPoint2;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(DragRect, eventData.position - eventData.delta, eventData.pressEventCamera, out localPoint2);
				Vector2 vector = localPoint - localPoint2;
				if (!Draggable.Horizontal)
				{
					vector.x = 0f;
				}
				if (!Draggable.Vertical)
				{
					vector.y = 0f;
				}
				Vector3 vector2 = new Vector3(DragRect.localPosition.x + vector.x, DragRect.localPosition.y + vector.y, DragRect.localPosition.z);
				if (Draggable.Restriction == DraggableRestriction.Strict)
				{
					vector2 = RestrictPosition(vector2);
				}
				DragRect.localPosition = vector2;
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (Animation != null)
			{
				StopCoroutine(Animation);
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (Draggable.Restriction == DraggableRestriction.AfterDrag)
			{
				Animation = AnimationCoroutine();
				StartCoroutine(Animation);
			}
		}

		protected IEnumerator AnimationCoroutine()
		{
			Vector3 start_pos = DragRect.localPosition;
			Vector3 end_pos = RestrictPosition(DragRect.localPosition);
			if (start_pos != end_pos)
			{
				float animation_length = Draggable.Curve.keys[Draggable.Curve.keys.Length - 1].time;
				float startTime = GetTime();
				float animation_position = 0f;
				do
				{
					animation_position = GetTime() - startTime;
					float value = Draggable.Curve.Evaluate(animation_position);
					DragRect.localPosition = Vector3.Lerp(start_pos, end_pos, value);
					yield return null;
				}
				while (animation_position < animation_length);
				DragRect.localPosition = end_pos;
			}
		}

		protected float GetTime()
		{
			return (!Draggable.UnscaledTime) ? Time.time : Time.unscaledTime;
		}

		protected virtual Vector3 RestrictPosition(Vector3 pos)
		{
			RectTransform rectTransform = DragRect.parent as RectTransform;
			Vector2 size = rectTransform.rect.size;
			Vector2 size2 = DragRect.rect.size;
			float min = (0f - size[0]) / 2f + size2[0] * DragRect.pivot.x;
			float max = size[0] / 2f - size2[0] * (1f - DragRect.pivot.x);
			float min2 = (0f - size[1]) / 2f + size2[1] * DragRect.pivot.y;
			float max2 = size[1] / 2f - size2[1] * (1f - DragRect.pivot.y);
			return new Vector3(Mathf.Clamp(pos.x, min, max), Mathf.Clamp(pos.y, min2, max2), pos.z);
		}
	}
}
