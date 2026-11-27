using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class PickerString : Picker<string, PickerString>
	{
		[SerializeField]
		public ListView ListView;

		public override void BeforeOpen(string defaultValue)
		{
			ListView.SelectedIndex = ListView.DataSource.IndexOf(defaultValue);
			ListView.OnSelectString.AddListener(ListViewCallback);
		}

		private void ListViewCallback(int index, string value)
		{
			Selected(value);
		}

		public override void BeforeClose()
		{
			ListView.OnSelectString.RemoveListener(ListViewCallback);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			ListView.SetStyle(style);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			return true;
		}
	}
}
