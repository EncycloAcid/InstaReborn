using System;
using UnityEngine;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleSupportStop : MonoBehaviour, IStylable
	{
		public virtual bool SetStyle(Style style)
		{
			return true;
		}
	}
}
