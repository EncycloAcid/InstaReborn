using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleButton : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Mask;

		[SerializeField]
		public StyleImage Border;

		[SerializeField]
		public StyleText Text;

		[SerializeField]
		public StyleImage Image;

		public virtual void ApplyTo(GameObject go)
		{
			if (!(go != null))
			{
				return;
			}
			StyleSupportButton component = go.GetComponent<StyleSupportButton>();
			if (component != null)
			{
				ApplyTo(component);
				return;
			}
			Button component2 = go.GetComponent<Button>();
			if (component2 != null)
			{
				ApplyTo(component2);
			}
		}

		public virtual void ApplyTo(Transform transform)
		{
			if (transform != null)
			{
				ApplyTo(transform.gameObject);
			}
		}

		public virtual void ApplyTo(StyleSupportButton button)
		{
			if (!(button == null))
			{
				Background.ApplyTo(button.Background);
				Mask.ApplyTo(button.Mask);
				Border.ApplyTo(button.Border);
				Text.ApplyTo(button.Text);
				Image.ApplyTo(button.Image);
			}
		}

		public virtual void ApplyTo(Button button)
		{
			if (!(button == null) && !(button.transform.Find("Mask") == null))
			{
				Background.ApplyTo(button.transform.Find("Mask/Texture"));
				Mask.ApplyTo(button.transform.Find("Mask"));
				Border.ApplyTo(button.transform.Find("Border"));
				Text.ApplyTo(button.transform.Find("Text"));
				Image.ApplyTo(button.transform.Find("Image"));
			}
		}
	}
}
