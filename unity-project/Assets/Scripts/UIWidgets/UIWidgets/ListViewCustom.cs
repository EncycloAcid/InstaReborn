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
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class ListViewCustom<TComponent, TItem> : ListViewBase, IStylable where TComponent : ListViewItem
	{
		protected abstract class ListViewTypeBase
		{
			protected ListViewCustom<TComponent, TItem> Owner;

			protected List<ILayoutElement> layoutElements = new List<ILayoutElement>();

			public virtual bool IsTileView
			{
				get
				{
					return false;
				}
			}

			protected ListViewTypeBase(ListViewCustom<TComponent, TItem> owner)
			{
				Owner = owner;
			}

			public virtual void ResetDefaultItem()
			{
			}

			public abstract int GetMaxVisibleItems();

			public virtual Vector2 GetItemSize(bool reset = false)
			{
				TComponent defaultItem = Owner.DefaultItem;
				RectTransform rectTransform = defaultItem.transform as RectTransform;
				layoutElements.Clear();
				TComponent defaultItem2 = Owner.DefaultItem;
				Compatibility.GetComponents(defaultItem2.gameObject, layoutElements);
				Vector2 itemSize = Owner.ItemSize;
				if (itemSize.y == 0f || reset)
				{
					float a = layoutElements.Max((ILayoutElement x) => Mathf.Max(x.minHeight, x.preferredHeight));
					itemSize.y = Mathf.Max(a, rectTransform.rect.height);
				}
				if (itemSize.x == 0f || reset)
				{
					float a2 = layoutElements.Max((ILayoutElement x) => Mathf.Max(x.minWidth, x.preferredWidth));
					itemSize.x = Mathf.Max(a2, rectTransform.rect.width);
				}
				return itemSize;
			}

			public abstract float CalculateTopFillerSize();

			public abstract float CalculateBottomFillerSize();

			public abstract int GetFirstVisibleIndex(bool strict = false);

			public abstract int GetLastVisibleIndex(bool strict = false);

			public abstract float GetItemPosition(int index);

			public abstract float GetItemPositionMiddle(int index);

			public abstract float GetItemPositionBottom(int index);

			public virtual void CalculateItemsSizes(ObservableList<TItem> items, bool forceUpdate = true)
			{
			}

			public virtual void AddCallback(ListViewItem item)
			{
			}

			public virtual void RemoveCallback(ListViewItem item)
			{
			}

			public virtual void ForEachComponent(Action<ListViewItem> func)
			{
			}

			public abstract int GetNearestIndex(Vector2 point);

			public abstract int GetNearestItemIndex();

			public abstract float ListSize();

			public virtual int GetBlockIndex(int index)
			{
				return index;
			}

			public virtual int GetItemsPerBlock()
			{
				return 1;
			}

			public virtual bool CanVirtualize()
			{
				bool flag = Owner.scrollRect != null;
				LayoutGroup layoutGroup = ((!(Owner.Container != null)) ? null : ((!(Owner.layout != null)) ? Owner.Container.GetComponent<LayoutGroup>() : Owner.layout));
				bool flag2 = (bool)layoutGroup && (layoutGroup is EasyLayout || layoutGroup is HorizontalOrVerticalLayoutGroup);
				return flag && flag2;
			}

			public virtual void OnItemMove(AxisEventData eventData, ListViewItem item)
			{
				if (!Owner.Navigation)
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
						Owner.SelectComponentByIndex(item.Index - 1);
					}
					break;
				case MoveDirection.Down:
					if (Owner.IsValid(item.Index + 1))
					{
						Owner.SelectComponentByIndex(item.Index + 1);
					}
					break;
				}
			}

			public virtual void ValidateContentSize()
			{
			}
		}

		protected class ListViewTypeFixed : ListViewTypeBase
		{
			public ListViewTypeFixed(ListViewCustom<TComponent, TItem> owner)
				: base(owner)
			{
			}

			protected float GetItemSize()
			{
				return (!Owner.IsHorizontal()) ? (Owner.ItemSize.y + Owner.LayoutBridge.GetSpacing()) : (Owner.ItemSize.x + Owner.LayoutBridge.GetSpacing());
			}

			public override float CalculateTopFillerSize()
			{
				if (Owner.topHiddenItems == 0)
				{
					return 0f;
				}
				float num = (float)Owner.topHiddenItems * GetItemSize();
				return (!Owner.LoopedListAvailable) ? Mathf.Max(0f, num) : num;
			}

			public override float CalculateBottomFillerSize()
			{
				return Mathf.Max(0f, (float)(Owner.DataSource.Count - Owner.DisplayedIndicesLast - 1) * GetItemSize());
			}

			public override int GetFirstVisibleIndex(bool strict = false)
			{
				int num = ((!strict) ? Mathf.FloorToInt(Owner.GetScrollValue() / GetItemSize()) : Mathf.CeilToInt(Owner.GetScrollValue() / GetItemSize()));
				if (Owner.LoopedListAvailable)
				{
					return num;
				}
				num = Mathf.Max(0, num);
				if (strict)
				{
					return num;
				}
				return Mathf.Min(num, Mathf.Max(0, Owner.DataSource.Count - Owner.visibleItems));
			}

			public override int GetLastVisibleIndex(bool strict = false)
			{
				float num = Owner.GetScrollValue() + Owner.GetScrollSize();
				int num2 = ((!strict) ? Mathf.CeilToInt(num / GetItemSize()) : Mathf.FloorToInt(num / GetItemSize()));
				return num2 - 1;
			}

			public override float GetItemPosition(int index)
			{
				int blockIndex = Owner.GetBlockIndex(index);
				return (float)blockIndex * GetItemSize();
			}

			public override float GetItemPositionMiddle(int index)
			{
				return GetItemPosition(index) - Owner.GetScrollSize() / 2f + GetItemSize() / 2f;
			}

			public override float GetItemPositionBottom(int index)
			{
				return GetItemPosition(index) + GetItemSize() + Owner.LayoutBridge.GetMargin() - Owner.GetScrollSize();
			}

			public override int GetMaxVisibleItems()
			{
				int a = ((!Owner.IsHorizontal()) ? Mathf.CeilToInt(Owner.ScrollRectSize.y / Owner.ItemSize.y) : Mathf.CeilToInt(Owner.ScrollRectSize.x / Owner.ItemSize.x));
				return Mathf.Max(a, 1) + 1;
			}

			public override int GetNearestIndex(Vector2 point)
			{
				if (Owner.IsSortEnabled())
				{
					return -1;
				}
				float num = ((!Owner.IsHorizontal()) ? (0f - point.y) : point.x);
				int a = Mathf.RoundToInt(num / GetItemSize());
				return Mathf.Min(a, Owner.DataSource.Count);
			}

			public override int GetNearestItemIndex()
			{
				return Mathf.Clamp(Mathf.RoundToInt(Owner.GetScrollValue() / GetItemSize()), 0, Owner.DataSource.Count - 1);
			}

			public override float ListSize()
			{
				if (Owner.DataSource.Count == 0)
				{
					return 0f;
				}
				int num = Mathf.CeilToInt((float)Owner.DataSource.Count / (float)Owner.GetItemsPerBlock());
				return (float)num * GetItemSize() - Owner.LayoutBridge.GetSpacing();
			}

			public override void ValidateContentSize()
			{
				float itemSpacingX = Owner.GetItemSpacingX();
				float itemSpacingY = Owner.GetItemSpacingY();
				float num = Owner.ScrollRectSize.y + itemSpacingY - Owner.LayoutBridge.GetFullMarginY();
				float num2 = Owner.ScrollRectSize.x + itemSpacingX - Owner.LayoutBridge.GetFullMarginX();
				int b;
				if (Owner.IsHorizontal())
				{
					b = Mathf.FloorToInt(num / (Owner.ItemSize.y + itemSpacingY));
					b = Mathf.Max(1, b);
					b = Owner.LayoutBridge.RowsConstraint(b);
				}
				else
				{
					b = Mathf.FloorToInt(num2 / (Owner.ItemSize.x + itemSpacingX));
					b = Mathf.Max(1, b);
					b = Owner.LayoutBridge.ColumnsConstraint(b);
				}
				if (b <= 1)
				{
				}
			}
		}

		protected class ListViewTypeSize : ListViewTypeBase
		{
			protected readonly Dictionary<TItem, Vector2> ItemSizes = new Dictionary<TItem, Vector2>();

			protected LayoutGroup DefaultItemLayoutGroup;

			protected LayoutGroup DefaultItemLayout;

			protected LayoutGroup[] DefaultItemNestedLayouts;

			private TComponent defaultItemCopy;

			private RectTransform defaultItemCopyRect;

			protected TComponent DefaultItemCopy
			{
				get
				{
					if (defaultItemCopy == null)
					{
						defaultItemCopy = Compatibility.Instantiate(Owner.DefaultItem);
						Transform transform = defaultItemCopy.transform;
						TComponent defaultItem = Owner.DefaultItem;
						transform.SetParent(defaultItem.transform.parent, false);
						defaultItemCopy.gameObject.name = "DefaultItemCopy";
						defaultItemCopy.gameObject.SetActive(false);
						Utilites.FixInstantiated(Owner.DefaultItem, defaultItemCopy);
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

			public ListViewTypeSize(ListViewCustom<TComponent, TItem> owner)
				: base(owner)
			{
			}

			public override void ResetDefaultItem()
			{
				if (defaultItemCopy != null)
				{
					UnityEngine.Object.Destroy(defaultItemCopy.gameObject);
					defaultItemCopy = (TComponent)null;
				}
				if (defaultItemCopyRect != null)
				{
					UnityEngine.Object.Destroy(defaultItemCopyRect.gameObject);
					defaultItemCopyRect = null;
				}
			}

			public override int GetMaxVisibleItems()
			{
				CalculateItemsSizes(Owner.DataSource, false);
				return GetMaxVisibleItems(Owner.DataSource);
			}

			protected virtual int GetMaxVisibleItems(ObservableList<TItem> items)
			{
				float size = Owner.GetScrollSize();
				return items.OrderBy(GetItemSize).TakeWhile((TItem x) =>
				{
					size -= GetItemSize(x);
					return size > 0f;
				}).Count() + 2;
			}

			protected float GetItemSize(int index)
			{
				return GetItemSize(Owner.DataSource[index]);
			}

			protected float GetItemSize(TItem item)
			{
				return (!Owner.IsHorizontal()) ? ItemSizes[item].y : ItemSizes[item].x;
			}

			public override float CalculateTopFillerSize()
			{
				return GetItemsSize(0, Owner.topHiddenItems);
			}

			public override float CalculateBottomFillerSize()
			{
				int displayedIndicesLast = Owner.DisplayedIndicesLast;
				return (displayedIndicesLast >= 0) ? GetItemsSize(displayedIndicesLast, Owner.DataSource.Count - displayedIndicesLast - 1) : 0f;
			}

			public override int GetFirstVisibleIndex(bool strict = false)
			{
				int num = Mathf.Max(0, GetIndexAtPosition(Owner.GetScrollValue()));
				if (Owner.LoopedListAvailable)
				{
					return num;
				}
				if (strict)
				{
					return num;
				}
				return Mathf.Min(num, Mathf.Max(0, Owner.DataSource.Count - Owner.visibleItems));
			}

			public override int GetLastVisibleIndex(bool strict = false)
			{
				int indexAtPosition = GetIndexAtPosition(Owner.GetScrollValue() + Owner.GetScrollSize());
				return (!strict) ? (indexAtPosition + 2) : indexAtPosition;
			}

			protected float GetItemsSize(int start, int count)
			{
				if (count == 0)
				{
					return 0f;
				}
				IEnumerable<int> source = Enumerable.Range(start, (!Owner.LoopedListAvailable) ? Mathf.Min(count, Owner.DataSource.Count - start) : count);
				float num = source.Select((int x) => Owner.DataSource[Owner.VisibleIndex2ItemIndex(x)]).SumFloat(GetItemSize);
				return Mathf.Max(0f, num + Owner.LayoutBridge.GetSpacing() * (float)(count - 1));
			}

			public override float GetItemPosition(int index)
			{
				float num = Owner.DataSource.GetRange(0, Mathf.Min(index, Owner.DataSource.Count)).SumFloat(GetItemSize);
				return num + Owner.LayoutBridge.GetSpacing() * (float)index;
			}

			public override float GetItemPositionMiddle(int index)
			{
				return GetItemPosition(index) - Owner.GetScrollSize() / 2f + GetItemSize(index) / 2f;
			}

			public override float GetItemPositionBottom(int index)
			{
				return GetItemPosition(index) + GetItemSize(index) + Owner.LayoutBridge.GetMargin() - Owner.GetScrollSize();
			}

			public override void CalculateItemsSizes(ObservableList<TItem> items, bool forceUpdate = true)
			{
				ItemSizes.Keys.Except(items).ToArray().ForEach((TItem x) =>
				{
					ItemSizes.Remove(x);
				});
				TComponent val = DefaultItemCopy;
				val.gameObject.SetActive(true);
				if (DefaultItemLayout == null)
				{
					TComponent val2 = DefaultItemCopy;
					DefaultItemLayout = val2.GetComponent<LayoutGroup>();
					TComponent val3 = DefaultItemCopy;
					DefaultItemNestedLayouts = val3.GetComponentsInChildren<LayoutGroup>();
					Array.Reverse(DefaultItemNestedLayouts);
				}
				if (forceUpdate)
				{
					items.ForEach((TItem x) =>
					{
						ItemSizes[x] = CalculateComponentSize(x);
					});
				}
				else
				{
					items.Except(ItemSizes.Keys).ForEach((TItem x) =>
					{
						ItemSizes[x] = CalculateComponentSize(x);
					});
				}
				TComponent val4 = DefaultItemCopy;
				val4.gameObject.SetActive(false);
			}

			private int GetIndexAtPosition(float position)
			{
				float spacing = Owner.LayoutBridge.GetSpacing();
				return Owner.DataSource.TakeWhile((TItem item, int index) =>
				{
					position -= GetItemSize(item);
					if (index > 0)
					{
						position -= spacing;
					}
					return position >= 0f;
				}).Count();
			}

			protected virtual Vector2 CalculateComponentSize(TItem item)
			{
				if (DefaultItemLayout == null)
				{
					return Owner.ItemSize;
				}
				Owner.SetData(DefaultItemCopy, item);
				DefaultItemNestedLayouts.ForEach(LayoutUtilites.UpdateLayout);
				LayoutUtilites.UpdateLayout(DefaultItemLayout);
				return new Vector2(LayoutUtility.GetPreferredWidth(DefaultItemCopyRect), LayoutUtility.GetPreferredHeight(DefaultItemCopyRect));
			}

			public override void AddCallback(ListViewItem item)
			{
				item.onResize.AddListener(OnItemSizeChanged);
			}

			public override void RemoveCallback(ListViewItem item)
			{
				item.onResize.RemoveListener(OnItemSizeChanged);
			}

			protected void OnItemSizeChanged(int index, Vector2 size)
			{
				UpdateItemSize(index, size);
			}

			protected virtual bool UpdateItemSize(int index, Vector2 newSize)
			{
				if (index < 0)
				{
					return false;
				}
				Vector2 vector = ItemSizes[Owner.DataSource[index]];
				if (vector == newSize)
				{
					return false;
				}
				ItemSizes[Owner.DataSource[index]] = newSize;
				if (GetMaxVisibleItems(Owner.DataSource) > Owner.maxVisibleItems)
				{
					Owner.NeedResize = true;
				}
				else
				{
					Owner.ScrollUpdate();
				}
				return true;
			}

			public override void ForEachComponent(Action<ListViewItem> func)
			{
				func(DefaultItemCopy);
			}

			public override int GetNearestIndex(Vector2 point)
			{
				if (Owner.IsSortEnabled())
				{
					return -1;
				}
				float num = ((!Owner.IsHorizontal()) ? (0f - point.y) : point.x);
				int num2 = GetIndexAtPosition(num);
				if (num2 != Owner.DataSource.Count - 1)
				{
					float itemsSize = GetItemsSize(0, num2);
					float num3 = num - itemsSize;
					float num4 = num - (itemsSize + GetItemSize(num2 + 1) + Owner.LayoutBridge.GetSpacing());
					if (num4 < num3)
					{
						num2++;
					}
				}
				return Mathf.Min(num2, Owner.DataSource.Count - 1);
			}

			public override int GetNearestItemIndex()
			{
				return GetIndexAtPosition(Owner.GetScrollValue());
			}

			public override float ListSize()
			{
				if (Owner.DataSource.Count == 0)
				{
					return 0f;
				}
				float num = 0f;
				foreach (TItem item in (IEnumerable<TItem>)Owner.DataSource)
				{
					num += GetItemSize(item);
				}
				return num + (float)Owner.DataSource.Count * Owner.LayoutBridge.GetSpacing() - Owner.LayoutBridge.GetSpacing();
			}
		}

		protected class TileViewTypeFixed : ListViewTypeFixed
		{
			protected int ItemsPerRow;

			protected int ItemsPerColumn;

			public override bool IsTileView
			{
				get
				{
					return true;
				}
			}

			public TileViewTypeFixed(ListViewCustom<TComponent, TItem> owner)
				: base(owner)
			{
			}

			protected int GetBlocksCount(int items)
			{
				return (items >= 0) ? Mathf.CeilToInt((float)items / (float)GetItemsPerBlock()) : Mathf.FloorToInt((float)items / (float)GetItemsPerBlock());
			}

			public override int GetMaxVisibleItems()
			{
				float itemSpacingX = Owner.GetItemSpacingX();
				float itemSpacingY = Owner.GetItemSpacingY();
				float num = Owner.ScrollRectSize.x + itemSpacingX - Owner.LayoutBridge.GetFullMarginX();
				float num2 = Owner.ScrollRectSize.y + itemSpacingY - Owner.LayoutBridge.GetFullMarginY();
				if (Owner.IsHorizontal())
				{
					ItemsPerRow = Mathf.CeilToInt(num / (Owner.ItemSize.x + itemSpacingX)) + 1;
					ItemsPerRow = Mathf.Max(2, ItemsPerRow);
					ItemsPerColumn = Mathf.FloorToInt(num2 / (Owner.ItemSize.y + itemSpacingY));
					ItemsPerColumn = Mathf.Max(1, ItemsPerColumn);
					ItemsPerColumn = Owner.LayoutBridge.RowsConstraint(ItemsPerColumn);
				}
				else
				{
					ItemsPerRow = Mathf.FloorToInt(num / (Owner.ItemSize.x + itemSpacingX));
					ItemsPerRow = Mathf.Max(1, ItemsPerRow);
					ItemsPerRow = Owner.LayoutBridge.ColumnsConstraint(ItemsPerRow);
					ItemsPerColumn = Mathf.CeilToInt(num2 / (Owner.ItemSize.y + itemSpacingY)) + 1;
					ItemsPerColumn = Mathf.Max(2, ItemsPerColumn);
				}
				return ItemsPerRow * ItemsPerColumn;
			}

			public override int GetFirstVisibleIndex(bool strict = false)
			{
				int num = base.GetFirstVisibleIndex(strict) * GetItemsPerBlock();
				if (num > Owner.DataSource.Count - 1)
				{
					num = Owner.DataSource.Count - 2;
				}
				return Mathf.Max(0, num);
			}

			public override int GetLastVisibleIndex(bool strict = false)
			{
				return (base.GetLastVisibleIndex(strict) + 1) * GetItemsPerBlock() - 1;
			}

			public override float CalculateBottomFillerSize()
			{
				int displayedIndicesLast = Owner.DisplayedIndicesLast;
				int num = ((displayedIndicesLast >= 0) ? GetBlocksCount(Owner.DataSource.Count - displayedIndicesLast - 1) : 0);
				return (num != 0) ? ((float)num * GetItemSize()) : 0f;
			}

			public override float CalculateTopFillerSize()
			{
				int blocksCount = GetBlocksCount(Owner.topHiddenItems);
				if (blocksCount == 0)
				{
					return 0f;
				}
				return (float)blocksCount * GetItemSize();
			}

			public override int GetNearestIndex(Vector2 point)
			{
				if (Owner.IsSortEnabled())
				{
					return -1;
				}
				float num = ((!Owner.IsHorizontal()) ? (0f - point.y) : point.x);
				int num2 = Mathf.FloorToInt(num / GetItemSize());
				float num3 = ((!Owner.IsHorizontal()) ? point.x : (0f - point.y));
				float num4 = ((!Owner.IsHorizontal()) ? (Owner.ItemSize.x + Owner.GetItemSpacingX()) : (Owner.ItemSize.y + Owner.GetItemSpacingY()));
				int num5 = Mathf.FloorToInt(num3 / num4);
				return num2 * GetItemsPerBlock() + num5;
			}

			public override int GetNearestItemIndex()
			{
				return base.GetNearestItemIndex() * GetItemsPerBlock();
			}

			public override int GetItemsPerBlock()
			{
				return (!Owner.IsHorizontal()) ? ItemsPerRow : ItemsPerColumn;
			}

			public override int GetBlockIndex(int index)
			{
				return Mathf.FloorToInt((float)index / (float)GetItemsPerBlock());
			}

			public override bool CanVirtualize()
			{
				bool flag = Owner.scrollRect != null;
				LayoutGroup layoutGroup = ((!(Owner.Container != null)) ? null : ((!(Owner.layout != null)) ? Owner.Container.GetComponent<LayoutGroup>() : Owner.layout));
				bool flag2 = layoutGroup is EasyLayout;
				return flag && flag2;
			}

			public override void OnItemMove(AxisEventData eventData, ListViewItem item)
			{
				if (!Owner.Navigation)
				{
					return;
				}
				int num = item.Index % GetItemsPerBlock();
				switch (eventData.moveDir)
				{
				case MoveDirection.Left:
					if (num > 0)
					{
						Owner.SelectComponentByIndex(item.Index - 1);
					}
					break;
				case MoveDirection.Right:
					if (num < GetItemsPerBlock() - 1)
					{
						Owner.SelectComponentByIndex(item.Index + 1);
					}
					break;
				case MoveDirection.Up:
				{
					int index2 = item.Index - GetItemsPerBlock();
					if (Owner.IsValid(index2))
					{
						Owner.SelectComponentByIndex(index2);
					}
					break;
				}
				case MoveDirection.Down:
				{
					int index = item.Index + GetItemsPerBlock();
					if (Owner.IsValid(index))
					{
						Owner.SelectComponentByIndex(index);
					}
					break;
				}
				}
			}

			public override void ValidateContentSize()
			{
			}
		}

		protected class TileViewTypeSize : ListViewTypeSize
		{
			protected readonly List<float> BlockSizes = new List<float>();

			protected int ItemsPerRow;

			protected int ItemsPerColumn;

			public override bool IsTileView
			{
				get
				{
					return true;
				}
			}

			public TileViewTypeSize(ListViewCustom<TComponent, TItem> owner)
				: base(owner)
			{
			}

			public override bool CanVirtualize()
			{
				bool flag = Owner.scrollRect != null;
				LayoutGroup layoutGroup = ((!(Owner.Container != null)) ? null : ((!(Owner.layout != null)) ? Owner.Container.GetComponent<LayoutGroup>() : Owner.layout));
				bool flag2 = layoutGroup is EasyLayout;
				return flag && flag2;
			}

			public override int GetMaxVisibleItems()
			{
				CalculateItemsSizes(Owner.DataSource, false);
				return GetMaxVisibleItems(Owner.DataSource);
			}

			protected override int GetMaxVisibleItems(ObservableList<TItem> items)
			{
				float num = ((ItemSizes.Count <= 0) ? 1f : ItemSizes.Values.Min((Vector2 x) => x.x));
				float num2 = ((ItemSizes.Count <= 0) ? 1f : ItemSizes.Values.Min((Vector2 x) => x.y));
				float itemSpacingX = Owner.GetItemSpacingX();
				float itemSpacingY = Owner.GetItemSpacingY();
				float num3 = Owner.ScrollRectSize.y + itemSpacingY - Owner.LayoutBridge.GetFullMarginY();
				float num4 = Owner.ScrollRectSize.x + itemSpacingX - Owner.LayoutBridge.GetFullMarginX();
				if (Owner.IsHorizontal())
				{
					ItemsPerColumn = Mathf.FloorToInt(num3 / (num2 + itemSpacingY));
					ItemsPerColumn = Mathf.Max(1, ItemsPerColumn);
					ItemsPerColumn = Owner.LayoutBridge.ColumnsConstraint(ItemsPerColumn);
					CalculateBlockSizes(ItemsPerColumn);
					ItemsPerRow = RequiredBlocksCount(num4) + 1;
					ItemsPerRow = Mathf.Max(2, ItemsPerRow);
				}
				else
				{
					ItemsPerRow = Mathf.FloorToInt(num4 / (num + itemSpacingX));
					ItemsPerRow = Mathf.Max(1, ItemsPerRow);
					ItemsPerRow = Owner.LayoutBridge.RowsConstraint(ItemsPerRow);
					CalculateBlockSizes(ItemsPerRow);
					ItemsPerColumn = RequiredBlocksCount(num3) + 1;
					ItemsPerColumn = Mathf.Max(2, ItemsPerColumn);
				}
				return ItemsPerRow * ItemsPerColumn;
			}

			protected int RequiredBlocksCount(float total)
			{
				float spacing = Owner.LayoutBridge.GetSpacing();
				return BlockSizes.OrderBy((float x) => x).TakeWhile((float size, int index) =>
				{
					total -= size;
					if (index > 0)
					{
						total -= spacing;
					}
					return total >= 0f;
				}).Count() + 1;
			}

			protected void CalculateBlockSizes(int perBlock)
			{
				BlockSizes.Clear();
				int num = Mathf.CeilToInt((float)Owner.DataSource.Count / (float)perBlock);
				for (int i = 0; i < num; i++)
				{
					float num2 = GetItemSize(Owner.DataSource[i * perBlock]);
					for (int j = i * perBlock + 1; j < (i + 1) * perBlock && j != Owner.DataSource.Count; j++)
					{
						num2 = Mathf.Max(num2, GetItemSize(Owner.DataSource[j]));
					}
					BlockSizes.Add(num2);
				}
			}

			public override float CalculateTopFillerSize()
			{
				return GetBlocksSize(0, Owner.topHiddenItems);
			}

			public override float CalculateBottomFillerSize()
			{
				int num = Owner.DisplayedIndicesLast + 1;
				return (num > 0) ? GetBlocksSize(num, Owner.DataSource.Count - num) : 0f;
			}

			protected int GetBlocksCount(int items)
			{
				return (items >= 0) ? Mathf.CeilToInt((float)items / (float)GetItemsPerBlock()) : Mathf.FloorToInt((float)items / (float)GetItemsPerBlock());
			}

			protected virtual int VisibleBlockIndex2BlockIndex(int index)
			{
				return index % BlockSizes.Count;
			}

			protected float GetBlocksSize(int start, int count)
			{
				int num = 0;
				int num2 = 0;
				if (count < 0)
				{
					num = GetBlocksCount(count);
					num2 = 0;
				}
				else
				{
					num = GetBlocksCount(start);
					num2 = GetBlocksCount(start + count);
				}
				int num3 = num2 - num;
				float num4 = 0f;
				for (int i = num; i < num2; i++)
				{
					num4 += BlockSizes[VisibleBlockIndex2BlockIndex(i)];
				}
				num4 += Owner.LayoutBridge.GetSpacing() * (float)(num3 - 1);
				if (count < 0)
				{
					num4 = 0f - num4;
				}
				return (!Owner.LoopedListAvailable) ? Mathf.Max(0f, num4) : num4;
			}

			public override int GetBlockIndex(int index)
			{
				return Mathf.FloorToInt((float)index / (float)GetItemsPerBlock());
			}

			public override float GetItemPosition(int index)
			{
				int blockIndex = GetBlockIndex(index);
				return BlockSizes.GetRange(0, blockIndex).SumFloat() + Owner.LayoutBridge.GetSpacing() * (float)blockIndex;
			}

			public override float GetItemPositionMiddle(int index)
			{
				float itemPosition = GetItemPosition(index);
				float itemPositionBottom = GetItemPositionBottom(index);
				return itemPosition + (itemPositionBottom - itemPosition) / 2f;
			}

			public override float GetItemPositionBottom(int index)
			{
				int num = Mathf.Min(GetBlockIndex(index) + 1, BlockSizes.Count);
				return BlockSizes.GetRange(0, num).SumFloat() + Owner.LayoutBridge.GetSpacing() * (float)(num - 1) + Owner.LayoutBridge.GetMargin() - Owner.GetScrollSize();
			}

			private int GetIndexAtPosition(float total_size)
			{
				float spacing = Owner.LayoutBridge.GetSpacing();
				int num = 0;
				if (total_size >= 0f)
				{
					num = BlockSizes.TakeWhile((float size, int index) =>
					{
						total_size -= size;
						if (index > 0)
						{
							total_size -= spacing;
						}
						return total_size >= 0f;
					}).Count();
				}
				else
				{
					total_size = 0f - total_size;
					for (int num2 = BlockSizes.Count - 1; num2 >= 0; num2--)
					{
						total_size -= BlockSizes[num2];
						if (num2 > 0)
						{
							total_size -= spacing;
						}
						num--;
						if (total_size < 0f)
						{
							break;
						}
					}
				}
				return num * GetItemsPerBlock();
			}

			public override int GetFirstVisibleIndex(bool strict = false)
			{
				return Mathf.Max(0, GetIndexAtPosition(Owner.GetScrollValue()));
			}

			public override int GetLastVisibleIndex(bool strict = false)
			{
				int indexAtPosition = GetIndexAtPosition(Owner.GetScrollValue() + Owner.GetScrollSize());
				return (!strict) ? (indexAtPosition + GetItemsPerBlock()) : indexAtPosition;
			}

			public override int GetNearestIndex(Vector2 point)
			{
				if (Owner.IsSortEnabled())
				{
					return -1;
				}
				float total_size = ((!Owner.IsHorizontal()) ? (0f - point.y) : point.x);
				int indexAtPosition = GetIndexAtPosition(total_size);
				float num = ((!Owner.IsHorizontal()) ? point.x : (0f - point.y));
				float spacing = Owner.LayoutBridge.GetSpacing();
				int num2 = Mathf.Min(Owner.DataSource.Count, indexAtPosition + GetItemsPerBlock());
				for (int i = indexAtPosition; i < num2; i++)
				{
					num -= GetItemSize(Owner.DataSource[i]);
					if (i > 0)
					{
						num -= spacing;
					}
					if (num < 0f)
					{
						return i - 1;
					}
				}
				return Mathf.Min(Owner.DataSource.Count, indexAtPosition);
			}

			public override int GetItemsPerBlock()
			{
				return (!Owner.IsHorizontal()) ? ItemsPerRow : ItemsPerColumn;
			}

			public override float ListSize()
			{
				if (Owner.DataSource.Count == 0)
				{
					return 0f;
				}
				return BlockSizes.Sum() + (float)BlockSizes.Count * Owner.LayoutBridge.GetSpacing() - Owner.LayoutBridge.GetSpacing();
			}
		}

		[SerializeField]
		protected ListViewType listType;

		[SerializeField]
		protected List<TItem> customItems = new List<TItem>();

		protected ObservableList<TItem> dataSource;

		protected bool DataSourceSetted;

		protected bool DataSourceChanged;

		[SerializeField]
		[FormerlySerializedAs("DefaultItem")]
		private TComponent defaultItem;

		protected ListViewComponentPool<TComponent, TItem> ComponentsPool = new ListViewComponentPool<TComponent, TItem>();

		protected List<int> DisplayedIndices = new List<int>();

		[SerializeField]
		public bool LimitScrollValue = true;

		[SerializeField]
		[FormerlySerializedAs("Sort")]
		private bool sort = true;

		private Func<IEnumerable<TItem>, IEnumerable<TItem>> sortFunc;

		[DataBindEvent(new string[] { "SelectedItem", "SelectedItems" })]
		public ListViewCustomEvent OnSelectObject = new ListViewCustomEvent();

		[DataBindEvent(new string[] { "SelectedItem", "SelectedItems" })]
		public ListViewCustomEvent OnDeselectObject = new ListViewCustomEvent();

		public ListViewCustomEvent OnPointerEnterObject = new ListViewCustomEvent();

		public ListViewCustomEvent OnPointerExitObject = new ListViewCustomEvent();

		public UnityEvent OnUpdateView = new UnityEvent();

		[SerializeField]
		private Color defaultBackgroundColor = Color.white;

		[SerializeField]
		private Color defaultColor = Color.black;

		[SerializeField]
		public Color HighlightedBackgroundColor = new Color(203f, 230f, 244f, 255f);

		[SerializeField]
		public Color HighlightedColor = Color.black;

		[SerializeField]
		private Color selectedBackgroundColor = new Color(53f, 83f, 227f, 255f);

		[SerializeField]
		private Color selectedColor = Color.black;

		[SerializeField]
		public float FadeDuration;

		[SerializeField]
		protected ScrollRect scrollRect;

		private ListViewTypeBase listRenderer;

		protected Vector2 ItemSize;

		protected Vector2 ScrollRectSize;

		protected int maxVisibleItems;

		protected int visibleItems;

		protected int topHiddenItems;

		protected int bottomHiddenItems;

		[SerializeField]
		protected ListViewDirection direction = ListViewDirection.Vertical;

		[SerializeField]
		[FormerlySerializedAs("_setContentSizeFitter")]
		protected bool setContentSizeFitter = true;

		[NonSerialized]
		private bool isListViewCustomInited;

		protected LayoutGroup layout;

		protected HashSet<TItem> SelectedItemsCache = new HashSet<TItem>();

		private ILayoutBridge layoutBridge;

		[SerializeField]
		public bool ScrollUnscaledTime = true;

		[SerializeField]
		[Tooltip("Requirements: start value should be less than end value; Recommended start value = 0; end value = 1;")]
		public AnimationCurve ScrollMovement = AnimationCurve.EaseInOut(0f, 0f, 0.25f, 1f);

		protected IEnumerator ScrollCoroutine;

		protected Thread MainThread;

		protected bool CanSetData;

		[SerializeField]
		[Tooltip("Center the list items if all items visible.")]
		protected bool centerTheItems;

		[SerializeField]
		protected bool loopedList;

		[SerializeField]
		protected bool KeepSelection = true;

		public UnityEvent OnStartScrolling = new UnityEvent();

		public UnityEvent OnEndScrolling = new UnityEvent();

		public float EndScrollDelay = 0.3f;

		protected bool Scrolling;

		protected float LastScrollingTime;

		protected bool NeedResize;

		public ListViewType ListType
		{
			get
			{
				return listType;
			}
			set
			{
				listType = value;
				listRenderer = null;
				if (isListViewCustomInited)
				{
					SetDefaultItem(defaultItem);
				}
			}
		}

		[DataBindField]
		public virtual ObservableList<TItem> DataSource
		{
			get
			{
				if (dataSource == null)
				{
					dataSource = new ObservableList<TItem>(customItems);
					dataSource.OnChange += UpdateItems;
					customItems = null;
				}
				return dataSource;
			}
			set
			{
				if (!isListViewCustomInited)
				{
					Init();
				}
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

		public TComponent DefaultItem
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
		public TItem SelectedItem
		{
			get
			{
				if (base.SelectedIndex == -1)
				{
					return default(TItem);
				}
				return DataSource[base.SelectedIndex];
			}
		}

		[DataBindField]
		public List<TItem> SelectedItems
		{
			get
			{
				return base.SelectedIndices.Convert(GetDataItem);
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
				if (sort && isListViewCustomInited)
				{
					UpdateItems();
				}
			}
		}

		public Func<IEnumerable<TItem>, IEnumerable<TItem>> SortFunc
		{
			get
			{
				return sortFunc;
			}
			set
			{
				sortFunc = value;
				if (Sort && isListViewCustomInited)
				{
					UpdateItems();
				}
			}
		}

		public Color DefaultBackgroundColor
		{
			get
			{
				return defaultBackgroundColor;
			}
			set
			{
				defaultBackgroundColor = value;
				ComponentsColoring(true);
			}
		}

		public Color DefaultColor
		{
			get
			{
				return defaultColor;
			}
			set
			{
				defaultColor = value;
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

		public Color SelectedColor
		{
			get
			{
				return selectedColor;
			}
			set
			{
				selectedColor = value;
				ComponentsColoring(true);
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
					scrollRect.onValueChanged.RemoveListener(OnScrollRectUpdate);
				}
				scrollRect = value;
				if (scrollRect != null)
				{
					ResizeListener orAddComponent = Utilites.GetOrAddComponent<ResizeListener>(scrollRect);
					orAddComponent.OnResize.AddListener(SetNeedResize);
					scrollRect.onValueChanged.AddListener(OnScrollRectUpdate);
					ScrollRectSize = (scrollRect.transform as RectTransform).rect.size;
				}
			}
		}

		protected ListViewTypeBase ListRenderer
		{
			get
			{
				if (listRenderer == null)
				{
					listRenderer = GetRenderer(ListType);
				}
				return listRenderer;
			}
			set
			{
				listRenderer = value;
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
				SetDirection(value, isListViewCustomInited);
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
						EasyLayout obj = layout as EasyLayout;
						TComponent val = DefaultItem;
						layoutBridge = new EasyLayoutBridge(obj, val.transform as RectTransform, setContentSizeFitter);
						layoutBridge.IsHorizontal = IsHorizontal();
					}
					else if (layout is HorizontalOrVerticalLayoutGroup)
					{
						HorizontalOrVerticalLayoutGroup obj2 = layout as HorizontalOrVerticalLayoutGroup;
						TComponent val2 = DefaultItem;
						layoutBridge = new StandardLayoutBridge(obj2, val2.transform as RectTransform, setContentSizeFitter);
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
				if (isListViewCustomInited)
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
				return LoopedList && !ListRenderer.IsTileView && CanOptimize() && GetScrollSize() < ListSize();
			}
		}

		[Obsolete("Use DataSource instead.")]
		public new List<TItem> Items
		{
			get
			{
				return new List<TItem>(DataSource);
			}
			set
			{
				DataSource = new ObservableList<TItem>(value);
			}
		}

		public override void Init()
		{
			if (!isListViewCustomInited)
			{
				isListViewCustomInited = true;
				MainThread = Thread.CurrentThread;
				base.Init();
				base.Items = new List<ListViewItem>();
				SelectedItemsCache.Clear();
				SelectedItems.ForEach((TItem x) =>
				{
					SelectedItemsCache.Add(x);
				});
				SetItemIndices = false;
				DestroyGameObjects = false;
				CanSetData = DefaultItem is IViewData<TItem>;
				TComponent val = DefaultItem;
				val.gameObject.SetActive(true);
				ComponentsPool.Owner = this;
				ComponentsPool.Container = Container;
				ComponentsPool.CallbackAdd = AddCallback;
				ComponentsPool.CallbackRemove = RemoveCallback;
				ComponentsPool.Template = DefaultItem;
				if (CanOptimize())
				{
					ScrollRect = scrollRect;
					CalculateItemSize();
					CalculateMaxVisibleItems();
				}
				SetContentSizeFitter = setContentSizeFitter;
				TComponent val2 = DefaultItem;
				val2.gameObject.SetActive(false);
				SetDirection(direction, false);
				UpdateItems();
			}
		}

		protected virtual ListViewTypeBase GetRenderer(ListViewType type)
		{
			switch (type)
			{
			case ListViewType.ListViewWithFixedSize:
				return new ListViewTypeFixed(this);
			case ListViewType.ListViewWithVariableSize:
				return new ListViewTypeSize(this);
			case ListViewType.TileViewWithFixedSize:
				return new TileViewTypeFixed(this);
			case ListViewType.TileViewWithVariableSize:
				return new TileViewTypeSize(this);
			default:
				throw new NotSupportedException("Unknown ListView type: " + type);
			}
		}

		protected virtual void SetDefaultItem(TComponent newDefaultItem)
		{
			if (newDefaultItem == null)
			{
				throw new ArgumentNullException("newDefaultItem");
			}
			ListRenderer.ResetDefaultItem();
			defaultItem = newDefaultItem;
			if (!isListViewCustomInited)
			{
				return;
			}
			defaultItem.gameObject.SetActive(true);
			CalculateItemSize(true);
			CanSetData = defaultItem is IViewData<TItem>;
			ComponentsPool.Template = defaultItem;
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

		protected void DestroyComponent(TComponent component)
		{
			UnityEngine.Object.Destroy(component.gameObject);
		}

		public override Vector4 GetLayoutMargin()
		{
			return LayoutBridge.GetMarginSize();
		}

		protected virtual void SetDirection(ListViewDirection newDirection, bool isInited = true)
		{
			direction = newDirection;
			if ((bool)scrollRect)
			{
				scrollRect.horizontal = IsHorizontal();
				scrollRect.vertical = !IsHorizontal();
			}
			(Container as RectTransform).anchoredPosition = Vector2.zero;
			if (CanOptimize() && layout is EasyLayout)
			{
				LayoutBridge.IsHorizontal = IsHorizontal();
				if (isInited)
				{
					CalculateMaxVisibleItems();
				}
			}
			if (isInited)
			{
				UpdateView();
			}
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
			if (IsSortEnabled())
			{
				return -1;
			}
			RectTransform rectTransform = Container as RectTransform;
			Vector2 localPoint;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
			{
				return DataSource.Count;
			}
			if (!rectTransform.rect.Contains(localPoint))
			{
				return DataSource.Count;
			}
			return GetNearestIndex(localPoint);
		}

		public virtual int GetNearestIndex(Vector2 point)
		{
			return ListRenderer.GetNearestIndex(point);
		}

		public override float GetItemSpacing()
		{
			return LayoutBridge.GetSpacing();
		}

		public override float GetItemSpacingX()
		{
			return LayoutBridge.GetSpacingX();
		}

		public override float GetItemSpacingY()
		{
			return LayoutBridge.GetSpacingY();
		}

		protected TItem GetDataItem(int index)
		{
			return DataSource[index];
		}

		protected virtual void CalculateItemSize(bool reset = false)
		{
			ItemSize = ListRenderer.GetItemSize(reset);
		}

		public override bool IsHorizontal()
		{
			return direction == ListViewDirection.Horizontal;
		}

		protected virtual void CalculateMaxVisibleItems()
		{
			maxVisibleItems = ListRenderer.GetMaxVisibleItems();
			ListRenderer.ValidateContentSize();
		}

		public virtual void Resize()
		{
			ListRenderer.CalculateItemsSizes(DataSource);
			NeedResize = false;
			ScrollRectSize = (scrollRect.transform as RectTransform).rect.size;
			CalculateItemSize(true);
			CalculateMaxVisibleItems();
			UpdateView();
		}

		protected virtual bool CanOptimize()
		{
			return ListRenderer.CanVirtualize();
		}

		protected override void InvokeSelect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			ListViewItem component = GetComponent(index);
			TItem item = DataSource[index];
			base.InvokeSelect(index);
			SelectedItemsCache.Add(item);
			OnSelectObject.Invoke(index);
			SelectColoring(component);
		}

		protected override void InvokeDeselect(int index)
		{
			if (!IsValid(index))
			{
				Debug.LogWarning("Incorrect index: " + index, this);
			}
			ListViewItem component = GetComponent(index);
			TItem item = DataSource[index];
			base.InvokeDeselect(index);
			SelectedItemsCache.Remove(item);
			OnDeselectObject.Invoke(index);
			DefaultColoring(component);
		}

		private void OnPointerEnterCallback(ListViewItem item)
		{
			OnPointerEnterObject.Invoke(item.Index);
			if (!IsSelected(item.Index))
			{
				HighlightColoring(item);
			}
		}

		private void OnPointerExitCallback(ListViewItem item)
		{
			OnPointerExitObject.Invoke(item.Index);
			if (!IsSelected(item.Index))
			{
				DefaultColoring(item);
			}
		}

		public override void UpdateItems()
		{
			SetNewItems(DataSource, IsMainThread);
			DataSourceChanged = !IsMainThread;
		}

		public override void Clear()
		{
			DataSource.Clear();
			SetScrollValue(0f);
		}

		public virtual int Add(TItem item)
		{
			DataSource.Add(item);
			return DataSource.IndexOf(item);
		}

		public virtual int Remove(TItem item)
		{
			int num = DataSource.IndexOf(item);
			if (num == -1)
			{
				return num;
			}
			DataSource.RemoveAt(num);
			return num;
		}

		public virtual void Remove(int index)
		{
			DataSource.RemoveAt(index);
		}

		protected void SetScrollValue(float value, bool callScrollUpdate = true)
		{
			if (scrollRect.content == null)
			{
				return;
			}
			Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			Vector2 anchoredPosition2 = ((!IsHorizontal()) ? new Vector2(anchoredPosition.x, value) : new Vector2(0f - value, anchoredPosition.y));
			bool flag = (IsHorizontal() && Mathf.Abs(anchoredPosition.x - anchoredPosition2.x) != 0.01f) || (!IsHorizontal() && Mathf.Abs(anchoredPosition.y - anchoredPosition2.y) != 0.01f);
			scrollRect.StopMovement();
			if (flag)
			{
				scrollRect.content.anchoredPosition = anchoredPosition2;
				if (callScrollUpdate)
				{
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
			return (!float.IsNaN(num)) ? num : 0f;
		}

		protected virtual int GetBlockIndex(int index)
		{
			return ListRenderer.GetBlockIndex(index);
		}

		public override void ScrollTo(int index)
		{
			if (CanOptimize())
			{
				float scrollValue = GetScrollValue();
				float itemPosition = GetItemPosition(index);
				float itemPositionBottom = GetItemPositionBottom(index);
				if (itemPosition < scrollValue)
				{
					SetScrollValue(itemPosition);
				}
				else if (itemPositionBottom > scrollValue)
				{
					SetScrollValue(itemPositionBottom);
				}
			}
		}

		public virtual void ScrollToPosition(float position)
		{
			if (CanOptimize())
			{
				SetScrollValue(position);
			}
		}

		public virtual bool IsVisible(int index)
		{
			if (!CanOptimize())
			{
				return false;
			}
			int firstVisibleIndex = GetFirstVisibleIndex(true);
			int lastVisibleIndex = GetLastVisibleIndex(true);
			int blockIndex = GetBlockIndex(index);
			if (firstVisibleIndex > blockIndex)
			{
				return false;
			}
			if (lastVisibleIndex < blockIndex)
			{
				return false;
			}
			return true;
		}

		protected virtual void StartScrollCoroutine(IEnumerator coroutine)
		{
			StopScrollCoroutine();
			ScrollCoroutine = coroutine;
			StartCoroutine(ScrollCoroutine);
		}

		protected virtual void StopScrollCoroutine()
		{
			if (ScrollCoroutine != null)
			{
				StopCoroutine(ScrollCoroutine);
			}
		}

		public virtual void ScrollStop()
		{
			StopScrollCoroutine();
		}

		public virtual void ScrollToAnimated(int index)
		{
			StartScrollCoroutine(ScrollToAnimatedCoroutine(index, ScrollUnscaledTime));
		}

		public virtual void ScrollToPositionAnimated(float position)
		{
			StartScrollCoroutine(ScrollToAnimatedCoroutine(position, ScrollUnscaledTime));
		}

		protected virtual IEnumerator ScrollToAnimatedCoroutine(int index, bool unscaledTime)
		{
			Vector2 anchoredPosition = ScrollRect.content.anchoredPosition;
			float num = ((!IsHorizontal()) ? anchoredPosition.y : Mathf.Abs(anchoredPosition.x));
			float num2 = GetItemPosition(index);
			if (num2 > num)
			{
				num2 = GetItemPositionBottom(index);
			}
			return ScrollToAnimatedCoroutine(num2, unscaledTime);
		}

		protected virtual IEnumerator ScrollToAnimatedCoroutine(float targetPosition, bool unscaledTime)
		{
			Vector2 current_position = ScrollRect.content.anchoredPosition;
			float base_position = ((!IsHorizontal()) ? current_position.y : Mathf.Abs(current_position.x));
			float animationLength = ScrollMovement.keys[ScrollMovement.keys.Length - 1].time;
			float startTime = ((!unscaledTime) ? Time.time : Time.unscaledTime);
			float delta;
			do
			{
				delta = ((!unscaledTime) ? Time.time : Time.unscaledTime) - startTime;
				float value = ScrollMovement.Evaluate(delta);
				float scroll_pos = base_position + (targetPosition - base_position) * value;
				ScrollRect.content.anchoredPosition = ((!IsHorizontal()) ? new Vector2(current_position.x, scroll_pos) : new Vector2(0f - scroll_pos, current_position.y));
				yield return null;
			}
			while (delta < animationLength);
			ScrollRect.content.anchoredPosition = ((!IsHorizontal()) ? new Vector2(current_position.x, targetPosition) : new Vector2(0f - targetPosition, current_position.y));
		}

		public override float GetItemPosition(int index)
		{
			return ListRenderer.GetItemPosition(index);
		}

		public virtual float GetItemPositionMiddle(int index)
		{
			return ListRenderer.GetItemPositionMiddle(index);
		}

		public virtual float GetItemPositionBottom(int index)
		{
			return ListRenderer.GetItemPositionBottom(index);
		}

		protected virtual void AddCallback(ListViewItem item)
		{
			ListRenderer.AddCallback(item);
			item.onPointerEnterItem.AddListener(OnPointerEnterCallback);
			item.onPointerExitItem.AddListener(OnPointerExitCallback);
		}

		protected virtual void RemoveCallback(ListViewItem item)
		{
			if (!(item == null))
			{
				ListRenderer.RemoveCallback(item);
				item.onPointerEnterItem.RemoveListener(OnPointerEnterCallback);
				item.onPointerExitItem.RemoveListener(OnPointerExitCallback);
			}
		}

		public int Set(TItem item, bool allowDuplicate = true)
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

		protected virtual void UpdateComponentLayout(TComponent component)
		{
			LayoutUtilites.UpdateLayoutsRecursive(component);
		}

		protected virtual void SetData(TComponent component, TItem item)
		{
			if (CanSetData)
			{
				(component as IViewData<TItem>).SetData(item);
			}
		}

		public override float GetDefaultItemWidth()
		{
			return ItemSize.x;
		}

		public override float GetDefaultItemHeight()
		{
			return ItemSize.y;
		}

		protected float GetScrollSize()
		{
			return (!IsHorizontal()) ? ScrollRectSize.y : ScrollRectSize.x;
		}

		protected virtual int GetFirstVisibleIndex(bool strict = false)
		{
			return ListRenderer.GetFirstVisibleIndex(strict);
		}

		protected virtual int GetLastVisibleIndex(bool strict = false)
		{
			return ListRenderer.GetLastVisibleIndex(strict);
		}

		protected virtual int VisibleIndex2ItemIndex(int index)
		{
			return index % DataSource.Count;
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
			if (LoopedListAvailable)
			{
				bottomHiddenItems = Mathf.Max(0, DataSource.Count - VisibleIndex2ItemIndex(topHiddenItems + visibleItems));
			}
			else
			{
				if (CanOptimize() && DataSource.Count > 0)
				{
					visibleItems = ((maxVisibleItems >= DataSource.Count) ? DataSource.Count : maxVisibleItems);
				}
				else
				{
					visibleItems = DataSource.Count;
				}
				if (topHiddenItems + visibleItems > DataSource.Count)
				{
					visibleItems = DataSource.Count - topHiddenItems;
					if (visibleItems < GetItemsPerBlock())
					{
						visibleItems = Mathf.Min(DataSource.Count, visibleItems + GetItemsPerBlock());
						topHiddenItems = DataSource.Count - visibleItems;
					}
				}
				bottomHiddenItems = Mathf.Max(0, DataSource.Count - visibleItems - topHiddenItems);
			}
			SetDisplayedIndices(topHiddenItems, topHiddenItems + visibleItems, ListRenderer.IsTileView);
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

		protected virtual void OnScrollRectUpdate(Vector2 position)
		{
			StartScrolling();
			ScrollUpdate();
		}

		protected virtual void ComponentSetData(TComponent component)
		{
			SetData(component, DataSource[component.Index]);
			Coloring(component);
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

		protected void UpdateView()
		{
			CalculateVisibilityData();
			SetDisplayedIndices(topHiddenItems, topHiddenItems + visibleItems);
			OnUpdateView.Invoke();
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
					float first2 = CalculateTopFillerSize();
					float last = CalculateBottomFillerSize();
					LayoutBridge.SetFiller(first2, last);
				}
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
					SetScrollValue(num, false);
				}
				if (scrollValue < 0f)
				{
					SetScrollValue(0f, false);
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
			return ListRenderer.ListSize();
		}

		protected bool IndexNotFound(int index)
		{
			return index == -1;
		}

		protected virtual void SetNewItems(ObservableList<TItem> newItems, bool updateView = true)
		{
			ListRenderer.CalculateItemsSizes(newItems, false);
			lock (DataSource)
			{
				DataSource.OnChange -= UpdateItems;
				if (Sort && SortFunc != null)
				{
					newItems.BeginUpdate();
					TItem[] array = SortFunc(newItems).ToArray();
					newItems.Clear();
					newItems.AddRange(array);
					newItems.EndUpdate();
				}
				SilentDeselect(base.SelectedIndices);
				List<int> indixes = RecalculateSelectedIndices(newItems);
				dataSource = newItems;
				CalculateMaxVisibleItems();
				if (KeepSelection)
				{
					SilentSelect(indixes);
				}
				SelectedItemsCache.Clear();
				SelectedItems.ForEach((TItem x) =>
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

		protected virtual List<int> RecalculateSelectedIndices(ObservableList<TItem> newItems)
		{
			List<int> list = SelectedItemsCache.Select((TItem x) => newItems.IndexOf(x)).ToList();
			list.RemoveAll(IndexNotFound);
			return list;
		}

		protected virtual float CalculateTopFillerSize()
		{
			return ListRenderer.CalculateTopFillerSize();
		}

		protected virtual float CalculateBottomFillerSize()
		{
			return ListRenderer.CalculateBottomFillerSize();
		}

		public override bool IsValid(int index)
		{
			return index >= 0 && index < DataSource.Count;
		}

		protected override void OnItemMove(AxisEventData eventData, ListViewItem item)
		{
			ListRenderer.OnItemMove(eventData, item);
		}

		protected override void Coloring(ListViewItem component)
		{
			if (!(component == null))
			{
				if (IsSelected(component.Index))
				{
					SelectColoring(component);
				}
				else
				{
					DefaultColoring(component);
				}
			}
		}

		protected override void HighlightColoring(ListViewItem component)
		{
			if (!(component == null) && !IsSelected(component.Index))
			{
				HighlightColoring(component as TComponent);
			}
		}

		protected virtual void HighlightColoring(TComponent component)
		{
			if (!(component == null) && !IsSelected(component.Index))
			{
				component.GraphicsColoring(HighlightedColor, HighlightedBackgroundColor, FadeDuration);
			}
		}

		protected virtual void SelectColoring(ListViewItem component)
		{
			if (!(component == null))
			{
				SelectColoring(component as TComponent);
			}
		}

		protected virtual void SelectColoring(TComponent component)
		{
			if (!(component == null))
			{
				if (IsInteractable())
				{
					component.GraphicsColoring(SelectedColor, SelectedBackgroundColor, FadeDuration);
				}
				else
				{
					component.GraphicsColoring(SelectedColor * base.DisabledColor, SelectedBackgroundColor * base.DisabledColor, FadeDuration);
				}
			}
		}

		protected virtual void DefaultColoring(ListViewItem component)
		{
			if (!(component == null))
			{
				DefaultColoring(component as TComponent);
			}
		}

		protected virtual void DefaultColoring(TComponent component)
		{
			if (!(component == null))
			{
				if (IsInteractable())
				{
					component.GraphicsColoring(DefaultColor, DefaultBackgroundColor, FadeDuration);
				}
				else
				{
					component.GraphicsColoring(DefaultColor * base.DisabledColor, DefaultBackgroundColor * base.DisabledColor, FadeDuration);
				}
			}
		}

		public override void ComponentsColoring(bool instant = false)
		{
			if (instant)
			{
				float fadeDuration = FadeDuration;
				FadeDuration = 0f;
				ComponentsPool.ForEach((TComponent x) =>
				{
					Coloring(x);
				});
				FadeDuration = fadeDuration;
			}
			else
			{
				ComponentsPool.ForEach((TComponent x) =>
				{
					Coloring(x);
				});
			}
		}

		protected override void OnDestroy()
		{
			layout = null;
			layoutBridge = null;
			ScrollRect = null;
			ComponentsPool.Template = (TComponent)null;
			base.OnDestroy();
		}

		public override void ForEachComponent(Action<ListViewItem> func)
		{
			base.ForEachComponent(func);
			func(DefaultItem);
			ListRenderer.ForEachComponent(func);
			ComponentsPool.ForEachCache((TComponent x) =>
			{
				func(x);
			});
		}

		public virtual void ForEachComponent(Action<TComponent> func)
		{
			base.ForEachComponent(func);
			func(DefaultItem);
			ComponentsPool.ForEachCache(func);
		}

		public bool IsItemVisible(int index)
		{
			return DisplayedIndices.Contains(index);
		}

		public List<int> GetVisibleIndices()
		{
			return DisplayedIndices.ToList();
		}

		public List<TComponent> GetVisibleComponents()
		{
			return ComponentsPool.List();
		}

		public TComponent GetItemComponent(int index)
		{
			return GetComponent(index) as TComponent;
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
			if (IsStopScrolling())
			{
				EndScrolling();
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

		protected virtual void StartScrolling()
		{
			LastScrollingTime = Time.unscaledTime;
			if (!Scrolling)
			{
				Scrolling = true;
				OnStartScrolling.Invoke();
			}
		}

		protected virtual bool IsStopScrolling()
		{
			if (!Scrolling)
			{
				return false;
			}
			return LastScrollingTime + EndScrollDelay <= Time.unscaledTime;
		}

		protected virtual void EndScrolling()
		{
			Scrolling = false;
			OnEndScrolling.Invoke();
		}

		protected virtual void SetNeedResize()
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
			return ListRenderer.GetItemsPerBlock();
		}

		public override int GetNearestItemIndex()
		{
			return ListRenderer.GetNearestItemIndex();
		}

		[Obsolete("Use GetVisibleIndices()")]
		public List<int> GetVisibleIndicies()
		{
			return GetVisibleIndices();
		}

		protected virtual void SetStyleDefaultItem(Style style)
		{
			if (defaultItem != null)
			{
				defaultItem.Owner = this;
				defaultItem.SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
			}
			if (ComponentsPool != null)
			{
				ComponentsPool.ForEachAll((TComponent x) =>
				{
					x.SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
				});
			}
		}

		protected virtual void SetStyleColors(Style style)
		{
			defaultBackgroundColor = style.Collections.DefaultBackgroundColor;
			defaultColor = style.Collections.DefaultColor;
			HighlightedBackgroundColor = style.Collections.HighlightedBackgroundColor;
			HighlightedColor = style.Collections.HighlightedColor;
			selectedBackgroundColor = style.Collections.SelectedBackgroundColor;
			selectedColor = style.Collections.SelectedColor;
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
			if (IsTable)
			{
				Image orAddComponent = Utilites.GetOrAddComponent<Image>(Container);
				orAddComponent.sprite = null;
				orAddComponent.color = DefaultColor;
				Image orAddComponent2 = Utilites.GetOrAddComponent<Image>(Container.parent);
				orAddComponent2.sprite = null;
				Mask orAddComponent3 = Utilites.GetOrAddComponent<Mask>(Container.parent);
				orAddComponent3.showMaskGraphic = false;
				defaultBackgroundColor = style.Table.Background.Color;
			}
			if (ComponentsPool != null)
			{
				ComponentsColoring(true);
			}
			style.ApplyTo(base.transform.Find("Header"));
			return true;
		}
	}
}
