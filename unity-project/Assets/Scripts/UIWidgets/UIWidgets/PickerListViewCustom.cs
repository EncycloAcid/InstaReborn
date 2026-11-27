using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class PickerListViewCustom<TListView, TListViewComponent, TValue, TPicker> : Picker<TValue, TPicker> where TListView : ListViewCustom<TListViewComponent, TValue> where TListViewComponent : ListViewItem where TPicker : Picker<TValue, TPicker>
	{
		[SerializeField]
		public TListView ListView;

		public override void BeforeOpen(TValue defaultValue)
		{
			ListView.SelectedIndex = ListView.DataSource.IndexOf(defaultValue);
			ListView.OnSelectObject.AddListener(ListViewCallback);
		}

		private void ListViewCallback(int index)
		{
			Selected(ListView.DataSource[index]);
		}

		public override void BeforeClose()
		{
			ListView.OnSelectObject.RemoveListener(ListViewCallback);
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
