using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleColorPicker : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleButton PaletteToggle;

		[SerializeField]
		public StyleImage PaletteBorder;

		[SerializeField]
		public StyleImage PaletteCursor;

		[SerializeField]
		public StyleImage SliderVerticalHandle;

		[SerializeField]
		public StyleImage SliderHorizontalHandle;

		[SerializeField]
		public StyleButton InputToggle;

		[SerializeField]
		public StyleText InputChannelLabel;

		[SerializeField]
		public StyleSpinner InputSpinner;

		[SerializeField]
		public StyleImage HexInputBackground;

		[SerializeField]
		public StyleText HexInputText;

		[SerializeField]
		public StyleText HexInputPlaceholder;
	}
}
