using System.IO;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	public class FileDialog : Picker<string, FileDialog>
	{
		[SerializeField]
		public FileListView FileListView;

		[SerializeField]
		public PickerBool ConfirmDialog;

		[SerializeField]
		public InputField FilenameInput;

		protected IInputFieldProxy FilenameInputProxy;

		[SerializeField]
		public Button OkButton;

		[SerializeField]
		public bool FileShouldExists;

		[SerializeField]
		[FormerlySerializedAs("RequestConfirmationIsFileExists")]
		public bool RequestConfirmationIfFileExists = true;

		protected virtual void InitFilenameInputProxy()
		{
			if (FilenameInputProxy == null)
			{
				FilenameInputProxy = new InputFieldProxy(FilenameInput);
			}
		}

		public override void BeforeOpen(string defaultValue)
		{
			InitFilenameInputProxy();
			FileListView.OnSelectObject.AddListener(FileSelected);
			FilenameInputProxy.onValueChanged.AddListener(FilenameChanged);
			OkButton.onClick.AddListener(OkClick);
			if (!string.IsNullOrEmpty(defaultValue))
			{
				FileListView.CurrentDirectory = Path.GetDirectoryName(defaultValue);
				FileListView.Select(FileListView.DataSource.FindIndex((FileSystemEntry x) => x.FullName == defaultValue));
			}
			FilenameChanged(FilenameInputProxy.text);
		}

		protected virtual void FileSelected(int index)
		{
			FilenameInputProxy.text = ((!FileListView.SelectedItem.IsFile) ? string.Empty : Path.GetFileName(FileListView.SelectedItem.FullName));
		}

		protected virtual void FilenameChanged(string filename)
		{
			OkButton.interactable = IsValidFile(filename);
		}

		protected virtual bool IsValidFile(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				return false;
			}
			string path = Path.Combine(FileListView.CurrentDirectory, filename);
			if (FileShouldExists && !File.Exists(path))
			{
				return false;
			}
			return true;
		}

		public void OkClick()
		{
			string fullname = Path.Combine(FileListView.CurrentDirectory, FilenameInputProxy.text);
			if (RequestConfirmationIfFileExists && File.Exists(fullname))
			{
				PickerBool pickerBool = ConfirmDialog.Clone();
				pickerBool.Show(false, (bool result) =>
				{
					if (result)
					{
						Selected(fullname);
					}
				}, DoNothing);
			}
			else
			{
				Selected(fullname);
			}
		}

		protected void DoNothing()
		{
		}

		public override void BeforeClose()
		{
			FileListView.OnSelectObject.RemoveListener(FileSelected);
			FilenameInputProxy.onValueChanged.RemoveListener(FilenameChanged);
			OkButton.onClick.RemoveListener(OkClick);
		}

		public override bool SetStyle(Style style)
		{
			base.SetStyle(style);
			FileListView.SetStyle(style);
			style.InputField.ApplyTo(FilenameInput);
			style.Dialog.Button.ApplyTo(OkButton.gameObject);
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Cancel"));
			ConfirmDialog.SetStyle(style);
			return true;
		}
	}
}
