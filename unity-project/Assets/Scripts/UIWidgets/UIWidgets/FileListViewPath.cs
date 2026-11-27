using System.Collections.Generic;
using System.IO;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class FileListViewPath : MonoBehaviour, IStylable
	{
		[HideInInspector]
		public FileListView FileView;

		protected string path;

		[SerializeField]
		public FileListViewPathComponentBase Template;

		[HideInInspector]
		protected List<FileListViewPathComponentBase> Components = new List<FileListViewPathComponentBase>();

		protected List<string> CurrentDirectories = new List<string>();

		public string Path
		{
			get
			{
				return path;
			}
			set
			{
				SetPath(value);
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			Template.gameObject.SetActive(false);
		}

		protected virtual void SetPath(string newPath)
		{
			path = newPath;
			CurrentDirectories.Clear();
			do
			{
				CurrentDirectories.Add(newPath);
				newPath = System.IO.Path.GetDirectoryName(newPath);
			}
			while (!string.IsNullOrEmpty(newPath));
			CurrentDirectories.Reverse();
			for (int num = Components.Count - 1; num >= CurrentDirectories.Count; num--)
			{
				FileListViewPathComponentBase fileListViewPathComponentBase = Components[num];
				Components.RemoveAt(num);
				fileListViewPathComponentBase.Owner = null;
				fileListViewPathComponentBase.Free();
			}
			for (int i = Components.Count; i < CurrentDirectories.Count; i++)
			{
				Components.Add(Template.Instance());
			}
			CurrentDirectories.ForEach((string x, int index) =>
			{
				Components[index].Owner = this;
				Components[index].SetPath(x);
			});
		}

		public virtual void Open(string directory)
		{
			int num = CurrentDirectories.IndexOf(directory);
			string select_directory = ((num != CurrentDirectories.Count - 1) ? CurrentDirectories[num + 1] : string.Empty);
			FileView.CurrentDirectory = directory;
			if (!string.IsNullOrEmpty(select_directory))
			{
				FileView.Select(FileView.DataSource.FindIndex((FileSystemEntry x) => x.FullName == select_directory));
			}
		}

		protected virtual void OnDestroy()
		{
			Components.ForEach((FileListViewPathComponentBase x) =>
			{
				x.Owner = null;
				x.Free();
			});
			Components.Clear();
		}

		public virtual bool SetStyle(Style style)
		{
			if (Template != null)
			{
				Template.SetStyle(style.FileListView.PathItemBackground, style.FileListView.PathItemText, style);
				Template.ForEachCache((FileListViewPathComponentBase x) =>
				{
					x.SetStyle(style.FileListView.PathItemBackground, style.FileListView.PathItemText, style);
				});
			}
			Components.ForEach((FileListViewPathComponentBase x) =>
			{
				x.SetStyle(style.FileListView.PathItemBackground, style.FileListView.PathItemText, style);
			});
			return true;
		}
	}
}
