using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerHexBlock : ColorPickerHexBlockBase
	{
		[SerializeField]
		protected InputField InputHex;

		protected override void InitInput()
		{
			if (InputHex != null)
			{
				InputProxyHex = new InputFieldProxy(InputHex);
			}
		}

		public override void SetStyle(StyleColorPicker styleColorPicker, Style style)
		{
			if (InputHex != null)
			{
				styleColorPicker.HexInputBackground.ApplyTo(InputHex);
				styleColorPicker.HexInputText.ApplyTo(InputHex.textComponent);
				if (InputHex.placeholder != null)
				{
					styleColorPicker.HexInputPlaceholder.ApplyTo(InputHex.placeholder.gameObject);
				}
			}
		}
	}
}
