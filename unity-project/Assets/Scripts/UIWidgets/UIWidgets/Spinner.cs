using UIWidgets.Attributes;
using UnityEngine;

namespace UIWidgets
{
	public class Spinner : SpinnerBase<int>
	{
		[DataBindEvent(new string[] { "Value" })]
		public OnChangeEventInt onValueChangeInt = new OnChangeEventInt();

		public SubmitEventInt onEndEditInt = new SubmitEventInt();

		public Spinner()
		{
			ValueMax = 100;
			ValueStep = 1;
		}

		public override void Plus()
		{
			if (base.Value <= 0 || int.MaxValue - base.Value >= base.Step)
			{
				base.Value += base.Step;
			}
			else
			{
				base.Value = int.MaxValue;
			}
		}

		public override void Minus()
		{
			if (base.Value >= 0 || Mathf.Abs(int.MinValue - base.Value) >= base.Step)
			{
				base.Value -= base.Step;
			}
			else
			{
				base.Value = int.MinValue;
			}
		}

		protected override void SetValue(int newValue)
		{
			if (SpinnerValue == InBounds(newValue))
			{
				SetTextValue();
				return;
			}
			SpinnerValue = InBounds(newValue);
			SetTextValue();
			onValueChangeInt.Invoke(SpinnerValue);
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

		protected void ParseValue(string value)
		{
			int result;
			if (!int.TryParse(value, out result))
			{
				result = ((value.Trim()[0] != '-') ? int.MaxValue : int.MinValue);
			}
			SetValue(result);
		}

		protected override void ValueEndEdit(string value)
		{
			if (value.Length == 0)
			{
				value = "0";
			}
			ParseValue(value);
			onEndEditInt.Invoke(SpinnerValue);
		}

		protected override char ValidateShort(string validateText, int charIndex, char addedChar)
		{
			bool flag = validateText.Length <= 0;
			bool flag2 = flag || validateText[0] != '-';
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
				if (addedChar == '-' && charIndex == 0 && base.Min < 0)
				{
					return addedChar;
				}
			}
			return '\0';
		}

		protected override char ValidateFull(string validateText, int charIndex, char addedChar)
		{
			string text = validateText.Insert(charIndex, addedChar.ToString());
			if (base.Min > 0 && charIndex == 0 && addedChar == '-')
			{
				return '\0';
			}
			int num = ((text.Length <= 0 || text[0] != '-') ? 1 : 2);
			if (text.Length >= num)
			{
				int result;
				if (!int.TryParse(text, out result))
				{
					return '\0';
				}
				if (result != InBounds(result))
				{
					return '\0';
				}
			}
			return addedChar;
		}

		protected override int InBounds(int value)
		{
			return Mathf.Clamp(value, ValueMin, ValueMax);
		}
	}
}
