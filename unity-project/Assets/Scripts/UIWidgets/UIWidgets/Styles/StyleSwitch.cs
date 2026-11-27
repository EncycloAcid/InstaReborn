using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleSwitch : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Border;

		[SerializeField]
		public StyleImage BackgroundDefault;

		[SerializeField]
		public Color BackgroundOnColor;

		[SerializeField]
		public Color BackgroundOffColor;

		[SerializeField]
		public StyleImage MarkDefault;

		[SerializeField]
		public Color MarkOnColor;

		[SerializeField]
		public Color MarkOffColor;
	}
}
