using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleProgressbarIndeterminate : IStyleDefaultValues
	{
		[SerializeField]
		public StyleRawImage Texture;

		[SerializeField]
		public StyleImage Mask;

		[SerializeField]
		public StyleImage Border;
	}
}
