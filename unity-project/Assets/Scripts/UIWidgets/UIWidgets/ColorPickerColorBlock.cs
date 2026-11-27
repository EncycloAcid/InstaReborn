using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerColorBlock : MonoBehaviour
	{
		[SerializeField]
		private Image colorView;

		[SerializeField]
		private RectTransform alphaView;

		private ColorPickerInputMode inputMode;

		private ColorPickerPaletteMode paletteMode;

		public ColorRGBChangedEvent OnChangeRGB = new ColorRGBChangedEvent();

		public ColorHSVChangedEvent OnChangeHSV = new ColorHSVChangedEvent();

		public ColorAlphaChangedEvent OnChangeAlpha = new ColorAlphaChangedEvent();

		private bool isInited;

		protected Color32 currentColor;

		public Image ColorView
		{
			get
			{
				return colorView;
			}
			set
			{
				colorView = value;
				if (colorView != null)
				{
					UpdateView();
				}
			}
		}

		public RectTransform AlphaView
		{
			get
			{
				return alphaView;
			}
			set
			{
				alphaView = value;
				if (alphaView != null)
				{
					UpdateView();
				}
			}
		}

		public ColorPickerInputMode InputMode
		{
			get
			{
				return inputMode;
			}
			set
			{
				inputMode = value;
			}
		}

		public ColorPickerPaletteMode PaletteMode
		{
			get
			{
				return paletteMode;
			}
			set
			{
				paletteMode = value;
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				ColorView = colorView;
				AlphaView = alphaView;
			}
		}

		protected virtual void OnEnable()
		{
			UpdateView();
		}

		public void SetColor(Color32 color)
		{
			currentColor = color;
			UpdateView();
		}

		public void SetColor(ColorHSV color)
		{
			currentColor = color;
			UpdateView();
		}

		protected virtual void UpdateView()
		{
			Color color = currentColor;
			if (alphaView != null)
			{
				alphaView.anchorMax = new Vector2(color.a, alphaView.anchorMax.y);
				alphaView.sizeDelta = Vector2.zero;
			}
			if (colorView != null)
			{
				color.a = 1f;
				colorView.color = color;
			}
		}
	}
}
