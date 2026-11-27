using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportPopup : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image ContentBackground;

		[SerializeField]
		public Image Delimiter;

		[SerializeField]
		public StyleSupportButtonClose HeaderCloseButton;

		[SerializeField]
		public StyleSupportButton CloseButton;

		public virtual bool SetStyle(Style style)
		{
			style.Dialog.ContentBackground.ApplyTo(ContentBackground);
			style.Dialog.Delimiter.ApplyTo(Delimiter);
			style.Dialog.Button.ApplyTo(CloseButton);
			HeaderCloseButton.SetStyle(style);
			return true;
		}
	}
}
