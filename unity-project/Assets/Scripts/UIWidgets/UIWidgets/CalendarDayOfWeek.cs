using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class CalendarDayOfWeek : CalendarDayOfWeekBase
	{
		[SerializeField]
		protected Text Day;

		public override void SetDate(DateTime currentDate)
		{
			Day.text = currentDate.ToString("ddd", Calendar.Culture);
		}

		public override void SetStyle(StyleCalendar styleCalendar, Style style)
		{
			styleCalendar.DayOfWeekText.ApplyTo(Day);
			styleCalendar.DayOfWeekBackground.ApplyTo(GetComponent<Image>());
		}
	}
}
