using System;
using System.Globalization;
using UIWidgets.Attributes;
using UnityEngine;

namespace UIWidgets
{
	public class SpinnerFloat : SpinnerBase<float>
	{
		[SerializeField]
		private string format = "0.00";

		[SerializeField]
		[Tooltip("Allowed decimal separators.")]
		public char[] DecimalSeparators = new char[2] { '.', ',' };

		[DataBindEvent(new string[] { "Value" })]
		public OnChangeEventFloat onValueChangeFloat = new OnChangeEventFloat();

		public SubmitEventFloat onEndEditFloat = new SubmitEventFloat();

		private NumberStyles numberStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands;

		private CultureInfo culture = CultureInfo.InvariantCulture;

		public string Format
		{
			get
			{
				return format;
			}
			set
			{
				format = value;
				SetTextValue();
			}
		}

		public NumberStyles NumberStyle
		{
			get
			{
				return numberStyle;
			}
			set
			{
				numberStyle = value;
			}
		}

		public CultureInfo Culture
		{
			get
			{
				return culture;
			}
			set
			{
				culture = value;
				SetTextValue();
			}
		}

		public SpinnerFloat()
		{
			ValueMax = 100f;
			ValueStep = 1f;
		}

		public override void Plus()
		{
			if (base.Value <= 0f || float.MaxValue - base.Value >= base.Step)
			{
				base.Value += base.Step;
			}
			else
			{
				base.Value = float.MaxValue;
			}
		}

		public override void Minus()
		{
			if (base.Value >= 0f || Mathf.Abs(float.MinValue - base.Value) >= base.Step)
			{
				base.Value -= base.Step;
			}
			else
			{
				base.Value = float.MinValue;
			}
		}

		protected override void SetValue(float newValue)
		{
			if (SpinnerValue == InBounds(newValue))
			{
				SetTextValue();
				return;
			}
			SpinnerValue = InBounds(newValue);
			SetTextValue();
			onValueChangeFloat.Invoke(SpinnerValue);
		}

		protected override void SetTextValue()
		{
			if (m_Text != SpinnerValue.ToString(format, culture))
			{
				m_Text = SpinnerValue.ToString(format, culture);
				UpdateLabel();
			}
		}

		protected override void ValueChange(string value)
		{
			if (Validation != SpinnerValidation.OnEndInput)
			{
				if (value.Length == 0)
				{
					value = "0";
				}
				ParseValue(value);
			}
		}

		protected override void ValueEndEdit(string value)
		{
			if (value.Length == 0)
			{
				value = "0";
			}
			ParseValue(value);
			onEndEditFloat.Invoke(SpinnerValue);
		}

		protected void ParseValue(string value)
		{
			float result;
			if (!float.TryParse(value, NumberStyle, culture, out result))
			{
				result = ((value.Trim()[0] != '-') ? float.MaxValue : float.MinValue);
			}
			SetValue(result);
		}

		protected override char ValidateShort(string validateText, int charIndex, char addedChar)
		{
			if (Array.IndexOf(DecimalSeparators, addedChar) != -1)
			{
				addedChar = culture.NumberFormat.NumberDecimalSeparator[0];
			}
			bool flag = validateText.Length <= 0;
			bool flag2 = flag || validateText[0] != culture.NumberFormat.NegativeSign[0];
			int num = Mathf.Min(base.selectionAnchorPosition, base.selectionFocusPosition);
			int num2 = Mathf.Max(base.selectionAnchorPosition, base.selectionFocusPosition);
			bool flag3 = num == 0 && num != num2;
			if (flag3)
			{
				charIndex = num;
			}
			if (charIndex != 0 || flag || flag2 || flag3)
			{
				if (addedChar >= '0' && addedChar <= '9')
				{
					return addedChar;
				}
				if (addedChar == culture.NumberFormat.NegativeSign[0] && charIndex == 0 && base.Min < 0f)
				{
					return addedChar;
				}
				char c = culture.NumberFormat.NumberDecimalSeparator[0];
				if (addedChar == c && !validateText.Contains(c.ToString()))
				{
					return addedChar;
				}
			}
			return '\0';
		}

		protected override char ValidateFull(string validateText, int charIndex, char addedChar)
		{
			if (Array.IndexOf(DecimalSeparators, addedChar) != -1)
			{
				addedChar = culture.NumberFormat.NumberDecimalSeparator[0];
			}
			string text = validateText.Insert(charIndex, addedChar.ToString());
			if (base.Min > 0f && charIndex == 0 && addedChar == culture.NumberFormat.NegativeSign[0])
			{
				return '\0';
			}
			int num = ((text.Length <= 0 || text[0] != culture.NumberFormat.NegativeSign[0]) ? 1 : 2);
			if (text.Length >= num)
			{
				float result;
				if (!float.TryParse(text, NumberStyle, culture, out result))
				{
					return '\0';
				}
				if (result != InBounds(result))
				{
					return '\0';
				}
				SpinnerValue = result;
			}
			return addedChar;
		}

		protected override float InBounds(float value)
		{
			return Mathf.Clamp(value, ValueMin, ValueMax);
		}
	}
}
