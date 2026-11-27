using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[RequireComponent(typeof(Button))]
	public class StyleSupportUnityButton : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public GameObject Text;

		public virtual bool SetStyle(Style style)
		{
			style.Button.Background.ApplyTo(Background);
			style.Button.Text.ApplyTo(Text);
			return true;
		}

		public virtual void SetStyle(StyleUnityButton style)
		{
			style.Background.ApplyTo(Background);
			style.Text.ApplyTo(Text);
		}
	}
}
