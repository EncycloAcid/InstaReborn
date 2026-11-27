using UnityEngine;

namespace UIWidgets
{
	public class TabIconActiveButton : TabIconButton
	{
		public override void SetData(TabIcons tab)
		{
			Name.text = tab.Name;
			if (Icon != null)
			{
				Icon.sprite = tab.IconActive;
				if (SetNativeSize)
				{
					Icon.SetNativeSize();
				}
				Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
			}
		}
	}
}
