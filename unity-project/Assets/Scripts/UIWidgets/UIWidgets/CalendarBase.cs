using System;
using System.Collections.Generic;
using System.Globalization;
using EasyLayoutNS;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.Serialization;

namespace UIWidgets
{
	[DataBindSupport]
	public abstract class CalendarBase : MonoBehaviour, IStylable
	{
		[SerializeField]
		private DateTime date = DateTime.Today;

		[SerializeField]
		private DateTime dateMin = DateTime.MinValue;

		[SerializeField]
		private DateTime dateMax = DateTime.MaxValue;

		[SerializeField]
		private DayOfWeek firstDayOfWeek;

		[SerializeField]
		public RectTransform Container;

		[SerializeField]
		private CalendarDateBase calendarDateTemplate;

		[SerializeField]
		public RectTransform HeaderContainer;

		[SerializeField]
		private CalendarDayOfWeekBase calendarDayOfWeekTemplate;

		private DateTime dateDisplay = DateTime.Today;

		private CultureInfo culture = CultureInfo.InvariantCulture;

		[SerializeField]
		private bool currentDateAsDefault = true;

		[SerializeField]
		[FormerlySerializedAs("currentDate")]
		private string defaultDate = DateTime.Today.ToString("yyyy-MM-dd");

		[SerializeField]
		[FormerlySerializedAs("currentDateMin")]
		private string defaultDateMin = DateTime.MinValue.ToString("yyyy-MM-dd");

		[SerializeField]
		[FormerlySerializedAs("currentDateMax")]
		private string defaultDateMax = DateTime.MaxValue.ToString("yyyy-MM-dd");

		[SerializeField]
		private string format = "yyyy-MM-dd";

		[DataBindEvent(new string[] { "Date" })]
		public CalendarDateEvent OnDateChanged = new CalendarDateEvent();

		public CalendarDateEvent OnDateClick = new CalendarDateEvent();

		protected int DaysInWeek = 7;

		protected int DisplayedWeeks = 6;

		private bool isInited;

		private EasyLayout layout;

		protected Stack<CalendarDateBase> Cache = new Stack<CalendarDateBase>();

		protected List<CalendarDateBase> Days = new List<CalendarDateBase>();

		protected List<CalendarDayOfWeekBase> Header = new List<CalendarDayOfWeekBase>();

		[DataBindField]
		public DateTime Date
		{
			get
			{
				return date;
			}
			set
			{
				bool flag = date != value;
				Init();
				date = Clamp(value);
				dateDisplay = date;
				UpdateCalendar();
				if (flag)
				{
					OnDateChanged.Invoke(date);
				}
			}
		}

		public DateTime DateMin
		{
			get
			{
				return dateMin;
			}
			set
			{
				Init();
				dateMin = value;
				date = Clamp(date);
			}
		}

		public DateTime DateMax
		{
			get
			{
				return dateMax;
			}
			set
			{
				Init();
				dateMax = value;
				date = Clamp(date);
			}
		}

		public DayOfWeek FirstDayOfWeek
		{
			get
			{
				return firstDayOfWeek;
			}
			set
			{
				firstDayOfWeek = value;
				UpdateCalendar();
			}
		}

		public CalendarDateBase CalendarDateTemplate
		{
			get
			{
				return calendarDateTemplate;
			}
			set
			{
				calendarDateTemplate = value;
				Init();
				UpdateCalendar();
			}
		}

		public CalendarDayOfWeekBase CalendarDayOfWeekTemplate
		{
			get
			{
				return calendarDayOfWeekTemplate;
			}
			set
			{
				calendarDayOfWeekTemplate = value;
				InitHeader();
				UpdateCalendar();
			}
		}

		public DateTime DateDisplay
		{
			get
			{
				return dateDisplay;
			}
			set
			{
				dateDisplay = value;
				UpdateCalendar();
			}
		}

		public CultureInfo Culture
		{
			get
			{
				return culture;
			}
			set
			{
				culture = value;
				UpdateCalendar();
			}
		}

