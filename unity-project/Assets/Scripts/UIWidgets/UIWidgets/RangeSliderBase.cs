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
	public abstract class RangeSliderBase<T> : UIBehaviour, IPointerClickHandler, IStylable, IEventSystemHandler where T : struct
	{
		[Serializable]
		public class OnChangeEvent : UnityEvent<T, T>
		{
		}

		[SerializeField]
		private RangeSliderType type;

		[SerializeField]
		protected T valueMin;

		[SerializeField]
		protected T valueMax;

		[SerializeField]
		protected T step;

		[SerializeField]
		protected T limitMin;

		[SerializeField]
		protected T limitMax;

		[SerializeField]
		protected RangeSliderHandle handleMin;

		protected RectTransform handleMinRect;

		[SerializeField]
		protected RangeSliderHandle handleMax;

		protected RectTransform handleMaxRect;

		[SerializeField]
		protected RectTransform UsableRangeRect;

		[SerializeField]
		protected RectTransform FillRect;

		protected RectTransform rangeSliderRect;

		[DataBindEvent(new string[] { "ValueMin", "ValueMax" })]
		public OnChangeEvent OnValuesChange = new OnChangeEvent();

		public UnityEvent OnChange = new UnityEvent();

		public bool WholeNumberOfSteps;

		private bool initCalled;

		public RangeSliderType Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
				UpdateMinHandle();
				UpdateMaxHandle();
				UpdateFill();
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
				if (!EqualityComparer<T>.Default.Equals(valueMin, InBoundsMin(value)))
				{
					valueMin = InBoundsMin(value);
					UpdateMinHandle();
					UpdateFill();
					OnValuesChange.Invoke(valueMin, valueMax);
					OnChange.Invoke();
				}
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
				if (!EqualityComparer<T>.Default.Equals(valueMax, InBoundsMax(value)))
				{
					valueMax = InBoundsMax(value);
					UpdateMaxHandle();
					UpdateFill();
					OnValuesChange.Invoke(valueMin, valueMax);
					OnChange.Invoke();
				}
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
				ValueMin = valueMin;
				ValueMax = valueMax;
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
				ValueMin = valueMin;
				ValueMax = valueMax;
			}
		}

		public RectTransform HandleMinRect
		{
			get
			{
				if (handleMin != null && handleMinRect == null)
				{
					handleMinRect = handleMin.transform as RectTransform;
				}
				return handleMinRect;
			}
		}

		public RangeSliderHandle HandleMin
		{
			get
			{
				return handleMin;
			}
			set
			{
				handleMin = value;
				handleMinRect = null;
				handleMin.IsHorizontal = IsHorizontal;
				handleMin.PositionLimits = MinPositionLimits;
				handleMin.PositionChanged = UpdateMinValue;
				handleMin.OnSubmit = SelectMaxHandle;
				handleMin.Increase = IncreaseMin;
				handleMin.Decrease = DecreaseMin;
				HandleMinRect.anchorMin = new Vector2(0f, 0f);
				HandleMinRect.anchorMax = ((!IsHorizontal()) ? new Vector2(1f, 0f) : new Vector2(0f, 1f));
			}
		}

		public RectTransform HandleMaxRect
		{
			get
			{
				if (handleMax != null && handleMaxRect == null)
				{
					handleMaxRect = handleMax.transform as RectTransform;
				}
				return handleMaxRect;
			}
		}

		public RangeSliderHandle HandleMax
		{
			get
			{
				return handleMax;
			}
			set
			{
				handleMax = value;
				handleMaxRect = null;
				handleMax.IsHorizontal = IsHorizontal;
				handleMax.PositionLimits = MaxPositionLimits;
				handleMax.PositionChanged = UpdateMaxValue;
				handleMax.OnSubmit = SelectMinHandle;
				handleMax.Increase = IncreaseMax;
				handleMax.Decrease = DecreaseMax;
				HandleMaxRect.anchorMin = new Vector2(0f, 0f);
				HandleMaxRect.anchorMax = ((!IsHorizontal()) ? new Vector2(1f, 0f) : new Vector2(0f, 1f));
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

		private void Init()
		{
			if (!initCalled)
			{
				initCalled = true;
				HandleMin = handleMin;
				HandleMax = handleMax;
				UpdateMinHandle();
				UpdateMaxHandle();
				UpdateFill();
			}
		}

		protected override void Start()
		{
			base.Start();
			Init();
		}

		public void SetValue(T min, T max)
		{
			T x = valueMin;
			T x2 = valueMax;
			valueMin = min;
			valueMax = max;
			valueMin = InBoundsMin(valueMin);
			valueMax = InBoundsMax(valueMax);
			bool flag = EqualityComparer<T>.Default.Equals(x, valueMin);
			bool flag2 = EqualityComparer<T>.Default.Equals(x2, valueMax);
			if (!flag || !flag2)
			{
				UpdateMinHandle();
				UpdateMaxHandle();
				UpdateFill();
				OnValuesChange.Invoke(valueMin, valueMax);
				OnChange.Invoke();
			}
		}

		public void SetLimit(T min, T max)
		{
			T x = valueMin;
			T x2 = valueMax;
			limitMin = min;
			limitMax = max;
			valueMin = InBoundsMin(valueMin);
			valueMax = InBoundsMax(valueMax);
			bool flag = EqualityComparer<T>.Default.Equals(x, valueMin);
			bool flag2 = EqualityComparer<T>.Default.Equals(x2, valueMax);
			if (!flag || !flag2)
			{
				UpdateMinHandle();
				UpdateMaxHandle();
				UpdateFill();
				OnValuesChange.Invoke(valueMin, valueMax);
				OnChange.Invoke();
			}
		}

		protected virtual bool IsHorizontal()
		{
			return true;
		}

		protected float FillSize()
		{
			float num = ((!IsHorizontal()) ? UsableRangeRect.rect.height : UsableRangeRect.rect.width);
			if (type == RangeSliderType.DisableHandleOverlay)
			{
				num -= ((!IsHorizontal()) ? HandleMinRect.rect.height : HandleMinRect.rect.width);
			}
			return num;
		}

		protected float MinHandleSize()
		{
			if (IsHorizontal())
			{
				return HandleMinRect.rect.width;
			}
			return HandleMinRect.rect.height;
		}

		protected float MaxHandleSize()
		{
			if (IsHorizontal())
			{
				return HandleMaxRect.rect.width;
			}
			return HandleMaxRect.rect.height;
		}

		protected void UpdateMinValue(float delta)
		{
			float num = GetHandlePosition(HandleMinRect) + delta;
			ValueMin = PositionToValue(num - GetStartPoint());
		}

		protected void UpdateMaxValue(float delta)
		{
			float num = GetHandlePosition(HandleMaxRect) + delta;
			ValueMax = PositionToValue(num - GetStartPoint());
		}

		protected abstract float ValueToPosition(T value);

		protected abstract T PositionToValue(float position);

		protected float GetStartPoint()
		{
			float num = ((!IsHorizontal()) ? (UsableRangeRect.sizeDelta.y / 2f) : ((0f - UsableRangeRect.sizeDelta.x) / 2f));
			if (type == RangeSliderType.DisableHandleOverlay)
			{
				num += ((!IsHorizontal()) ? HandleMinRect.rect.height : HandleMinRect.rect.width);
			}
			return num;
		}

		protected abstract Vector2 MinPositionLimits();

		protected abstract Vector2 MaxPositionLimits();

		protected abstract T InBounds(T value);

		protected abstract T InBoundsMin(T value);

		protected abstract T InBoundsMax(T value);

		protected abstract void IncreaseMin();

		protected abstract void DecreaseMin();

		protected abstract void IncreaseMax();

		protected abstract void DecreaseMax();

		protected void UpdateMinHandle()
		{
			UpdateHandle(HandleMinRect, valueMin);
		}

		protected void UpdateMaxHandle()
		{
			UpdateHandle(HandleMaxRect, valueMax);
		}

		protected void UpdateFill()
		{
			Vector2 sizeDelta = FillRect.sizeDelta;
			if (IsHorizontal())
			{
				FillRect.anchorMin = new Vector2(HandleMinRect.anchorMin.x, 0.5f);
				FillRect.anchorMax = new Vector2(HandleMaxRect.anchorMin.x, 0.5f);
				FillRect.anchoredPosition = Vector2.zero;
				FillRect.sizeDelta = new Vector2(0f, sizeDelta.y);
			}
			else
			{
				FillRect.anchorMin = new Vector2(0.5f, HandleMinRect.anchorMin.y);
				FillRect.anchorMax = new Vector2(0.5f, HandleMaxRect.anchorMin.y);
				FillRect.anchoredPosition = Vector2.zero;
				FillRect.sizeDelta = new Vector2(sizeDelta.x, 0f);
			}
		}

		protected void UpdateHandle(RectTransform handle, T value)
		{
			Vector2 anchoredPosition = handle.anchoredPosition;
			Vector2 anchorMin = handle.anchorMin;
			Vector2 anchorMax = handle.anchorMax;
			Vector2 size = (base.transform as RectTransform).rect.size;
			if (IsHorizontal())
			{
				float num = ((type != RangeSliderType.DisableHandleOverlay || !(handle == HandleMinRect)) ? 0.5f : 1.5f);
				anchorMin.x = (ValueToPosition(value) + handle.rect.width * (handle.pivot.x - num)) / size[0];
				anchorMax.x = anchorMin.x;
				anchoredPosition.x = 0f;
			}
			else
			{
				float num2 = ((type != RangeSliderType.DisableHandleOverlay || !(handle == HandleMinRect)) ? (-1f) : 0f);
				anchorMin.y = (ValueToPosition(value) + handle.rect.height * (handle.pivot.y - num2)) / size[1];
				anchorMax.y = anchorMin.y;
				anchoredPosition.y = 0f;
			}
			handle.anchoredPosition = anchoredPosition;
			handle.anchorMin = anchorMin;
			handle.anchorMax = anchorMax;
		}

		private void SelectMinHandle()
		{
			if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(handleMin.gameObject);
			}
		}

		private void SelectMaxHandle()
		{
			if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(handleMax.gameObject);
			}
		}

		protected float GetHandlePosition(RectTransform handle)
		{
			Vector2 size = (base.transform as RectTransform).rect.size;
			if (IsHorizontal())
			{
				return handle.anchorMin.x * size[0];
			}
			return handle.anchorMin.y * size[1];
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			Vector2 localPoint;
			if (eventData.button == PointerEventData.InputButton.Left && RectTransformUtility.ScreenPointToLocalPointInRectangle(UsableRangeRect, eventData.position, eventData.pressEventCamera, out localPoint))
			{
				localPoint -= UsableRangeRect.rect.position;
				float num = ((!IsHorizontal()) ? localPoint.y : localPoint.x) + GetStartPoint();
				float num2 = num;
				float handlePosition = GetHandlePosition(HandleMinRect);
				float num3 = GetHandlePosition(HandleMaxRect);
				float num4 = MinHandleSize();
				if (type == RangeSliderType.DisableHandleOverlay)
				{
					num3 += ((!IsHorizontal()) ? (0f - num4) : num4);
				}
				float num5 = num - handlePosition;
				float num6 = num3 - num2;
				if (num5 - num4 < num6)
				{
					UpdateMinValue(num5);
				}
				else
				{
					UpdateMaxValue(0f - num6);
				}
			}
		}

		protected override void OnRectTransformDimensionsChange()
		{
			UpdateMinHandle();
			UpdateMaxHandle();
			UpdateFill();
		}

		public virtual bool SetStyle(Style style)
		{
			StyleRangeSlider styleRangeSlider = ((!IsHorizontal()) ? style.RangeSliderVertical : style.RangeSliderHorizontal);
			styleRangeSlider.Background.ApplyTo(GetComponent<Image>());
			if (UsableRangeRect != null)
			{
				styleRangeSlider.UsableRange.ApplyTo(UsableRangeRect.GetComponent<Image>());
			}
			if (FillRect != null)
			{
				styleRangeSlider.Fill.ApplyTo(FillRect.GetComponent<Image>());
			}
			if (handleMin != null)
			{
				styleRangeSlider.HandleMin.ApplyTo(handleMin.GetComponent<Image>());
				handleMin.transition = styleRangeSlider.HandleMinTransition;
				handleMin.colors = styleRangeSlider.HandleMinColors;
				handleMin.spriteState = styleRangeSlider.HandleMinSprites;
				handleMin.animationTriggers = styleRangeSlider.HandleMinAnimation;
			}
			if (handleMax != null)
			{
				styleRangeSlider.HandleMax.ApplyTo(handleMax.GetComponent<Image>());
				handleMax.transition = styleRangeSlider.HandleMaxTransition;
				handleMax.colors = styleRangeSlider.HandleMaxColors;
				handleMax.spriteState = styleRangeSlider.HandleMaxSprites;
				handleMax.animationTriggers = styleRangeSlider.HandleMaxAnimation;
			}
			return true;
		}
	}
}
