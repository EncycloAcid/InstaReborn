using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ScrollRectPageWithNumber : ScrollRectPage
	{
		[SerializeField]
		public Text Number;

		public override void SetPage(int page)
		{
			base.SetPage(page);
			if (Number != null)
			{
				Number.text = (page + 1).ToString();
			}
		}

		public override void SetStyle(StyleText styleText, Style style)
		{
			styleText.ApplyTo(Number);
		}
	}
}
