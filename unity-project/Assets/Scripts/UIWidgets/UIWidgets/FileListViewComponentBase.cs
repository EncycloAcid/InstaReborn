using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public abstract class FileListViewComponentBase : ListViewItem, IViewData<FileSystemEntry>
	{
		[SerializeField]
		protected Image Icon;

		[SerializeField]
		protected Sprite DirectoryIcon;

		protected FileSystemEntry Item;

		public virtual void SetData(FileSystemEntry item)
		{
			Item = item;
			Icon.sprite = GetIcon(item);
			Icon.color = ((!(Icon.sprite == null)) ? Color.white : Color.clear);
		}

		public virtual Sprite GetIcon(FileSystemEntry item)
		{
			if (item.IsDirectory)
			{
				return DirectoryIcon;
			}
			return null;
		}

		public virtual void DoubleClick()
		{
			if (Item.IsDirectory)
			{
				(Owner as FileListView).CurrentDirectory = Item.FullName;
			}
		}
	}
}
