using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets.Styles
{
	public class StyleSupportColorPicker : MonoBehaviour, IStylable
	{
		[SerializeField]
		public StyleSupportButton PaletteToggle;

		[SerializeField]
		public StyleSupportButton InputToggle;

		public List<GameObject> InputChannelLabels;

		public virtual bool SetStyle(Style style)
		{
			style.ColorPicker.PaletteToggle.ApplyTo(PaletteToggle);
			style.ColorPicker.InputToggle.ApplyTo(InputToggle);
			InputChannelLabels.ForEach((GameObject x) =>
			{
				style.ColorPicker.InputChannelLabel.ApplyTo(x);
			});
			return true;
		}
	}
}
