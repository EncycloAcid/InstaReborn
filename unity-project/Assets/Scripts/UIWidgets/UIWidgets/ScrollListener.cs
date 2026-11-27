using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class ScrollListener : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		public PointerUnityEvent ScrollEvent = new PointerUnityEvent();

		public void OnScroll(PointerEventData eventData)
		{
			ScrollEvent.Invoke(eventData);
		}
	}
}
