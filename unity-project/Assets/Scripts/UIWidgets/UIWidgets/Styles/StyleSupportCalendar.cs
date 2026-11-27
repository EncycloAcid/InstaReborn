using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportCalendar : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image NextMonth;

		[SerializeField]
		public Image PrevMonth;

		public virtual bool SetStyle(Style style)
		{
			style.Calendar.NextMonth.ApplyTo(NextMonth);
			style.Calendar.PrevMonth.ApplyTo(PrevMonth);
			return true;
		}
	}
}
