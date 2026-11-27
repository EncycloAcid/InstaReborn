using System;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public abstract class CalendarDayOfWeekBase : MonoBehaviour
	{
		[HideInInspector]
		public CalendarBase Calendar;

		public abstract void SetDate(DateTime currentDate);

		public virtual void SetStyle(StyleCalendar styleCalendar, Style style)
		{
		}
	}
}
