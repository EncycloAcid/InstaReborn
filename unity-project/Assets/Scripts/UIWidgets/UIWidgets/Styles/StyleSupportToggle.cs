using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[RequireComponent(typeof(Toggle))]
	public class StyleSupportToggle : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		[SerializeField]
		public Image Checkmark;

		[SerializeField]
		public GameObject Label;

		public virtual bool SetStyle(Style style)
		{
			Toggle component = GetComponent<Toggle>();
			if (component == null)
			{
				return false;
			}
			SetStyle(style.Toggle);
			return true;
		}

		public virtual void SetStyle(StyleToggle style)
		{
			style.Background.ApplyTo(Background);
			style.Checkmark.ApplyTo(Checkmark);
			style.Label.ApplyTo(Label);
		}
	}
}
