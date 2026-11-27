using System;
using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Resizable Header")]
	[RequireComponent(typeof(LayoutGroup))]
	public class ResizableHeader : MonoBehaviour, IDropSupport<ResizableHeaderDragCell>, IPointerEnterHandler, IPointerExitHandler, IStylable, IEventSystemHandler
	{
		[SerializeField]
		public ListViewBase List;

		[SerializeField]
		public bool AllowResize = true;

		[SerializeField]
		public bool AllowReorder = true;

		[NonSerialized]
		[HideInInspector]
		public bool ProcessCellReorder;

		[SerializeField]
		public bool OnDragUpdate = true;

		[SerializeField]
		public float ActiveRegion = 5f;

		[SerializeField]
		public Camera CurrentCamera;

		[SerializeField]
		public Texture2D CursorTexture;

		[SerializeField]
		public Vector2 CursorHotSpot = new Vector2(16f, 16f);

		[SerializeField]
		public Texture2D AllowDropCursor;

		[SerializeField]
		public Vector2 AllowDropCursorHotSpot = new Vector2(4f, 2f);

		[SerializeField]
		public Texture2D DeniedDropCursor;

		[SerializeField]
		public Vector2 DeniedDropCursorHotSpot = new Vector2(4f, 2f);

		[SerializeField]
		public Texture2D DefaultCursorTexture;

		[SerializeField]
		public Vector2 DefaultCursorHotSpot;

		private RectTransform rectTransform;

		protected List<ResizableHeaderCellInfo> CellsInfo = new List<ResizableHeaderCellInfo>();

		protected bool IsCursorOver;

		private Canvas canvas;

		private RectTransform canvasRect;

		private LayoutElement leftTarget;

		private LayoutElement rightTarget;

		private bool processDrag;

		private LayoutGroup layout;

		protected bool cursorChanged;

		private float widthLimit;

		private List<RaycastResult> raycastResults = new List<RaycastResult>();

		public RectTransform RectTransform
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

		public RectTransform[] Cells
		{
			get
			{
				return CellsInfo.Select((ResizableHeaderCellInfo x) => x.Rect).ToArray();
			}
		}

		public bool InActiveRegion
		{
			get
			{
				return CheckInActiveRegion(Input.mousePosition, CurrentCamera);
			}
		}

		protected virtual void Start()
		{
			Refresh();
		}

		public void OnInitializePotentialDrag(PointerEventData eventData)
		{
		}

		public void RestoreOrder()
		{
			if (!(List != null) || CellsInfo == null || CellsInfo.Count <= 1)
			{
				return;
			}
			CellsInfo.ForEach((ResizableHeaderCellInfo x, int i) =>
			{
				x.Position = i;
				x.Rect.SetSiblingIndex(i);
			});
			List.Init();
			List.ForEachComponent((ListViewItem component) =>
			{
				IResizableItem resizableItem = component as IResizableItem;
				if (resizableItem != null)
				{
					GameObject[] objectsToResize = resizableItem.ObjectsToResize;
					objectsToResize.ForEach((GameObject x, int i) =>
					{
						x.transform.SetSiblingIndex(i);
					});
				}
			});
		}

		public void Reinit()
		{
			RestoreOrder();
			CellsInfo.Clear();
			foreach (Transform item in base.transform)
			{
				base.transform.gameObject.SetActive(true);
				ResizableHeaderDragCell orAddComponent = Utilites.GetOrAddComponent<ResizableHeaderDragCell>(item);
				orAddComponent.Position = -1;
				ResizableHeaderCell orAddComponent2 = Utilites.GetOrAddComponent<ResizableHeaderCell>(item);
				orAddComponent2.OnInitializePotentialDragEvent.RemoveListener(OnInitializePotentialDrag);
				orAddComponent2.OnBeginDragEvent.RemoveListener(OnBeginDrag);
				orAddComponent2.OnDragEvent.RemoveListener(OnDrag);
				orAddComponent2.OnEndDragEvent.RemoveListener(OnEndDrag);
			}
			Refresh();
		}

		public void Init()
		{
			canvasRect = Utilites.FindTopmostCanvas(base.transform) as RectTransform;
			canvas = canvasRect.GetComponent<Canvas>();
			foreach (Transform item in base.transform)
			{
				ResizableHeaderDragCell orAddComponent = Utilites.GetOrAddComponent<ResizableHeaderDragCell>(item);
				if (orAddComponent.Position == -1)
				{
					orAddComponent.Position = CellsInfo.Count;
					orAddComponent.ResizableHeader = this;
					orAddComponent.AllowDropCursor = AllowDropCursor;
					orAddComponent.AllowDropCursorHotSpot = AllowDropCursorHotSpot;
					orAddComponent.DeniedDropCursor = DeniedDropCursor;
					orAddComponent.DeniedDropCursorHotSpot = DeniedDropCursorHotSpot;
					ResizableHeaderCell orAddComponent2 = Utilites.GetOrAddComponent<ResizableHeaderCell>(item);
					orAddComponent2.OnInitializePotentialDragEvent.AddListener(OnInitializePotentialDrag);
					orAddComponent2.OnBeginDragEvent.AddListener(OnBeginDrag);
					orAddComponent2.OnDragEvent.AddListener(OnDrag);
					orAddComponent2.OnEndDragEvent.AddListener(OnEndDrag);
					CellsInfo.Add(new ResizableHeaderCellInfo
					{
						Rect = (item as RectTransform),
						LayoutElement = Utilites.GetOrAddComponent<LayoutElement>(item),
						Position = CellsInfo.Count
					});
				}
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			IsCursorOver = true;
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			IsCursorOver = false;
			cursorChanged = false;
			Cursor.SetCursor(DefaultCursorTexture, DefaultCursorHotSpot, Compatibility.GetCursorMode());
		}

		protected virtual void LateUpdate()
		{
			if (AllowResize && IsCursorOver && !processDrag && !ProcessCellReorder && !(CursorTexture == null) && Input.mousePresent)
			{
				if (InActiveRegion)
				{
					Cursor.SetCursor(CursorTexture, CursorHotSpot, Compatibility.GetCursorMode());
					cursorChanged = true;
				}
				else if (cursorChanged)
				{
					Cursor.SetCursor(DefaultCursorTexture, DefaultCursorHotSpot, Compatibility.GetCursorMode());
					cursorChanged = false;
				}
			}
		}

		public virtual bool CheckInActiveRegion(PointerEventData eventData)
		{
			return CheckInActiveRegion(eventData.pressPosition, eventData.pressEventCamera);
		}

		protected virtual bool CheckInActiveRegion(Vector2 position, Camera currentCamera)
		{
			Vector2 localPoint;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, position, currentCamera, out localPoint))
			{
				return false;
			}
			Rect rect = RectTransform.rect;
			if (!rect.Contains(localPoint))
			{
				return false;
			}
			localPoint += new Vector2(rect.width * RectTransform.pivot.x, 0f);
			int num = 0;
			foreach (ResizableHeaderCellInfo item in CellsInfo.OrderBy((ResizableHeaderCellInfo x) => x.Position))
			{
				if (!item.ActiveSelf)
				{
					num++;
					continue;
				}
				if (GetTargetIndex(num, -1) != -1 && CheckLeft(item.Rect, localPoint))
				{
					return true;
				}
				if (GetTargetIndex(num, 1) != -1 && CheckRight(item.Rect, localPoint))
				{
					return true;
				}
				num++;
			}
			return false;
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (!AllowResize || ProcessCellReorder)
			{
				return;
			}
			processDrag = false;
			Vector2 localPoint;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.pressPosition, eventData.pressEventCamera, out localPoint))
			{
				return;
			}
			localPoint += new Vector2(RectTransform.rect.width * RectTransform.pivot.x, 0f);
			foreach (ResizableHeaderCellInfo item in CellsInfo.OrderBy((ResizableHeaderCellInfo x) => x.Position))
			{
				int position = item.Position;
				if (!item.ActiveSelf)
				{
					continue;
				}
				if (CheckLeft(item.Rect, localPoint))
				{
					int targetIndex = GetTargetIndex(position, -1);
					if (targetIndex != -1)
					{
						processDrag = true;
						ResizableHeaderCellInfo cellAtPosition = GetCellAtPosition(targetIndex);
						leftTarget = cellAtPosition.LayoutElement;
						rightTarget = item.LayoutElement;
						widthLimit = cellAtPosition.Width + item.Width;
						break;
					}
				}
				if (CheckRight(item.Rect, localPoint))
				{
					int targetIndex2 = GetTargetIndex(position, 1);
					if (targetIndex2 != -1)
					{
						processDrag = true;
						ResizableHeaderCellInfo cellAtPosition2 = GetCellAtPosition(targetIndex2);
						leftTarget = item.LayoutElement;
						rightTarget = cellAtPosition2.LayoutElement;
						widthLimit = item.Width + cellAtPosition2.Width;
						break;
					}
				}
			}
		}

		private ResizableHeaderCellInfo GetCellAtPosition(int position)
		{
			foreach (ResizableHeaderCellInfo item in CellsInfo)
			{
				if (item.Position == position)
				{
					return item;
				}
			}
			return null;
		}

		private int GetTargetIndex(int index, int direction)
		{
			if (index + direction == -1)
			{
				return -1;
			}
			if (index + direction == CellsInfo.Count)
			{
				return -1;
			}
			return (!GetCellAtPosition(index + direction).ActiveSelf) ? GetTargetIndex(index + direction, direction) : (index + direction);
		}

		private bool CheckLeft(RectTransform childRectTransform, Vector2 point)
		{
			Rect rect = childRectTransform.rect;
			rect.position += new Vector2(childRectTransform.anchoredPosition.x, 0f);
			rect.width = ActiveRegion;
			return rect.Contains(point);
		}

		private bool CheckRight(RectTransform childRectTransform, Vector2 point)
		{
			Rect rect = childRectTransform.rect;
			rect.position += new Vector2(childRectTransform.anchoredPosition.x, 0f);
			rect.position = new Vector2(rect.position.x + rect.width - ActiveRegion - 1f, rect.position.y);
			rect.width = ActiveRegion + 1f;
			return rect.Contains(point);
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (processDrag)
			{
				Cursor.SetCursor(DefaultCursorTexture, DefaultCursorHotSpot, Compatibility.GetCursorMode());
				ResetChildren();
				if (!OnDragUpdate)
				{
					Resize();
				}
				processDrag = false;
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (processDrag)
			{
				if (canvas == null)
				{
					throw new MissingComponentException(base.gameObject.name + " not in Canvas hierarchy.");
				}
				Cursor.SetCursor(CursorTexture, CursorHotSpot, Compatibility.GetCursorMode());
				Vector2 localPoint;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position, CurrentCamera, out localPoint);
				Vector2 localPoint2;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position - eventData.delta, CurrentCamera, out localPoint2);
				Vector2 vector = localPoint - localPoint2;
				if (vector.x > 0f)
				{
					leftTarget.preferredWidth = Mathf.Min(leftTarget.preferredWidth + vector.x, widthLimit - rightTarget.minWidth);
					rightTarget.preferredWidth = widthLimit - leftTarget.preferredWidth;
				}
				else
				{
					rightTarget.preferredWidth = Mathf.Min(rightTarget.preferredWidth - vector.x, widthLimit - leftTarget.minWidth);
					leftTarget.preferredWidth = widthLimit - rightTarget.preferredWidth;
				}
				LayoutUtilites.UpdateLayout(layout);
				if (OnDragUpdate)
				{
					Resize();
				}
			}
		}

		private void ResetChildren()
		{
			CellsInfo.ForEach(ResetChildrenWidth);
		}

		private void ResetChildrenWidth(ResizableHeaderCellInfo cell)
		{
			cell.LayoutElement.preferredWidth = cell.Rect.rect.width;
		}

		public void Resize()
		{
			if (!(List == null) && CellsInfo.Count >= 2)
			{
				List.Init();
				List.ForEachComponent(ResizeComponent);
			}
		}

		private void ResizeGameObject(GameObject go, int index)
		{
			(go.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, CellsInfo[index].Width);
			LayoutElement component = go.GetComponent<LayoutElement>();
			if ((bool)component)
			{
				component.minWidth = CellsInfo[index].LayoutElement.minWidth;
				component.flexibleWidth = CellsInfo[index].LayoutElement.flexibleWidth;
				component.preferredWidth = CellsInfo[index].Width;
			}
		}

		private void ResizeComponent(ListViewItem component)
		{
			IResizableItem resizableItem = component as IResizableItem;
			if (resizableItem != null)
			{
				resizableItem.ObjectsToResize.ForEach(ResizeGameObject);
			}
		}

		private void ReorderComponent(ListViewItem component)
		{
			IResizableItem resizableItem = component as IResizableItem;
			if (resizableItem == null)
			{
				return;
			}
			GameObject[] objectsToResize = resizableItem.ObjectsToResize;
			int num = 0;
			foreach (ResizableHeaderCellInfo item in CellsInfo)
			{
				objectsToResize[num].transform.SetSiblingIndex(item.Position);
				num++;
			}
		}

		public void Reorder(int oldColumnPosition, int newColumnPosition)
		{
			CellsInfo[oldColumnPosition].Rect.SetSiblingIndex(CellsInfo[newColumnPosition].Rect.GetSiblingIndex());
			CellsInfo.ForEach((ResizableHeaderCellInfo x) =>
			{
				x.Position = x.Rect.GetSiblingIndex();
			});
			if (!(List == null) && CellsInfo.Count >= 2)
			{
				List.Init();
				List.ForEachComponent(ReorderComponent);
			}
		}

		public bool CanReceiveDrop(ResizableHeaderDragCell data, PointerEventData eventData)
		{
			if (!AllowReorder)
			{
				return false;
			}
			ResizableHeaderDragCell resizableHeaderDragCell = FindTarget(eventData);
			return resizableHeaderDragCell != null && resizableHeaderDragCell != data;
		}

		public void Drop(ResizableHeaderDragCell data, PointerEventData eventData)
		{
			ResizableHeaderDragCell resizableHeaderDragCell = FindTarget(eventData);
			Reorder(data.Position, resizableHeaderDragCell.Position);
		}

		public void DropCanceled(ResizableHeaderDragCell data, PointerEventData eventData)
		{
		}

		protected static void ChangePosition<T>(List<T> list, int oldPosition, int newPosition)
		{
			T item = list[oldPosition];
			list.RemoveAt(oldPosition);
			list.Insert(newPosition, item);
		}

		protected ResizableHeaderDragCell FindTarget(PointerEventData eventData)
		{
			raycastResults.Clear();
			EventSystem.current.RaycastAll(eventData, raycastResults);
			foreach (RaycastResult raycastResult in raycastResults)
			{
				if (raycastResult.isValid)
				{
					ResizableHeaderDragCell component = raycastResult.gameObject.GetComponent<ResizableHeaderDragCell>();
					if (component != null && component.transform.IsChildOf(base.transform))
					{
						return component;
					}
				}
			}
			return null;
		}

		protected virtual void OnDestroy()
		{
			CellsInfo.Clear();
			foreach (Transform item in base.transform)
			{
				ResizableHeaderCell component = item.GetComponent<ResizableHeaderCell>();
				if (!(component == null))
				{
					component.OnInitializePotentialDragEvent.RemoveListener(OnInitializePotentialDrag);
					component.OnBeginDragEvent.RemoveListener(OnBeginDrag);
					component.OnDragEvent.RemoveListener(OnDrag);
					component.OnEndDragEvent.RemoveListener(OnEndDrag);
				}
			}
		}

		public void Refresh()
		{
			if (layout == null)
			{
				layout = GetComponent<LayoutGroup>();
			}
			if (layout != null)
			{
				LayoutUtilites.UpdateLayout(layout);
			}
			Init();
			ResetChildren();
			Resize();
		}

		public void ColumnToggle(int index, bool active)
		{
			CellsInfo[index].Rect.gameObject.SetActive(active);
			List.ForEachComponent((ListViewItem component) =>
			{
				IResizableItem resizableItem = component as IResizableItem;
				if (resizableItem != null)
				{
					resizableItem.ObjectsToResize[index].SetActive(active);
				}
			});
			List.ComponentsColoring();
			Refresh();
		}

		public void ColumnDisable(int index)
		{
			ColumnToggle(index, false);
		}

		public void ColumnEnable(int index)
		{
			ColumnToggle(index, true);
		}

		public void AddCell(GameObject cell)
		{
			cell.transform.SetParent(base.transform, false);
			cell.SetActive(true);
			Refresh();
		}

		public void RemoveCell(GameObject cell, RectTransform parent = null)
		{
			int num = CellsInfo.FindIndex((ResizableHeaderCellInfo x) => x.Rect.gameObject == cell);
			ResizableHeaderCellInfo cell_info = CellsInfo[num];
			if (num == -1)
			{
				Debug.LogWarning("Cell not in header", cell);
				return;
			}
			cell.SetActive(false);
			cell.transform.SetParent(parent, false);
			if (parent == null)
			{
				UnityEngine.Object.Destroy(cell);
			}
			CellsInfo.RemoveAt(num);
			ResizableHeaderCell orAddComponent = Utilites.GetOrAddComponent<ResizableHeaderCell>(cell);
			orAddComponent.OnInitializePotentialDragEvent.RemoveListener(OnInitializePotentialDrag);
			orAddComponent.OnBeginDragEvent.RemoveListener(OnBeginDrag);
			orAddComponent.OnDragEvent.RemoveListener(OnDrag);
			orAddComponent.OnEndDragEvent.RemoveListener(OnEndDrag);
			CellsInfo.ForEach((ResizableHeaderCellInfo x) =>
			{
				if (x.Position > cell_info.Position)
				{
					x.Position--;
				}
			});
			LayoutUtilites.UpdateLayout(layout);
			Resize();
		}

		public virtual bool SetStyle(Style style)
		{
			style.Table.Border.ApplyTo(base.gameObject);
			foreach (Transform item in base.transform)
			{
				StyleSupportHeaderCell component = item.GetComponent<StyleSupportHeaderCell>();
				if (component != null)
				{
					component.SetStyle(style);
					continue;
				}
				style.Table.Background.ApplyTo(item);
				style.Table.HeaderText.ApplyTo(item.Find("Text"));
			}
			style.Table.Border.ApplyTo(List.Container);
			List.ForEachComponent((ListViewItem listViewItem) =>
			{
				style.Table.Border.ApplyTo(listViewItem);
				IResizableItem resizableItem = listViewItem as IResizableItem;
				if (resizableItem != null)
				{
					GameObject[] objectsToResize = resizableItem.ObjectsToResize;
					objectsToResize.ForEach(style.Table.Background.ApplyTo);
				}
			});
			return true;
		}
	}
}
