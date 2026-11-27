using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleTabs : IStyleDefaultValues
	{
		[SerializeField]
		public StyleButton DefaultButton;

		[SerializeField]
		public StyleButton ActiveButton;

		[SerializeField]
		public StyleImage ContentBackground;
	}
}
