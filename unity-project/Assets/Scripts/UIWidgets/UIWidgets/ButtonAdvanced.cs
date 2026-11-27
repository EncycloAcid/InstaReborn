using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ButtonAdvanced : Button, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
	{
		[SerializeField]
		public PointerUnityEvent onPointerDown = new PointerUnityEvent();

		[SerializeField]
		public PointerUnityEvent onPointerUp = new PointerUnityEvent();

		[SerializeField]
		public PointerUnityEvent onPointerEnter = new PointerUnityEvent();

		[SerializeField]
		public PointerUnityEvent onPointerExit = new PointerUnityEvent();

		public override void OnPointerDown(PointerEventData eventData)
		{
			onPointerDown.Invoke(eventData);
			base.OnPointerDown(eventData);
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			onPointerUp.Invoke(eventData);
			base.OnPointerUp(eventData);
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			onPointerEnter.Invoke(eventData);
			base.OnPointerEnter(eventData);
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			onPointerExit.Invoke(eventData);
			base.OnPointerExit(eventData);
		}
	}
}
