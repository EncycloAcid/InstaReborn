namespace UIWidgets
{
	public class FileSystemEntry
	{
		public string FullName { get; protected set; }

		public string DisplayName { get; protected set; }

		public bool IsDirectory { get; protected set; }

		public bool IsFile { get; protected set; }

		public FileSystemEntry(string fullName, string displayName, bool isFile)
		{
			FullName = fullName;
			DisplayName = displayName;
			IsDirectory = !isFile;
			IsFile = isFile;
		}
	}
}
