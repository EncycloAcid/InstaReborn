using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[RequireComponent(typeof(Slider))]
	public class StyleSupportSlider : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public Image Fill;

		[SerializeField]
		public Image Handle;

		public virtual bool SetStyle(Style style)
		{
			Slider component = GetComponent<Slider>();
			if (component == null)
			{
				return false;
			}
			SetStyle(style.Slider);
			return true;
		}

		public virtual void SetStyle(StyleSlider style)
		{
			style.Background.ApplyTo(Background);
			style.Fill.ApplyTo(Fill);
			style.Handle.ApplyTo(Handle);
		}
	}
}
