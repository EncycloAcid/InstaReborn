using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	public abstract class ListViewBase : UIBehaviour, ISelectHandler, IDeselectHandler, ISubmitHandler, ICancelHandler, IEventSystemHandler
	{
		[SerializeField]
		[HideInInspector]
		private List<ListViewItem> items = new List<ListViewItem>();

		[SerializeField]
		[HideInInspector]
		public bool DestroyGameObjects = true;

		[SerializeField]
		[FormerlySerializedAs("Multiple")]
		[FormerlySerializedAs("multiple")]
		private bool multipleSelect;

		[SerializeField]
		private int selectedIndex = -1;

		[SerializeField]
		[FormerlySerializedAs("selectedIndicies")]
		private LinkedHashSet<int> selectedIndices = new LinkedHashSet<int>();

		[SerializeField]
		public bool IsTable;

		[SerializeField]
		public bool Navigation = true;

		public ListViewBaseEvent OnSelect = new ListViewBaseEvent();

		public ListViewBaseEvent OnDeselect = new ListViewBaseEvent();

		public UnityEvent onSubmit = new UnityEvent();

		public UnityEvent onCancel = new UnityEvent();

		public UnityEvent onItemSelect = new UnityEvent();

		public UnityEvent onItemCancel = new UnityEvent();

		[SerializeField]
		public Transform Container;

		public ListViewFocusEvent OnFocusIn = new ListViewFocusEvent();

		public ListViewFocusEvent OnFocusOut = new ListViewFocusEvent();

		[NonSerialized]
		protected bool SetItemIndices = true;

		private GameObject Unused;

		[NonSerialized]
		private bool isListViewBaseInited;

		[SerializeField]
		private bool interactable = true;

		[SerializeField]
		private Color disabledColor = new Color32(200, 200, 200, 128);

		protected bool GroupsAllowInteraction = true;

		protected readonly List<CanvasGroup> CanvasGroupCache = new List<CanvasGroup>();

		public List<ListViewItem> Items
		{
			get
			{
				return new List<ListViewItem>(items);
			}
			set
			{
				UpdateItems(value);
			}
		}

		public bool MultipleSelect
		{
			get
			{
				return multipleSelect;
			}
			set
			{
				if (!value && selectedIndices.Count > 1)
				{
					List<int> list = SelectedIndices;
					for (int i = 0; i < list.Count - 1; i++)
					{
						Deselect(list[i]);
					}
				}
				multipleSelect = value;
			}
		}

		[Obsolete("Use MultipleSelect instead.")]
		public bool Multiple
		{
			get
			{
				return MultipleSelect;
			}
			set
			{
				MultipleSelect = value;
			}
		}

		public int SelectedIndex
		{
			get
			{
				return selectedIndex;
			}
			set
			{
				if (value == -1)
				{
					if (selectedIndex != -1)
					{
						Deselect(selectedIndex);
					}
					selectedIndex = value;
				}
				else
				{
					Select(value);
				}
			}
		}

		public List<int> SelectedIndices
		{
			get
			{
				return selectedIndices.Items();
			}
			set
			{
				int[] enumerable = selectedIndices.Except(value).ToArray();
				int[] enumerable2 = value.Except(selectedIndices).ToArray();
				enumerable.ForEach(Deselect);
				enumerable2.ForEach(Select);
			}
		}

		[Obsolete("Use SelectedIndices.")]
		public List<int> SelectedIndicies
		{
			get
			{
				return SelectedIndices;
			}
			set
			{
				SelectedIndices = value;
			}
		}

		public Color DisabledColor
		{
			get
			{
				return disabledColor;
			}
			set
			{
				if (disabledColor != value)
				{
					disabledColor = value;
					InteractableChanged();
				}
			}
		}

		public bool Interactable
		{
			get
			{
				return interactable;
			}
			set
			{
				if (interactable != value)
				{
					interactable = value;
					InteractableChanged();
				}
			}
		}

		public new virtual void Start()
		{
			base.Start();
			Init();
		}

		public virtual void Init()
		{
			if (!isListViewBaseInited)
			{
				isListViewBaseInited = true;
				Unused = new GameObject("unused base");
				Unused.SetActive(value: false);
				Unused.transform.SetParent(base.transform, worldPositionStays: false);
				if (selectedIndex != -1 && selectedIndices.Count == 0)
				{
					selectedIndices.Add(selectedIndex);
				}
				selectedIndices.RemoveWhere(NotIsValid);
				if (selectedIndices.Count == 0)
				{
					selectedIndex = -1;
				}
				OnCanvasGroupChanged();
			}
		}

		protected bool NotIsValid(int index)
		{
			return !IsValid(index);
		}

		public virtual void UpdateItems()
		{
			UpdateItems(items);
		}

		public virtual bool IsHorizontal()
		{
			throw new NotSupportedException();
		}

		public virtual float GetDefaultItemHeight()
		{
			throw new NotSupportedException();
		}

		public virtual float GetDefaultItemWidth()
		{
			throw new NotSupportedException();
		}

		public virtual float GetItemSpacing()
		{
			throw new NotSupportedException();
		}

		public virtual float GetItemSpacingX()
		{
			throw new NotSupportedException();
		}

		public virtual float GetItemSpacingY()
		{
			throw new NotSupportedException();
		}

		public virtual Vector4 GetLayoutMargin()
		{
			throw new NotSupportedException();
		}

		private void RemoveCallback(ListViewItem item)
		{
			if (!(item == null))
			{
				item.onClickItem.RemoveListener(Toggle);
				item.onSubmit.RemoveListener(Toggle);
				item.onCancel.RemoveListener(OnItemCancel);
				item.onSelect.RemoveListener(OnItemSelect);
				item.onSelect.RemoveListener(HighlightColoring);
				item.onDeselect.RemoveListener(Coloring);
				item.onMove.RemoveListener(OnItemMove);
			}
		}

		private void OnItemCancel(ListViewItem item)
		{
			if (!EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(base.gameObject);
				onItemCancel.Invoke();
			}
		}

		private void RemoveCallbacks()
		{
			items.ForEach(RemoveCallback);
		}

		private void AddCallbacks()
		{
			items.ForEach(AddCallback);
		}

		private void AddCallback(ListViewItem item)
		{
			item.onClickItem.AddListener(Toggle);
			item.onSubmit.AddListener(OnItemSubmit);
			item.onCancel.AddListener(OnItemCancel);
			item.onSelect.AddListener(OnItemSelect);
			item.onSelect.AddListener(HighlightColoring);
			item.onDeselect.AddListener(Coloring);
			item.onMove.AddListener(OnItemMove);
		}

		private void OnItemSelect(ListViewItem item)
		{
			onItemSelect.Invoke();
		}

		private void OnItemSubmit(ListViewItem item)
		{
			Toggle(item);
			if (!IsSelected(item.Index))
			{
				HighlightColoring(item);
			}
		}

		protected virtual void OnItemMove(AxisEventData eventData, ListViewItem item)
		{
			if (!Navigation)
			{
				return;
			}
			switch (eventData.moveDir)
			{
			case MoveDirection.Left:
				break;
			case MoveDirection.Right:
				break;
			case MoveDirection.Up:
				if (item.Index > 0)
				{
					SelectComponentByIndex(item.Index - 1);
				}
				break;
			case MoveDirection.Down:
				if (IsValid(item.Index + 1))
				{
					SelectComponentByIndex(item.Index + 1);
				}
				break;
			}
		}

		public virtual void ScrollTo(int index)
		{
		}

		public virtual int Add(ListViewItem item)
		{
			if (item.transform.parent != Container)
			{
				item.transform.SetParent(Container, worldPositionStays: false);
			}
			AddCallback(item);
			items.Add(item);
			item.Index = items.Count - 1;
			return items.Count - 1;
		}

		public virtual void Clear()
		{
			items.Clear();
			UpdateItems();
		}

		protected virtual int Remove(ListViewItem item)
		{
			RemoveCallbacks();
			int index = item.Index;
			// Same behaviour as the original library (x-- yields x); lambda form so it compiles.
			selectedIndices = new LinkedHashSet<int>(selectedIndices.Where((int x) => x != index).Select((int x) => (x <= index) ? x : x--));
			if (selectedIndex == index)
			{
				Deselect(index);
				selectedIndex = ((selectedIndices.Count <= 0) ? (-1) : selectedIndices.Last());
			}
			else if (selectedIndex > index)
			{
				selectedIndex--;
			}
			items.Remove(item);
			Free(item);
			AddCallbacks();
			return index;
		}

		private void Free(Component item)
		{
			if (!(item == null) && !(item.transform == null) && !(Unused == null) && !(Unused.transform == null))
			{
				item.transform.SetParent(Unused.transform, worldPositionStays: false);
			}
		}

		private void UpdateItems(List<ListViewItem> newItems)
		{
			RemoveCallbacks();
			items.Where((ListViewItem item) => item != null && !newItems.Contains(item)).ForEach(Free);
			newItems.ForEach(UpdateItem);
			items = newItems;
			AddCallbacks();
		}

		private void UpdateItem(ListViewItem item, int index)
		{
			if (!(item == null))
			{
				if (SetItemIndices)
				{
					item.Index = index;
				}
				item.transform.SetParent(Container, worldPositionStays: false);
			}
		}

		public virtual bool IsValid(int index)
		{
			return index >= 0 && index < items.Count;
		}

		protected ListViewItem GetComponent(int index)
		{
			return items.Find((ListViewItem x) => x.Index == index);
		}

		public void Select(int index)
		{
			Select(index, raiseEvents: true);
		}

		public virtual void Select(int index, bool raiseEvents)
		{
			if (index == -1)
			{
				return;
			}
			if (!IsValid(index))
			{
				string message = string.Format("Index must be between 0 and Items.Count ({0}), but {2}, Gameobject {1}.", items.Count - 1, base.name, index);
				throw new IndexOutOfRangeException(message);
			}
			if (IsSelected(index) || !CanBeSelected(index))
			{
				return;
			}
			if (!MultipleSelect)
			{
				if (selectedIndex != -1 && selectedIndex != index)
				{
					Deselect(selectedIndex);
				}
				selectedIndices.Clear();
			}
			selectedIndices.Add(index);
			selectedIndex = index;
			SelectItem(index);
			if (raiseEvents)
			{
				InvokeSelect(index);
			}
		}

		protected virtual bool CanBeSelected(int index)
		{
			return true;
		}

		protected virtual bool CanBeDeselected(int index)
		{
			return true;
		}

		protected virtual void InvokeSelect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			OnSelect.Invoke(index, GetComponent(index));
		}

		protected virtual void InvokeDeselect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			OnDeselect.Invoke(index, GetComponent(index));
		}

		protected virtual void SilentDeselect(IEnumerable<int> indixes)
		{
			if (indixes != null)
			{
				indixes.ForEach(delegate(int x)
				{
					selectedIndices.Remove(x);
				});
				selectedIndex = ((selectedIndices.Count <= 0) ? (-1) : selectedIndices.Last());
			}
		}

		protected virtual void SilentSelect(IEnumerable<int> indixes)
		{
			if (indixes != null)
			{
				indixes.ForEach(selectedIndices.Add);
				selectedIndex = ((selectedIndices.Count <= 0) ? (-1) : selectedIndices.Last());
			}
		}

		public void Deselect(int index)
		{
			if (index != -1 && IsSelected(index) && CanBeDeselected(index))
			{
				selectedIndices.Remove(index);
				selectedIndex = ((selectedIndices.Count <= 0) ? (-1) : selectedIndices.Last());
				if (IsValid(index))
				{
					DeselectItem(index);
					InvokeDeselect(index);
				}
			}
		}

		public virtual bool IsSelected(int index)
		{
			return selectedIndices.Contains(index);
		}

		public void Toggle(int index)
		{
			if (IsSelected(index) && MultipleSelect)
			{
				Deselect(index);
			}
			else
			{
				Select(index);
			}
		}

		private void Toggle(ListViewItem item)
		{
			bool flag = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			bool flag2 = selectedIndices.Count > 0;
			int num = selectedIndex;
			if (MultipleSelect && flag && flag2 && num != item.Index)
			{
				selectedIndices.Items().ForEach(Deselect);
				int num2 = Mathf.Min(num, item.Index);
				int num3 = Mathf.Max(num, item.Index);
				Enumerable.Range(num2, num3 - num2 + 1).ForEach(Select);
			}
			else
			{
				Toggle(item.Index);
			}
		}

		protected static void SetComponentAsLastSibling(Component item)
		{
			item.transform.SetAsLastSibling();
		}

		protected virtual void SelectItem(int index)
		{
		}

		protected virtual void DeselectItem(int index)
		{
		}

		public virtual void ComponentsColoring(bool instant = false)
		{
		}

		protected virtual void Coloring(ListViewItem component)
		{
		}

		protected virtual void HighlightColoring(ListViewItem component)
		{
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			RemoveCallbacks();
			items.ForEach(Free);
		}

		public virtual bool SelectComponent()
		{
			if (items.Count == 0)
			{
				return false;
			}
			int index = ((SelectedIndex != -1) ? SelectedIndex : 0);
			SelectComponentByIndex(index);
			return true;
		}

		public void SelectComponentByIndex(int index)
		{
			ScrollTo(index);
			ListViewItemEventData listViewItemEventData = new ListViewItemEventData(EventSystem.current);
			listViewItemEventData.NewSelectedObject = GetComponent(index).gameObject;
			ListViewItemEventData listViewItemEventData2 = listViewItemEventData;
			ExecuteEvents.Execute(listViewItemEventData2.NewSelectedObject, listViewItemEventData2, ExecuteEvents.selectHandler);
		}

		void ISelectHandler.OnSelect(BaseEventData eventData)
		{
			SelectHandlerOnSelect(eventData);
		}

		protected virtual void SelectHandlerOnSelect(BaseEventData eventData)
		{
			if (!EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(base.gameObject);
			}
			OnFocusIn.Invoke(eventData);
		}

		void IDeselectHandler.OnDeselect(BaseEventData eventData)
		{
			DeselectHandlerOnDeselect(eventData);
		}

		protected virtual void DeselectHandlerOnDeselect(BaseEventData eventData)
		{
			OnFocusOut.Invoke(eventData);
		}

		void ISubmitHandler.OnSubmit(BaseEventData eventData)
		{
			SubmitHandlerOnSubmit(eventData);
		}

		protected virtual void SubmitHandlerOnSubmit(BaseEventData eventData)
		{
			SelectComponent();
			onSubmit.Invoke();
		}

		void ICancelHandler.OnCancel(BaseEventData eventData)
		{
			CancelHandlerOnCancel(eventData);
		}

		protected virtual void CancelHandlerOnCancel(BaseEventData eventData)
		{
			onCancel.Invoke();
		}

		public virtual void ForEachComponent(Action<ListViewItem> func)
		{
			items.ForEach(func);
		}

		protected virtual void ForEachComponent<T>(Action<T> func) where T : ListViewItem
		{
			items.Select((ListViewItem x) => x as T).ForEach(func);
		}

		public virtual ScrollRect GetScrollRect()
		{
			throw new NotSupportedException();
		}

		public virtual int GetItemsCount()
		{
			throw new NotSupportedException();
		}

		public virtual int GetItemsPerBlock()
		{
			throw new NotSupportedException();
		}

		public virtual float GetItemPosition(int index)
		{
			throw new NotSupportedException();
		}

		public virtual int GetNearestItemIndex()
		{
			throw new NotSupportedException();
		}

		protected override void OnCanvasGroupChanged()
		{
			bool flag = true;
			Transform parent = base.transform;
			while (parent != null)
			{
				parent.GetComponents(CanvasGroupCache);
				bool flag2 = false;
				foreach (CanvasGroup item in CanvasGroupCache)
				{
					if (!item.interactable)
					{
						flag = false;
						flag2 = true;
					}
					flag2 |= item.ignoreParentGroups;
				}
				if (flag2)
				{
					break;
				}
				parent = parent.parent;
			}
			if (flag != GroupsAllowInteraction)
			{
				GroupsAllowInteraction = flag;
				InteractableChanged();
			}
		}

		public virtual bool IsInteractable()
		{
			return GroupsAllowInteraction && Interactable;
		}

		protected virtual void InteractableChanged()
		{
			ComponentsColoring(instant: true);
			if (IsInteractable())
			{
				OnInteractableEnabled();
			}
			else
			{
				OnInteractableDisabled();
			}
		}

		protected virtual void OnInteractableEnabled()
		{
		}

		protected virtual void OnInteractableDisabled()
		{
		}
	}
}
