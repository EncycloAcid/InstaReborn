using System;
using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ComboboxCustom<TListViewCustom, TComponent, TItem> : MonoBehaviour, ISubmitHandler, IStylable, IEventSystemHandler where TListViewCustom : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		[Serializable]
		public class ComboboxCustomEvent : UnityEvent<int, TItem>
		{
		}

		[SerializeField]
		private TListViewCustom listView;

		[SerializeField]
		private Button toggleButton;

		[SerializeField]
		private TComponent current;

		protected bool CanSetData;

		public ComboboxCustomEvent OnSelect = new ComboboxCustomEvent();

		private UnityAction<int> onSelectCallback;

		private Transform listCanvas;

		private Transform listParent;

		protected List<TComponent> components = new List<TComponent>();

		protected List<TComponent> componentsCache = new List<TComponent>();

		[NonSerialized]
		private bool isComboboxCustomInited;

		protected int? ModalKey;

		protected List<SelectListener> childrenDeselect = new List<SelectListener>();

		protected List<int> currentIndices;

		public TListViewCustom ListView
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

		public TComponent Current
		{
			get
			{
				return current;
			}
			set
			{
				SetCurrent(value);
			}
		}

		protected virtual void Awake()
		{
			TListViewCustom val = ListView;
			val.Sort = false;
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (isComboboxCustomInited)
			{
				return;
			}
			TListViewCustom val = ListView;
			val.Sort = false;
			isComboboxCustomInited = true;
			onSelectCallback = (int index) =>
			{
				OnSelect.Invoke(index, listView.DataSource[index]);
			};
			CanSetData = current is IViewData<TItem>;
			SetToggleButton(toggleButton);
			SetListView(listView);
			if (listView != null)
			{
				current.gameObject.SetActive(false);
				listView.OnSelectObject.RemoveListener(UpdateView);
				listView.OnDeselectObject.RemoveListener(UpdateView);
				listCanvas = Utilites.FindTopmostCanvas(listParent);
				listView.gameObject.SetActive(true);
				listView.Init();
				if (listView.SelectedIndex == -1 && listView.DataSource.Count > 0 && !listView.MultipleSelect)
				{
					listView.SelectedIndex = 0;
				}
				if (listView.SelectedIndex != -1)
				{
					UpdateView();
				}
				listView.gameObject.SetActive(false);
				listView.OnSelectObject.AddListener(UpdateView);
				listView.OnDeselectObject.AddListener(UpdateView);
			}
		}

		protected virtual void SetCurrent(TComponent newCurrent)
		{
			components.ForEach(DeactivateComponent);
			components.ForEach((TComponent x) =>
			{
				UnityEngine.Object.Destroy(x);
			});
			components.Clear();
			componentsCache.ForEach((TComponent x) =>
			{
				UnityEngine.Object.Destroy(x);
			});
			componentsCache.Clear();
			current = newCurrent;
			current.Owner = ListView;
			current.gameObject.SetActive(false);
			CanSetData = current is IViewData<TItem>;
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

		protected virtual void SetListView(TListViewCustom value)
		{
			if (listView != null)
			{
				listParent = null;
				listView.OnSelectObject.RemoveListener(UpdateView);
				listView.OnDeselectObject.RemoveListener(UpdateView);
				listView.OnSelectObject.RemoveListener(onSelectCallback);
				listView.OnFocusOut.RemoveListener(OnFocusHideList);
				listView.onCancel.RemoveListener(OnListViewCancel);
				listView.onItemCancel.RemoveListener(OnListViewCancel);
				RemoveDeselectCallbacks();
			}
			listView = value;
			if (listView != null)
			{
				listParent = listView.transform.parent;
				listView.OnSelectObject.AddListener(UpdateView);
				listView.OnDeselectObject.AddListener(UpdateView);
				listView.OnSelectObject.AddListener(onSelectCallback);
				listView.OnFocusOut.AddListener(OnFocusHideList);
				listView.onCancel.AddListener(OnListViewCancel);
				listView.onItemCancel.AddListener(OnListViewCancel);
				AddDeselectCallbacks();
			}
		}

		public virtual int Set(TItem item, bool allowDuplicate = true)
		{
			return listView.Set(item, allowDuplicate);
		}

		public virtual void Clear()
		{
			listView.Clear();
			UpdateView();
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
				ModalKey = ModalHelper.Open(this, null, new Color(0f, 0f, 0f, 0f), HideList);
				if (listCanvas != null)
				{
					listParent = listView.transform.parent;
					listView.transform.SetParent(listCanvas, true);
				}
				listView.gameObject.SetActive(true);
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
				if (listCanvas != null)
				{
					listView.transform.SetParent(listParent);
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
			if (gameObject == null)
			{
				HideList();
			}
			else if (!gameObject.Equals(toggleButton.gameObject))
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

		protected SelectListener GetDeselectListener(GameObject go)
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

		private void UpdateView(int index)
		{
			UpdateView();
		}

		protected virtual void UpdateView()
		{
			TListViewCustom val = ListView;
			currentIndices = val.SelectedIndices;
			UpdateComponentsCount();
			components.ForEach(SetData);
			HideList();
			if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(base.gameObject);
			}
		}

		protected virtual void SetData(TComponent component, int i)
		{
			component.Index = currentIndices[i];
			TListViewCustom val = ListView;
			SetData(component, val.DataSource[currentIndices[i]]);
		}

		protected virtual void SetData(TComponent component, TItem item)
		{
			if (CanSetData)
			{
				(component as IViewData<TItem>).SetData(item);
			}
		}

		private void OnListViewCancel()
		{
			HideList();
		}

		protected virtual void AddComponent(int index)
		{
			TComponent val;
			if (componentsCache.Count > 0)
			{
				val = componentsCache[componentsCache.Count - 1];
				componentsCache.RemoveAt(componentsCache.Count - 1);
			}
			else
			{
				val = Compatibility.Instantiate(current);
				val.transform.SetParent(current.transform.parent, false);
				Utilites.FixInstantiated(current, val);
			}
			val.Index = -2;
			val.Owner = ListView;
			val.transform.SetAsLastSibling();
			val.gameObject.SetActive(true);
			components.Add(val);
		}

		protected virtual void DeactivateComponent(TComponent component)
		{
			if (component != null)
			{
				component.MovedToCache();
				component.Index = -1;
				component.gameObject.SetActive(false);
			}
		}

		protected void UpdateComponentsCount()
		{
			components.RemoveAll(IsNullComponent);
			if (components.Count != currentIndices.Count)
			{
				if (components.Count < currentIndices.Count)
				{
					componentsCache.RemoveAll(IsNullComponent);
					Enumerable.Range(0, currentIndices.Count - components.Count).ForEach(AddComponent);
					return;
				}
				IOrderedEnumerable<TComponent> orderedEnumerable = components.GetRange(currentIndices.Count, components.Count - currentIndices.Count).OrderByDescending(GetComponentIndex);
				orderedEnumerable.ForEach(DeactivateComponent);
				componentsCache.AddRange(orderedEnumerable);
				components.RemoveRange(currentIndices.Count, components.Count - currentIndices.Count);
			}
		}

		protected bool IsNullComponent(TComponent component)
		{
			return component == null;
		}

		protected int GetComponentIndex(TComponent item)
		{
			return item.Index;
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			ShowList();
		}

		[Obsolete("Use SetData() instead.")]
		protected virtual void UpdateCurrent()
		{
			HideList();
		}

		protected virtual void OnDestroy()
		{
			ListView = (TListViewCustom)null;
			ToggleButton = null;
		}

		protected virtual void SetComponentStyle(Style style, TComponent component)
		{
			if (!(component == null))
			{
				if (listView.MultipleSelect)
				{
					component.SetStyle(style.Combobox.MultipleDefaultItemBackground, style.Combobox.MultipleDefaultItemText, style);
				}
				else
				{
					component.SetStyle(style.Combobox.SingleDefaultItemBackground, style.Combobox.SingleDefaultItemText, style);
				}
				Transform transform = component.transform.Find("Remove");
				if (transform != null)
				{
					style.Combobox.RemoveBackground.ApplyTo(transform);
					style.Combobox.RemoveText.ApplyTo(transform.Find("Text"));
				}
			}
		}

		public virtual bool SetStyle(Style style)
		{
			if (listView.MultipleSelect)
			{
				style.Combobox.MultipleInputBackground.ApplyTo(GetComponent<Image>());
			}
			else
			{
				style.Combobox.SingleInputBackground.ApplyTo(GetComponent<Image>());
			}
			if (toggleButton != null)
			{
				style.Combobox.ToggleButton.ApplyTo(toggleButton.GetComponent<Image>());
			}
			if (current != null)
			{
				SetComponentStyle(style, current);
			}
			components.ForEach((TComponent x) =>
			{
				SetComponentStyle(style, x);
			});
			componentsCache.ForEach((TComponent x) =>
			{
				SetComponentStyle(style, x);
			});
			if ((bool)listView)
			{
				listView.SetStyle(style);
			}
			return true;
		}
	}
}
