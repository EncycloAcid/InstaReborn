using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TabButtonComponent : TabButtonComponentBase
	{
		[SerializeField]
		public Text Name;

		public override void SetButtonData(Tab tab)
		{
			Name.text = tab.Name;
		}
	}
}
