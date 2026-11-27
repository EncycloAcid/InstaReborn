using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleSupportAny : MonoBehaviour, IStylable
	{
		[SerializeField]
		public GameObject Object;

		public virtual bool SetStyle(Style style)
		{
			style.ApplyTo(Object);
			return true;
		}
	}
}
