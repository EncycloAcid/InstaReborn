using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Calendar : CalendarBase
	{
		[SerializeField]
		private Text dateText;

		[SerializeField]
		private Text monthText;

		public Text DateText
		{
			get
			{
				return dateText;
			}
			set
			{
				dateText = value;
				UpdateDate();
			}
		}

		public Text MonthText
		{
			get
			{
				return monthText;
			}
			set
			{
				monthText = value;
				UpdateCalendar();
			}
		}

		protected override void UpdateDate()
		{
			if (dateText != null)
			{
				dateText.text = base.Date.ToString("D", base.Culture);
			}
			if (monthText != null)
			{
				monthText.text = base.DateDisplay.ToString("Y", base.Culture);
			}
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			style.Calendar.CurrentDate.ApplyTo(dateText);
			style.Calendar.CurrentMonth.ApplyTo(monthText);
			return true;
		}
	}
}
