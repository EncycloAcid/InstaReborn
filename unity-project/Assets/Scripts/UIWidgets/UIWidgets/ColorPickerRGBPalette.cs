using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerRGBPalette : MonoBehaviour
	{
		[SerializeField]
		private Image palette;

		private RectTransform paletteRect;

		private OnDragListener dragListener;

		private ClickListener clickListener;

		[SerializeField]
		private Shader paletteShader;

		[SerializeField]
		private RectTransform paletteCursor;

		[SerializeField]
		private Slider slider;

		[SerializeField]
		private Image sliderBackground;

		[SerializeField]
		private Shader sliderShader;

		private ColorPickerInputMode inputMode;

		private ColorPickerPaletteMode paletteMode;

		public ColorRGBChangedEvent OnChangeRGB = new ColorRGBChangedEvent();

		public ColorHSVChangedEvent OnChangeHSV = new ColorHSVChangedEvent();

		public ColorAlphaChangedEvent OnChangeAlpha = new ColorAlphaChangedEvent();

		private bool isInited;

		protected bool inUpdateMode;

		protected Color32 currentColor;

		public Image Palette
		{
			get
			{
				return palette;
			}
			set
			{
				SetPalette(value);
			}
		}

		public Shader PaletteShader
		{
			get
			{
				return paletteShader;
			}
			set
			{
				paletteShader = value;
				UpdateMaterial();
			}
		}

		public RectTransform PaletteCursor
		{
			get
			{
				return paletteCursor;
			}
			set
			{
				paletteCursor = value;
				if (paletteCursor != null)
				{
					UpdateView();
				}
			}
		}

		public Slider Slider
		{
			get
			{
				return slider;
			}
			set
			{
				SetSlider(value);
			}
		}

		public Image SliderBackground
		{
			get
			{
				return sliderBackground;
			}
			set
			{
				sliderBackground = value;
				UpdateMaterial();
			}
		}

		public Shader SliderShader
		{
			get
			{
				return sliderShader;
			}
			set
			{
				sliderShader = value;
				UpdateMaterial();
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
				SetPaletteMode(value);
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
				Palette = palette;
				Slider = slider;
				SliderBackground = sliderBackground;
			}
		}

		protected virtual void OnEnable()
		{
			UpdateMaterial();
		}

		protected virtual void SetPalette(Image value)
		{
			if (dragListener != null)
			{
				dragListener.OnDragEvent.RemoveListener(OnDrag);
			}
			palette = value;
			if (palette != null)
			{
				paletteRect = palette.transform as RectTransform;
				dragListener = Utilites.GetOrAddComponent<OnDragListener>(palette);
				dragListener.OnDragEvent.AddListener(OnDrag);
				clickListener = Utilites.GetOrAddComponent<ClickListener>(palette);
				clickListener.ClickEvent.AddListener(OnDrag);
				UpdateMaterial();
			}
			else
			{
				paletteRect = null;
			}
		}

		protected virtual void SetPaletteMode(ColorPickerPaletteMode value)
		{
			paletteMode = value;
			bool flag = paletteMode == ColorPickerPaletteMode.Red || paletteMode == ColorPickerPaletteMode.Green || paletteMode == ColorPickerPaletteMode.Blue;
			base.gameObject.SetActive(flag);
			if (flag)
			{
				UpdateView();
			}
		}

		protected virtual void SetSlider(Slider value)
		{
			if (slider != null)
			{
				slider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			slider = value;
			if (slider != null)
			{
				slider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		private void SliderValueChanged(float value)
		{
			ValueChanged();
		}

		protected virtual void ValueChanged()
		{
			if (!inUpdateMode)
			{
				currentColor = GetColor();
				OnChangeRGB.Invoke(currentColor);
			}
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

		protected virtual void OnDrag(PointerEventData eventData)
		{
			Vector2 size = paletteRect.rect.size;
			Vector2 localPoint;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(paletteRect, eventData.position, eventData.pressEventCamera, out localPoint);
			localPoint.x = Mathf.Clamp(localPoint.x, 0f, size.x);
			localPoint.y = Mathf.Clamp(localPoint.y, 0f - size.y, 0f);
			paletteCursor.localPosition = localPoint;
			ValueChanged();
		}

		protected Color32 GetColor()
		{
			Vector2 cursorCoords = GetCursorCoords();
			byte b = (byte)slider.value;
			byte b2 = (byte)Mathf.RoundToInt(cursorCoords.x);
			byte b3 = (byte)Mathf.RoundToInt(cursorCoords.y);
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Red:
				return new Color32(b, b3, b2, currentColor.a);
			case ColorPickerPaletteMode.Green:
				return new Color32(b3, b, b2, currentColor.a);
			case ColorPickerPaletteMode.Blue:
				return new Color32(b2, b3, b, currentColor.a);
			default:
				return currentColor;
			}
		}

		protected Vector2 GetCursorCoords()
		{
			Vector3 localPosition = paletteCursor.localPosition;
			Vector2 size = paletteRect.rect.size;
			float x = localPosition.x / size.x * 255f;
			float y = (localPosition.y / size.y + 1f) * 255f;
			return new Vector2(x, y);
		}

		protected virtual void UpdateView()
		{
			UpdateViewReal();
			Palette.gameObject.SetActive(false);
			Palette.gameObject.SetActive(true);
		}

		protected virtual void UpdateViewReal()
		{
			inUpdateMode = true;
			if (slider != null)
			{
				slider.value = GetSliderValue();
			}
			if (sliderBackground != null)
			{
				Color32[] sliderColors = GetSliderColors();
				sliderBackground.material.SetColor("_ColorBottom", sliderColors[0]);
				sliderBackground.material.SetColor("_ColorTop", sliderColors[1]);
			}
			if (paletteCursor != null && palette != null && paletteRect != null)
			{
				Vector2 paletteCoords = GetPaletteCoords();
				Vector2 size = paletteRect.rect.size;
				paletteCursor.localPosition = new Vector3(paletteCoords.x / 255f * size.x, (0f - (1f - paletteCoords.y / 255f)) * size.y, 0f);
			}
			if (palette != null)
			{
				Color[] paletteColors = GetPaletteColors();
				palette.material.SetColor("_ColorLeft", paletteColors[0]);
				palette.material.SetColor("_ColorRight", paletteColors[1]);
				palette.material.SetColor("_ColorBottom", paletteColors[2]);
				palette.material.SetColor("_ColorTop", paletteColors[3]);
			}
			inUpdateMode = false;
		}

		protected int GetSliderValue()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Red:
				return currentColor.r;
			case ColorPickerPaletteMode.Green:
				return currentColor.g;
			case ColorPickerPaletteMode.Blue:
				return currentColor.b;
			default:
				return 0;
			}
		}

		protected Color32[] GetSliderColors()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Red:
				return new Color32[2]
				{
					new Color32(0, currentColor.g, currentColor.b, byte.MaxValue),
					new Color32(byte.MaxValue, currentColor.g, currentColor.b, byte.MaxValue)
				};
			case ColorPickerPaletteMode.Green:
				return new Color32[2]
				{
					new Color32(currentColor.r, 0, currentColor.b, byte.MaxValue),
					new Color32(currentColor.r, byte.MaxValue, currentColor.b, byte.MaxValue)
				};
			case ColorPickerPaletteMode.Blue:
				return new Color32[2]
				{
					new Color32(currentColor.r, currentColor.g, 0, byte.MaxValue),
					new Color32(currentColor.r, currentColor.g, byte.MaxValue, byte.MaxValue)
				};
			default:
				return new Color32[2]
				{
					new Color32(0, 0, 0, byte.MaxValue),
					new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)
				};
			}
		}

		protected Vector2 GetPaletteCoords()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Red:
				return new Vector2((int)currentColor.b, (int)currentColor.g);
			case ColorPickerPaletteMode.Green:
				return new Vector2((int)currentColor.b, (int)currentColor.r);
			case ColorPickerPaletteMode.Blue:
				return new Vector2((int)currentColor.r, (int)currentColor.g);
			default:
				return new Vector2(0f, 0f);
			}
		}

		protected Color[] GetPaletteColors()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Red:
				return new Color[4]
				{
					new Color((float)(int)currentColor.r / 255f / 2f, 0f, 0f, 1f),
					new Color((float)(int)currentColor.r / 255f / 2f, 0f, 1f, 1f),
					new Color((float)(int)currentColor.r / 255f / 2f, 0f, 0f, 1f),
					new Color((float)(int)currentColor.r / 255f / 2f, 1f, 0f, 1f)
				};
			case ColorPickerPaletteMode.Green:
				return new Color[4]
				{
					new Color(0f, (float)(int)currentColor.g / 255f / 2f, 0f, 1f),
					new Color(0f, (float)(int)currentColor.g / 255f / 2f, 1f, 1f),
					new Color(0f, (float)(int)currentColor.g / 255f / 2f, 0f, 1f),
					new Color(1f, (float)(int)currentColor.g / 255f / 2f, 0f, 1f)
				};
			case ColorPickerPaletteMode.Blue:
				return new Color[4]
				{
					new Color(0f, 0f, (float)(int)currentColor.b / 255f / 2f, 1f),
					new Color(1f, 0f, (float)(int)currentColor.b / 255f / 2f, 1f),
					new Color(0f, 0f, (float)(int)currentColor.b / 255f / 2f, 1f),
					new Color(0f, 1f, (float)(int)currentColor.b / 255f / 2f, 1f)
				};
			default:
				return new Color[4]
				{
					new Color(0f, 0f, 0f, 1f),
					new Color(1f, 1f, 1f, 1f),
					new Color(0f, 0f, 0f, 1f),
					new Color(1f, 1f, 1f, 1f)
				};
			}
		}

		protected virtual void UpdateMaterial()
		{
			if (paletteShader != null && palette != null)
			{
				palette.material = new Material(paletteShader);
			}
			if (sliderShader != null && sliderBackground != null)
			{
				sliderBackground.material = new Material(sliderShader);
			}
			UpdateViewReal();
		}

		protected virtual void OnDestroy()
		{
			dragListener = null;
			slider = null;
		}

		public virtual void SetStyle(StyleColorPicker styleColorPicker, Style style)
		{
			styleColorPicker.PaletteBorder.ApplyTo(palette.transform.parent.GetComponent<Image>());
			if (paletteCursor != null)
			{
				styleColorPicker.PaletteCursor.ApplyTo(paletteCursor.GetComponent<Image>());
			}
			if (slider != null && slider.handleRect != null)
			{
				StyleImage styleImage = ((!Utilites.IsHorizontal(slider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage.ApplyTo(slider.handleRect.GetComponent<Image>());
			}
		}
	}
}
