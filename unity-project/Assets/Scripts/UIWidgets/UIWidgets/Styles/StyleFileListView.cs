using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleFileListView : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage ButtonToggle;

		[SerializeField]
		public StyleImage ButtonUp;

		[SerializeField]
		public StyleImage PathItemBackground;

		[SerializeField]
		public StyleText PathItemText;
	}
}
