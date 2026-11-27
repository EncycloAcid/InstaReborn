using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportDialog : MonoBehaviour, IStylable
	{
		[SerializeField]
		public GameObject Title;

		[SerializeField]
		public Image ContentBackground;

		[SerializeField]
		public Image Delimiter;

		[SerializeField]
		public List<StyleSupportButton> Buttons;

		[SerializeField]
		public StyleSupportButtonClose CloseButton;

		public virtual bool SetStyle(Style style)
		{
			style.Dialog.ContentBackground.ApplyTo(ContentBackground);
			style.Dialog.Delimiter.ApplyTo(Delimiter);
			if (Buttons != null)
			{
				Buttons.ForEach(style.Dialog.Button.ApplyTo);
			}
			CloseButton.SetStyle(style);
			return true;
		}
	}
}
