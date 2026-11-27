using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class CalendarDate : CalendarDateBase
	{
		[SerializeField]
		protected Text Day;

		[SerializeField]
		protected Image DayImage;

		[SerializeField]
		public Sprite SelectedDayBackground;

		[SerializeField]
		public Color SelectedDay = Color.white;

		[SerializeField]
		public Sprite DefaultDayBackground;

		[SerializeField]
		public Color CurrentMonth = Color.white;

		[SerializeField]
		public Color Weekend = Color.red;

		[SerializeField]
		public Color OtherMonth = Color.gray;

		public override void DateChanged()
		{
			Day.text = CurrentDate.ToString("dd", Calendar.Culture);
			if (Calendar.IsSameDay(Calendar.Date, CurrentDate))
			{
				Day.color = SelectedDay;
				DayImage.sprite = SelectedDayBackground;
				return;
			}
			DayImage.sprite = DefaultDayBackground;
			if (Calendar.IsSameMonth(Calendar.DateDisplay, CurrentDate))
			{
				if (Calendar.IsWeekend(CurrentDate) || Calendar.IsHoliday(CurrentDate))
				{
					Day.color = Weekend;
				}
				else
				{
					Day.color = CurrentMonth;
				}
			}
			else if (Calendar.IsWeekend(CurrentDate) || Calendar.IsHoliday(CurrentDate))
			{
				Day.color = Weekend * OtherMonth;
			}
			else
			{
				Day.color = OtherMonth;
			}
			if (CurrentDate < Calendar.DateMin)
			{
				Day.color *= OtherMonth;
			}
			else if (CurrentDate > Calendar.DateMax)
			{
				Day.color *= OtherMonth;
			}
		}

		public override void SetStyle(StyleCalendar styleCalendar, Style style)
		{
			styleCalendar.DayText.ApplyTo(Day);
			styleCalendar.DayBackground.ApplyTo(DayImage);
			DefaultDayBackground = styleCalendar.DayBackground.Sprite;
			SelectedDayBackground = styleCalendar.SelectedDayBackground;
			SelectedDay = styleCalendar.ColorSelectedDay;
			Weekend = styleCalendar.ColorWeekend;
			CurrentMonth = styleCalendar.ColorCurrentMonth;
			OtherMonth = styleCalendar.ColorOtherMonth;
			base.SetStyle(styleCalendar, style);
		}
	}
}
