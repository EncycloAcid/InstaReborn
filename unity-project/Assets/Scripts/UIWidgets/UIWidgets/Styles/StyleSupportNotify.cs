using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportNotify : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		public virtual bool SetStyle(Style style)
		{
			style.Notify.Background.ApplyTo(Background);
			return true;
		}
	}
}
