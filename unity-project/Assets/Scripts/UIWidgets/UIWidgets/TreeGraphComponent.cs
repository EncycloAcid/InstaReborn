using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(MultipleConnector))]
	public abstract class TreeGraphComponent<T> : MonoBehaviour, IStylable
	{
		[SerializeField]
		public Image Background;

		protected TreeNode<T> Node;

		public virtual Graphic[] GraphicsForeground
		{
			get
			{
				return new Graphic[0];
			}
		}

		public virtual Graphic[] GraphicsBackground
		{
			get
			{
				return new Graphic[1] { Background };
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!(Background != null))
			{
				Transform transform = base.transform.Find("Background");
				if (!(transform == null))
				{
					Background = transform.GetComponent<Image>();
				}
			}
		}

		public abstract void SetData(TreeNode<T> node);

		public virtual void MovedToCache()
		{
		}

		public virtual void ToggleVisibility()
		{
			Node.IsVisible = !Node.IsVisible;
		}

		public virtual void ToggleExpanded()
		{
			Node.IsExpanded = !Node.IsExpanded;
		}

		public virtual void SetStyle(StyleImage styleBackground, StyleText styleText, Style style)
		{
			styleBackground.ApplyTo(Background);
			Graphic[] graphicsForeground = GraphicsForeground;
			foreach (Graphic graphic in graphicsForeground)
			{
				if (graphic != null)
				{
					styleText.ApplyTo(graphic.gameObject);
				}
			}
			MultipleConnector component = GetComponent<MultipleConnector>();
			component.color = style.Collections.DefaultColor;
		}

		public virtual bool SetStyle(Style style)
		{
			SetStyle(style.Collections.DefaultItemBackground, style.Collections.DefaultItemText, style);
			return true;
		}
	}
}
