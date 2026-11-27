using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleTooltip : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText Text;
	}
}
