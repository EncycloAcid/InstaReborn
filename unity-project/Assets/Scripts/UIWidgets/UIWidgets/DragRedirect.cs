using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class DragRedirect : UIBehaviour, IBeginDragHandler, IInitializePotentialDragHandler, IDragHandler, IEndDragHandler, IScrollHandler, IEventSystemHandler
	{
		[SerializeField]
		public GameObject RedirectTo;

		protected T[] GetHandlers<T>() where T : class
		{
			return RedirectTo.GetComponents<T>();
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			IBeginDragHandler[] handlers = GetHandlers<IBeginDragHandler>();
			foreach (IBeginDragHandler beginDragHandler in handlers)
			{
				beginDragHandler.OnBeginDrag(eventData);
			}
		}

		public void OnInitializePotentialDrag(PointerEventData eventData)
		{
			IInitializePotentialDragHandler[] handlers = GetHandlers<IInitializePotentialDragHandler>();
			foreach (IInitializePotentialDragHandler initializePotentialDragHandler in handlers)
			{
				initializePotentialDragHandler.OnInitializePotentialDrag(eventData);
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			IDragHandler[] handlers = GetHandlers<IDragHandler>();
			foreach (IDragHandler dragHandler in handlers)
			{
				dragHandler.OnDrag(eventData);
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			IEndDragHandler[] handlers = GetHandlers<IEndDragHandler>();
			foreach (IEndDragHandler endDragHandler in handlers)
			{
				endDragHandler.OnEndDrag(eventData);
			}
		}

		public void OnScroll(PointerEventData eventData)
		{
			IScrollHandler[] handlers = GetHandlers<IScrollHandler>();
			foreach (IScrollHandler scrollHandler in handlers)
			{
				scrollHandler.OnScroll(eventData);
			}
		}
	}
}
