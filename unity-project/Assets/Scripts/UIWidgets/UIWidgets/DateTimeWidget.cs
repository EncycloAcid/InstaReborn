using System;
using UIWidgets.Attributes;
using UnityEngine;

namespace UIWidgets
{
	[DataBindSupport]
	public class DateTimeWidget : MonoBehaviour
	{
		[SerializeField]
		protected CalendarBase calendar;

		[SerializeField]
		protected TimeBase time;

		[SerializeField]
		protected DateTime dateTime;

		[SerializeField]
		protected string currentDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

		[SerializeField]
		protected string format = "yyyy-MM-dd HH:mm:ss";

		[DataBindEvent(new string[] { "DateTime" })]
		public CalendarDateEvent OnDateTimeChanged = new CalendarDateEvent();

		private bool isInited;

		public CalendarBase Calendar
		{
			get
			{
				return calendar;
			}
			set
			{
				RemoveListeners();
				calendar = value;
				AddListeners();
			}
		}

		public TimeBase Time
		{
			get
			{
				return time;
			}
			set
			{
				RemoveListeners();
				time = value;
				AddListeners();
			}
		}

		[DataBindField]
		public DateTime DateTime
		{
			get
			{
				return dateTime;
			}
			set
			{
				dateTime = value;
				if (dateTime != value)
				{
					UpdateWidgets();
					OnDateTimeChanged.Invoke(dateTime);
				}
			}
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				dateTime = DateTime.ParseExact(currentDateTime, format, calendar.Culture);
				UpdateWidgets();
				AddListeners();
			}
		}

		protected virtual void UpdateWidgets()
		{
			calendar.Date = dateTime;
			time.Time = dateTime.TimeOfDay;
		}

		protected virtual void AddListeners()
		{
			calendar.OnDateChanged.AddListener(DateChanged);
			time.OnTimeChanged.AddListener(TimeChanged);
		}

		protected virtual void RemoveListeners()
		{
			calendar.OnDateChanged.RemoveListener(DateChanged);
			time.OnTimeChanged.RemoveListener(TimeChanged);
		}

		protected virtual void DateChanged(DateTime d)
		{
			DateTime dateTime = d;
			dateTime += time.Time - dateTime.TimeOfDay;
			DateTime = dateTime;
		}

		protected virtual void TimeChanged(TimeSpan t)
		{
			DateTime date = calendar.Date;
			date += t - date.TimeOfDay;
			DateTime = date;
		}

		protected virtual void OnDestroy()
		{
			RemoveListeners();
		}
	}
}