		public string Format
		{
			get
			{
				return format;
			}
			set
			{
				format = value;
				UpdateDate();
			}
		}

		public EasyLayout Layout
		{
			get
			{
				if (layout == null)
				{
					layout = Container.GetComponent<EasyLayout>();
				}
				return layout;
			}
		}

		public virtual void Start()
		{
			InitFull();
		}

		public virtual void InitFull()
		{
			if (!isInited)
			{
				isInited = true;
				dateMin = DateTime.ParseExact(defaultDateMin, format, Culture);
				dateMax = DateTime.ParseExact(defaultDateMax, format, Culture);
				date = ((!currentDateAsDefault) ? Clamp(DateTime.ParseExact(defaultDate, format, Culture)) : Clamp(DateTime.Now));
				dateDisplay = date;
				Init();
				InitHeader();
				UpdateCalendar();
			}
		}

		protected virtual void Init()
		{
			calendarDateTemplate.gameObject.SetActive(false);
			Layout.LayoutType = LayoutTypes.Grid;
			Layout.Stacking = Stackings.Horizontal;
			Layout.GridConstraint = GridConstraints.FixedColumnCount;
			Layout.GridConstraintCount = DaysInWeek;
			Cache.ForEach((CalendarDateBase x) =>
			{
				UnityEngine.Object.Destroy(x.gameObject);
			});
			Cache.Clear();
			Days.ForEach((CalendarDateBase x) =>
			{
				UnityEngine.Object.Destroy(x.gameObject);
			});
			Days.Clear();
		}

		protected virtual void InitHeader()
		{
			calendarDayOfWeekTemplate.gameObject.SetActive(false);
			Header.ForEach((CalendarDayOfWeekBase x) =>
			{
				UnityEngine.Object.Destroy(x.gameObject);
			});
			Header.Clear();
		}

		protected virtual DateTime Clamp(DateTime d)
		{
			if (d < dateMin)
			{
				d = dateMin;
			}
			if (d > dateMax)
			{
				d = dateMax;
			}
			return d;
		}

		protected virtual int GetMaxDisplayedDays(DateTime displayedMonth)
		{
			return DaysInWeek * DisplayedWeeks;
		}

		public virtual void UpdateCalendar()
		{
			InitFull();
			UpdateHeader();
			UpdateDays();
			UpdateDate();
		}

		protected virtual void UpdateDate()
		{
		}

		protected virtual void UpdateHeader()
		{
			if (!(CalendarDayOfWeekTemplate == null))
			{
				GenerateHeader();
				DateTime firstBlockDay = GetFirstBlockDay(dateDisplay);
				for (int i = 0; i < DaysInWeek; i++)
				{
					Header[i].SetDate(firstBlockDay.AddDays(i));
				}
			}
		}

		protected virtual void UpdateDays()
		{
			GenerateDays(dateDisplay);
			int maxDisplayedDays = GetMaxDisplayedDays(dateDisplay);
			DateTime firstBlockDay = GetFirstBlockDay(dateDisplay);
			for (int i = 0; i < maxDisplayedDays; i++)
			{
				Days[i].SetDate(firstBlockDay.AddDays(i));
			}
		}

		protected virtual DateTime GetFirstBlockDay(DateTime day)
		{
			DateTime dateTime = day.AddDays(-culture.DateTimeFormat.Calendar.GetDayOfMonth(day) + 1);
			while (culture.DateTimeFormat.Calendar.GetDayOfWeek(dateTime) != FirstDayOfWeek)
			{
				dateTime = dateTime.AddDays(-1.0);
			}
			return dateTime;
		}

		protected virtual CalendarDateBase GenerateDay()
		{
			CalendarDateBase calendarDateBase;
			if (Cache.Count > 0)
			{
				calendarDateBase = Cache.Pop();
			}
			else
			{
				calendarDateBase = Compatibility.Instantiate(CalendarDateTemplate);
				calendarDateBase.transform.SetParent(Container, false);
				Utilites.FixInstantiated(CalendarDateTemplate, calendarDateBase);
				calendarDateBase.Calendar = this;
			}
			calendarDateBase.gameObject.SetActive(true);
			calendarDateBase.transform.SetAsLastSibling();
			return calendarDateBase;
		}

