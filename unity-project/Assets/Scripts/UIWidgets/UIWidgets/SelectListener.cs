using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class SelectListener : MonoBehaviour, ISelectHandler, IDeselectHandler, IEventSystemHandler
	{
		public SelectEvent onSelect = new SelectEvent();

		public SelectEvent onDeselect = new SelectEvent();

		public void OnSelect(BaseEventData eventData)
		{
			onSelect.Invoke(eventData);
		}

		public void OnDeselect(BaseEventData eventData)
		{
			onDeselect.Invoke(eventData);
		}
	}
}
