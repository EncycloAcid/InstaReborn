using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleInputField : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText Text;

		[SerializeField]
		public StyleText Placeholder;

		public virtual void ApplyTo(InputField component)
		{
			if (!(component == null))
			{
				Background.ApplyTo(component);
				Text.ApplyTo(component.textComponent);
				if (component.placeholder != null)
				{
					Placeholder.ApplyTo(component.placeholder.gameObject);
				}
			}
		}
	}
}
