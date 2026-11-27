using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Time24 : TimeBase
	{
		[SerializeField]
		protected InputField InputHours;

		[SerializeField]
		protected InputField InputMinutes;

		[SerializeField]
		protected InputField InputSeconds;

		protected override void InitInput()
		{
			if (InputHours != null)
			{
				InputProxyHours = new InputFieldProxy(InputHours);
			}
			if (InputMinutes != null)
			{
				InputProxyMinutes = new InputFieldProxy(InputMinutes);
			}
			if (InputSeconds != null)
			{
				InputProxySeconds = new InputFieldProxy(InputSeconds);
			}
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			if (InputHours != null)
			{
				style.Time.InputBackground.ApplyTo(InputHours);
				style.Time.InputText.ApplyTo(InputHours.textComponent);
			}
			if ((bool)InputMinutes)
			{
				style.Time.InputBackground.ApplyTo(InputMinutes);
				style.Time.InputText.ApplyTo(InputMinutes.textComponent);
			}
			if ((bool)InputSeconds)
			{
				style.Time.InputBackground.ApplyTo(InputSeconds);
				style.Time.InputText.ApplyTo(InputSeconds.textComponent);
			}
			return true;
		}
	}
}
