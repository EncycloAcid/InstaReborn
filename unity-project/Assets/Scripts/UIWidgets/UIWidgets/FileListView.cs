using System;
using System.IO;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class FileListView : TileViewCustomSize<FileListViewComponentBase, FileSystemEntry>
	{
		[SerializeField]
		protected string currentDirectory;

		[SerializeField]
		protected string directoryPatterns = string.Empty;

		[SerializeField]
		protected string filePatterns = string.Empty;

		[SerializeField]
		protected Button ButtonUp;

		[SerializeField]
		protected Button ButtonToggleDrivers;

		[SerializeField]
		protected FileListViewPath PathView;

		[SerializeField]
		protected DrivesListView DrivesListView;

		[SerializeField]
		public IOExceptionsView ExceptionsView;

		public Func<FileSystemEntry, bool> CanDisplayEntry = DisplayAll;

		protected Comparison<FileSystemEntry> ComparisonDefault = (FileSystemEntry x, FileSystemEntry y) => (x.IsFile == y.IsFile) ? x.DisplayName.CompareTo(y.DisplayName) : x.IsFile.CompareTo(y.IsFile);

		private bool isInited;

		public string CurrentDirectory
		{
			get
			{
				return currentDirectory;
			}
			set
			{
				SetCurrentDirectory(value);
			}
		}

		public string DirectoryPatterns
		{
			get
			{
				return directoryPatterns;
			}
			set
			{
				directoryPatterns = value;
			}
		}

		public string FilePatterns
		{
			get
			{
				return filePatterns;
			}
			set
			{
				filePatterns = value;
			}
		}

		public override void Init()
		{
			if (!isInited)
			{
				isInited = true;
				base.Init();
				DataSource.Comparison = ComparisonDefault;
				SetCurrentDirectory(currentDirectory);
				if (ButtonUp != null)
				{
					ButtonUp.onClick.AddListener(Up);
				}
				if (ButtonToggleDrivers != null)
				{
					ButtonToggleDrivers.onClick.AddListener(DrivesListView.Toggle);
				}
				if (DrivesListView != null)
				{
					DrivesListView.OnSelectObject.AddListener(ChangeDrive);
					DrivesListView.FileListView = this;
					DrivesListView.gameObject.SetActive(false);
				}
			}
		}

		protected override void OnDestroy()
		{
			if (ButtonUp != null)
			{
				ButtonUp.onClick.RemoveListener(Up);
			}
			if (DrivesListView != null)
			{
				DrivesListView.OnSelectObject.RemoveListener(ChangeDrive);
			}
			base.OnDestroy();
		}

		protected virtual void ChangeDrive(int index)
		{
			CurrentDirectory = DrivesListView.DataSource[index].FullName;
			DrivesListView.Close();
		}

		public virtual void Up()
		{
			string current = CurrentDirectory;
			string directoryName = Path.GetDirectoryName(current);
			if (!string.IsNullOrEmpty(directoryName))
			{
				CurrentDirectory = directoryName;
				Select(DataSource.FindIndex((FileSystemEntry x) => x.FullName == current));
			}
		}

		protected virtual void SetCurrentDirectory(string directory)
		{
			currentDirectory = Path.GetFullPath((!string.IsNullOrEmpty(directory)) ? directory : Application.persistentDataPath);
			if (ButtonUp != null)
			{
				ButtonUp.gameObject.SetActive(!string.IsNullOrEmpty(Path.GetDirectoryName(CurrentDirectory)));
			}
			if (PathView != null)
			{
				PathView.FileView = this;
				PathView.Path = currentDirectory;
			}
			DataSource.BeginUpdate();
			DataSource.Clear();
			try
			{
				ExceptionsView.Execute(GetFiles);
			}
			finally
			{
				DataSource.EndUpdate();
			}
		}

		protected virtual void GetFiles()
		{
			if (!string.IsNullOrEmpty(directoryPatterns))
			{
				directoryPatterns.Split(';').ForEach((string pattern) =>
				{
					string[] directories2 = Directory.GetDirectories(currentDirectory, pattern);
					directories2.ForEach(AddDirectory);
				});
			}
			else
			{
				string[] directories = Directory.GetDirectories(currentDirectory);
				directories.ForEach(AddDirectory);
			}
			if (!string.IsNullOrEmpty(filePatterns))
			{
				filePatterns.Split(';').ForEach((string pattern) =>
				{
					string[] files2 = Directory.GetFiles(currentDirectory, pattern);
					files2.ForEach(AddFiles);
				});
			}
			else
			{
				string[] files = Directory.GetFiles(currentDirectory);
				files.ForEach(AddFiles);
			}
		}

		protected virtual void AddDirectory(string directory)
		{
			FileSystemEntry fileSystemEntry = new FileSystemEntry(directory, Path.GetFileName(directory), false);
			if (CanDisplayEntry(fileSystemEntry))
			{
				DataSource.Add(fileSystemEntry);
			}
		}

		protected virtual void AddFiles(string file)
		{
			FileSystemEntry fileSystemEntry = new FileSystemEntry(file, Path.GetFileName(file), true);
			if (CanDisplayEntry(fileSystemEntry))
			{
				DataSource.Add(fileSystemEntry);
			}
		}

		public static bool DisplayAll(FileSystemEntry item)
		{
			return true;
		}

		public static bool DisplayOnlyDirectories(FileSystemEntry item)
		{
			return item.IsDirectory;
		}

		public static bool DisplayOnlyFiles(FileSystemEntry item)
		{
			return item.IsFile;
		}

		public override bool SetStyle(Style style)
		{
			if (ExceptionsView != null)
			{
				ExceptionsView.SetStyle(style);
			}
			if (ButtonUp != null)
			{
				style.FileListView.ButtonUp.ApplyTo(ButtonUp.GetComponent<Image>());
			}
			if (ButtonToggleDrivers != null)
			{
				style.FileListView.ButtonToggle.ApplyTo(ButtonToggleDrivers.GetComponent<Image>());
			}
			if (DrivesListView != null)
			{
				DrivesListView.SetStyle(style);
			}
			if (PathView != null)
			{
				PathView.SetStyle(style);
			}
			return base.SetStyle(style);
		}
	}
}
