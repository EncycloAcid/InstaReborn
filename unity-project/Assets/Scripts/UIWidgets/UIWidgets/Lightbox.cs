using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(Image))]
	public class Lightbox : MonoBehaviour
	{
		protected int? ModalKey;

		public virtual void Show(Sprite image, Sprite modalSprite = null, Color? modalColor = null, Canvas canvas = null)
		{
			GetComponent<Image>().sprite = image;
			Transform transform = ((!(canvas != null)) ? Utilites.FindTopmostCanvas(base.gameObject.transform) : canvas.transform);
			if (transform != null)
			{
				base.transform.SetParent(transform, false);
			}
			if (!modalColor.HasValue)
			{
				modalColor = new Color(0f, 0f, 0f, 0.8f);
			}
			ModalKey = ModalHelper.Open(this, modalSprite, modalColor, Close);
			base.transform.SetAsLastSibling();
			base.gameObject.SetActive(true);
		}

		public virtual void Close()
		{
			base.gameObject.SetActive(false);
			int? modalKey = ModalKey;
			if (modalKey.HasValue)
			{
				int? modalKey2 = ModalKey;
				ModalHelper.Close(modalKey2.Value);
			}
		}
	}
}
