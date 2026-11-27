using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleFastProgressbarIndeterminate : IStyleDefaultValues
	{
		[SerializeField]
		public StyleRawImage Background;

		[SerializeField]
		public StyleImage Border;

		[SerializeField]
		public StyleImage Mask;
	}
}
