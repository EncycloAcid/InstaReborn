using System;
using System.Collections.Generic;
using UIWidgets.Attributes;
using UnityEngine;

namespace UIWidgets
{
	[RequireComponent(typeof(CalendarBase))]
	public class CalendarMultipleDates : MonoBehaviour
	{
		protected ObservableList<DateTime> dataSource;

		private CalendarBase currentCalendar;

		private bool isInited;

		[DataBindField]
		public virtual ObservableList<DateTime> DataSource
		{
			get
			{
				if (dataSource == null)
				{
					dataSource = new ObservableList<DateTime>();
					dataSource.OnChange += UpdateCalendar;
				}
				return dataSource;
			}
			set
			{
				Init();
				dataSource = value;
				dataSource.OnChange += UpdateCalendar;
				UpdateCalendar();
			}
		}

		public CalendarBase CurrentCalendar
		{
			get
			{
				if (currentCalendar == null)
				{
					currentCalendar = GetComponent<CalendarBase>();
				}
				return currentCalendar;
			}
		}

		public void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				CurrentCalendar.OnDateClick.AddListener(ToggleDate);
				isInited = true;
				UpdateCalendar();
			}
		}

		public virtual void ToggleDate(DateTime date)
		{
			if (IsSelected(date))
			{
				DataSource.RemoveAll((DateTime x) => CurrentCalendar.IsSameDay(date, x));
			}
			else
			{
				DataSource.Add(date);
			}
		}

		public virtual void SelectDate(DateTime date)
		{
			if (!IsSelected(date))
			{
				DataSource.Add(date);
			}
		}

		public virtual void DeselectDate(DateTime date)
		{
			if (IsSelected(date))
			{
				DataSource.RemoveAll((DateTime x) => CurrentCalendar.IsSameDay(date, x));
			}
		}

		public virtual bool IsSelected(DateTime date)
		{
			foreach (DateTime item in (IEnumerable<DateTime>)DataSource)
			{
				if (CurrentCalendar.IsSameDay(date, item))
				{
					return true;
				}
			}
			return false;
		}

		protected virtual void UpdateCalendar()
		{
			CurrentCalendar.UpdateCalendar();
		}
	}
}
