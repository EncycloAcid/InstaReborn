using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleButtonClose : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText Text;
	}
}
