using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StylePaginator : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage DefaultBackground;

		[SerializeField]
		public StyleText DefaultText;

		[SerializeField]
		public StyleImage ActiveBackground;

		[SerializeField]
		public StyleText ActiveText;
	}
}
