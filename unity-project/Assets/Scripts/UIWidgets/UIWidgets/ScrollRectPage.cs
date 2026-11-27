using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public class ScrollRectPage : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, ISubmitHandler, IEventSystemHandler
	{
		[HideInInspector]
		public int Page;

		[SerializeField]
		public ScrollRectPageSelect OnPageSelect = new ScrollRectPageSelect();

		public virtual void SetPage(int page)
		{
			Page = page;
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			OnPageSelect.Invoke(Page);
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
			OnPageSelect.Invoke(Page);
		}

		public virtual void SetStyle(StyleText styleText, Style style)
		{
		}
	}
}
