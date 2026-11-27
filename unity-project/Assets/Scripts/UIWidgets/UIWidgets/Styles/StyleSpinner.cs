using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleSpinner : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage InputBackground;

		[SerializeField]
		public StyleText InputText;

		[SerializeField]
		public StyleText InputPlaceholder;

		[SerializeField]
		public StyleImage ButtonPlus;

		[SerializeField]
		public StyleImage ButtonMinus;
	}
}
