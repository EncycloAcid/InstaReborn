using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ProgressbarDeterminate : ProgressbarDeterminateBase
	{
		[SerializeField]
		public Text EmptyBarText;

		[SerializeField]
		public Text FullBarText;

		protected override void UpdateText()
		{
			string text = base.TextFunc(this);
			if (FullBarText != null)
			{
				FullBarText.text = text;
			}
			if (EmptyBarText != null)
			{
				EmptyBarText.text = text;
			}
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			style.ProgressbarDeterminate.FullBarText.ApplyTo(FullBarText);
			style.ProgressbarDeterminate.EmptyBarText.ApplyTo(EmptyBarText);
			return true;
		}
	}
}
