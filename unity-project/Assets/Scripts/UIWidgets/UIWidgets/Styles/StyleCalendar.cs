using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleCalendar : IStyleDefaultValues
	{
		[SerializeField]
		public StyleText CurrentDate;

		[SerializeField]
		public StyleText CurrentMonth;

		[SerializeField]
		public StyleImage PrevMonth;

		[SerializeField]
		public StyleImage NextMonth;

		[SerializeField]
		public StyleImage DayOfWeekBackground;

		[SerializeField]
		public StyleText DayOfWeekText;

		[SerializeField]
		public StyleImage DaysBackground;

		[SerializeField]
		public StyleImage DayBackground;

		[SerializeField]
		public Sprite SelectedDayBackground;

		[SerializeField]
		public StyleText DayText;

		[SerializeField]
		public Color ColorSelectedDay = Color.white;

		[SerializeField]
		public Color ColorWeekend = Color.red;

		[SerializeField]
		public Color ColorCurrentMonth = Color.white;

		[SerializeField]
		public Color ColorOtherMonth = Color.gray;
	}
}
