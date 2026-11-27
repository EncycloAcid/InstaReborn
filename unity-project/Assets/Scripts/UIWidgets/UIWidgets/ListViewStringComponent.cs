using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewStringComponent : ListViewItem, IViewData<string>
	{
		public Text Text;

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[1] { Text };
			}
		}

		public virtual void SetData(string item)
		{
			Text.text = item.Replace("\\n", "\n");
		}
	}
}
