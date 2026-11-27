using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewIntComponent : ListViewIntComponentBase, IViewData<int>
	{
		[SerializeField]
		public Text Number;

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[1] { Number };
			}
		}

		public override void SetData(int item)
		{
			Number.text = item.ToString();
		}
	}
}
