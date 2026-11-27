using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class PickerBool : Picker<bool, PickerBool>
	{
		[SerializeField]
		protected Text Message;

		public virtual void SetMessage(string message)
		{
			Message.text = message;
		}

		public override void BeforeOpen(bool defaultValue)
		{
		}

		public void Yes()
		{
			Selected(true);
		}

		public void No()
		{
			Selected(false);
		}

		public override void BeforeClose()
		{
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			style.Dialog.ContentText.ApplyTo(Message);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Yes"));
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/No"));
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			return true;
		}
	}
}
