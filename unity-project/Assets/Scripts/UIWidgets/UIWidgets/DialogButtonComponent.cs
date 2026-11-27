using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class DialogButtonComponent : DialogButtonComponentBase
	{
		[SerializeField]
		public Text Name;

		public override void SetButtonName(string name)
		{
			Name.text = name;
		}
	}
}
