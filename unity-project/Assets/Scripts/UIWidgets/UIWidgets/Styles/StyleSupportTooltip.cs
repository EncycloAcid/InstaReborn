using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportTooltip : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public GameObject Text;

		public virtual bool SetStyle(Style style)
		{
			style.Tooltip.Background.ApplyTo(Background);
			style.Tooltip.Text.ApplyTo(Text);
			return true;
		}
	}
}
