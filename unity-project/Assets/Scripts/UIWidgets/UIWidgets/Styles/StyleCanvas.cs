using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleCanvas : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		public virtual void ApplyTo(Canvas component)
		{
			if (!(component == null))
			{
				Background.ApplyTo(component);
			}
		}
	}
}