		protected virtual void GenerateHeader()
		{
			if (!(CalendarDayOfWeekTemplate == null))
			{
				for (int i = Header.Count; i < DaysInWeek; i++)
				{
					CalendarDayOfWeekBase calendarDayOfWeekBase = Compatibility.Instantiate(CalendarDayOfWeekTemplate);
					calendarDayOfWeekBase.transform.SetParent(HeaderContainer, false);
					Utilites.FixInstantiated(CalendarDayOfWeekTemplate, calendarDayOfWeekBase);
					calendarDayOfWeekBase.Calendar = this;
					calendarDayOfWeekBase.gameObject.SetActive(true);
					Header.Add(calendarDayOfWeekBase);
				}
			}
		}

		protected virtual void GenerateDays(DateTime displayedDate)
		{
			int maxDisplayedDays = GetMaxDisplayedDays(displayedDate);
			if (maxDisplayedDays > Days.Count)
			{
				for (int i = Days.Count; i < maxDisplayedDays; i++)
				{
					Days.Add(GenerateDay());
				}
			}
			else if (maxDisplayedDays < Days.Count)
			{
				Days.GetRange(maxDisplayedDays, Days.Count - maxDisplayedDays).ForEach(Cache.Push);
				Cache.ForEach((CalendarDateBase x) =>
				{
					x.gameObject.SetActive(false);
				});
				Days.RemoveRange(maxDisplayedDays, Days.Count - maxDisplayedDays);
			}
		}

		public virtual void NextMonth()
		{
			DateDisplay = DateDisplay.AddMonths(1);
		}

		public virtual void PrevMonth()
		{
			DateDisplay = DateDisplay.AddMonths(-1);
		}

		public virtual void NextYear()
		{
			DateDisplay = DateDisplay.AddYears(1);
		}

		public virtual void PrevYear()
		{
			DateDisplay = DateDisplay.AddYears(-1);
		}

		public virtual bool IsWeekend(DateTime displayedDate)
		{
			DayOfWeek dayOfWeek = culture.DateTimeFormat.Calendar.GetDayOfWeek(displayedDate);
			return dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday;
		}

		public virtual bool IsHoliday(DateTime displayedDate)
		{
			return false;
		}

		public virtual bool IsSameMonth(DateTime date1, DateTime date2)
		{
			return culture.DateTimeFormat.Calendar.GetYear(date1) == culture.DateTimeFormat.Calendar.GetYear(date2) && culture.DateTimeFormat.Calendar.GetMonth(date1) == culture.DateTimeFormat.Calendar.GetMonth(date2);
		}

		public virtual bool IsSameDay(DateTime date1, DateTime date2)
		{
			return date1.Date == date2.Date;
		}

		public void SetCalendar(System.Globalization.Calendar calendar)
		{
			culture.DateTimeFormat.Calendar = calendar;
			UpdateCalendar();
		}

		public virtual bool SetStyle(Style style)
		{
			calendarDateTemplate.SetStyle(style.Calendar, style);
			Days.ForEach((CalendarDateBase x) =>
			{
				x.SetStyle(style.Calendar, style);
			});
			Cache.ForEach((CalendarDateBase x) =>
			{
				x.SetStyle(style.Calendar, style);
			});
			calendarDayOfWeekTemplate.SetStyle(style.Calendar, style);
			Header.ForEach((CalendarDayOfWeekBase x) =>
			{
				x.SetStyle(style.Calendar, style);
			});
			style.Calendar.PrevMonth.ApplyTo(base.transform.Find("MonthToggle/PrevMonth"));
			style.Calendar.NextMonth.ApplyTo(base.transform.Find("MonthToggle/NextMonth"));
			return true;
		}
	}
}
