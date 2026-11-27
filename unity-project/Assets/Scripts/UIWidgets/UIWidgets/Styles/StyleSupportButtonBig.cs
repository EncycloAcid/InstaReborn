namespace UIWidgets.Styles
{
	public class StyleSupportButtonBig : StyleSupportButton, IStylable
	{
		public virtual bool SetStyle(Style style)
		{
			style.ButtonBig.ApplyTo(this);
			return true;
		}
	}
}
