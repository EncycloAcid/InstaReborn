using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleAccordion : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage ToggleBackground;

		[SerializeField]
		public StyleText ToggleText;

		[SerializeField]
		public StyleImage ContentBackground;

		[SerializeField]
		public StyleText ContentText;

		public virtual void ApplyTo(AccordionItem item)
		{
			if (item != null)
			{
				if (item.ToggleObject != null)
				{
					ToggleBackground.ApplyTo(item.ToggleObject.GetComponent<Image>());
					ToggleText.ApplyTo(item.ToggleObject.transform.Find("Text"));
				}
				if (item.ContentObject != null)
				{
					ContentBackground.ApplyTo(item.ContentObject.GetComponent<Image>());
					ContentText.ApplyTo(item.ContentObject.transform.Find("Text"));
				}
			}
		}
	}
}
