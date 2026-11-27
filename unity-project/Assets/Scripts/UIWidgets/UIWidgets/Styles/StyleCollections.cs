using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleCollections : IStyleDefaultValues
	{
		[SerializeField]
		public Color DefaultColor = new Color32(byte.MaxValue, 215, 115, byte.MaxValue);

		[SerializeField]
		public Color DefaultBackgroundColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		[SerializeField]
		public Color HighlightedColor = new Color32(0, 0, 0, byte.MaxValue);

		[SerializeField]
		public Color HighlightedBackgroundColor = new Color32(181, 122, 36, byte.MaxValue);

		[SerializeField]
		public Color SelectedColor = new Color32(0, 0, 0, byte.MaxValue);

		[SerializeField]
		public Color SelectedBackgroundColor = new Color32(196, 156, 39, byte.MaxValue);

		[SerializeField]
		public Color DisabledColor = new Color32(200, 200, 200, byte.MaxValue);

		[SerializeField]
		public float FadeDuration = 0.3f;

		[SerializeField]
		public StyleImage MainBackground;

		[SerializeField]
		public StyleImage Viewport;

		[SerializeField]
		public StyleImage DefaultItemBackground;

		[SerializeField]
		public StyleText DefaultItemText;
	}
}
