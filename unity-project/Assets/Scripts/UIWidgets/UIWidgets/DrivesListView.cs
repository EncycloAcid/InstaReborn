using System.IO;
using UnityEngine;

namespace UIWidgets
{
	public class DrivesListView : ListViewCustom<DrivesListViewComponentBase, FileSystemEntry>
	{
		[HideInInspector]
		public FileListView FileListView;

		[HideInInspector]
		protected int? DrivesModalKey;

		[HideInInspector]
		protected Transform DrivesParent;

		[HideInInspector]
		protected bool DrivesLoaded;

		public void Load()
		{
			DataSource.BeginUpdate();
			DataSource.Clear();
			try
			{
				FileListView.ExceptionsView.Execute(GetDrives);
			}
			finally
			{
				DrivesLoaded = true;
				DataSource.EndUpdate();
			}
		}

		public void Toggle()
		{
			int? drivesModalKey = DrivesModalKey;
			if (drivesModalKey.HasValue)
			{
				Close();
			}
			else
			{
				Open();
			}
		}

		public void Open()
		{
			if (!DrivesLoaded)
			{
				Load();
			}
			DrivesModalKey = ModalHelper.Open(this, null, new Color(0f, 0f, 0f, 0f), Close);
			DrivesParent = base.transform.parent;
			Transform parent = Utilites.FindTopmostCanvas(base.transform);
			base.transform.SetParent(parent);
			base.SelectedIndices.ForEach(base.Deselect);
			base.gameObject.SetActive(true);
		}

		public void Close()
		{
			int? drivesModalKey = DrivesModalKey;
			if (drivesModalKey.HasValue)
			{
				int? drivesModalKey2 = DrivesModalKey;
				ModalHelper.Close(drivesModalKey2.Value);
				DrivesModalKey = null;
			}
			if (DrivesParent != null)
			{
				base.transform.SetParent(DrivesParent);
			}
			base.gameObject.SetActive(false);
		}

		protected virtual void GetDrives()
		{
			string[] logicalDrives = Directory.GetLogicalDrives();
			logicalDrives.ForEach((string drive) =>
			{
				FileSystemEntry item = new FileSystemEntry(drive, drive, false);
				DataSource.Add(item);
			});
		}
	}
}
