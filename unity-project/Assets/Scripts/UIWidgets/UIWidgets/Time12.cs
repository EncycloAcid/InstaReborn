using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Time12 : Time24
	{
		[SerializeField]
		protected Button AMPMButton;

		[SerializeField]
		protected Text AMPMText;

		protected override void AddListeners()
		{
			base.AddListeners();
			if (AMPMButton != null)
			{
				AMPMButton.onClick.AddListener(ToggleAMPM);
			}
		}

		protected override void RemoveListeners()
		{
			base.RemoveListeners();
			if (AMPMButton != null)
			{
				AMPMButton.onClick.RemoveListener(ToggleAMPM);
			}
		}

		public virtual void ToggleAMPM()
		{
			Time += new TimeSpan(12, 0, 0);
		}

		public override void UpdateInputs()
		{
			if (InputProxyMinutes != null)
			{
				InputProxyMinutes.text = Time.Minutes.ToString("D2");
			}
			if (InputProxySeconds != null)
			{
				InputProxySeconds.text = Time.Seconds.ToString("D2");
			}
			int num = Time.Hours;
			if (AMPMText != null)
			{
				AMPMText.text = ((num >= 12) ? "PM" : "AM");
			}
			if (InputProxyHours != null)
			{
				if (num == 0)
				{
					num = 12;
				}
				else if (num >= 13)
				{
					num -= 12;
				}
				InputProxyHours.text = num.ToString("D2");
			}
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			if (AMPMButton != null)
			{
				style.Time.AMPMBackground.ApplyTo(AMPMButton);
			}
			if (AMPMText != null)
			{
				style.Time.AMPMText.ApplyTo(AMPMText);
			}
			return true;
		}
	}
}
