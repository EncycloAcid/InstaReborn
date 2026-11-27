namespace UIWidgets.Styles
{
	public class StyleSupportButtonSmall : StyleSupportButton, IStylable
	{
		public virtual bool SetStyle(Style style)
		{
			style.ButtonSmall.ApplyTo(this);
			return true;
		}
	}
}
