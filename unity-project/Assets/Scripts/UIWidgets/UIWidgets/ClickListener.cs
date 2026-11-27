using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class ClickListener : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
	{
		public PointerUnityEvent ClickEvent = new PointerUnityEvent();

		public PointerUnityEvent DownEvent = new PointerUnityEvent();

		public PointerUnityEvent UpEvent = new PointerUnityEvent();

		public void OnPointerClick(PointerEventData eventData)
		{
			ClickEvent.Invoke(eventData);
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			DownEvent.Invoke(eventData);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			UpEvent.Invoke(eventData);
		}
	}
}
