using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(Image))]
	public class ListViewItem : UIBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler, ICancelHandler, ISelectHandler, IDeselectHandler, IMoveHandler, IStylable, IEventSystemHandler
	{
		[HideInInspector]
		public int Index = -1;

		public UnityEvent onClick = new UnityEvent();

		public ListViewItemSelect onClickItem = new ListViewItemSelect();

		public PointerUnityEvent onPointerDown = new PointerUnityEvent();

		public PointerUnityEvent onPointerUp = new PointerUnityEvent();

		public ListViewItemSelect onSubmit = new ListViewItemSelect();

		public ListViewItemSelect onCancel = new ListViewItemSelect();

		public ListViewItemSelect onSelect = new ListViewItemSelect();

		public ListViewItemSelect onDeselect = new ListViewItemSelect();

		public ListViewItemMove onMove = new ListViewItemMove();

		public PointerUnityEvent onPointerClick = new PointerUnityEvent();

		public PointerUnityEvent onPointerEnter = new PointerUnityEvent();

		public ListViewItemSelect onPointerEnterItem = new ListViewItemSelect();

		public PointerUnityEvent onPointerExit = new PointerUnityEvent();

		public ListViewItemSelect onPointerExitItem = new ListViewItemSelect();

		public ListViewItemResize onResize = new ListViewItemResize();

		public ListViewItemClick onDoubleClick = new ListViewItemClick();

		[HideInInspector]
		public ListViewBase Owner;

		private Image background;

		private RectTransform rectTransform;

		protected bool GraphicsColorSetted;

		[SerializeField]
		protected bool LocalPositionZReset;

		private Rect oldRect;

		public Image Background
		{
			get
			{
				if (background == null)
				{
					background = GetComponent<Image>();
				}
				return background;
			}
		}

		protected RectTransform RectTransform
		{
			get
			{
				if (rectTransform == null)
				{
					rectTransform = base.transform as RectTransform;
				}
				return rectTransform;
			}
		}

		public virtual Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[0];
			}
		}

		public virtual Graphic[] GraphicsBackground
		{
			get
			{
				return new Graphic[1] { Background };
			}
		}

		protected virtual void GraphicsReset(Graphic graphic)
		{
			if (graphic != null)
			{
				graphic.color = Color.white;
			}
		}

		public virtual void GraphicsColoring(Color foregroundColor, Color backgroundColor, float fadeDuration = 0f)
		{
			if (!GraphicsColorSetted)
			{
				GraphicsForeground.ForEach(GraphicsReset);
				GraphicsBackground.ForEach(GraphicsReset);
			}
			Graphic[] graphicsForeground = GraphicsForeground;
			foreach (Graphic graphic in graphicsForeground)
			{
				if (graphic != null)
				{
					graphic.CrossFadeColor(foregroundColor, (!GraphicsColorSetted) ? 0f : fadeDuration, true, true);
				}
			}
			Graphic[] graphicsBackground = GraphicsBackground;
			foreach (Graphic graphic2 in graphicsBackground)
			{
				if (graphic2 != null)
				{
					graphic2.CrossFadeColor(backgroundColor, (!GraphicsColorSetted) ? 0f : fadeDuration, true, true);
				}
			}
			GraphicsColorSetted = true;
		}

		protected override void Awake()
		{
			if (LocalPositionZReset && base.transform.localPosition.z != 0f)
			{
				Vector3 localPosition = base.transform.localPosition;
				localPosition.z = 0f;
				base.transform.localPosition = localPosition;
			}
		}

		protected bool IsInteractable()
		{
			if (Owner == null)
			{
				return true;
			}
			return Owner.IsInteractable();
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
			if (IsInteractable())
			{
				onPointerDown.Invoke(eventData);
			}
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
			if (IsInteractable())
			{
				onPointerUp.Invoke(eventData);
			}
		}

		public virtual void OnMove(AxisEventData eventData)
		{
			if (IsInteractable())
			{
				onMove.Invoke(eventData, this);
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			if (IsInteractable())
			{
				onSubmit.Invoke(this);
			}
		}

		public virtual void OnCancel(BaseEventData eventData)
		{
			if (IsInteractable())
			{
				onCancel.Invoke(this);
			}
		}

		public virtual void OnSelect(BaseEventData eventData)
		{
			if (IsInteractable())
			{
				Select();
				onSelect.Invoke(this);
			}
		}

		public virtual void OnDeselect(BaseEventData eventData)
		{
			if (IsInteractable())
			{
				onDeselect.Invoke(this);
			}
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (IsInteractable())
			{
				onPointerClick.Invoke(eventData);
				if (eventData.button == PointerEventData.InputButton.Left)
				{
					onClick.Invoke();
					onClickItem.Invoke(this);
					Select();
				}
				if (eventData.clickCount == 2)
				{
					eventData.clickCount = 0;
					onDoubleClick.Invoke(Index);
				}
			}
		}

		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			if (IsInteractable())
			{
				onPointerEnter.Invoke(eventData);
				onPointerEnterItem.Invoke(this);
			}
		}

		public virtual void OnPointerExit(PointerEventData eventData)
		{
			if (IsInteractable())
			{
				onPointerExit.Invoke(eventData);
				onPointerExitItem.Invoke(this);
			}
		}

		public virtual void Select()
		{
			if (IsInteractable() && !EventSystem.current.alreadySelecting)
			{
				ListViewItemEventData listViewItemEventData = new ListViewItemEventData(EventSystem.current);
				listViewItemEventData.NewSelectedObject = base.gameObject;
				ListViewItemEventData listViewItemEventData2 = listViewItemEventData;
				EventSystem.current.SetSelectedGameObject(listViewItemEventData2.NewSelectedObject, listViewItemEventData2);
			}
		}

		protected override void OnRectTransformDimensionsChange()
		{
			if (!oldRect.Equals(RectTransform.rect))
			{
				oldRect = RectTransform.rect;
				onResize.Invoke(Index, oldRect.size);
			}
		}

		public virtual void MovedToCache()
		{
		}

		protected virtual void ResetGraphics()
		{
			if (true)
			{
				GraphicsForeground.ForEach(GraphicsReset);
				GraphicsBackground.ForEach(GraphicsReset);
			}
		}

		public virtual void SetStyle(StyleImage styleBackground, StyleText styleText, Style style)
		{
			styleBackground.ApplyTo(Background);
			if (Owner != null && Owner.IsTable)
			{
				Background.sprite = null;
				GraphicsBackground.ForEach(style.Table.Background.ApplyTo);
			}
			Graphic[] graphicsForeground = GraphicsForeground;
			foreach (Graphic graphic in graphicsForeground)
			{
				if (graphic != null)
				{
					styleText.ApplyTo(graphic.gameObject);
				}
			}
			ResetGraphics();
		}

		public virtual bool SetStyle(Style style)
		{
			SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
			ResetGraphics();
			return true;
		}
	}
}
