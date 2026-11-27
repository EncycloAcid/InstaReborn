using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportHeaderCell : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public GameObject Text;

		public virtual bool SetStyle(Style style)
		{
			style.Table.Background.ApplyTo(Background);
			style.Table.HeaderText.ApplyTo(Text);
			return true;
		}
	}
}
