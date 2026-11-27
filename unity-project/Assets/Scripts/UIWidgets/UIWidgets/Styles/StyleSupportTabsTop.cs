using UnityEngine;

namespace UIWidgets.Styles
{
	public class StyleSupportTabsTop : MonoBehaviour, IStylable
	{
		public virtual bool SetStyle(Style style)
		{
			IStylable<StyleTabs> component = Compatibility.GetComponent<IStylable<StyleTabs>>(base.gameObject);
			if (component != null)
			{
				component.SetStyle(style.TabsTop, style);
			}
			return true;
		}
	}
}
