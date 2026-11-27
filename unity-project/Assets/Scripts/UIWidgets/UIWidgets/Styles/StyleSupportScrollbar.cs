using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[RequireComponent(typeof(Scrollbar))]
	public class StyleSupportScrollbar : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image MainBackground;

		[SerializeField]
		public Image Background;

		[SerializeField]
		public Image Handle;

		public virtual bool SetStyle(Style style)
		{
			Scrollbar component = GetComponent<Scrollbar>();
			if (component == null)
			{
				return false;
			}
			StyleScrollbar style2 = ((component.direction != Scrollbar.Direction.LeftToRight && component.direction != Scrollbar.Direction.RightToLeft) ? style.VerticalScrollbar : style.HorizontalScrollbar);
			SetStyle(style2);
			return true;
		}

		public virtual void SetStyle(StyleScrollbar style)
		{
			style.MainBackground.ApplyTo(MainBackground);
			style.Background.ApplyTo(Background);
			style.Handle.ApplyTo(Handle);
		}
	}
}
