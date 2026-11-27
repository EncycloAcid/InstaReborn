using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class StyleSupportCombobox : MonoBehaviour, IStylable
	{
		[SerializeField]
		public GameObject Combobox;

		public virtual bool SetStyle(Style style)
		{
			style.Combobox.Background.ApplyTo(GetComponent<Image>());
			if (Combobox != null && Combobox.GetHashCode() != base.gameObject.GetHashCode())
			{
				IStylable component = Compatibility.GetComponent<IStylable>(Combobox);
				if (component != null)
				{
					component.SetStyle(style);
				}
			}
			return true;
		}
	}
}
