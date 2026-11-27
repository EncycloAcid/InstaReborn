using UnityEngine;

namespace UIWidgets.Styles
{
	public class StyleSupportTable : MonoBehaviour, IStylable
	{
		[SerializeField]
		public ResizableHeader Header;

		public virtual bool SetStyle(Style style)
		{
			Header.SetStyle(style);
			return true;
		}
	}
}
