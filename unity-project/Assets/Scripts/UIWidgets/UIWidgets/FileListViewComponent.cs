using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class FileListViewComponent : FileListViewComponentBase
	{
		[SerializeField]
		protected Text Name;

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[1] { Name };
			}
		}

		public override void SetData(FileSystemEntry item)
		{
			base.SetData(item);
			Name.text = item.DisplayName;
		}
	}
}
