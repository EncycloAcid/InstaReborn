using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class DialogInfo : DialogInfoBase
	{
		[SerializeField]
		public Text Title;

		[SerializeField]
		public Text Message;

		[SerializeField]
		public Image Icon;

		public override void SetInfo(string title, string message, Sprite icon)
		{
			if (Title != null)
			{
				Title.text = title;
			}
			if (Message != null)
			{
				Message.text = message;
			}
			if (Icon != null)
			{
				Icon.sprite = icon;
			}
		}
	}
}
