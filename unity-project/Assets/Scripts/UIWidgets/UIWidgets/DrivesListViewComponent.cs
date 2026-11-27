using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class DrivesListViewComponent : DrivesListViewComponentBase
	{
		[SerializeField]
		protected Text Name;

		public override void SetData(FileSystemEntry item)
		{
			base.Item = item;
			Name.text = base.Item.DisplayName;
		}

		public override void SetStyle(StyleImage styleBackground, StyleText styleText, Style style)
		{
			base.SetStyle(styleBackground, styleText, style);
			styleText.ApplyTo(Name);
		}
	}
}
