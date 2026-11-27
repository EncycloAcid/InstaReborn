using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleTime : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage InputBackground;

		[SerializeField]
		public StyleText InputText;

		[SerializeField]
		public StyleImage ButtonIncrease;

		[SerializeField]
		public StyleImage ButtonDecrease;

		[SerializeField]
		public StyleImage AMPMBackground;

		[SerializeField]
		public StyleText AMPMText;
	}
}
