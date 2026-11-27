using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleAutocomplete : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText InputField;

		[SerializeField]
		public StyleText Placeholder;
	}
}
