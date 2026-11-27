using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleColorPickerRange : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage Handle;
	}
}
