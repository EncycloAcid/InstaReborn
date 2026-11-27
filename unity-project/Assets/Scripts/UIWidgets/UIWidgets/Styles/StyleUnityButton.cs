using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleUnityButton : IStyleDefaultValues
	{
		[SerializeField]
		public bool StyleSupportRequired = true;

		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText Text;

		public virtual void ApplyTo(Button component)
		{
			if (!(component == null))
			{
				StyleSupportUnityButton component2 = component.GetComponent<StyleSupportUnityButton>();
				if (component2 != null)
				{
					component2.SetStyle(this);
				}
				else if (!StyleSupportRequired)
				{
					Background.ApplyTo(component.GetComponent<Image>());
					Text.ApplyTo(component.transform.Find("Text"));
				}
			}
		}
	}
}
