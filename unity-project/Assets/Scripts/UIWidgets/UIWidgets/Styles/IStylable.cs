namespace UIWidgets.Styles
{
	public interface IStylable
	{
		bool SetStyle(Style style);
	}
	public interface IStylable<T>
	{
		bool SetStyle(T styleTyped, Style style);
	}
}
