using System.Collections.Generic;
using System.ComponentModel;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class TreeGraphCustom<TItem, TComponent> : MonoBehaviour, IStylable where TComponent : TreeGraphComponent<TItem>
	{
		[SerializeField]
		private ObservableList<TreeNode<TItem>> nodes = new ObservableList<TreeNode<TItem>>();

		[SerializeField]
		private TreeGraphDirections direction;

		[SerializeField]
		private TComponent defaultItem;

		[SerializeField]
		private RectTransform container;

		protected LayoutElement ContainerLayoutElement;

		[SerializeField]
		[Tooltip("Empty space between nodes.")]
		private Vector2 spacing;

		protected Vector2 ComponentSize = Vector2.zero;

		private bool isInited;

		protected bool ContainerSizeChanged;

		protected Stack<TComponent> Cache = new Stack<TComponent>();

		protected Stack<TComponent> Used = new Stack<TComponent>();

		[DataBindField]
		public virtual ObservableList<TreeNode<TItem>> Nodes
		{
			get
			{
				return nodes;
			}
			set
			{
				if (nodes != null)
				{
					nodes.OnChange -= NodesChanged;
					TreeNode<TItem> treeNode = new TreeNode<TItem>(default(TItem));
					treeNode.Nodes = nodes;
				}
				nodes = value;
				Refresh();
				if (nodes != null)
				{
					nodes.OnChange += NodesChanged;
				}
			}
		}

		public TreeGraphDirections Direction
		{
			get
			{
				return direction;
			}
			set
			{
				if (direction != value)
				{
					direction = value;
					Refresh();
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
				if (!(defaultItem != value))
				{
					return;
				}
				defaultItem = value;
				if (isInited)
				{
					defaultItem.gameObject.SetActive(false);
					RectTransform rectTransform = defaultItem.transform as RectTransform;
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.zero;
					rectTransform.pivot = new Vector2(0.5f, 0.5f);
					ResetComponents();
					Cache.ForEach((TComponent x) =>
					{
						Object.Destroy(x.gameObject);
					});
					ComponentSize = GetComponentSize(value);
					Refresh();
				}
			}
		}

		public RectTransform Container
		{
			get
			{
				return container;
			}
			set
			{
				if (container != value)
				{
					ChangeContainer(value);
					ResetComponents();
					Cache.ForEach((TComponent x) =>
					{
						Object.Destroy(x.gameObject);
					});
					Refresh();
				}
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
				if (spacing != value)
				{
					spacing = value;
					Refresh();
				}
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public void Init()
		{
			if (!isInited)
			{
				isInited = true;
				ChangeContainer(container);
				TComponent val = DefaultItem;
				RectTransform rectTransform = val.transform as RectTransform;
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.zero;
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				TComponent val2 = DefaultItem;
				val2.gameObject.SetActive(false);
				ComponentSize = GetComponentSize(defaultItem);
				Refresh();
			}
		}

		protected virtual void ChangeContainer(RectTransform value)
		{
			if (value == null)
			{
				value = base.transform as RectTransform;
			}
			if (container != null)
			{
				ResizeListener component = container.GetComponent<ResizeListener>();
				if (component != null)
				{
					component.OnResize.RemoveListener(SizeChanged);
				}
			}
			container = value;
			if (container != null)
			{
				ResizeListener orAddComponent = Utilites.GetOrAddComponent<ResizeListener>(container);
				orAddComponent.OnResize.AddListener(SizeChanged);
				ContainerLayoutElement = Utilites.GetOrAddComponent<LayoutElement>(container);
			}
		}

		protected virtual Vector2 GetComponentSize(TComponent defaultItemComponent)
		{
			LayoutUtilites.UpdateLayoutsRecursive(defaultItemComponent);
			return (defaultItemComponent.transform as RectTransform).rect.size;
		}

		protected virtual void SizeChanged()
		{
			ContainerSizeChanged = true;
		}

		protected virtual void Update()
		{
			if (ContainerSizeChanged)
			{
				ContainerSizeChanged = false;
				Refresh();
			}
		}

		protected virtual void NodesChanged()
		{
			Refresh();
		}

		public virtual void Refresh()
		{
			if (isInited && Nodes != null)
			{
				ResetComponents();
				Vector2 nodesSize = GetNodesSize(Nodes);
				ContainerLayoutElement.minWidth = nodesSize.x;
				ContainerLayoutElement.minHeight = nodesSize.y;
				DisplayNodes(Nodes);
			}
		}

		protected virtual void DisplayNodes(ObservableList<TreeNode<TItem>> nodesToDisplay)
		{
			if (nodesToDisplay == null)
			{
				return;
			}
			Vector2 zero = Vector2.zero;
			Vector2 position = GetStartPosition();
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)nodesToDisplay)
			{
				if (item.IsVisible)
				{
					zero = DisplayNode(item, null, position);
					position = GetNextPosition(position, zero);
				}
			}
		}

		protected virtual Vector2 GetStartPosition()
		{
			Vector2 size = Container.rect.size;
			switch (Direction)
			{
			case TreeGraphDirections.TopToBottom:
				return new Vector2(0f, 0f - size.y + ComponentSize.y / 2f);
			case TreeGraphDirections.BottomToTop:
				return new Vector2(0f, (0f - ComponentSize.y) / 2f);
			case TreeGraphDirections.LeftToRight:
				return new Vector2(ComponentSize.x / 2f, 0f - size.y);
			case TreeGraphDirections.RightToLeft:
				return new Vector2(size.x - ComponentSize.x / 2f, 0f - size.y);
			default:
				throw new InvalidEnumArgumentException("Unsupported direction: " + Direction);
			}
		}

		protected virtual Vector2 GetNextPosition(Vector2 position, Vector2 size)
		{
			return (!IsHorizontal()) ? new Vector2(position.x + size.x + spacing.x, position.y) : new Vector2(position.x, position.y + size.y + spacing.y);
		}

		protected virtual Vector2 GetNextLevelPosition(Vector2 position)
		{
			float num = ((!IsHorizontal()) ? (ComponentSize.y + spacing.y) : (ComponentSize.x + spacing.x));
			switch (Direction)
			{
			case TreeGraphDirections.TopToBottom:
				return new Vector2(position.x, position.y + num);
			case TreeGraphDirections.BottomToTop:
				return new Vector2(position.x, position.y - num);
			case TreeGraphDirections.LeftToRight:
				return new Vector2(position.x + num, position.y);
			case TreeGraphDirections.RightToLeft:
				return new Vector2(position.x - num, position.y);
			default:
				throw new InvalidEnumArgumentException("Unsupported direction: " + Direction);
			}
		}

		protected virtual void DisplayNodes(ObservableList<TreeNode<TItem>> nodesToDisplay, MultipleConnector connector, Vector2 position)
		{
			if (nodesToDisplay == null)
			{
				return;
			}
			Vector2 zero = Vector2.zero;
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)nodesToDisplay)
			{
				if (item.IsVisible)
				{
					zero = DisplayNode(item, connector, position);
					position = GetNextPosition(position, zero);
				}
			}
		}

		protected virtual Vector2 DisplayNode(TreeNode<TItem> node, MultipleConnector connector, Vector2 position)
		{
			TComponent componentInstance = GetComponentInstance();
			Vector2 nodeSize = GetNodeSize(node);
			(componentInstance.transform as RectTransform).anchoredPosition = ((!IsHorizontal()) ? new Vector2(position.x + nodeSize.x / 2f, 0f - position.y) : new Vector2(position.x, 0f - position.y - nodeSize.y / 2f));
			componentInstance.SetData(node);
			if (connector != null)
			{
				ConnectorPosition connectorPosition = ConnectorPosition.Center;
				ConnectorPosition connectorPosition2 = ConnectorPosition.Center;
				switch (Direction)
				{
				case TreeGraphDirections.TopToBottom:
					connectorPosition = ConnectorPosition.Bottom;
					connectorPosition2 = ConnectorPosition.Top;
					break;
				case TreeGraphDirections.BottomToTop:
					connectorPosition = ConnectorPosition.Top;
					connectorPosition2 = ConnectorPosition.Bottom;
					break;
				case TreeGraphDirections.LeftToRight:
					connectorPosition = ConnectorPosition.Right;
					connectorPosition2 = ConnectorPosition.Left;
					break;
				case TreeGraphDirections.RightToLeft:
					connectorPosition = ConnectorPosition.Left;
					connectorPosition2 = ConnectorPosition.Right;
					break;
				default:
					throw new InvalidEnumArgumentException("Unsupported direction: " + Direction);
				}
				ConnectorLine connectorLine = new ConnectorLine();
				connectorLine.Target = componentInstance.transform as RectTransform;
				connectorLine.Start = connectorPosition;
				connectorLine.End = connectorPosition2;
				connectorLine.Thickness = 1f;
				connectorLine.Type = ConnectorType.Straight;
				ConnectorLine item = connectorLine;
				connector.Lines.Add(item);
			}
			if (node.IsExpanded)
			{
				Vector2 nextLevelPosition = GetNextLevelPosition(position);
				DisplayNodes(node.Nodes, componentInstance.GetComponent<MultipleConnector>(), nextLevelPosition);
			}
			return nodeSize;
		}

		protected TComponent GetComponentInstance()
		{
			TComponent val;
			if (Cache.Count > 0)
			{
				val = Cache.Pop();
			}
			else
			{
				val = Compatibility.Instantiate(defaultItem);
				val.transform.SetParent(container, false);
				Utilites.FixInstantiated(defaultItem, val);
			}
			val.gameObject.SetActive(true);
			Used.Push(val);
			return val;
		}

		protected void ResetComponents()
		{
			Used.ForEach(ResetComponent);
		}

		protected void ResetComponent(TComponent component)
		{
			component.MovedToCache();
			component.GetComponent<MultipleConnector>().Lines.Clear();
			component.gameObject.SetActive(false);
			Cache.Push(component);
		}

		protected virtual Vector2 GetNodesSize(ObservableList<TreeNode<TItem>> displayNodes)
		{
			Vector2 zero = Vector2.zero;
			if (displayNodes == null)
			{
				return zero;
			}
			foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)displayNodes)
			{
				if (item.IsVisible)
				{
					Vector2 nodeSize = GetNodeSize(item);
					if (IsHorizontal())
					{
						zero.y += nodeSize.y + spacing.y;
						zero.x = Mathf.Max(zero.x, nodeSize.x);
					}
					else
					{
						zero.x += nodeSize.x + spacing.x;
						zero.y = Mathf.Max(zero.y, nodeSize.y);
					}
				}
			}
			if (zero != Vector2.zero)
			{
				if (IsHorizontal())
				{
					zero.y -= spacing.y;
				}
				else
				{
					zero.x -= spacing.x;
				}
			}
			return zero;
		}

		protected virtual Vector2 GetNodeSize(TreeNode<TItem> node)
		{
			Vector2 zero = Vector2.zero;
			if (node.IsExpanded && node.Nodes != null)
			{
				foreach (TreeNode<TItem> item in (IEnumerable<TreeNode<TItem>>)node.Nodes)
				{
					if (item.IsVisible)
					{
						Vector2 nodeSize = GetNodeSize(item);
						if (IsHorizontal())
						{
							zero.y += nodeSize.y + spacing.y;
							zero.x = Mathf.Max(zero.x, nodeSize.x);
						}
						else
						{
							zero.x += nodeSize.x + spacing.x;
							zero.y = Mathf.Max(zero.y, nodeSize.y);
						}
					}
				}
			}
			if (zero == Vector2.zero)
			{
				return ComponentSize;
			}
			if (IsHorizontal())
			{
				zero.y -= spacing.y;
				zero.x += ComponentSize.x + spacing.x;
			}
			else
			{
				zero.x -= spacing.x;
				zero.y += ComponentSize.y + spacing.y;
			}
			return zero;
		}

		protected bool IsHorizontal()
		{
			return Direction == TreeGraphDirections.LeftToRight || Direction == TreeGraphDirections.RightToLeft;
		}

		public virtual bool SetStyle(Style style)
		{
			if (defaultItem != null)
			{
				defaultItem.SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
			}
			if (Used != null)
			{
				Used.ForEach((TComponent x) =>
				{
					x.SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
				});
			}
			if (Cache != null)
			{
				Cache.ForEach((TComponent x) =>
				{
					x.SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
				});
			}
			return true;
		}
	}
}
