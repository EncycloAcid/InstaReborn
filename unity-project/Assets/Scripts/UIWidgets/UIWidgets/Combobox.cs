using System;
using System.Collections.Generic;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Combobox : MonoBehaviour, ISubmitHandler, IStylable, IEventSystemHandler
	{
		[SerializeField]
		private ListView listView;

		[SerializeField]
		private Button toggleButton;

		[SerializeField]
		protected bool editable = true;

		protected IInputFieldProxy InputProxy;

		public ListViewEvent OnSelect = new ListViewEvent();

		private Transform listViewCanvas;

		protected Transform ListViewParent;

		[NonSerialized]
		private bool isComboboxInited;

		protected int? ModalKey;

		protected List<SelectListener> childrenDeselect = new List<SelectListener>();

		public ListView ListView
		{
			get
			{
				return listView;
			}
			set
			{
				SetListView(value);
			}
		}

		public Button ToggleButton
		{
			get
			{
				return toggleButton;
			}
			set
			{
				SetToggleButton(value);
			}
		}

		public bool Editable
		{
			get
			{
				return editable;
			}
			set
			{
				editable = value;
				if (InputProxy != null)
				{
					InputProxy.interactable = editable;
				}
			}
		}

		public string InputValue
		{
			get
			{
				return InputProxy.text;
			}
			set
			{
				if (InputValue != null)
				{
					InputProxy.text = value;
				}
			}
		}

		protected Transform ListViewCanvas
		{
			get
			{
				if (listViewCanvas == null)
				{
					listViewCanvas = Utilites.FindTopmostCanvas(listView.transform.parent);
				}
				return listViewCanvas;
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (isComboboxInited)
			{
				return;
			}
			isComboboxInited = true;
			InitInputFieldProxy();
			SetToggleButton(toggleButton);
			SetListView(listView);
			if (listView != null)
			{
				listView.gameObject.SetActive(true);
				listView.Init();
				if (listView.SelectedIndex != -1)
				{
					InputValue = listView.DataSource[listView.SelectedIndex];
				}
				listView.gameObject.SetActive(false);
			}
		}

		protected virtual void InitInputFieldProxy()
		{
			InputProxy = new InputFieldProxy(GetComponent<InputField>());
			InputProxy.interactable = editable;
			InputProxy.onEndEdit.AddListener(InputItem);
		}

		protected virtual void SetListView(ListView value)
		{
			if (listView != null)
			{
				ListViewParent = null;
				listView.OnSelectString.RemoveListener(SelectItem);
				listView.OnFocusOut.RemoveListener(OnFocusHideList);
				listView.onCancel.RemoveListener(OnListViewCancel);
				listView.onItemCancel.RemoveListener(OnListViewCancel);
				RemoveDeselectCallbacks();
			}
			listView = value;
			if (listView != null)
			{
				ListViewParent = listView.transform.parent;
				listView.OnSelectString.AddListener(SelectItem);
				listView.OnFocusOut.AddListener(OnFocusHideList);
				listView.onCancel.AddListener(OnListViewCancel);
				listView.onItemCancel.AddListener(OnListViewCancel);
				AddDeselectCallbacks();
			}
		}

		protected virtual void SetToggleButton(Button value)
		{
			if (toggleButton != null)
			{
				toggleButton.onClick.RemoveListener(ToggleList);
			}
			toggleButton = value;
			if (toggleButton != null)
			{
				toggleButton.onClick.AddListener(ToggleList);
			}
		}

		public virtual void Clear()
		{
			listView.DataSource.Clear();
			InputValue = string.Empty;
		}

		public virtual void ToggleList()
		{
			if (!(listView == null))
			{
				if (listView.gameObject.activeSelf)
				{
					HideList();
				}
				else
				{
					ShowList();
				}
			}
		}

		public virtual void ShowList()
		{
			if (!(listView == null))
			{
				listView.gameObject.SetActive(true);
				ModalKey = ModalHelper.Open(this, null, new Color(0f, 0f, 0f, 0f), HideList);
				if (ListViewCanvas != null)
				{
					ListViewParent = listView.transform.parent;
					listView.transform.SetParent(ListViewCanvas);
				}
				if (listView.Layout != null)
				{
					listView.Layout.UpdateLayout();
				}
				if (listView.SelectComponent())
				{
					SetChildDeselectListener(EventSystem.current.currentSelectedGameObject);
				}
				else
				{
					EventSystem.current.SetSelectedGameObject(listView.gameObject);
				}
			}
		}

		public virtual void HideList()
		{
			int? modalKey = ModalKey;
			if (modalKey.HasValue)
			{
				int? modalKey2 = ModalKey;
				ModalHelper.Close(modalKey2.Value);
				ModalKey = null;
			}
			if (!(listView == null))
			{
				if (ListViewCanvas != null)
				{
					listView.transform.SetParent(ListViewParent);
				}
				listView.gameObject.SetActive(false);
			}
		}

		protected void OnFocusHideList(BaseEventData eventData)
		{
			if (eventData.selectedObject == base.gameObject)
			{
				return;
			}
			ListViewItemEventData listViewItemEventData = eventData as ListViewItemEventData;
			if (listViewItemEventData != null)
			{
				if (listViewItemEventData.NewSelectedObject != null)
				{
					SetChildDeselectListener(listViewItemEventData.NewSelectedObject);
				}
				return;
			}
			PointerEventData pointerEventData = eventData as PointerEventData;
			if (pointerEventData == null)
			{
				HideList();
				return;
			}
			GameObject gameObject = pointerEventData.pointerPressRaycast.gameObject;
			if (!(gameObject == null) && !gameObject.Equals(toggleButton.gameObject))
			{
				if (gameObject.transform.IsChildOf(listView.transform))
				{
					SetChildDeselectListener(gameObject);
				}
				else
				{
					HideList();
				}
			}
		}

		protected void SetChildDeselectListener(GameObject child)
		{
			SelectListener deselectListener = GetDeselectListener(child);
			if (!childrenDeselect.Contains(deselectListener))
			{
				deselectListener.onDeselect.AddListener(OnFocusHideList);
				childrenDeselect.Add(deselectListener);
			}
		}

		protected static SelectListener GetDeselectListener(GameObject go)
		{
			return Utilites.GetOrAddComponent<SelectListener>(go);
		}

		protected void AddDeselectCallbacks()
		{
			if (!(listView.ScrollRect == null) && !(listView.ScrollRect.verticalScrollbar == null))
			{
				GameObject go = listView.ScrollRect.verticalScrollbar.gameObject;
				SelectListener deselectListener = GetDeselectListener(go);
				deselectListener.onDeselect.AddListener(OnFocusHideList);
				childrenDeselect.Add(deselectListener);
			}
		}

		protected void RemoveDeselectCallbacks()
		{
			childrenDeselect.ForEach(RemoveDeselectCallback);
			childrenDeselect.Clear();
		}

		protected void RemoveDeselectCallback(SelectListener listener)
		{
			if (listener != null)
			{
				listener.onDeselect.RemoveListener(OnFocusHideList);
			}
		}

		public virtual int Set(string item, bool allowDuplicate = true)
		{
			return listView.Set(item, allowDuplicate);
		}

		protected virtual void SelectItem(int index, string text)
		{
			InputValue = text;
			HideList();
			if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(toggleButton.gameObject);
			}
			OnSelect.Invoke(index, text);
		}

		protected virtual void InputItem(string item)
		{
			if (editable && !string.IsNullOrEmpty(item))
			{
				if (!listView.DataSource.Contains(item))
				{
					int index = listView.Add(item);
					listView.Select(index);
				}
				else
				{
					int index2 = listView.FindIndex(item);
					listView.Select(index2);
				}
			}
		}

		protected virtual void OnDestroy()
		{
			ListView = null;
			ToggleButton = null;
			if (InputProxy != null)
			{
				InputProxy.onEndEdit.RemoveListener(InputItem);
			}
		}

		protected void OnListViewCancel()
		{
			HideList();
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			ShowList();
		}

		public virtual bool SetStyle(Style style)
		{
			style.Combobox.SingleInputBackground.ApplyTo(GetComponent<Image>());
			if (toggleButton != null)
			{
				style.Combobox.ToggleButton.ApplyTo(toggleButton.GetComponent<Image>());
			}
			InputField component = GetComponent<InputField>();
			if (component != null)
			{
				style.Combobox.Input.ApplyTo(component.textComponent, true);
				if (component.placeholder != null)
				{
					style.Combobox.Placeholder.ApplyTo(component.placeholder.gameObject, true);
				}
			}
			if (listView != null)
			{
				listView.SetStyle(style);
			}
			return true;
		}
	}
}
