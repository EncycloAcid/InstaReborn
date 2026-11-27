using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleCenteredSlider : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage UsableRange;

		[SerializeField]
		public StyleImage Fill;

		[SerializeField]
		public StyleImage Handle;
	}
}
