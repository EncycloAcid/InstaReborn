using System;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleDialog : IStyleDefaultValues
	{
		public StyleImage Background;

		public StyleText Title;

		public StyleImage ContentBackground;

		public StyleText ContentText;

		public StyleImage Delimiter;

		public StyleButton Button;
	}
}
