using System.IO;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class FileListViewPathComponent : FileListViewPathComponentBase
	{
		[SerializeField]
		protected Text Name;

		public override void SetPath(string path)
		{
			base.FullName = path;
			string fileName = Path.GetFileName(path);
			Name.text = (string.IsNullOrEmpty(fileName) ? path : fileName);
		}

		public override void SetStyle(StyleImage styleBackground, StyleText styleText, Style style)
		{
			base.SetStyle(styleBackground, styleText, style);
			styleText.ApplyTo(Name);
		}
	}
}
