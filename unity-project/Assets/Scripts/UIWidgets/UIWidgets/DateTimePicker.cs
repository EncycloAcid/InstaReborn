using System;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class DateTimePicker : Picker<DateTime, DateTimePicker>
	{
		[SerializeField]
		public DateTimeWidget DateTimeWidget;

		protected DateTime Value;

		public override void BeforeOpen(DateTime defaultValue)
		{
			Value = defaultValue;
			DateTimeWidget.DateTime = defaultValue;
			DateTimeWidget.OnDateTimeChanged.AddListener(DateTimeSelected);
		}

		protected void DateTimeSelected(DateTime dt)
		{
			Value = dt;
		}

		public void Ok()
		{
			Selected(Value);
		}

		public override void BeforeClose()
		{
			DateTimeWidget.OnDateTimeChanged.RemoveListener(DateTimeSelected);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			DateTimeWidget.Calendar.SetStyle(style);
			DateTimeWidget.Time.SetStyle(style);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/OK"));
			return true;
		}
	}
}
