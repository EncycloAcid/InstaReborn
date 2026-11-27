using System;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class DatePicker : Picker<DateTime, DatePicker>
	{
		[SerializeField]
		public CalendarBase Calendar;

		public override void BeforeOpen(DateTime defaultValue)
		{
			Calendar.Date = defaultValue;
			Calendar.OnDateChanged.AddListener(DateSelected);
		}

		private void DateSelected(DateTime date)
		{
			Selected(date);
		}

		public override void BeforeClose()
		{
			Calendar.OnDateChanged.RemoveListener(DateSelected);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			Calendar.SetStyle(style);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			return true;
		}
	}
}
