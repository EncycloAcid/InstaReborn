using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportButtonClose : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public GameObject Text;

		public virtual bool SetStyle(Style style)
		{
			style.ButtonClose.Background.ApplyTo(Background);
			style.ButtonClose.Text.ApplyTo(Text);
			return true;
		}
	}
}
