namespace UIWidgets
{
	public abstract class DrivesListViewComponentBase : ListViewItem, IViewData<FileSystemEntry>
	{
		public FileSystemEntry Item { get; protected set; }

		public abstract void SetData(FileSystemEntry item);
	}
}
