using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleText : IStyleDefaultValues
	{
		[SerializeField]
		[Header("Character")]
		public bool ChangeFont = true;

		[SerializeField]
		public Font Font;

		[SerializeField]
		public ScriptableObject FontTMPro;

		[SerializeField]
		public bool ChangeFontStyle;

		[SerializeField]
		public FontStyle FontStyle;

		[SerializeField]
		public bool ChangeSize;

		[SerializeField]
		public int Size = 18;

		[SerializeField]
		public bool ChangeLineSpacing;

		[SerializeField]
		public int LineSpacing = 1;

		[SerializeField]
		public bool ChangeRichText;

		[SerializeField]
		public bool RichText = true;

		[Header("Paragraph")]
		[SerializeField]
		public bool ChangeAlignment;

		[SerializeField]
		public TextAnchor Alignment;

		[SerializeField]
		public bool ChangeHorizontalOverflow;

		[SerializeField]
		public HorizontalWrapMode HorizontalOverflow;

		[SerializeField]
		public bool ChangeVerticalOverflow;

		[SerializeField]
		public VerticalWrapMode VerticalOverflow;

		[SerializeField]
		public bool ChangeBestFit;

		[SerializeField]
		public bool BestFit;

		[SerializeField]
		public int MinSize = 10;

		[SerializeField]
		public int MaxSize = 40;

		[Header("Other")]
		[SerializeField]
		public bool ChangeColor = true;

		[SerializeField]
		public Color Color = new Color32(byte.MaxValue, 215, 115, byte.MaxValue);

		[SerializeField]
		public bool ChangeMaterial;

		[SerializeField]
		public Material Material;

		public virtual void ApplyTo(GameObject go, bool isInputField = false)
		{
			if (go != null)
			{
				ApplyTo(go.GetComponent<Text>(), isInputField);
			}
			Style.TMProSupport(this, go);
		}

		public virtual void ApplyTo(Transform transform, bool isInputField = false)
		{
			if (transform != null)
			{
				ApplyTo(transform.gameObject, isInputField);
			}
		}

		public virtual void ApplyTo(InputField component)
		{
			if (component != null)
			{
				ApplyTo(component.textComponent, true);
				if (component.placeholder != null)
				{
					ApplyTo(component.placeholder.gameObject, true);
				}
			}
		}

		public virtual void ApplyTo(Text component, bool isInputField = false)
		{
			if (!(component == null))
			{
				if (ChangeFont && Font != null)
				{
					component.font = Font;
				}
				if (ChangeFontStyle)
				{
					component.fontStyle = FontStyle;
				}
				if (ChangeSize)
				{
					component.fontSize = Size;
				}
				if (ChangeLineSpacing)
				{
					component.lineSpacing = LineSpacing;
				}
				if (ChangeRichText && !isInputField)
				{
					component.supportRichText = RichText;
				}
				if (ChangeAlignment)
				{
					component.alignment = Alignment;
				}
				if (ChangeHorizontalOverflow)
				{
					component.horizontalOverflow = HorizontalOverflow;
				}
				if (ChangeVerticalOverflow)
				{
					component.verticalOverflow = VerticalOverflow;
				}
				if (ChangeBestFit && !isInputField)
				{
					component.resizeTextForBestFit = BestFit;
					component.resizeTextMinSize = MinSize;
					component.resizeTextMaxSize = MaxSize;
				}
				if (ChangeColor)
				{
					component.color = Color;
				}
				if (ChangeMaterial)
				{
					component.material = Material;
				}
				component.SetAllDirty();
			}
		}
	}
}
