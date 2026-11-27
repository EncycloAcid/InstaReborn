using System;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class TimePicker : Picker<TimeSpan, TimePicker>
	{
		[SerializeField]
		public TimeBase Time;

		protected TimeSpan Value;

		public override void BeforeOpen(TimeSpan defaultValue)
		{
			Value = defaultValue;
			Time.Time = defaultValue;
			Time.OnTimeChanged.AddListener(TimeSelected);
		}

		protected void TimeSelected(TimeSpan time)
		{
			Value = time;
		}

		public void Ok()
		{
			Selected(Value);
		}

		public override void BeforeClose()
		{
			Time.OnTimeChanged.RemoveListener(TimeSelected);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			Time.SetStyle(style);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/OK"));
			return true;
		}
	}
}
