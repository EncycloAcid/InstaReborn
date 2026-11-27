using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleSlider : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Fill;

		[SerializeField]
		public StyleImage Handle;

		public virtual void ApplyTo(Slider component)
		{
			if (!(component == null))
			{
				StyleSupportSlider component2 = component.GetComponent<StyleSupportSlider>();
				if (component2 != null)
				{
					component2.SetStyle(this);
					return;
				}
				Background.ApplyTo(component.transform.Find("Background"));
				Fill.ApplyTo(component.fillRect);
				Handle.ApplyTo(component.handleRect);
			}
		}
	}
}
