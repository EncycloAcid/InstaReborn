using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleFastScrollbar : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Handle;
	}
}
