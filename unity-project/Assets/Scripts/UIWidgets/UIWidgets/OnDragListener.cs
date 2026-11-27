using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class OnDragListener : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IInitializePotentialDragHandler, IEventSystemHandler
	{
		[SerializeField]
		public PointerUnityEvent OnDragEvent = new PointerUnityEvent();

		[SerializeField]
		public PointerUnityEvent OnDragStartEvent = new PointerUnityEvent();

		[SerializeField]
		public PointerUnityEvent OnDragEndEvent = new PointerUnityEvent();

		[SerializeField]
		public PointerUnityEvent OnInitializePotentialDragEvent = new PointerUnityEvent();

		public virtual void OnDrag(PointerEventData eventData)
		{
			OnDragEvent.Invoke(eventData);
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			OnDragStartEvent.Invoke(eventData);
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			OnDragEndEvent.Invoke(eventData);
		}

		public void OnInitializePotentialDrag(PointerEventData eventData)
		{
			OnInitializePotentialDragEvent.Invoke(eventData);
		}
	}
}
