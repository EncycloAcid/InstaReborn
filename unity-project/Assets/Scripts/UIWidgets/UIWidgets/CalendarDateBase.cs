using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public abstract class CalendarDateBase : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IEventSystemHandler
	{
		protected DateTime CurrentDate;

		[HideInInspector]
		public CalendarBase Calendar;

		public virtual void SetDate(DateTime currentDate)
		{
			CurrentDate = currentDate;
			DateChanged();
		}

		public abstract void DateChanged();

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (!(CurrentDate < Calendar.DateMin) && !(CurrentDate > Calendar.DateMax))
			{
				Calendar.Date = CurrentDate;
				Calendar.OnDateClick.Invoke(CurrentDate);
			}
		}

		public virtual void SetStyle(StyleCalendar styleCalendar, Style style)
		{
			if (Calendar != null)
			{
				DateChanged();
			}
		}
	}
}
