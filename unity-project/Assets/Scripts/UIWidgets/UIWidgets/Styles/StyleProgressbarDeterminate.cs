using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleProgressbarDeterminate : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage FullbarImage;

		[SerializeField]
		public StyleImage FullbarMask;

		[SerializeField]
		public StyleImage FullbarBorder;

		[SerializeField]
		public StyleImage EmptyBar;

		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText EmptyBarText;

		[SerializeField]
		public StyleText FullBarText;
	}
}
