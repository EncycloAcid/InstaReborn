using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public abstract class NotifyInfoBase : MonoBehaviour, IStylable
	{
		public abstract void SetInfo(string message);

		public abstract bool SetStyle(Style style);
	}
}
