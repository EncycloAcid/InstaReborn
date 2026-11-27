using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleToggle : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Checkmark;

		[SerializeField]
		public StyleText Label;

		public virtual void ApplyTo(Toggle component)
		{
			if (!(component == null))
			{
				StyleSupportToggle component2 = component.GetComponent<StyleSupportToggle>();
				if (component2 != null)
				{
					component2.SetStyle(this);
					return;
				}
				Background.ApplyTo(component.transform.Find("Background"));
				Checkmark.ApplyTo(component.graphic as Image);
				Label.ApplyTo(component.transform.Find("Label"));
			}
		}
	}
}
