using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Resizable")]
	public class Resizable : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
	{
		[Serializable]
		public struct Directions
		{
			public bool Top;

			public bool Bottom;

			public bool Left;

			public bool Right;

			public bool TopLeft;

			public bool TopRight;

			public bool BottomLeft;

			public bool BottomRight;

			public bool Active
			{
				get
				{
					return Top || Bottom || Left || Right || TopLeft || TopRight || BottomLeft || BottomRight;
				}
			}

			public bool NWSE
			{
				get
				{
					return TopLeft || BottomRight;
				}
			}

			public bool NESW
			{
				get
				{
					return TopRight || BottomLeft;
				}
			}

			public bool NS
			{
				get
				{
					return Top || Bottom;
				}
			}

			public bool EW
			{
				get
				{
					return Left || Right;
				}
			}

			public Directions(bool top, bool bottom, bool left, bool right, bool topLeft = true, bool topRight = true, bool bottomLeft = true, bool bottomRight = true)
			{
				Top = top;
				Bottom = bottom;
				Left = left;
				Right = right;
				TopLeft = topLeft;
				TopRight = topRight;
				BottomLeft = bottomLeft;
				BottomRight = bottomRight;
			}

			public override bool Equals(object obj)
			{
				if (obj is Directions)
				{
					return Equals((Directions)obj);
				}
				return false;
			}

			public bool Equals(Directions other)
			{
				return Top == other.Top && Bottom == other.Bottom && Left == other.Left && Right == other.Right && TopLeft == other.TopLeft && TopRight == other.TopRight && BottomLeft == other.BottomLeft && BottomRight == other.BottomRight;
			}

			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			public static bool operator ==(Directions directions1, Directions directions2)
			{
				return object.Equals(directions1, directions2);
			}

			public static bool operator !=(Directions directions1, Directions directions2)
			{
				return !object.Equals(directions1, directions2);
			}
		}

		public struct Regions
		{
			public bool Top;

			public bool Bottom;

			public bool Left;

			public bool Right;

			public bool NW
			{
				get
				{
					return Top && Left;
				}
			}

			public bool SE
			{
				get
				{
					return Bottom && Right;
				}
			}

			public bool NWSE
			{
				get
				{
					return NW || SE;
				}
			}

			public bool NE
			{
				get
				{
					return Top && Right;
				}
			}

			public bool SW
			{
				get
				{
					return Bottom && Left;
				}
			}

			public bool NESW
			{
				get
				{
					return NE || SW;
				}
			}

			public bool NS
			{
				get
				{
					return (Top && !Right) || (Bottom && !Left);
				}
			}

			public bool EW
			{
				get
				{
					return (!Top && Right) || (!Bottom && Left);
				}
			}

			public bool Active
			{
				get
				{
					return Top || Bottom || Left || Right;
				}
			}

			public void Reset()
			{
				Top = false;
				Bottom = false;
				Left = false;
				Right = false;
			}

			public override string ToString()
			{
				return string.Format("Top: {0}; Bottom: {1}; Left: {2}; Right: {3}", Top, Bottom, Left, Right);
			}

			public override bool Equals(object obj)
			{
				if (obj is Regions)
				{
					return Equals((Regions)obj);
				}
				return false;
			}

			public bool Equals(Regions other)
			{
				return Top == other.Top && Bottom == other.Bottom && Left == other.Left && Right == other.Right;
			}

			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			public static bool operator ==(Regions regions1, Regions regions2)
			{
				return object.Equals(regions1, regions2);
			}

			public static bool operator !=(Regions regions1, Regions regions2)
			{
				return !object.Equals(regions1, regions2);
			}
		}

		[SerializeField]
		public bool UpdateRectTransform = true;

		[SerializeField]
		public bool UpdateLayoutElement = true;

		[SerializeField]
		[Tooltip("Maximum padding from border where resize active.")]
		public float ActiveRegion = 5f;

		[SerializeField]
		public Vector2 MinSize;

		[SerializeField]
		[Tooltip("Set 0 to unlimit.")]
		public Vector2 MaxSize;

		[SerializeField]
		public bool KeepAspectRatio;

		[SerializeField]
		public Directions ResizeDirections = new Directions(true, true, true, true);

		[SerializeField]
		public Camera CurrentCamera;

		[SerializeField]
		public Texture2D CursorEWTexture;

		[SerializeField]
		public Vector2 CursorEWHotSpot = new Vector2(16f, 16f);

		[SerializeField]
		public Texture2D CursorNSTexture;

		[SerializeField]
		public Vector2 CursorNSHotSpot = new Vector2(16f, 16f);

		[SerializeField]
		public Texture2D CursorNESWTexture;

		[SerializeField]
		public Vector2 CursorNESWHotSpot = new Vector2(16f, 16f);

		[SerializeField]
		public Texture2D CursorNWSETexture;

		[SerializeField]
		public Vector2 CursorNWSEHotSpot = new Vector2(16f, 16f);

		[SerializeField]
		public Texture2D DefaultCursorTexture;

		[SerializeField]
		public Vector2 DefaultCursorHotSpot;

		public ResizableEvent OnStartResize = new ResizableEvent();

		public ResizableEvent OnEndResize = new ResizableEvent();

		private RectTransform rectTransform;

		private LayoutElement layoutElement;

		protected Regions regions;

		protected Regions dragRegions;

		protected Canvas canvas;

		protected RectTransform canvasRect;

		protected bool processDrag;

		protected static bool globalCursorSetted;

		protected bool cursorChanged;

		protected bool IsCursorOver;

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

		public LayoutElement LayoutElement
		{
			get
			{
				if (layoutElement == null)
				{
					layoutElement = Utilites.GetOrAddComponent<LayoutElement>(this);
				}
				return layoutElement;
			}
		}

		protected virtual void Start()
		{
			HorizontalOrVerticalLayoutGroup component = GetComponent<HorizontalOrVerticalLayoutGroup>();
			if (component != null)
			{
				LayoutUtilites.UpdateLayout(component);
			}
			Init();
		}

		public void OnInitializePotentialDrag(PointerEventData eventData)
		{
			Init();
		}

		public void Init()
		{
			canvasRect = Utilites.FindTopmostCanvas(base.transform) as RectTransform;
			canvas = canvasRect.GetComponent<Canvas>();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			IsCursorOver = true;
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			IsCursorOver = false;
			if (!processDrag)
			{
				ResetCursor();
			}
		}

		protected virtual void LateUpdate()
		{
			if (globalCursorSetted && !cursorChanged)
			{
				return;
			}
			globalCursorSetted = false;
			Vector2 localPoint;
			if (IsCursorOver && !processDrag && Input.mousePresent && RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, Input.mousePosition, CurrentCamera, out localPoint))
			{
				if (!RectTransform.rect.Contains(localPoint))
				{
					regions.Reset();
					UpdateCursor();
				}
				else
				{
					UpdateRegions(localPoint);
					UpdateCursor();
				}
			}
		}

		private void UpdateRegions(Vector2 point)
		{
			regions.Top = CheckTop(point);
			regions.Bottom = CheckBottom(point);
			regions.Left = CheckLeft(point);
			regions.Right = CheckRight(point);
		}

		protected virtual void UpdateCursor()
		{
			if ((regions.NW && ResizeDirections.TopLeft) || (regions.SE && ResizeDirections.BottomRight))
			{
				globalCursorSetted = true;
				cursorChanged = true;
				Cursor.SetCursor(CursorNWSETexture, CursorNWSEHotSpot, Compatibility.GetCursorMode());
			}
			else if ((regions.NE && ResizeDirections.TopRight) || (regions.SW && ResizeDirections.BottomLeft))
			{
				globalCursorSetted = true;
				cursorChanged = true;
				Cursor.SetCursor(CursorNESWTexture, CursorNESWHotSpot, Compatibility.GetCursorMode());
			}
			else if ((regions.Top && ResizeDirections.Top) || (regions.Bottom && ResizeDirections.Bottom))
			{
				globalCursorSetted = true;
				cursorChanged = true;
				Cursor.SetCursor(CursorNSTexture, CursorNSHotSpot, Compatibility.GetCursorMode());
			}
			else if ((regions.Left && ResizeDirections.Left) || (regions.Right && ResizeDirections.Right))
			{
				globalCursorSetted = true;
				cursorChanged = true;
				Cursor.SetCursor(CursorEWTexture, CursorEWHotSpot, Compatibility.GetCursorMode());
			}
			else if (cursorChanged)
			{
				ResetCursor();
			}
		}

		private bool CheckTop(Vector2 point)
		{
			Rect rect = RectTransform.rect;
			rect.position = new Vector2(rect.position.x, rect.position.y + rect.height - ActiveRegion);
			rect.height = ActiveRegion;
			return rect.Contains(point);
		}

		private bool CheckBottom(Vector2 point)
		{
			Rect rect = RectTransform.rect;
			rect.height = ActiveRegion;
			return rect.Contains(point);
		}

		private bool CheckLeft(Vector2 point)
		{
			Rect rect = RectTransform.rect;
			rect.width = ActiveRegion;
			return rect.Contains(point);
		}

		private bool CheckRight(Vector2 point)
		{
			Rect rect = RectTransform.rect;
			rect.position = new Vector2(rect.position.x + rect.width - ActiveRegion, rect.position.y);
			rect.width = ActiveRegion;
			return rect.Contains(point);
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			processDrag = false;
			Vector2 localPoint;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.pressPosition, eventData.pressEventCamera, out localPoint))
			{
				UpdateRegions(localPoint);
				processDrag = IsAllowedDrag();
				dragRegions = regions;
				UpdateCursor();
				LayoutElement.preferredHeight = RectTransform.rect.height;
				LayoutElement.preferredWidth = RectTransform.rect.width;
				OnStartResize.Invoke(this);
				if (processDrag && !eventData.used)
				{
					eventData.Use();
				}
			}
		}

		protected virtual bool IsAllowedDrag()
		{
			return (regions.Top && ResizeDirections.Top) || (regions.Bottom && ResizeDirections.Bottom) || (regions.Left && ResizeDirections.Left) || (regions.Right && ResizeDirections.Right) || IsAllowedResizeCorner();
		}

		protected virtual bool IsAllowedResizeHorizontal()
		{
			return (dragRegions.Left && ResizeDirections.Left) || (dragRegions.Right && ResizeDirections.Right) || IsAllowedResizeCorner();
		}

		protected virtual bool IsAllowedResizeVertical()
		{
			return (dragRegions.Top && ResizeDirections.Top) || (dragRegions.Bottom && ResizeDirections.Bottom) || IsAllowedResizeCorner();
		}

		protected virtual bool IsAllowedResizeCorner()
		{
			return (regions.NW && ResizeDirections.TopLeft) || (regions.SE && ResizeDirections.BottomRight) || (regions.NE && ResizeDirections.TopRight) || (regions.SW && ResizeDirections.BottomLeft);
		}

		private void ResetCursor()
		{
			globalCursorSetted = false;
			cursorChanged = false;
			Cursor.SetCursor(DefaultCursorTexture, DefaultCursorHotSpot, Compatibility.GetCursorMode());
		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
			ResetCursor();
			processDrag = false;
			OnEndResize.Invoke(this);
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
			if (processDrag && !eventData.used)
			{
				eventData.Use();
				if (canvas == null)
				{
					throw new MissingComponentException(base.gameObject.name + " not in Canvas hierarchy.");
				}
				Vector2 localPoint;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position, CurrentCamera, out localPoint);
				Vector2 localPoint2;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, eventData.position - eventData.delta, CurrentCamera, out localPoint2);
				Vector2 delta = localPoint - localPoint2;
				if (UpdateRectTransform)
				{
					PerformUpdateRectTransform(delta);
				}
				if (UpdateLayoutElement)
				{
					PerformUpdateLayoutElement(delta);
				}
			}
		}

		private void PerformUpdateRectTransform(Vector2 delta)
		{
			Vector2 pivot = RectTransform.pivot;
			Vector2 vector = RectTransform.rect.size;
			Vector2 vector2 = vector;
			Vector2 vector3 = new Vector2(1f, 1f);
			if (IsAllowedResizeHorizontal())
			{
				vector3.x = (dragRegions.Right ? 1 : (-1));
				vector.x = Mathf.Max(MinSize.x, vector.x + vector3.x * delta.x);
				if (MaxSize.x != 0f)
				{
					vector.x = Mathf.Min(MaxSize.x, vector.x);
				}
			}
			if (IsAllowedResizeVertical())
			{
				vector3.y = (dragRegions.Top ? 1 : (-1));
				vector.y = Mathf.Max(MinSize.y, vector.y + vector3.y * delta.y);
				if (MaxSize.y != 0f)
				{
					vector.y = Mathf.Min(MaxSize.y, vector.y);
				}
			}
			if (KeepAspectRatio)
			{
				vector = FixAspectRatio(vector, vector2);
			}
			Vector2 vector4 = new Vector2((!dragRegions.Right) ? (pivot.x - 1f) : pivot.x, (!dragRegions.Top) ? (pivot.y - 1f) : pivot.y);
			Vector2 vector5 = vector - vector2;
			vector5 = new Vector2(vector5.x * vector4.x, vector5.y * vector4.y);
			RectTransform.anchoredPosition += vector5;
			RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, vector.x);
			RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, vector.y);
		}

		protected virtual Vector2 FixAspectRatio(Vector2 newSize, Vector2 baseSize)
		{
			Vector2 result = newSize;
			float num = baseSize.x / baseSize.y;
			Vector2 vector = new Vector2(Mathf.Abs(newSize.x - baseSize.x), Mathf.Abs(newSize.y - baseSize.y));
			if (vector.x >= vector.y)
			{
				result.y = result.x / num;
			}
			else
			{
				result.x = result.y * num;
			}
			return result;
		}

		private void PerformUpdateLayoutElement(Vector2 delta)
		{
			Vector2 vector = new Vector2(LayoutElement.preferredWidth, LayoutElement.preferredHeight);
			Vector2 baseSize = vector;
			if (dragRegions.Left || dragRegions.Right)
			{
				int num = (dragRegions.Right ? 1 : (-1));
				float b = Mathf.Max(MinSize.x, LayoutElement.preferredWidth + (float)num * delta.x);
				if (MaxSize.x != 0f)
				{
					vector.x = Mathf.Min(MaxSize.x, b);
				}
			}
			if (dragRegions.Top || dragRegions.Bottom)
			{
				int num2 = (dragRegions.Top ? 1 : (-1));
				float b2 = Mathf.Max(MinSize.y, LayoutElement.preferredHeight + (float)num2 * delta.y);
				if (MaxSize.y != 0f)
				{
					vector.y = Mathf.Min(MaxSize.y, b2);
				}
			}
			if (KeepAspectRatio)
			{
				vector = FixAspectRatio(vector, baseSize);
			}
			LayoutElement.preferredWidth = vector.x;
			LayoutElement.preferredHeight = vector.y;
		}
	}
}
