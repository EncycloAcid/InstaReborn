using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollButtons : MonoBehaviour
	{
		[SerializeField]
		public bool Interactable = true;

		protected ScrollRect scrollRect;

		[SerializeField]
		protected RectTransform scrollButtonLeft;

		[SerializeField]
		protected RectTransform scrollButtonRight;

		[SerializeField]
		protected RectTransform scrollButtonTop;

		[SerializeField]
		protected RectTransform scrollButtonBottom;

		[SerializeField]
		public float ScrollSensitivityRateOnClick = 10f;

		[SerializeField]
		public float ScrollSensitivityRateHold = 50f;

		[SerializeField]
		[Tooltip("Animate scroll on click or scroll immediately?")]
		public bool Animate = true;

		[SerializeField]
		protected AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 0.2f, 1f);

		protected float AnimationLength;

		[SerializeField]
		public bool UnscaledTime;

		protected IEnumerator CurrentCoroutine;

		protected float AnimationStartTime;

		protected Vector3 StartPosition;

		private bool isInited;

		public ScrollRect ScrollRect
		{
			get
			{
				if (scrollRect == null)
				{
					scrollRect = GetComponent<ScrollRect>();
				}
				return scrollRect;
			}
		}

		public RectTransform ScrollButtonLeft
		{
			get
			{
				return scrollButtonLeft;
			}
			set
			{
				scrollButtonLeft = SetScrollButton(scrollButtonLeft, value, ScrollOnHoldLeft, ScrollOnClickLeft);
			}
		}

		public RectTransform ScrollButtonRight
		{
			get
			{
				return scrollButtonRight;
			}
			set
			{
				scrollButtonRight = SetScrollButton(scrollButtonRight, value, ScrollOnHoldRight, ScrollOnClickRight);
			}
		}

		public RectTransform ScrollButtonTop
		{
			get
			{
				return scrollButtonTop;
			}
			set
			{
				scrollButtonTop = SetScrollButton(scrollButtonTop, value, ScrollOnHoldTop, ScrollOnClickTop);
			}
		}

		public RectTransform ScrollButtonBottom
		{
			get
			{
				return scrollButtonBottom;
			}
			set
			{
				scrollButtonBottom = SetScrollButton(scrollButtonBottom, value, ScrollOnHoldBottom, ScrollOnClickBottom);
			}
		}

		public AnimationCurve Curve
		{
			get
			{
				return curve;
			}
			set
			{
				curve = value;
				AnimationLength = curve.keys[curve.keys.Length - 1].time;
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				Curve = curve;
				scrollButtonLeft = SetScrollButton(scrollButtonLeft, scrollButtonLeft, ScrollOnHoldLeft, ScrollOnClickLeft);
				scrollButtonRight = SetScrollButton(scrollButtonRight, scrollButtonRight, ScrollOnHoldRight, ScrollOnClickRight);
				scrollButtonTop = SetScrollButton(scrollButtonTop, scrollButtonTop, ScrollOnHoldTop, ScrollOnClickTop);
				scrollButtonBottom = SetScrollButton(scrollButtonBottom, scrollButtonBottom, ScrollOnHoldBottom, ScrollOnClickBottom);
				isInited = true;
			}
		}

		protected virtual void ScrollOnHoldLeft()
		{
			ScrolOnHold(ScrollButtonType.Left);
		}

		protected virtual void ScrollOnHoldRight()
		{
			ScrolOnHold(ScrollButtonType.Right);
		}

		protected virtual void ScrollOnHoldTop()
		{
			ScrolOnHold(ScrollButtonType.Top);
		}

		protected virtual void ScrollOnHoldBottom()
		{
			ScrolOnHold(ScrollButtonType.Bottom);
		}

		public void ScrolOnHold(ScrollButtonType type)
		{
			if (Interactable)
			{
				AnimationStop();
				AnimationStartTime = GetTime();
				StartPosition = ScrollRect.content.localPosition;
				ScrollRect.StopMovement();
				CurrentCoroutine = AnimationHold(type);
				StartCoroutine(CurrentCoroutine);
			}
		}

		protected virtual void AnimationStop()
		{
			if (CurrentCoroutine != null)
			{
				StopCoroutine(CurrentCoroutine);
			}
		}

		protected virtual RectTransform SetScrollButton(RectTransform oldButton, RectTransform newButton, UnityAction downAction, UnityAction clickAction)
		{
			if (oldButton != null)
			{
				Utilites.GetOrAddComponent<ScrollButton>(oldButton).OnDown.RemoveListener(downAction);
				Utilites.GetOrAddComponent<ScrollButton>(oldButton).OnUp.RemoveListener(AnimationStop);
				Utilites.GetOrAddComponent<ScrollButton>(oldButton).OnClick.RemoveListener(clickAction);
			}
			if (newButton != null)
			{
				Utilites.GetOrAddComponent<ScrollButton>(newButton).OnDown.AddListener(downAction);
				Utilites.GetOrAddComponent<ScrollButton>(newButton).OnUp.AddListener(AnimationStop);
				Utilites.GetOrAddComponent<ScrollButton>(newButton).OnClick.AddListener(clickAction);
			}
			return newButton;
		}

		public void ScrollOnClickLeft()
		{
			ScrollOnClick(ScrollButtonType.Left);
		}

		public void ScrollOnClickRight()
		{
			ScrollOnClick(ScrollButtonType.Right);
		}

		public void ScrollOnClickTop()
		{
			ScrollOnClick(ScrollButtonType.Top);
		}

		public void ScrollOnClickBottom()
		{
			ScrollOnClick(ScrollButtonType.Bottom);
		}

		public void ScrollOnClick(ScrollButtonType type)
		{
			if (!Interactable)
			{
				return;
			}
			AnimationStop();
			if (!(AnimationStartTime + AnimationLength < GetTime()))
			{
				ScrollRect.StopMovement();
				Vector3 localPosition = ScrollRect.content.localPosition;
				Vector3 vector = ScrollOnClick(type, localPosition, ScrollRect.scrollSensitivity * ScrollSensitivityRateOnClick);
				if (Animate)
				{
					CurrentCoroutine = AnimationClick(localPosition, vector);
					StartCoroutine(CurrentCoroutine);
				}
				else
				{
					ScrollRect.content.localPosition = vector;
					ForceUpdateBounds();
				}
			}
		}

		protected void ForceUpdateBounds()
		{
			if (ScrollRect.movementType != ScrollRect.MovementType.Unrestricted)
			{
				ScrollRect.horizontalNormalizedPosition = Mathf.Clamp(ScrollRect.horizontalNormalizedPosition, 0f, 1f);
				ScrollRect.verticalNormalizedPosition = Mathf.Clamp(ScrollRect.verticalNormalizedPosition, 0f, 1f);
			}
		}

		protected virtual IEnumerator AnimationHold(ScrollButtonType type)
		{
			do
			{
				float delta = ((!UnscaledTime) ? Time.deltaTime : Time.unscaledDeltaTime);
				float step = scrollRect.scrollSensitivity * ScrollSensitivityRateHold * delta;
				ScrollRect.content.localPosition = ScrollOnClick(type, ScrollRect.content.localPosition, step);
				ForceUpdateBounds();
				yield return null;
			}
			while (base.gameObject.activeSelf);
		}

		protected virtual float GetTime()
		{
			return (!UnscaledTime) ? Time.time : Time.unscaledTime;
		}

		protected virtual IEnumerator AnimationClick(Vector3 start, Vector3 end)
		{
			float animation_position = 0f;
			do
			{
				animation_position = GetTime() - AnimationStartTime;
				Vector3 pos = Vector3.Lerp(start, end, Curve.Evaluate(animation_position));
				ScrollRect.content.localPosition = pos;
				ForceUpdateBounds();
				yield return null;
			}
			while (animation_position < AnimationLength);
			ScrollRect.content.localPosition = end;
			ForceUpdateBounds();
		}

		protected virtual Vector3 ScrollOnClick(ScrollButtonType type, Vector3 position, float value)
		{
			switch (type)
			{
			case ScrollButtonType.Top:
				position.y -= value;
				break;
			case ScrollButtonType.Bottom:
				position.y += value;
				break;
			case ScrollButtonType.Left:
				position.x += value;
				break;
			case ScrollButtonType.Right:
				position.x -= value;
				break;
			default:
				throw new NotSupportedException("Unknown ScrollButtonType: " + type);
			}
			return position;
		}

		protected virtual void OnDestroy()
		{
			ScrollButtonLeft = null;
			ScrollButtonRight = null;
			ScrollButtonTop = null;
			ScrollButtonBottom = null;
		}
	}
}
