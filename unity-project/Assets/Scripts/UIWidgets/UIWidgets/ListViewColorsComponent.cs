using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewColorsComponent : ListViewItem, IViewData<Color>
	{
		[SerializeField]
		public Image Color;

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[0];
			}
		}

		public override Graphic[] GraphicsBackground
		{
			get
			{
				return new Graphic[0];
			}
		}

		public void SetData(Color item)
		{
			Color.color = item;
		}
	}
}
