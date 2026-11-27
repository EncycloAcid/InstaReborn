using UnityEngine;

namespace UIWidgets.Styles
{
	[RequireComponent(typeof(IStylable<StyleTabs>))]
	public class StyleSupportTabsLeft : MonoBehaviour, IStylable
	{
		public virtual bool SetStyle(Style style)
		{
			IStylable<StyleTabs> component = Compatibility.GetComponent<IStylable<StyleTabs>>(base.gameObject);
			if (component != null)
			{
				component.SetStyle(style.TabsLeft, style);
			}
			return true;
		}
	}
}
