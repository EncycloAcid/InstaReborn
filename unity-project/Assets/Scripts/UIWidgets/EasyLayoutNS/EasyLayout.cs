using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EasyLayoutNS
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("UI/UIWidgets/EasyLayout")]
	public class EasyLayout : LayoutGroup, INotifyPropertyChanged
	{
		[SerializeField]
		public UnityEvent SettingsChanged = new UnityEvent();

		[SerializeField]
		[FormerlySerializedAs("GroupPosition")]
		private Anchors groupPosition;

		[SerializeField]
		[FormerlySerializedAs("Stacking")]
		private Stackings stacking;

		[SerializeField]
		[FormerlySerializedAs("LayoutType")]
		private LayoutTypes layoutType;

		[SerializeField]
		[FormerlySerializedAs("CompactConstraint")]
		private CompactConstraints compactConstraint;

		[SerializeField]
		[FormerlySerializedAs("CompactConstraintCount")]
		private int compactConstraintCount = 1;

		[SerializeField]
		[FormerlySerializedAs("GridConstraint")]
		private GridConstraints gridConstraint;

		[SerializeField]
		[FormerlySerializedAs("GridConstraintCount")]
		private int gridConstraintCount = 1;

		[SerializeField]
		[FormerlySerializedAs("RowAlign")]
		private HorizontalAligns rowAlign;

		[SerializeField]
		[FormerlySerializedAs("InnerAlign")]
		private InnerAligns innerAlign;

		[SerializeField]
		[FormerlySerializedAs("CellAlign")]
		private Anchors cellAlign;

		[SerializeField]
		[FormerlySerializedAs("Spacing")]
		private Vector2 spacing = new Vector2(5f, 5f);

		[SerializeField]
		[FormerlySerializedAs("Symmetric")]
		private bool symmetric = true;

		[SerializeField]
		[FormerlySerializedAs("Margin")]
		private Vector2 margin = new Vector2(5f, 5f);

		[SerializeField]
		[FormerlySerializedAs("PaddingInner")]
		private Padding paddingInner;

		[SerializeField]
		[FormerlySerializedAs("MarginTop")]
		private float marginTop = 5f;

		[SerializeField]
		[FormerlySerializedAs("MarginBottom")]
		private float marginBottom = 5f;

		[SerializeField]
		[FormerlySerializedAs("MarginLeft")]
		private float marginLeft = 5f;

		[SerializeField]
		[FormerlySerializedAs("MarginRight")]
		private float marginRight = 5f;

		[SerializeField]
		[FormerlySerializedAs("RightToLeft")]
		private bool rightToLeft;

		[SerializeField]
		[FormerlySerializedAs("TopToBottom")]
		private bool topToBottom = true;

		[SerializeField]
		[FormerlySerializedAs("SkipInactive")]
		private bool skipInactive = true;

		private Func<IEnumerable<GameObject>, IEnumerable<GameObject>> filter;

		[SerializeField]
		[FormerlySerializedAs("ChildrenWidth")]
		private ChildrenSize childrenWidth;

		[SerializeField]
		[FormerlySerializedAs("ChildrenHeight")]
		private ChildrenSize childrenHeight;

		[SerializeField]
		[Obsolete("Use ChildrenWidth with ChildrenSize.SetPreferred instead.")]
		public bool ControlWidth;

		[SerializeField]
		[Obsolete("Use ChildrenHeight with ChildrenSize.SetPreferred instead.")]
		[FormerlySerializedAs("ControlHeight")]
		public bool ControlHeight;

		[SerializeField]
		[Obsolete("Use ChildrenWidth with ChildrenSize.SetMaxFromPreferred instead.")]
		[FormerlySerializedAs("MaxWidth")]
		public bool MaxWidth;

		[SerializeField]
		[Obsolete("Use ChildrenHeight with ChildrenSize.SetMaxFromPreferred instead.")]
		[FormerlySerializedAs("MaxHeight")]
		public bool MaxHeight;

		private Vector2 blockSize;

		private Vector2 uiSize;

		private List<float> widths = new List<float>();

		private EasyLayoutPositioner positioner;

		private EasyLayoutResizer resizer;

		protected List<LayoutElementInfo> ElementsInfo = new List<LayoutElementInfo>();

		private Stack<LayoutElementInfo> layoutElementInfoCache = new Stack<LayoutElementInfo>();

		protected List<List<LayoutElementInfo>> LayoutElementsGroup = new List<List<LayoutElementInfo>>();

		[SerializeField]
		private int version;

		public Anchors GroupPosition
		{
			get
			{
				return groupPosition;
			}
			set
			{
				groupPosition = value;
				Changed("GroupPosition");
			}
		}

		public Stackings Stacking
		{
			get
			{
				return stacking;
			}
			set
			{
				stacking = value;
				Changed("Stacking");
			}
		}

		public LayoutTypes LayoutType
		{
			get
			{
				return layoutType;
			}
			set
			{
				layoutType = value;
				Changed("LayoutType");
			}
		}

		public CompactConstraints CompactConstraint
		{
			get
			{
				return compactConstraint;
			}
			set
			{
				compactConstraint = value;
				Changed("CompactConstraint");
			}
		}

		public int CompactConstraintCount
		{
			get
			{
				return Mathf.Max(1, compactConstraintCount);
			}
			set
			{
				compactConstraintCount = value;
				Changed("CompactConstraintCount");
			}
		}

		public GridConstraints GridConstraint
		{
			get
			{
				return gridConstraint;
			}
			set
			{
				gridConstraint = value;
				Changed("GridConstraint");
			}
		}

		public int GridConstraintCount
		{
			get
			{
				return Mathf.Max(1, gridConstraintCount);
			}
			set
			{
				gridConstraintCount = value;
				Changed("GridConstraintCount");
			}
		}

		public int ConstraintCount
		{
			get
			{
				if (LayoutType == LayoutTypes.Compact)
				{
					return CompactConstraintCount;
				}
				return GridConstraintCount;
			}
		}

		public HorizontalAligns RowAlign
		{
			get
			{
				return rowAlign;
			}
			set
			{
				rowAlign = value;
				Changed("RowAlign");
			}
		}

		public InnerAligns InnerAlign
		{
			get
			{
				return innerAlign;
			}
			set
			{
				innerAlign = value;
				Changed("InnerAlign");
			}
		}

		public Anchors CellAlign
		{
			get
			{
				return cellAlign;
			}
			set
			{
				cellAlign = value;
				Changed("CellAlign");
			}
		}

		public Vector2 Spacing
		{
			get
			{
				return spacing;
			}
			set
			{
				spacing = value;
				Changed("Spacing");
			}
		}

		public bool Symmetric
		{
			get
			{
				return symmetric;
			}
			set
			{
				symmetric = value;
				Changed("Symmetric");
			}
		}

		public Vector2 Margin
		{
			get
			{
				return margin;
			}
			set
			{
				margin = value;
				Changed("Margin");
			}
		}

		public Padding PaddingInner
		{
			get
			{
				return paddingInner;
			}
			set
			{
				paddingInner = value;
				Changed("PaddingInner");
			}
		}

		public float MarginTop
		{
			get
			{
				return marginTop;
			}
			set
			{
				marginTop = value;
				Changed("MarginTop");
			}
		}

		public float MarginBottom
		{
			get
			{
				return marginBottom;
			}
			set
			{
				marginBottom = value;
				Changed("MarginBottom");
			}
		}

		public float MarginLeft
		{
			get
			{
				return marginLeft;
			}
			set
			{
				marginLeft = value;
				Changed("MarginLeft");
			}
		}

		public float MarginRight
		{
			get
			{
				return marginRight;
			}
			set
			{
				marginRight = value;
				Changed("MarginRight");
			}
		}

		public bool RightToLeft
		{
			get
			{
				return rightToLeft;
			}
			set
			{
				rightToLeft = value;
				Changed("RightToLeft");
			}
		}

		public bool TopToBottom
		{
			get
			{
				return topToBottom;
			}
			set
			{
				topToBottom = value;
				Changed("TopToBottom");
			}
		}

		public bool SkipInactive
		{
			get
			{
				return skipInactive;
			}
			set
			{
				skipInactive = value;
				Changed("SkipInactive");
			}
		}

		public Func<IEnumerable<GameObject>, IEnumerable<GameObject>> Filter
		{
			get
			{
				return filter;
			}
			set
			{
				filter = value;
				Changed("Filter");
			}
		}

		public ChildrenSize ChildrenWidth
		{
			get
			{
				return childrenWidth;
			}
			set
			{
				childrenWidth = value;
				Changed("ChildrenWidth");
			}
		}

		public ChildrenSize ChildrenHeight
		{
			get
			{
				return childrenHeight;
			}
			set
			{
				childrenHeight = value;
				Changed("ChildrenHeight");
			}
		}

		public Vector2 BlockSize
		{
			get
			{
				return blockSize;
			}
			protected set
			{
				blockSize = value;
			}
		}

		public Vector2 UISize
		{
			get
			{
				return uiSize;
			}
			protected set
			{
				uiSize = value;
			}
		}

		public override float minHeight => BlockSize[1];

		public override float minWidth => BlockSize[0];

		public override float preferredHeight => BlockSize[1];

		public override float preferredWidth => BlockSize[0];

		protected EasyLayoutPositioner Positioner
		{
			get
			{
				if (positioner == null)
				{
					positioner = new EasyLayoutPositioner(this);
				}
				return positioner;
			}
		}

		protected EasyLayoutResizer Resizer
		{
			get
			{
				if (resizer == null)
				{
					resizer = new EasyLayoutResizer(this);
				}
				return resizer;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged = delegate
		{
		};

		protected void Changed(string propertyName)
		{
			SetDirty();
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			SettingsChanged.Invoke();
		}

		protected override void OnDisable()
		{
			Resizer.Clear();
			base.OnDisable();
		}

		protected virtual void OnRectTransformRemoved()
		{
			SetDirty();
		}

		public override void SetLayoutHorizontal()
		{
			RepositionUIElements();
		}

		public override void SetLayoutVertical()
		{
		}

		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			CalculateLayoutSize();
		}

		public override void CalculateLayoutInputVertical()
		{
			CalculateLayoutSize();
		}

		private void CalculateSize()
		{
			if (LayoutElementsGroup.Count == 0)
			{
				UISize = Vector2.zero;
			}
			else
			{
				UISize = new Vector2(GetWidth(), GetHeight());
			}
			if (Symmetric)
			{
				BlockSize = new Vector2(UISize.x + Margin.x * 2f, UISize.y + Margin.y * 2f);
			}
			else
			{
				BlockSize = new Vector2(UISize.x + MarginLeft + MarginRight, UISize.y + MarginTop + MarginBottom);
			}
		}

		private float GetHeight()
		{
			float num = Spacing.y * (float)(LayoutElementsGroup.Count - 1);
			foreach (List<LayoutElementInfo> item in LayoutElementsGroup)
			{
				float num2 = 0f;
				foreach (LayoutElementInfo item2 in item)
				{
					num2 = Mathf.Max(num2, item2.Height);
				}
				num += num2;
			}
			return num + PaddingInner.Top + PaddingInner.Bottom;
		}

		private float GetWidth()
		{
			foreach (List<LayoutElementInfo> item in LayoutElementsGroup)
			{
				for (int i = 0; i < item.Count; i++)
				{
					if (widths.Count == i)
					{
						widths.Add(0f);
					}
					widths[i] = Mathf.Max(widths[i], item[i].Width);
				}
			}
			float num = (float)widths.Count * Spacing.x - Spacing.x + PaddingInner.Left + PaddingInner.Right;
			foreach (float width in widths)
			{
				num += width;
			}
			widths.Clear();
			return num;
		}

		public void NeedUpdateLayout()
		{
			UpdateLayout();
		}

		public void CalculateLayoutSize()
		{
			GroupLayoutElements();
		}

		private void RepositionUIElements()
		{
			GroupLayoutElements();
			Positioner.SetPositions(LayoutElementsGroup);
		}

		public void UpdateLayout()
		{
			CalculateLayoutInputHorizontal();
			SetLayoutHorizontal();
			CalculateLayoutInputVertical();
			SetLayoutVertical();
		}

		protected static bool IsIgnoreLayout(Transform rect)
		{
			return rect.GetComponent<ILayoutIgnorer>()?.ignoreLayout ?? false;
		}

		protected void ElementsInfoUpdate()
		{
			List<RectTransform> list = base.rectChildren;
			if (!SkipInactive)
			{
				list = new List<RectTransform>();
				foreach (Transform item in base.transform)
				{
					if (!IsIgnoreLayout(item))
					{
						list.Add(item as RectTransform);
					}
				}
			}
			if (Filter != null)
			{
				list = ApplyFilter(list);
			}
			ElementInfoReset();
			foreach (RectTransform item2 in list)
			{
				ElementsInfo.Add(ElementInfoCreate(item2));
			}
			Resizer.ResizeElements(ElementsInfo);
		}

		protected void ElementInfoReset()
		{
			foreach (LayoutElementInfo item in ElementsInfo)
			{
				layoutElementInfoCache.Push(item);
			}
			ElementsInfo.Clear();
		}

		protected LayoutElementInfo ElementInfoCreate(RectTransform elem)
		{
			LayoutElementInfo layoutElementInfo = ((layoutElementInfoCache.Count <= 0) ? new LayoutElementInfo() : layoutElementInfoCache.Pop());
			layoutElementInfo.SetElement(elem, Resizer, this);
			return layoutElementInfo;
		}

		protected List<RectTransform> ApplyFilter(List<RectTransform> input)
		{
			List<GameObject> list = new List<GameObject>(input.Count);
			foreach (RectTransform item in input)
			{
				list.Add(item.gameObject);
			}
			List<RectTransform> list2 = new List<RectTransform>();
			foreach (GameObject item2 in Filter(list))
			{
				list2.Add(item2.transform as RectTransform);
			}
			return list2;
		}

		public float GetMarginTop()
		{
			return (!Symmetric) ? MarginTop : Margin.y;
		}

		public float GetMarginBottom()
		{
			return (!Symmetric) ? MarginBottom : Margin.y;
		}

		public float GetMarginLeft()
		{
			return (!Symmetric) ? MarginLeft : Margin.x;
		}

		public float GetMarginRight()
		{
			return (!Symmetric) ? MarginRight : Margin.y;
		}

		private static void ReverseList(List<LayoutElementInfo> list)
		{
			list.Reverse();
		}

		protected void GroupLayoutElements()
		{
			LayoutElementsGroup.Clear();
			float num = ((Stacking != Stackings.Horizontal) ? base.rectTransform.rect.height : base.rectTransform.rect.width);
			num -= ((Stacking != Stackings.Horizontal) ? (GetMarginTop() + GetMarginBottom()) : (GetMarginLeft() + GetMarginRight()));
			ElementsInfoUpdate();
			if (LayoutType == LayoutTypes.Compact)
			{
				EasyLayoutCompact.Group(ElementsInfo, num, this, LayoutElementsGroup);
			}
			else
			{
				EasyLayoutGrid.Group(ElementsInfo, num, this, LayoutElementsGroup);
			}
			if (!TopToBottom)
			{
				LayoutElementsGroup.Reverse();
			}
			if (RightToLeft)
			{
				LayoutElementsGroup.ForEach(ReverseList);
			}
			CalculateSize();
			Resizer.ResizeGroup(LayoutElementsGroup);
			foreach (List<LayoutElementInfo> item in LayoutElementsGroup)
			{
				foreach (LayoutElementInfo item2 in item)
				{
					item2.ApplyResize();
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Upgrade();
		}

		public virtual void Upgrade()
		{
			if (version == 0)
			{
				if (ControlWidth)
				{
					ChildrenWidth = ((!MaxWidth) ? ChildrenSize.SetPreferred : ChildrenSize.SetMaxFromPreferred);
				}
				if (ControlHeight)
				{
					ChildrenHeight = ((!MaxHeight) ? ChildrenSize.SetPreferred : ChildrenSize.SetMaxFromPreferred);
				}
			}
			version = 1;
		}
	}
}
