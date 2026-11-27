using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleTable : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Border;

		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleText HeaderText;
	}
}
