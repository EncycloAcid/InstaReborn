using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleFastButton : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Border;

		[SerializeField]
		public StyleImage Mask;
	}
}
