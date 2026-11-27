using UnityEngine;

namespace UIWidgets
{
	public abstract class DialogInfoBase : MonoBehaviour
	{
		public abstract void SetInfo(string title, string message, Sprite icon);
	}
}
