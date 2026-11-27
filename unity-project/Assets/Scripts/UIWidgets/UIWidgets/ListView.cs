using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using EasyLayoutNS;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class ListView : ListViewBase, IStylable
	{
		[SerializeField]
		[Obsolete("Use DataSource instead.")]
		private List<string> strings = new List<string>();

		protected ObservableList<string> dataSource;

		protected bool DataSourceSetted;

		protected bool DataSourceChanged;

		[SerializeField]
		private TextAsset file;

		[SerializeField]
		public List<string> CommentsStartWith = new List<string> { "#", "//" };

		[SerializeField]
		public ListViewSources Source;

		[SerializeField]
		public bool Unique = true;

		[SerializeField]
		public bool AllowEmptyItems;

		[SerializeField]
		private Color backgroundColor = Color.white;

		[SerializeField]
		private Color textColor = Color.black;

		[SerializeField]
		public Color HighlightedBackgroundColor = new Color(203f, 230f, 244f, 255f);

		[SerializeField]
		public Color HighlightedTextColor = Color.black;

		[SerializeField]
		private Color selectedBackgroundColor = new Color(53f, 83f, 227f, 255f);

		[SerializeField]
		private Color selectedTextColor = Color.black;

		[SerializeField]
		public float FadeDuration;

		[SerializeField]
		[FormerlySerializedAs("defaultItem")]
		private Image defaultItem;

		protected ListViewComponentPool<ListViewStringComponent, string> ComponentsPool = new ListViewComponentPool<ListViewStringComponent, string>();

		[SerializeField]
		protected List<int> DisplayedIndices = new List<int>();

		[SerializeField]
		public bool LimitScrollValue = true;

		[SerializeField]
		[FormerlySerializedAs("Sort")]
		protected bool sort = true;

		protected Func<IEnumerable<string>, IEnumerable<string>> sortFunc = (IEnumerable<string> items) => items.OrderBy((string x) => x);

		[DataBindEvent(new string[] { "SelectedItem", "SelectedItems" })]
		public ListViewEvent OnSelectString = new ListViewEvent();

		[DataBindEvent(new string[] { "SelectedItem", "SelectedItems" })]
		public ListViewEvent OnDeselectString = new ListViewEvent();

		[SerializeField]
		private ScrollRect scrollRect;

		protected Vector2 ItemSize;

		protected Vector2 ScrollRectSize;

		protected int maxVisibleItems;

		protected int visibleItems;

		protected int topHiddenItems;

		protected int bottomHiddenItems;

		[SerializeField]
		protected bool setContentSizeFitter = true;

		[SerializeField]
		protected ListViewDirection direction = ListViewDirection.Vertical;

		[NonSerialized]
		private bool isListViewInited;

		private LayoutGroup layout;

		private ILayoutBridge layoutBridge;

		private HashSet<string> SelectedItemsCache = new HashSet<string>();

		protected Thread MainThread;

		[SerializeField]
		[Tooltip("Center the items if all items visible.")]
		protected bool centerTheItems;

		[SerializeField]
		protected bool loopedList;

		protected bool NeedResize;

		[DataBindField]
		public virtual ObservableList<string> DataSource
		{
			get
			{
				if (dataSource == null)
				{
					dataSource = new ObservableList<string>(strings);
					dataSource.OnChange += UpdateItems;
					strings = null;
				}
				return dataSource;
			}
			set
			{
				Init();
				SetNewItems(value, IsMainThread);
				if (IsMainThread)
				{
					SetScrollValue(0f);
				}
				else
				{
					DataSourceSetted = true;
				}
			}
		}

		[Obsolete("Use DataSource instead.")]
		public List<string> Strings
		{
			get
			{
				return new List<string>(DataSource);
			}
			set
			{
				DataSource = new ObservableList<string>(value);
			}
		}

		[Obsolete("Use DataSource instead.")]
		public new List<string> Items
		{
			get
			{
				return new List<string>(DataSource);
			}
			set
			{
				DataSource = new ObservableList<string>(value);
			}
		}

		public TextAsset File
		{
			get
			{
				return file;
			}
			set
			{
				file = value;
				if (file != null)
				{
					GetItemsFromFile(file);
					SetScrollValue(0f);
				}
			}
		}

		public Color BackgroundColor
		{
			get
			{
				return backgroundColor;
			}
			set
			{
				backgroundColor = value;
				ComponentsColoring(true);
			}
		}

		public Color TextColor
		{
			get
			{
				return textColor;
			}
			set
			{
				textColor = value;
				ComponentsColoring(true);
			}
		}

		public Color SelectedBackgroundColor
		{
			get
			{
				return selectedBackgroundColor;
			}
			set
			{
				selectedBackgroundColor = value;
				ComponentsColoring(true);
			}
		}

		public Color SelectedTextColor
		{
			get
			{
				return selectedTextColor;
			}
			set
			{
				selectedTextColor = value;
				ComponentsColoring(true);
			}
		}

		public Image DefaultItem
		{
			get
			{
				return defaultItem;
			}
			set
			{
				SetDefaultItem(value);
			}
		}

		protected int DisplayedIndicesFirst
		{
			get
			{
				return (DisplayedIndices.Count <= 0) ? (-1) : DisplayedIndices[0];
			}
		}

		protected int DisplayedIndicesLast
		{
			get
			{
				return (DisplayedIndices.Count <= 0) ? (-1) : DisplayedIndices[DisplayedIndices.Count - 1];
			}
		}

		[DataBindField]
		public string SelectedItem
		{
			get
			{
				if (base.SelectedIndex == -1)
				{
					return null;
				}
				return DataSource[base.SelectedIndex];
			}
		}

		[DataBindField]
		public List<string> SelectedItems
		{
			get
			{
				return base.SelectedIndices.Convert((int x) => DataSource[x]);
			}
		}

		public bool Sort
		{
			get
			{
				return sort;
			}
			set
			{
				sort = value;
				if (Sort && isListViewInited && sortFunc != null)
				{
					UpdateItems();
				}
			}
		}

		public Func<IEnumerable<string>, IEnumerable<string>> SortFunc
		{
			get
			{
				return sortFunc;
			}
			set
			{
				sortFunc = value;
				if (Sort && isListViewInited && sortFunc != null)
				{
					UpdateItems();
				}
			}
		}

		public ScrollRect ScrollRect
		{
			get
			{
				return scrollRect;
			}
			set
			{
				if (scrollRect != null)
				{
					ResizeListener component = scrollRect.GetComponent<ResizeListener>();
					if (component != null)
					{
						component.OnResize.RemoveListener(SetNeedResize);
					}
					scrollRect.onValueChanged.RemoveListener(OnScrollUpdate);
				}
				scrollRect = value;
				if (scrollRect != null)
				{
					ResizeListener orAddComponent = Utilites.GetOrAddComponent<ResizeListener>(scrollRect);
					orAddComponent.OnResize.AddListener(SetNeedResize);
					scrollRect.onValueChanged.AddListener(OnScrollUpdate);
					ScrollRectSize = (scrollRect.transform as RectTransform).rect.size;
				}
			}
		}

		public bool SetContentSizeFitter
		{
			get
			{
				return setContentSizeFitter;
			}
			set
			{
				setContentSizeFitter = value;
				if (LayoutBridge != null)
				{
					LayoutBridge.UpdateContentSizeFitter = value;
				}
			}
		}

		public ListViewDirection Direction
		{
			get
			{
				return direction;
			}
			set
			{
				direction = value;
				(Container as RectTransform).anchoredPosition = Vector2.zero;
				if ((bool)scrollRect)
				{
					scrollRect.horizontal = IsHorizontal();
					scrollRect.vertical = !IsHorizontal();
				}
				if (CanOptimize() && layout is EasyLayout)
				{
					LayoutBridge.IsHorizontal = IsHorizontal();
					CalculateMaxVisibleItems();
				}
				UpdateView();
			}
		}

		public EasyLayout Layout
		{
			get
			{
				return layout as EasyLayout;
			}
		}

		protected ILayoutBridge LayoutBridge
		{
			get
			{
				if (layoutBridge == null && CanOptimize())
				{
					if (layout == null)
					{
						layout = Container.GetComponent<LayoutGroup>();
					}
					if (layout is EasyLayout)
					{
						layoutBridge = new EasyLayoutBridge(layout as EasyLayout, DefaultItem.transform as RectTransform, setContentSizeFitter);
						layoutBridge.IsHorizontal = IsHorizontal();
					}
					else if (layout is HorizontalOrVerticalLayoutGroup)
					{
						layoutBridge = new StandardLayoutBridge(layout as HorizontalOrVerticalLayoutGroup, DefaultItem.transform as RectTransform, setContentSizeFitter);
					}
				}
				return layoutBridge;
			}
		}

		protected bool IsMainThread
		{
			get
			{
				return MainThread != null && MainThread.Equals(Thread.CurrentThread);
			}
		}

		public virtual bool CenterTheItems
		{
			get
			{
				return centerTheItems;
			}
			set
			{
				centerTheItems = value;
				if (isListViewInited)
				{
					UpdateView();
				}
			}
		}

		public virtual bool LoopedList
		{
			get
			{
				return loopedList;
			}
			set
			{
				loopedList = value;
			}
		}

		public virtual bool LoopedListAvailable
		{
			get
			{
				return LoopedList && CanOptimize() && GetScrollSize() < ListSize();
			}
		}

		public override void Init()
		{
			if (!isListViewInited)
			{
				isListViewInited = true;
				MainThread = Thread.CurrentThread;
				base.Init();
				base.Items = new List<ListViewItem>();
				SelectedItemsCache.Clear();
				base.SelectedIndices.Convert(GetDataItem).ForEach((string x) =>
				{
					SelectedItemsCache.Add(x);
				});
				SetItemIndices = false;
				DestroyGameObjects = false;
				DefaultItem.gameObject.SetActive(true);
				ComponentsPool.Owner = this;
				ComponentsPool.Container = Container;
				ComponentsPool.CallbackAdd = AddCallback;
				ComponentsPool.CallbackRemove = RemoveCallback;
				ComponentsPool.Template = ConvertDefaultItem();
				if (CanOptimize())
				{
					ScrollRect = scrollRect;
					CalculateItemSize();
					CalculateMaxVisibleItems();
				}
				SetContentSizeFitter = setContentSizeFitter;
				DefaultItem.gameObject.SetActive(false);
				UpdateItems();
			}
		}

		protected ListViewStringComponent ConvertDefaultItem()
		{
			ListViewStringComponent orAddComponent = Utilites.GetOrAddComponent<ListViewStringComponent>(defaultItem);
			if (orAddComponent.Text == null)
			{
				orAddComponent.Text = defaultItem.GetComponentInChildren<Text>();
			}
			return orAddComponent;
		}

		protected virtual void SetDefaultItem(Image newDefaultItem)
		{
			if (newDefaultItem == null)
			{
				throw new ArgumentNullException("newDefaultItem");
			}
			defaultItem = newDefaultItem;
			if (!isListViewInited)
			{
				return;
			}
			defaultItem.gameObject.SetActive(true);
			CalculateItemSize();
			ComponentsPool.Template = ConvertDefaultItem();
			CalculateMaxVisibleItems();
			UpdateView();
			if (scrollRect != null)
			{
				ResizeListener component = scrollRect.GetComponent<ResizeListener>();
				if (component != null)
				{
					component.OnResize.Invoke();
				}
			}
		}

		protected static void DestroyComponent(Component component)
		{
			UnityEngine.Object.Destroy(component.gameObject);
		}

		protected virtual void CalculateItemSize()
		{
			if (LayoutBridge != null)
			{
				ItemSize = LayoutBridge.GetItemSize();
			}
		}

		protected string GetDataItem(int index)
		{
			return DataSource[index];
		}

		public override bool IsHorizontal()
		{
			return direction == ListViewDirection.Horizontal;
		}

		public override float GetDefaultItemHeight()
		{
			return ItemSize.y;
		}

		public override float GetDefaultItemWidth()
		{
			return ItemSize.x;
		}

		public override float GetItemSpacing()
		{
			return LayoutBridge.GetSpacing();
		}

		protected virtual void CalculateMaxVisibleItems()
		{
			if (IsHorizontal())
			{
				maxVisibleItems = Mathf.CeilToInt(ScrollRectSize.x / ItemSize.x) + 1;
			}
			else
			{
				maxVisibleItems = Mathf.CeilToInt(ScrollRectSize.y / ItemSize.y) + 1;
			}
		}

		public virtual void Resize()
		{
			NeedResize = false;
			ScrollRectSize = (scrollRect.transform as RectTransform).rect.size;
			CalculateMaxVisibleItems();
			UpdateView();
		}

		protected bool CanOptimize()
		{
			return scrollRect != null && (layout != null || Container.GetComponent<EasyLayout>() != null);
		}

		protected override void InvokeSelect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			ListViewItem component = GetComponent(index);
			string text = DataSource[index];
			base.InvokeSelect(index);
			SelectedItemsCache.Add(text);
			OnSelectString.Invoke(index, text);
			SelectColoring(component);
		}

		protected override void InvokeDeselect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			ListViewItem component = GetComponent(index);
			string text = DataSource[index];
			base.InvokeDeselect(index);
			SelectedItemsCache.Remove(text);
			OnDeselectString.Invoke(index, text);
			DefaultColoring(component);
		}

		public override void UpdateItems()
		{
			if (Source == ListViewSources.List)
			{
				SetNewItems(DataSource, IsMainThread);
				DataSourceChanged = !IsMainThread;
			}
			else
			{
				Source = ListViewSources.List;
				GetItemsFromFile(File);
			}
		}

		public override void Clear()
		{
			DataSource.Clear();
		}

		public void GetItemsFromFile()
		{
			GetItemsFromFile(File);
		}

		private string StringTrimEnd(string str)
		{
			return str.TrimEnd();
		}

		private bool IsStringNotEmpty(string str)
		{
			return !string.IsNullOrEmpty(str);
		}

		private bool NotComment(string str)
		{
			return !CommentsStartWith.Any((string comment) => str.StartsWith(comment));
		}

		public void GetItemsFromFile(TextAsset sourceFile)
		{
			if (!(file == null))
			{
				IEnumerable<string> enumerable = sourceFile.text.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None).Select(StringTrimEnd);
				if (Unique)
				{
					enumerable = enumerable.Distinct();
				}
				if (!AllowEmptyItems)
				{
					enumerable = enumerable.Where(IsStringNotEmpty);
				}
				if (CommentsStartWith.Count > 0)
				{
					enumerable = enumerable.Where(NotComment);
				}
				SetNewItems(enumerable.ToObservableList(), IsMainThread);
				DataSourceChanged = !IsMainThread;
			}
		}

		[Obsolete("Use FindIndices()")]
		public virtual List<int> FindIndicies(string item)
		{
			return FindIndices(item);
		}

		public virtual List<int> FindIndices(string item)
		{
			return (from i in Enumerable.Range(0, DataSource.Count)
				where DataSource[i] == item
				select i).ToList();
		}

		public virtual int FindIndex(string item)
		{
			return DataSource.IndexOf(item);
		}

		public virtual int Add(string item)
		{
			List<int> second = ((!Sort || SortFunc == null) ? null : FindIndices(item));
			DataSource.Add(item);
			if (Sort && SortFunc != null)
			{
				List<int> list = FindIndices(item);
				int[] array = list.Except(second).ToArray();
				if (array.Length > 0)
				{
					return array[0];
				}
				if (list.Count > 0)
				{
					return list[0];
				}
				return -1;
			}
			return DataSource.Count - 1;
		}

		public virtual int Remove(string item)
		{
			int num = FindIndex(item);
			if (num == -1)
			{
				return num;
			}
			DataSource.Remove(item);
			return num;
		}

		private void RemoveCallback(ListViewItem component)
		{
			if (!(component == null))
			{
				component.onPointerEnterItem.RemoveListener(OnPointerEnterCallback);
				component.onPointerExitItem.RemoveListener(OnPointerExitCallback);
			}
		}

		private void AddCallback(ListViewItem component)
		{
			component.onPointerEnterItem.AddListener(OnPointerEnterCallback);
			component.onPointerExitItem.AddListener(OnPointerExitCallback);
		}

		public override bool IsValid(int index)
		{
			return index >= 0 && index < DataSource.Count;
		}

		private void OnPointerEnterCallback(ListViewItem component)
		{
			OnPointerEnterCallback(component as ListViewStringComponent);
		}

		private void OnPointerEnterCallback(ListViewStringComponent component)
		{
			if (!IsValid(component.Index))
			{
				string message = string.Format("Index must be between 0 and Items.Count ({0})", DataSource.Count);
				throw new IndexOutOfRangeException(message);
			}
			if (!IsSelected(component.Index))
			{
				HighlightColoring(component);
			}
		}

		private void OnPointerExitCallback(ListViewItem component)
		{
			OnPointerExitCallback(component as ListViewStringComponent);
		}

		private void OnPointerExitCallback(ListViewStringComponent component)
		{
			if (!IsValid(component.Index))
			{
				string message = string.Format("Index must be between 0 and Items.Count ({0})", DataSource.Count);
				throw new IndexOutOfRangeException(message);
			}
			if (!IsSelected(component.Index))
			{
				DefaultColoring(component);
			}
		}

		protected void SetScrollValue(float value)
		{
			if (!(scrollRect.content == null))
			{
				Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
				Vector2 anchoredPosition2 = new Vector2(anchoredPosition.x, value);
				bool flag = (IsHorizontal() && Mathf.Abs(anchoredPosition.x - anchoredPosition2.x) != 0.1f) || (!IsHorizontal() && Mathf.Abs(anchoredPosition.y - anchoredPosition2.y) != 0.1f);
				scrollRect.StopMovement();
				if (flag)
				{
					scrollRect.content.anchoredPosition = anchoredPosition2;
					ScrollUpdate();
				}
			}
		}

		protected float GetScrollValue()
		{
			Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			float num = ((!IsHorizontal()) ? anchoredPosition.y : (0f - anchoredPosition.x));
			if (LoopedListAvailable)
			{
				return num;
			}
			num = Mathf.Max(0f, num);
			return (!float.IsNaN(num)) ? num : 0f;
		}

		protected float GetItemSize()
		{
			return (!IsHorizontal()) ? (ItemSize.y + LayoutBridge.GetSpacing()) : (ItemSize.x + LayoutBridge.GetSpacing());
		}

		protected float GetScrollSize()
		{
			return (!IsHorizontal()) ? ScrollRectSize.y : ScrollRectSize.x;
		}

		public override void ScrollTo(int index)
		{
			if (CanOptimize())
			{
				int firstVisibleIndex = GetFirstVisibleIndex(true);
				int lastVisibleIndex = GetLastVisibleIndex(true);
				if (firstVisibleIndex > index)
				{
					SetScrollValue(GetItemPosition(index));
				}
				else if (lastVisibleIndex < index)
				{
					SetScrollValue(GetItemPositionBottom(index));
				}
			}
		}

		public virtual float GetItemPositionBottom(int index)
		{
			return GetItemPosition(index) + GetItemSize() + LayoutBridge.GetFullMargin() - GetScrollSize();
		}

		protected virtual int GetLastVisibleIndex(bool strict = false)
		{
			float num = GetScrollValue() + GetScrollSize();
			int num2 = ((!strict) ? Mathf.CeilToInt(num / GetItemSize()) : Mathf.FloorToInt(num / GetItemSize()));
			return num2 - 1;
		}

		protected virtual int GetFirstVisibleIndex(bool strict = false)
		{
			int num = ((!strict) ? Mathf.FloorToInt(GetScrollValue() / GetItemSize()) : Mathf.CeilToInt(GetScrollValue() / GetItemSize()));
			if (LoopedListAvailable)
			{
				return num;
			}
			num = Mathf.Max(0, num);
			if (strict)
			{
				return num;
			}
			return Mathf.Min(num, Mathf.Max(0, DataSource.Count - visibleItems));
		}

		protected virtual void OnScrollUpdate(Vector2 position)
		{
			ScrollUpdate();
		}

		protected virtual void RefreshScrollPosition()
		{
			float scrollValue = GetScrollValue();
			float num = ListSize();
			if (scrollValue > num)
			{
				SetScrollValue(scrollValue - num);
			}
			else if (scrollValue < 0f)
			{
				SetScrollValue(scrollValue + num);
			}
		}

		protected virtual void ScrollUpdate()
		{
			if (LoopedListAvailable)
			{
				RefreshScrollPosition();
			}
			int num = topHiddenItems;
			topHiddenItems = GetFirstVisibleIndex();
			if (num == topHiddenItems)
			{
				ValidateScrollValue();
				return;
			}
			bottomHiddenItems = Mathf.Max(0, DataSource.Count - VisibleIndex2ItemIndex(topHiddenItems + visibleItems));
			SetDisplayedIndices(topHiddenItems, topHiddenItems + visibleItems, false);
		}

		public bool IsSortEnabled()
		{
			if (DataSource.Comparison != null)
			{
				return true;
			}
			return Sort && SortFunc != null;
		}

		public virtual int GetNearestIndex(PointerEventData eventData)
		{
			RectTransform rectTransform = Container as RectTransform;
			Vector2 localPoint;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
			{
				return -1;
			}
			if (!rectTransform.rect.Contains(localPoint))
			{
				return -1;
			}
			return GetNearestIndex(localPoint);
		}

		public virtual int GetNearestIndex(Vector2 point)
		{
			if (IsSortEnabled())
			{
				return -1;
			}
			float num = ((!IsHorizontal()) ? (0f - point.y) : point.x);
			int a = Mathf.RoundToInt(num / GetItemSize());
			return Mathf.Min(a, DataSource.Count - 1);
		}

		protected virtual void CalculateVisibilityData()
		{
			if (CanOptimize() && DataSource.Count > 0)
			{
				visibleItems = Mathf.Min(maxVisibleItems, DataSource.Count);
				topHiddenItems = GetFirstVisibleIndex();
				if (topHiddenItems > DataSource.Count - 1)
				{
					topHiddenItems = Mathf.Max(0, DataSource.Count - 2);
				}
				bottomHiddenItems = Mathf.Max(0, DataSource.Count - visibleItems - Mathf.Abs(topHiddenItems));
			}
			else
			{
				topHiddenItems = 0;
				bottomHiddenItems = 0;
				visibleItems = DataSource.Count;
			}
		}

		protected virtual int VisibleIndex2ItemIndex(int index)
		{
			return index % DataSource.Count;
		}

		protected void UpdateView()
		{
			CalculateVisibilityData();
			SetDisplayedIndices(topHiddenItems, topHiddenItems + visibleItems);
		}

		protected virtual void ComponentSetData(ListViewStringComponent component)
		{
			component.SetData(DataSource[component.Index]);
			Coloring(component);
		}

		protected virtual void SetDisplayedIndices(int startIndex, int endIndex, bool isNewData = true)
		{
			DisplayedIndices.Clear();
			for (int i = startIndex; i < endIndex; i++)
			{
				DisplayedIndices.Add(VisibleIndex2ItemIndex(i));
			}
			if (isNewData)
			{
				ComponentsPool.DisplayedIndicesSet(DisplayedIndices, ComponentSetData);
			}
			else
			{
				ComponentsPool.DisplayedIndicesUpdate(DisplayedIndices, ComponentSetData);
			}
			UpdateLayoutBridge();
		}

		protected virtual void UpdateLayoutBridge()
		{
			if (LayoutBridge != null)
			{
				if (IsRequiredCenterTheItems())
				{
					float first = (GetScrollSize() - ListSize() - LayoutBridge.GetFullMargin()) / 2f;
					LayoutBridge.SetFiller(first, 0f);
				}
				else
				{
					LayoutBridge.SetFiller(CalculateTopFillerSize(), CalculateBottomFillerSize());
				}
				LayoutBridge.UpdateLayout();
				ValidateScrollValue();
			}
		}

		protected virtual void ValidateScrollValue()
		{
			if (LimitScrollValue && !LoopedListAvailable && ScrollRect != null)
			{
				float num = ((DataSource.Count != 0) ? Mathf.Max(0f, GetItemPositionBottom(DataSource.Count - 1)) : 0f);
				float scrollValue = GetScrollValue();
				if (scrollValue > num)
				{
					SetScrollValue(num);
				}
				if (scrollValue < 0f)
				{
					SetScrollValue(0f);
				}
			}
		}

		protected virtual bool IsRequiredCenterTheItems()
		{
			if (!CenterTheItems)
			{
				return false;
			}
			return GetScrollSize() > ListSize();
		}

		protected virtual float ListSize()
		{
			return Mathf.Max(0f, (float)Mathf.CeilToInt((float)DataSource.Count / (float)GetItemsPerBlock()) * GetItemSize() - LayoutBridge.GetSpacing());
		}

		private bool IndexNotFound(int index)
		{
			return index == -1;
		}

		protected virtual void SetNewItems(ObservableList<string> newItems, bool updateView = true)
		{
			lock (DataSource)
			{
				DataSource.OnChange -= UpdateItems;
				if (Unique)
				{
					newItems.BeginUpdate();
					string[] array = newItems.Distinct().ToArray();
					if (array.Length != newItems.Count)
					{
						newItems.Clear();
						newItems.AddRange(array);
					}
					newItems.EndUpdate();
				}
				if (Sort && SortFunc != null)
				{
					newItems.BeginUpdate();
					string[] array2 = SortFunc(newItems).ToArray();
					newItems.Clear();
					newItems.AddRange(array2);
					newItems.EndUpdate();
				}
				SilentDeselect(base.SelectedIndices);
				List<int> list = SelectedItemsCache.Select((string x) => newItems.IndexOf(x)).ToList();
				list.RemoveAll(IndexNotFound);
				dataSource = newItems;
				SilentSelect(list);
				SelectedItemsCache.Clear();
				base.SelectedIndices.Convert(GetDataItem).ForEach((string x) =>
				{
					SelectedItemsCache.Add(x);
				});
				if (updateView)
				{
					UpdateView();
				}
				DataSource.OnChange += UpdateItems;
			}
		}

		protected virtual float CalculateBottomFillerSize()
		{
			return Mathf.Max(0f, (float)(DataSource.Count - DisplayedIndicesLast - 1) * GetItemSize());
		}

		protected virtual float CalculateTopFillerSize()
		{
			if (topHiddenItems == 0)
			{
				return 0f;
			}
			float num = (float)topHiddenItems * GetItemSize();
			return (!LoopedListAvailable) ? Mathf.Max(0f, num) : num;
		}

		protected override void Coloring(ListViewItem component)
		{
			if (!(component == null))
			{
				if (base.SelectedIndices.Contains(component.Index))
				{
					SelectColoring(component);
				}
				else
				{
					DefaultColoring(component);
				}
			}
		}

		public override void ComponentsColoring(bool instant = false)
		{
			if (instant)
			{
				float fadeDuration = FadeDuration;
				FadeDuration = 0f;
				ComponentsPool.ForEach((ListViewStringComponent x) =>
				{
					Coloring(x);
				});
				FadeDuration = fadeDuration;
			}
			else
			{
				ComponentsPool.ForEach((ListViewStringComponent x) =>
				{
					Coloring(x);
				});
			}
		}

		public int Set(string item, bool allowDuplicate = true)
		{
			int num;
			if (!allowDuplicate)
			{
				num = DataSource.IndexOf(item);
				if (num == -1)
				{
					num = Add(item);
				}
			}
			else
			{
				num = Add(item);
			}
			Select(num);
			return num;
		}

		protected override void SelectItem(int index)
		{
			SelectColoring(GetComponent(index));
		}

		protected override void DeselectItem(int index)
		{
			DefaultColoring(GetComponent(index));
		}

		protected override void HighlightColoring(ListViewItem component)
		{
			if (!(component == null) && !IsSelected(component.Index))
			{
				HighlightColoring(component as ListViewStringComponent);
			}
		}

		protected virtual void HighlightColoring(ListViewStringComponent component)
		{
			if (!(component == null) && !IsSelected(component.Index))
			{
				component.GraphicsColoring(HighlightedTextColor, HighlightedBackgroundColor, FadeDuration);
			}
		}

		protected virtual void SelectColoring(ListViewItem component)
		{
			if (!(component == null))
			{
				SelectColoring(component as ListViewStringComponent);
			}
		}

		protected virtual void SelectColoring(ListViewStringComponent component)
		{
			if (!(component == null))
			{
				component.GraphicsColoring(selectedTextColor, selectedBackgroundColor, FadeDuration);
			}
		}

		protected virtual void DefaultColoring(ListViewItem component)
		{
			if (!(component == null))
			{
				DefaultColoring(component as ListViewStringComponent);
			}
		}

		protected virtual void DefaultColoring(ListViewStringComponent component)
		{
			if (!(component == null))
			{
				component.GraphicsColoring(textColor, backgroundColor, FadeDuration);
			}
		}

		public bool IsItemVisible(int index)
		{
			return topHiddenItems <= index && index <= topHiddenItems + visibleItems - 1;
		}

		[Obsolete("Use GetVisibleIndices()")]
		public List<int> GetVisibleIndicies()
		{
			return GetVisibleIndices();
		}

		public List<int> GetVisibleIndices()
		{
			return Enumerable.Range(topHiddenItems, visibleItems).ToList();
		}

		protected override void OnDestroy()
		{
			layout = null;
			layoutBridge = null;
			ScrollRect = null;
			ComponentsPool.Template = null;
			base.OnDestroy();
		}

		protected virtual void Update()
		{
			if (DataSourceSetted || DataSourceChanged)
			{
				bool dataSourceSetted = DataSourceSetted;
				DataSourceSetted = false;
				DataSourceChanged = false;
				lock (DataSource)
				{
					UpdateView();
				}
				if (dataSourceSetted)
				{
					SetScrollValue(0f);
				}
			}
			if (NeedResize)
			{
				Resize();
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			StartCoroutine(ForceRebuild());
			float fadeDuration = FadeDuration;
			FadeDuration = 0f;
			ComponentsPool.ForEach(Coloring);
			FadeDuration = fadeDuration;
		}

		private IEnumerator ForceRebuild()
		{
			yield return null;
			ForEachComponent(MarkLayoutForRebuild);
		}

		private void MarkLayoutForRebuild(ListViewItem item)
		{
			if (item != null)
			{
				LayoutRebuilder.MarkLayoutForRebuild(item.transform as RectTransform);
			}
		}

		private void SetNeedResize()
		{
			if (CanOptimize())
			{
				NeedResize = true;
			}
		}

		public override ScrollRect GetScrollRect()
		{
			return ScrollRect;
		}

		public override int GetItemsCount()
		{
			return DataSource.Count;
		}

		public override int GetItemsPerBlock()
		{
			return 1;
		}

		public override float GetItemPosition(int index)
		{
			return (float)index * GetItemSize() - GetItemSpacing();
		}

		public override int GetNearestItemIndex()
		{
			return Mathf.Clamp(Mathf.RoundToInt(GetScrollValue() / GetItemSize()), 0, DataSource.Count - 1);
		}

		protected virtual void SetStyleDefaultItem(Style style)
		{
			if (defaultItem != null)
			{
				ConvertDefaultItem().SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
			}
			if (ComponentsPool != null)
			{
				ComponentsPool.ForEachAll((ListViewStringComponent x) =>
				{
					x.SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
				});
			}
		}

		protected virtual void SetStyleColors(Style style)
		{
			backgroundColor = style.Collections.DefaultBackgroundColor;
			textColor = style.Collections.DefaultColor;
			HighlightedBackgroundColor = style.Collections.HighlightedBackgroundColor;
			HighlightedTextColor = style.Collections.HighlightedColor;
			selectedBackgroundColor = style.Collections.SelectedBackgroundColor;
			selectedTextColor = style.Collections.SelectedColor;
			ComponentsColoring(true);
		}

		protected virtual void SetStyleScrollRect(Style style)
		{
			Transform transform = ((!(scrollRect.viewport != null)) ? Container.parent : scrollRect.viewport);
			style.Collections.Viewport.ApplyTo(transform.GetComponent<Image>());
			style.HorizontalScrollbar.ApplyTo(scrollRect.horizontalScrollbar);
			style.VerticalScrollbar.ApplyTo(scrollRect.verticalScrollbar);
		}

		public virtual bool SetStyle(Style style)
		{
			SetStyleDefaultItem(style);
			SetStyleColors(style);
			SetStyleScrollRect(style);
			style.Collections.MainBackground.ApplyTo(GetComponent<Image>());
			return true;
		}
	}
}
