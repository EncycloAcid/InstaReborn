using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TabIconButton : TabIconButtonBase
	{
		[SerializeField]
		public Text Name;

		[SerializeField]
		public Image Icon;

		[SerializeField]
		public bool SetNativeSize;

		public override void SetData(TabIcons tab)
		{
			Name.text = tab.Name;
		}
	}
}
