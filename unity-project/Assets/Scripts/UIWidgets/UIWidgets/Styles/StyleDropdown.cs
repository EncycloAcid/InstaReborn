using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleDropdown : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText Label;

		[SerializeField]
		public StyleImage Arrow;

		[SerializeField]
		public StyleImage OptionsBackground;

		[SerializeField]
		public StyleImage ItemBackground;

		[SerializeField]
		public StyleImage ItemCheckmark;

		[SerializeField]
		public StyleText ItemLabel;

		public virtual void ApplyTo(Dropdown component, Style style)
		{
			if (component == null)
			{
				return;
			}
			Background.ApplyTo(component.GetComponent<Image>());
			Label.ApplyTo(component.captionText);
			Arrow.ApplyTo(component.transform.Find("Arrow"));
			OptionsBackground.ApplyTo(component.template);
			ScrollRect component2 = component.template.GetComponent<ScrollRect>();
			OptionsBackground.ApplyTo(component2.viewport);
			if (component2.horizontalScrollbar != null)
			{
				style.ApplyTo(component2.horizontalScrollbar.gameObject);
			}
			if (component2.verticalScrollbar != null)
			{
				style.ApplyTo(component2.verticalScrollbar.gameObject);
			}
			Transform parent = component.itemText.transform.parent;
			if (parent != null)
			{
				ItemBackground.ApplyTo(parent.Find("Item Background"));
				Toggle component3 = parent.GetComponent<Toggle>();
				if (component3 != null)
				{
					ItemCheckmark.ApplyTo(component3.graphic as Image);
				}
			}
			ItemLabel.ApplyTo(component.itemText);
		}
	}
}
