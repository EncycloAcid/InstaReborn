using System;
using System.Collections.Generic;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public abstract class CenteredSliderBase<T> : UIBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IStylable, IEventSystemHandler where T : struct
	{
		[Serializable]
		public class OnChangeEvent : UnityEvent<T>
		{
		}

		[SerializeField]
		protected T sliderValue;

		[SerializeField]
		protected T limitMin;

		[SerializeField]
		protected T limitMax;

		[SerializeField]
		protected bool useValueLimits;

		[SerializeField]
		protected T valueMin;

		[SerializeField]
		protected T valueMax;

		[SerializeField]
		protected T step;

		[DataBindField]
		public bool WholeNumberOfSteps;

		[SerializeField]
		protected RangeSliderHandle handle;

		protected RectTransform handleRect;

		[SerializeField]
		protected RectTransform UsableRangeRect;

		[SerializeField]
		protected RectTransform FillRect;

		protected RectTransform rangeSliderRect;

		[DataBindEvent(new string[] { "Value" })]
		public OnChangeEvent OnValuesChange = new OnChangeEvent();

		public UnityEvent OnChange = new UnityEvent();

		private bool isInitCalled;

		[DataBindField]
		public T Value
		{
			get
			{
				return sliderValue;
			}
			set
			{
				SetValue(value);
			}
		}

		[DataBindField]
		public T LimitMin
		{
			get
			{
				return limitMin;
			}
			set
			{
				limitMin = value;
				SetValue(sliderValue);
			}
		}

		[DataBindField]
		public T LimitMax
		{
			get
			{
				return limitMax;
			}
			set
			{
				limitMax = value;
				SetValue(sliderValue);
			}
		}

		[DataBindField]
		public bool UseValueLimits
		{
			get
			{
				return useValueLimits;
			}
			set
			{
				useValueLimits = value;
				SetValue(sliderValue);
			}
		}

		[DataBindField]
		public T ValueMin
		{
			get
			{
				return valueMin;
			}
			set
			{
				valueMin = value;
				SetValue(sliderValue);
			}
		}

		[DataBindField]
		public T ValueMax
		{
			get
			{
				return valueMax;
			}
			set
			{
				valueMax = value;
				SetValue(sliderValue);
			}
		}

		[DataBindField]
		public T Step
		{
			get
			{
				return step;
			}
			set
			{
				step = value;
			}
		}

		public RectTransform HandleRect
		{
			get
			{
				if (handle != null && handleRect == null)
				{
					handleRect = handle.transform as RectTransform;
				}
				return handleRect;
			}
		}

		public RangeSliderHandle Handle
		{
			get
			{
				return handle;
			}
			set
			{
				SetHandle(value);
			}
		}

		public RectTransform RangeSliderRect
		{
			get
			{
				if (rangeSliderRect == null)
				{
					rangeSliderRect = base.transform as RectTransform;
				}
				return rangeSliderRect;
			}
		}

		protected virtual void Init()
		{
			if (!isInitCalled)
			{
				isInitCalled = true;
				SetHandle(handle);
				UpdateHandle();
				UpdateFill();
			}
		}

		protected override void OnRectTransformDimensionsChange()
		{
			UpdateHandle();
			UpdateFill();
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		protected virtual void SetValue(T value)
		{
			if (!EqualityComparer<T>.Default.Equals(sliderValue, InBounds(value)))
			{
				sliderValue = InBounds(value);
				UpdateHandle();
				OnValuesChange.Invoke(sliderValue);
				OnChange.Invoke();
			}
		}

		protected virtual void SetHandle(RangeSliderHandle value)
		{
			handle = value;
			handle.RectTransform = base.transform as RectTransform;
			handle.IsHorizontal = IsHorizontal;
			handle.PositionLimits = PositionLimits;
			handle.PositionChanged = UpdateValue;
			handle.Increase = Increase;
			handle.Decrease = Decrease;
		}

		protected override void Start()
		{
			Init();
		}

		public void SetLimit(T min, T max)
		{
			limitMin = min;
			limitMax = max;
			LimitMin = limitMin;
			LimitMax = limitMax;
		}

		public void SetValueLimit(T min, T max)
		{
			valueMin = min;
			valueMax = max;
			ValueMin = valueMin;
			ValueMax = valueMax;
		}

		protected virtual bool IsHorizontal()
		{
			return true;
		}

		protected float RangeSize()
		{
			return (!IsHorizontal()) ? UsableRangeRect.rect.height : UsableRangeRect.rect.width;
		}

		protected float HandleSize()
		{
			return (!IsHorizontal()) ? HandleRect.rect.height : HandleRect.rect.width;
		}

		protected void UpdateValue(float position)
		{
			sliderValue = PositionToValue(position - GetStartPoint());
			UpdateHandle();
			OnValuesChange.Invoke(sliderValue);
			OnChange.Invoke();
		}

		protected abstract float ValueToPosition(T value);

		protected abstract T PositionToValue(float position);

		protected float GetStartPoint()
		{
			return (!IsHorizontal()) ? ((0f - UsableRangeRect.sizeDelta.y) / 2f) : ((0f - UsableRangeRect.sizeDelta.x) / 2f);
		}

		protected abstract Vector2 PositionLimits();

		protected abstract T InBounds(T value);

		protected abstract void Increase();

		protected abstract void Decrease();

		protected void UpdateHandle()
		{
			Vector2 anchoredPosition = HandleRect.anchoredPosition;
			if (IsHorizontal())
			{
				anchoredPosition.x = ValueToPosition(sliderValue) + HandleRect.rect.width * (HandleRect.pivot.x - 0.5f);
			}
			else
			{
				anchoredPosition.y = ValueToPosition(sliderValue) + HandleRect.rect.width * (HandleRect.pivot.x - 0.5f);
			}
			HandleRect.anchoredPosition = anchoredPosition;
			UpdateFill();
		}

		protected abstract bool IsPositiveValue();

		protected virtual void UpdateFill()
		{
			FillRect.anchorMin = new Vector2(0.5f, 0.5f);
			FillRect.anchorMax = new Vector2(0.5f, 0.5f);
			if (IsHorizontal())
			{
				if (IsPositiveValue())
				{
					FillRect.pivot = new Vector2(0f, 0.5f);
					FillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, HandleRect.localPosition.x - UsableRangeRect.localPosition.x);
				}
				else
				{
					FillRect.pivot = new Vector2(1f, 0.5f);
					FillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UsableRangeRect.localPosition.x - HandleRect.localPosition.x);
				}
			}
			else if (IsPositiveValue())
			{
				FillRect.pivot = new Vector2(0.5f, 0f);
				FillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, HandleRect.localPosition.y - UsableRangeRect.localPosition.y);
			}
			else
			{
				FillRect.pivot = new Vector2(0.5f, 1f);
				FillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, UsableRangeRect.localPosition.y - HandleRect.localPosition.y);
			}
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			Vector2 localPoint;
			if (eventData.button == PointerEventData.InputButton.Left && RectTransformUtility.ScreenPointToLocalPointInRectangle(UsableRangeRect, eventData.position, eventData.pressEventCamera, out localPoint))
			{
				localPoint -= UsableRangeRect.rect.position;
				float position = ((!IsHorizontal()) ? localPoint.y : localPoint.x) + GetStartPoint();
				UpdateValue(position);
			}
		}

		public virtual bool SetStyle(Style style)
		{
			StyleCenteredSlider styleCenteredSlider = ((!IsHorizontal()) ? style.CenteredSliderVertical : style.CenteredSliderHorizontal);
			styleCenteredSlider.Background.ApplyTo(GetComponent<Image>());
			if (UsableRangeRect != null)
			{
				styleCenteredSlider.UsableRange.ApplyTo(UsableRangeRect.GetComponent<Image>());
			}
			if (FillRect != null)
			{
				styleCenteredSlider.Fill.ApplyTo(FillRect.GetComponent<Image>());
			}
			if (handle != null)
			{
				styleCenteredSlider.Handle.ApplyTo(handle.GetComponent<Image>());
			}
			return true;
		}
	}
}
