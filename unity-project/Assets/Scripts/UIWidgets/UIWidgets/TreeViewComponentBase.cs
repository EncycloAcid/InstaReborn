using System;
using System.Collections;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TreeViewComponentBase<T> : ListViewItem, IViewData<ListNode<T>>
	{
		public Image Icon;

		public Text Text;

		public TreeNodeToggle Toggle;

		private Image toggleImage;

		public NodeToggleEvent ToggleEvent = new NodeToggleEvent();

		[FormerlySerializedAs("Filler")]
		public LayoutElement Indentation;

		public NodeToggle OnNodeExpand;

		public bool AnimateArrow;

		public Sprite NodeOpened;

		public Sprite NodeClosed;

		public float PaddingPerLevel = 30f;

		public bool SetNativeSize = true;

		protected IEnumerator AnimationCoroutine;

		public override Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[1] { Text };
			}
		}

		protected Image ToggleImage
		{
			get
			{
				if (toggleImage == null)
				{
					toggleImage = Toggle.GetComponent<Image>();
				}
				return toggleImage;
			}
		}

		[Obsolete("Use Indentation instead.")]
		public LayoutElement Filler
		{
			get
			{
				return Indentation;
			}
			set
			{
				Indentation = value;
			}
		}

		public TreeNode<T> Node { get; protected set; }

		protected override void Start()
		{
			base.Start();
			Toggle.OnClick.AddListener(ToggleNode);
		}

		protected override void OnDestroy()
		{
			if (Toggle != null)
			{
				Toggle.OnClick.RemoveListener(ToggleNode);
			}
			base.OnDestroy();
		}

		protected virtual void ToggleNode()
		{
			if (AnimationCoroutine != null)
			{
				StopCoroutine(AnimationCoroutine);
			}
			SetToggle(Node.IsExpanded);
			ToggleEvent.Invoke(Index);
			if (OnNodeExpand == NodeToggle.Rotate)
			{
				if (AnimateArrow)
				{
					AnimationCoroutine = ((!Node.IsExpanded) ? OpenCoroutine() : CloseCoroutine());
					StartCoroutine(AnimationCoroutine);
				}
			}
			else
			{
				SetToggle(Node.IsExpanded);
			}
		}

		protected virtual void SetToggleSprite(bool isExpanded)
		{
			ToggleImage.sprite = ((!isExpanded) ? NodeClosed : NodeOpened);
		}

		protected virtual IEnumerator OpenCoroutine()
		{
			RectTransform rect = Toggle.transform as RectTransform;
			yield return StartCoroutine(Animations.RotateZ(rect, 0.2f, -90f, 0f));
		}

		protected virtual IEnumerator CloseCoroutine()
		{
			RectTransform rect = Toggle.transform as RectTransform;
			yield return StartCoroutine(Animations.RotateZ(rect, 0.2f, 0f, -90f));
		}

		protected virtual void SetToggleRotation(bool isExpanded)
		{
			if (!(Toggle == null))
			{
				Toggle.transform.localRotation = Quaternion.Euler(0f, 0f, isExpanded ? (-90) : 0);
			}
		}

		protected virtual void SetToggle(bool isExpanded)
		{
			if (OnNodeExpand == NodeToggle.Rotate)
			{
				SetToggleRotation(isExpanded);
			}
			else
			{
				SetToggleSprite(isExpanded);
			}
		}

		public void SetData(ListNode<T> item)
		{
			SetData(item.Node, item.Depth);
		}

		public virtual void SetData(TreeNode<T> node, int depth)
		{
			if (node != null)
			{
				Node = node;
				SetToggle(Node.IsExpanded);
			}
			if (Indentation != null)
			{
				Indentation.minWidth = (float)depth * PaddingPerLevel;
				Indentation.preferredWidth = (float)depth * PaddingPerLevel;
				Indentation.flexibleWidth = 0f;
			}
			if (Toggle != null && Toggle.gameObject != null)
			{
				bool flag = node != null && node.Nodes != null && node.Nodes.Count > 0;
				if (Toggle.gameObject.activeSelf != flag)
				{
					Toggle.gameObject.SetActive(flag);
				}
			}
		}

		public override void SetStyle(StyleImage styleBackground, StyleText styleText, Style style)
		{
			base.SetStyle(styleBackground, styleText, style);
			PaddingPerLevel = style.TreeView.PaddingPerLevel;
			style.TreeView.Toggle.ApplyTo(ToggleImage);
			OnNodeExpand = style.TreeView.OnNodeExpand;
			AnimateArrow = style.TreeView.AnimateArrow;
			NodeOpened = style.TreeView.NodeOpened;
			NodeClosed = style.TreeView.NodeClosed;
			styleText.ApplyTo(Text);
		}
	}
}
