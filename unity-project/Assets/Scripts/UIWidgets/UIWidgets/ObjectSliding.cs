using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ObjectSliding : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IEventSystemHandler
	{
		public List<float> Positions = new List<float>();

		public ObjectSlidingDirection Direction;

		[SerializeField]
		[Tooltip("Requirements: start value should be less than end value; Recommended start value = 0; end value = 1;")]
		public AnimationCurve Movement = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		public bool UnscaledTime = true;

		private RectTransform rectTransform;

		private ScrollRect parentScrollRect;

		protected IEnumerator CurrentAnimation;

		protected bool IsAnimationRunning;

		protected bool AllowDrag;

		protected RectTransform RectTransform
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

		protected ScrollRect ParentScrollRect
		{
			get
			{
				if (parentScrollRect == null)
				{
					parentScrollRect = GetComponentInParent<ScrollRect>();
				}
				return parentScrollRect;
			}
		}

		protected bool IsHorizontal()
		{
			return Direction == ObjectSlidingDirection.Horizontal;
		}

		protected float GetEndPosition()
		{
			float cur_pos = ((!IsHorizontal()) ? RectTransform.anchoredPosition.y : RectTransform.anchoredPosition.x);
			return Positions.OrderBy((float pos) => Mathf.Abs(pos - cur_pos)).First();
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (IsAnimationRunning)
			{
				IsAnimationRunning = false;
				if (CurrentAnimation != null)
				{
					StopCoroutine(CurrentAnimation);
				}
			}
			Vector2 localPoint;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position, null, out localPoint);
			Vector2 localPoint2;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position - eventData.delta, null, out localPoint2);
			Vector2 vector = localPoint - localPoint2;
			AllowDrag = (IsHorizontal() && Mathf.Abs(vector.x) > Mathf.Abs(vector.y)) || (!IsHorizontal() && Mathf.Abs(vector.y) > Mathf.Abs(vector.x));
			if (!AllowDrag && ParentScrollRect != null)
			{
				ParentScrollRect.OnBeginDrag(eventData);
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (!AllowDrag)
			{
				if (ParentScrollRect != null)
				{
					ParentScrollRect.OnDrag(eventData);
				}
			}
			else if (!eventData.used)
			{
				eventData.Use();
				Vector2 localPoint;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position, eventData.pressEventCamera, out localPoint);
				Vector2 localPoint2;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position - eventData.delta, eventData.pressEventCamera, out localPoint2);
				Vector3 localPosition = RectTransform.localPosition;
				Vector3 localPosition2 = new Vector3((!IsHorizontal()) ? localPosition.x : (localPosition.x + (localPoint.x - localPoint2.x)), IsHorizontal() ? localPosition.y : (localPosition.y + (localPoint.y - localPoint2.y)), localPosition.z);
				RectTransform.localPosition = localPosition2;
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (!AllowDrag)
			{
				if (ParentScrollRect != null)
				{
					ParentScrollRect.OnEndDrag(eventData);
				}
			}
			else if (Positions.Count != 0)
			{
				IsAnimationRunning = true;
				float startPosition = ((!IsHorizontal()) ? RectTransform.anchoredPosition.y : RectTransform.anchoredPosition.x);
				float endPosition = GetEndPosition();
				CurrentAnimation = RunAnimation(IsHorizontal(), startPosition, endPosition, UnscaledTime);
				StartCoroutine(CurrentAnimation);
			}
		}

		protected virtual IEnumerator RunAnimation(bool isHorizontal, float startPosition, float endPosition, bool unscaledTime)
		{
			float animation_length = Movement.keys[Movement.keys.Length - 1].time;
			float start_time = ((!unscaledTime) ? Time.time : Time.unscaledTime);
			float delta;
			do
			{
				delta = ((!unscaledTime) ? Time.time : Time.unscaledTime) - start_time;
				float value = Movement.Evaluate(delta);
				float position = startPosition + (endPosition - startPosition) * value;
				if (isHorizontal)
				{
					RectTransform.anchoredPosition = new Vector2(position, RectTransform.anchoredPosition.y);
				}
				else
				{
					RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, position);
				}
				yield return null;
			}
			while (delta < animation_length);
			if (isHorizontal)
			{
				RectTransform.anchoredPosition = new Vector2(endPosition, RectTransform.anchoredPosition.y);
			}
			else
			{
				RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, endPosition);
			}
			IsAnimationRunning = false;
		}
	}
}
