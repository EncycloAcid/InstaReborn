using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleScrollbar : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage MainBackground;

		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Handle;

		public virtual void ApplyTo(Scrollbar component)
		{
			if (!(component == null))
			{
				StyleSupportScrollbar component2 = component.GetComponent<StyleSupportScrollbar>();
				if (component2 != null)
				{
					component2.SetStyle(this);
					return;
				}
				MainBackground.ApplyTo(component.GetComponent<Image>());
				Background.ApplyTo(component.transform.Find("Background"));
				Handle.ApplyTo(component.targetGraphic as Image);
			}
		}
	}
}
