using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportPicker : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public GameObject TitleText;

		[SerializeField]
		public Image ContentBackground;

		[SerializeField]
		public GameObject ContentText;

		[SerializeField]
		public Image Delimiter;

		[SerializeField]
		public List<StyleSupportButton> Buttons = new List<StyleSupportButton>();

		[SerializeField]
		public List<GameObject> Stylables = new List<GameObject>();

		[SerializeField]
		public StyleSupportButtonClose HeaderCloseButton;

		public virtual bool SetStyle(Style style)
		{
			style.Dialog.Background.ApplyTo(GetComponent<Image>());
			style.Dialog.Title.ApplyTo(TitleText);
			style.Dialog.ContentBackground.ApplyTo(ContentBackground);
			style.Dialog.ContentText.ApplyTo(ContentText);
			style.Dialog.Delimiter.ApplyTo(Delimiter);
			Buttons.ForEach(style.Dialog.Button.ApplyTo);
			Stylables.ForEach((GameObject x) =>
			{
				style.ApplyTo(x);
			});
			HeaderCloseButton.SetStyle(style);
			return true;
		}
	}
}
