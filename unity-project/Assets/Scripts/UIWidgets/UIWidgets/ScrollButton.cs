using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UIWidgets
{
	public class ScrollButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IEventSystemHandler
	{
		public UnityEvent OnClick = new UnityEvent();

		public UnityEvent OnDown = new UnityEvent();

		public UnityEvent OnUp = new UnityEvent();

		public void OnPointerClick(PointerEventData eventData)
		{
			OnClick.Invoke();
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
			OnDown.Invoke();
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
			OnUp.Invoke();
		}
	}
}
