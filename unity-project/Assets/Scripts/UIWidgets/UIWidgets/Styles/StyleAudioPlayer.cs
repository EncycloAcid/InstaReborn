using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleAudioPlayer : IStyleDefaultValues
	{
		[SerializeField]
		public StyleSlider Progress;

		[SerializeField]
		public StyleButton Play;

		[SerializeField]
		public StyleButton Pause;

		[SerializeField]
		public StyleButton Stop;

		[SerializeField]
		public StyleButton Toggle;
	}
}
