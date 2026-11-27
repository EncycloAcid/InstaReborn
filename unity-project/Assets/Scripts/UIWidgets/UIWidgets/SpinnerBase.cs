using System.Collections;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public abstract class SpinnerBase<T> : InputField, IPointerDownHandler, IStylable, IEventSystemHandler where T : struct
	{
		[SerializeField]
		[FormerlySerializedAs("_min")]
		protected T ValueMin;

		[SerializeField]
		[FormerlySerializedAs("_max")]
		protected T ValueMax;

		[SerializeField]
		[FormerlySerializedAs("_step")]
		protected T ValueStep;

		[SerializeField]
		[FormerlySerializedAs("_value")]
		protected T SpinnerValue;

		[SerializeField]
		public SpinnerValidation Validation;

		[SerializeField]
		public bool AllowHold = true;

		[SerializeField]
		public float HoldStartDelay = 0.5f;

		[SerializeField]
		public float HoldChangeDelay = 0.1f;

		[SerializeField]
		[FormerlySerializedAs("_plusButton")]
		protected ButtonAdvanced plusButton;

		[SerializeField]
		[FormerlySerializedAs("_minusButton")]
		protected ButtonAdvanced minusButton;

		public UnityEvent onPlusClick = new UnityEvent();

		public UnityEvent onMinusClick = new UnityEvent();

		private IEnumerator coroutine;

		[DataBindField]
		public T Min
		{
			get
			{
				return ValueMin;
			}
			set
			{
				ValueMin = value;
			}
		}

		[DataBindField]
		public T Max
		{
			get
			{
				return ValueMax;
			}
			set
			{
				ValueMax = value;
			}
		}

		[DataBindField]
		public T Step
		{
			get
			{
				return ValueStep;
			}
			set
			{
				ValueStep = value;
			}
		}

		[DataBindField]
		public T Value
		{
			get
			{
				return SpinnerValue;
			}
			set
			{
				SetValue(value);
			}
		}

		public ButtonAdvanced PlusButton
		{
			get
			{
				return plusButton;
			}
			set
			{
				if (plusButton != null)
				{
					plusButton.onClick.RemoveListener(OnPlusClick);
					plusButton.onPointerDown.RemoveListener(OnPlusButtonDown);
					plusButton.onPointerUp.RemoveListener(OnPlusButtonUp);
				}
				plusButton = value;
				if (plusButton != null)
				{
					plusButton.onClick.AddListener(OnPlusClick);
					plusButton.onPointerDown.AddListener(OnPlusButtonDown);
					plusButton.onPointerUp.AddListener(OnPlusButtonUp);
				}
			}
		}

		public ButtonAdvanced MinusButton
		{
			get
			{
				return minusButton;
			}
			set
			{
				if (minusButton != null)
				{
					minusButton.onClick.RemoveListener(OnMinusClick);
					minusButton.onPointerDown.RemoveListener(OnMinusButtonDown);
					minusButton.onPointerUp.RemoveListener(OnMinusButtonUp);
				}
				minusButton = value;
				if (minusButton != null)
				{
					minusButton.onClick.AddListener(OnMinusClick);
					minusButton.onPointerDown.AddListener(OnMinusButtonDown);
					minusButton.onPointerUp.AddListener(OnMinusButtonUp);
				}
			}
		}

		public abstract void Plus();

		public abstract void Minus();

		protected abstract void SetValue(T newValue);

		protected override void Start()
		{
			base.Start();
			base.onValidateInput = SpinnerValidate;
			base.onValueChanged.AddListener(ValueChange);
			base.onEndEdit.AddListener(ValueEndEdit);
			PlusButton = plusButton;
			MinusButton = minusButton;
			Value = SpinnerValue;
			SetTextValue();
		}

		protected virtual void SetTextValue()
		{
			if (m_Text != SpinnerValue.ToString())
			{
				m_Text = SpinnerValue.ToString();
				UpdateLabel();
			}
		}

		protected virtual IEnumerator HoldPlus()
		{
			if (AllowHold)
			{
				yield return new WaitForSeconds(HoldStartDelay);
				while (AllowHold)
				{
					Plus();
					yield return new WaitForSeconds(HoldChangeDelay);
				}
			}
		}

		protected virtual IEnumerator HoldMinus()
		{
			if (AllowHold)
			{
				yield return new WaitForSeconds(HoldStartDelay);
				while (AllowHold)
				{
					Minus();
					yield return new WaitForSeconds(HoldChangeDelay);
				}
			}
		}

		public void OnMinusClick()
		{
			Minus();
			onMinusClick.Invoke();
		}

		public void OnPlusClick()
		{
			Plus();
			onPlusClick.Invoke();
		}

		public void OnPlusButtonDown(PointerEventData eventData)
		{
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
			}
			coroutine = HoldPlus();
			StartCoroutine(coroutine);
		}

		public void OnPlusButtonUp(PointerEventData eventData)
		{
			StopCoroutine(coroutine);
		}

		public void OnMinusButtonDown(PointerEventData eventData)
		{
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
			}
			coroutine = HoldMinus();
			StartCoroutine(coroutine);
		}

		public void OnMinusButtonUp(PointerEventData eventData)
		{
			StopCoroutine(coroutine);
		}

		protected virtual void onDestroy()
		{
			base.onValueChanged.RemoveListener(ValueChange);
			base.onEndEdit.RemoveListener(ValueEndEdit);
			PlusButton = null;
			MinusButton = null;
		}

		protected abstract void ValueChange(string value);

		protected abstract void ValueEndEdit(string value);

		private char SpinnerValidate(string validateText, int charIndex, char addedChar)
		{
			if (Validation == SpinnerValidation.OnEndInput)
			{
				return ValidateShort(validateText, charIndex, addedChar);
			}
			return ValidateFull(validateText, charIndex, addedChar);
		}

		protected abstract char ValidateShort(string validateText, int charIndex, char addedChar);

		protected abstract char ValidateFull(string validateText, int charIndex, char addedChar);

		protected abstract T InBounds(T value);

		public virtual bool SetStyle(Style style)
		{
			SetStyle(style.Spinner, style);
			return true;
		}

		public virtual void SetStyle(StyleSpinner styleSpinner, Style style)
		{
			styleSpinner.Background.ApplyTo(base.transform.parent);
			styleSpinner.InputBackground.ApplyTo(GetComponent<Image>());
			styleSpinner.InputText.ApplyTo(base.textComponent, true);
			if (base.placeholder != null)
			{
				styleSpinner.InputPlaceholder.ApplyTo(base.placeholder.gameObject, true);
			}
			if (minusButton != null)
			{
				styleSpinner.ButtonMinus.ApplyTo(minusButton.gameObject);
			}
			if (plusButton != null)
			{
				styleSpinner.ButtonPlus.ApplyTo(plusButton.gameObject);
			}
		}
	}
}
