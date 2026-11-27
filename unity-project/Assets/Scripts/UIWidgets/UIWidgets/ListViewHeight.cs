using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ListViewHeight : ListView
	{
		protected Dictionary<string, float> Heights = new Dictionary<string, float>();

		private ListViewStringComponent defaultItemCopy;

		private RectTransform defaultItemCopyRect;

		private LayoutGroup defaultItemLayoutGroup;

		protected ListViewStringComponent DefaultItemCopy
		{
			get
			{
				if (defaultItemCopy == null)
				{
					Image image = Compatibility.Instantiate(base.DefaultItem);
					image.gameObject.SetActive(true);
					defaultItemCopy = image.GetComponent<ListViewStringComponent>();
					defaultItemCopy.transform.SetParent(base.DefaultItem.transform.parent, false);
					defaultItemCopy.gameObject.name = "DefaultItemCopy";
					defaultItemCopy.gameObject.SetActive(false);
					Utilites.FixInstantiated(base.DefaultItem, defaultItemCopy);
				}
				return defaultItemCopy;
			}
		}

		protected RectTransform DefaultItemCopyRect
		{
			get
			{
				if (defaultItemCopyRect == null)
				{
					defaultItemCopyRect = defaultItemCopy.transform as RectTransform;
				}
				return defaultItemCopyRect;
			}
		}

		protected override void SetDefaultItem(Image newDefaultItem)
		{
			if (newDefaultItem != null)
			{
				if (defaultItemCopy != null)
				{
					UnityEngine.Object.Destroy(defaultItemCopy.gameObject);
					defaultItemCopy = null;
				}
				if (defaultItemCopyRect != null)
				{
					UnityEngine.Object.Destroy(defaultItemCopyRect.gameObject);
					defaultItemCopyRect = null;
				}
			}
			base.SetDefaultItem(newDefaultItem);
		}

		protected override void CalculateMaxVisibleItems()
		{
			SetItemsHeight(DataSource);
			float height = GetScrollSize();
			maxVisibleItems = DataSource.OrderBy(GetItemHeight).TakeWhile((string x) =>
			{
				height -= Heights[x];
				return height > 0f;
			}).Count() + 2;
		}

		protected override void CalculateItemSize()
		{
			RectTransform rectTransform = base.DefaultItem.transform as RectTransform;
			ILayoutElement[] components = rectTransform.GetComponents<ILayoutElement>();
			if (ItemSize.y == 0f)
			{
				float num = components.Max((ILayoutElement x) => Mathf.Max(x.minHeight, x.preferredHeight));
				ItemSize.y = ((!(num > 0f)) ? rectTransform.rect.height : num);
			}
			if (ItemSize.x == 0f)
			{
				float num2 = components.Max((ILayoutElement x) => Mathf.Max(x.minWidth, x.preferredWidth));
				ItemSize.x = ((!(num2 > 0f)) ? rectTransform.rect.width : num2);
			}
		}

		public override void ScrollTo(int index)
		{
			if (CanOptimize())
			{
				float scrollValue = GetScrollValue();
				float num = GetScrollValue() + GetScrollSize();
				float num2 = ItemStartAt(index);
				float num3 = ItemEndAt(index) + base.LayoutBridge.GetMargin();
				if (num2 < scrollValue)
				{
					SetScrollValue(num2);
				}
				else if (num3 > num)
				{
					SetScrollValue(num3 - GetScrollSize());
				}
			}
		}

		protected override float CalculateBottomFillerSize()
		{
			if (bottomHiddenItems == 0)
			{
				return 0f;
			}
			float num = DataSource.GetRange(topHiddenItems + visibleItems, bottomHiddenItems).SumFloat(GetItemHeight);
			return Mathf.Max(0f, num + base.LayoutBridge.GetSpacing() * (float)(bottomHiddenItems - 1));
		}

		protected override float CalculateTopFillerSize()
		{
			if (topHiddenItems == 0)
			{
				return 0f;
			}
			float num = DataSource.GetRange(0, topHiddenItems).SumFloat(GetItemHeight);
			return Mathf.Max(0f, num + base.LayoutBridge.GetSpacing() * (float)(topHiddenItems - 1));
		}

		private float GetItemHeight(string item)
		{
			return Heights[item];
		}

		public override float GetItemPosition(int index)
		{
			float num = DataSource.GetRange(0, Mathf.Min(index, DataSource.Count)).SumFloat(GetItemHeight);
			return num + base.LayoutBridge.GetSpacing() * (float)index;
		}

		public override float GetItemPositionBottom(int index)
		{
			return GetItemPosition(index) + GetItemHeight(DataSource[index]) + base.LayoutBridge.GetFullMargin() - GetScrollSize();
		}

		private float ItemStartAt(int index)
		{
			float num = DataSource.GetRange(0, index).SumFloat(GetItemHeight);
			return num + base.LayoutBridge.GetSpacing() * (float)index;
		}

		private float ItemEndAt(int index)
		{
			float num = DataSource.GetRange(0, index + 1).SumFloat(GetItemHeight);
			return num + base.LayoutBridge.GetSpacing() * (float)index;
		}

		public override int Add(string item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "Item is null.");
			}
			if (!Heights.ContainsKey(item))
			{
				Heights.Add(item, CalculateItemHeight(item));
			}
			return base.Add(item);
		}

		private void SetItemsHeight(ObservableList<string> items, bool forceUpdate = true)
		{
			if (forceUpdate)
			{
				Heights.Clear();
			}
			items.Except(Heights.Keys).Distinct().ForEach((string x) =>
			{
				Heights.Add(x, CalculateItemHeight(x));
			});
		}

		public override void Resize()
		{
			SetItemsHeight(DataSource);
			base.Resize();
		}

		protected override void SetNewItems(ObservableList<string> newItems, bool updateView = true)
		{
			base.SetNewItems(newItems, updateView);
		}

		protected override void Update()
		{
			if (DataSourceSetted || DataSourceChanged)
			{
				bool dataSourceSetted = DataSourceSetted;
				DataSourceSetted = false;
				DataSourceChanged = false;
				lock (DataSource)
				{
					SetItemsHeight(DataSource);
					CalculateMaxVisibleItems();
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

		private int GetIndexByHeight(float height)
		{
			float spacing = base.LayoutBridge.GetSpacing();
			return DataSource.TakeWhile((string item, int index) =>
			{
				height -= Heights[item];
				if (index > 0)
				{
					height -= spacing;
				}
				return height >= 0f;
			}).Count();
		}

		protected override int GetLastVisibleIndex(bool strict = false)
		{
			int indexByHeight = GetIndexByHeight(GetScrollValue() + GetScrollSize());
			return (!strict) ? (indexByHeight + 2) : indexByHeight;
		}

		protected override int GetFirstVisibleIndex(bool strict = false)
		{
			int indexByHeight = GetIndexByHeight(GetScrollValue());
			if (strict)
			{
				return indexByHeight;
			}
			return Mathf.Min(indexByHeight, Mathf.Max(0, DataSource.Count - visibleItems));
		}

		private float CalculateItemHeight(string item)
		{
			if (defaultItemLayoutGroup == null)
			{
				defaultItemLayoutGroup = DefaultItemCopy.GetComponent<LayoutGroup>();
			}
			float result = 0f;
			if (defaultItemLayoutGroup != null)
			{
				DefaultItemCopy.gameObject.SetActive(true);
				DefaultItemCopy.SetData(item);
				LayoutUtilites.UpdateLayout(defaultItemLayoutGroup);
				result = LayoutUtility.GetPreferredHeight(DefaultItemCopyRect);
				DefaultItemCopy.gameObject.SetActive(false);
			}
			return result;
		}

		public override void ForEachComponent(Action<ListViewItem> func)
		{
			base.ForEachComponent(func);
			func(DefaultItemCopy);
		}

		public override int GetNearestItemIndex()
		{
			return GetIndexByHeight(GetScrollValue());
		}
	}
}
