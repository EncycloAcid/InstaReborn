using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportSpinner : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Spinner Spinner;

		[SerializeField]
		public SpinnerFloat SpinnerFloat;

		[SerializeField]
		public Image Background;

		public virtual bool SetStyle(Style style)
		{
			if (Spinner != null)
			{
				Spinner.SetStyle(style);
			}
			if (SpinnerFloat != null)
			{
				SpinnerFloat.SetStyle(style);
			}
			style.Spinner.Background.ApplyTo(Background);
			return true;
		}
	}
}
