using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerHSVPalette : MonoBehaviour
	{
		[SerializeField]
		private Image palette;

		private RectTransform paletteRect;

		private OnDragListener dragListener;

		private ClickListener clickListener;

		private ResizeListener resizeListener;

		[SerializeField]
		private Shader paletteShader;

		[SerializeField]
		private Shader circleShader;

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

		protected ColorHSV currentColorHSV;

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

		public Shader CircleShader
		{
			get
			{
				return circleShader;
			}
			set
			{
				circleShader = value;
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

		protected bool IsCircle
		{
			get
			{
				return PaletteMode == ColorPickerPaletteMode.HSVCircle;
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
			if (clickListener != null)
			{
				clickListener.ClickEvent.RemoveListener(OnDrag);
			}
			if (resizeListener != null)
			{
				resizeListener.OnResize.RemoveListener(UpdateView);
			}
			palette = value;
			if (palette != null)
			{
				paletteRect = palette.transform as RectTransform;
				dragListener = Utilites.GetOrAddComponent<OnDragListener>(palette);
				dragListener.OnDragEvent.AddListener(OnDrag);
				clickListener = Utilites.GetOrAddComponent<ClickListener>(palette);
				clickListener.ClickEvent.AddListener(OnDrag);
				resizeListener = Utilites.GetOrAddComponent<ResizeListener>(palette);
				resizeListener.OnResize.AddListener(UpdateView);
				UpdateMaterial();
			}
			else
			{
				paletteRect = null;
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

		protected virtual void SetPaletteMode(ColorPickerPaletteMode value)
		{
			paletteMode = value;
			bool flag = paletteMode == ColorPickerPaletteMode.Hue || paletteMode == ColorPickerPaletteMode.Saturation || paletteMode == ColorPickerPaletteMode.Value || paletteMode == ColorPickerPaletteMode.HSVCircle;
			base.gameObject.SetActive(flag);
			slider.maxValue = ((paletteMode != ColorPickerPaletteMode.Hue) ? 255 : 359);
			if (flag)
			{
				UpdateMaterial();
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
				currentColorHSV = GetColor();
				OnChangeHSV.Invoke(currentColorHSV);
			}
		}

		public void SetColor(Color32 color)
		{
			currentColorHSV = new ColorHSV(color);
			UpdateView();
		}

		public void SetColor(ColorHSV color)
		{
			currentColorHSV = color;
			UpdateView();
		}

		protected virtual void OnDrag(PointerEventData eventData)
		{
			Vector2 size = paletteRect.rect.size;
			Vector2 localPoint;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(paletteRect, eventData.position, eventData.pressEventCamera, out localPoint);
			localPoint.x = Mathf.Clamp(localPoint.x, 0f, size.x);
			localPoint.y = Mathf.Clamp(localPoint.y, 0f - size.y, 0f);
			if (IsCircle)
			{
				float num = localPoint.x / size.x - 0.5f;
				float num2 = localPoint.y / size.y + 0.5f;
				float f = Mathf.Atan2(num, num2);
				float num3 = Mathf.Min(1f, Mathf.Sqrt(num * num * 4f + num2 * num2 * 4f));
				float num4 = Mathf.Sin(f) * num3 / 2f;
				float num5 = Mathf.Cos(f) * num3 / 2f;
				float x = size.x * (num4 + 0.5f);
				float y = size.y * (num5 - 0.5f);
				paletteCursor.localPosition = new Vector2(x, y);
			}
			else
			{
				paletteCursor.localPosition = localPoint;
			}
			ValueChanged();
		}

		protected ColorHSV GetColor()
		{
			Vector2 cursorCoords = GetCursorCoords();
			int num = Mathf.RoundToInt(slider.value);
			float x = cursorCoords.x;
			float y = cursorCoords.y;
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Hue:
				return new ColorHSV(num, Mathf.RoundToInt(x * 255f), Mathf.RoundToInt(y * 255f), currentColorHSV.A);
			case ColorPickerPaletteMode.Saturation:
				return new ColorHSV(Mathf.RoundToInt(x * 359f), num, Mathf.RoundToInt(y * 255f), currentColorHSV.A);
			case ColorPickerPaletteMode.Value:
				return new ColorHSV(Mathf.RoundToInt(x * 359f), Mathf.RoundToInt(y * 255f), num, currentColorHSV.A);
			case ColorPickerPaletteMode.HSVCircle:
			{
				float num2 = x - 0.5f;
				float num3 = y - 0.5f;
				float num4 = Mathf.Atan2(num2, num3) / ((float)Math.PI * 2f);
				if (num4 < 0f)
				{
					num4++;
				}
				float num5 = Mathf.Sqrt(num2 * num2 * 4f + num3 * num3 * 4f);
				return new ColorHSV(Mathf.RoundToInt(num4 * 359f), Mathf.RoundToInt(num5 * 255f), num, currentColorHSV.A);
			}
			default:
				return currentColorHSV;
			}
		}

		protected Vector2 GetCursorCoords()
		{
			Vector3 localPosition = paletteCursor.localPosition;
			Vector2 size = paletteRect.rect.size;
			float x = localPosition.x / size.x;
			float y = localPosition.y / size.y + 1f;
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
				Color[] sliderColors = GetSliderColors();
				sliderBackground.material.SetColor("_ColorBottom", sliderColors[0]);
				sliderBackground.material.SetColor("_ColorTop", sliderColors[1]);
			}
			if (paletteCursor != null && palette != null && paletteRect != null)
			{
				Vector2 paletteCoords = GetPaletteCoords();
				Vector2 size = paletteRect.rect.size;
				paletteCursor.localPosition = new Vector3(paletteCoords.x * size.x, (paletteCoords.y - 1f) * size.y, 0f);
			}
			if (palette != null)
			{
				if (IsCircle)
				{
					float value = 4f * Mathf.Pow(Mathf.Abs(paletteRect.rect.width), -1f);
					palette.material.SetFloat("_Quality", value);
					palette.material.SetFloat("_Value", (float)currentColorHSV.V / 255f);
				}
				else
				{
					Color[] paletteColors = GetPaletteColors();
					palette.material.SetColor("_ColorLeft", paletteColors[0]);
					palette.material.SetColor("_ColorRight", paletteColors[1]);
					palette.material.SetColor("_ColorBottom", paletteColors[2]);
					palette.material.SetColor("_ColorTop", paletteColors[3]);
				}
			}
			inUpdateMode = false;
		}

		protected int GetSliderValue()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Hue:
				return currentColorHSV.H;
			case ColorPickerPaletteMode.Saturation:
				return currentColorHSV.S;
			case ColorPickerPaletteMode.Value:
			case ColorPickerPaletteMode.HSVCircle:
				return currentColorHSV.V;
			default:
				return 0;
			}
		}

		protected Color[] GetSliderColors()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Hue:
				return new Color[2]
				{
					new Color(0f, 1f, 1f, 1f),
					new Color(1f, 1f, 1f, 1f)
				};
			case ColorPickerPaletteMode.Saturation:
				return new Color[2]
				{
					new Color((float)currentColorHSV.H / 359f, 0f, (float)Mathf.Max(80, currentColorHSV.V) / 255f, 1f),
					new Color((float)currentColorHSV.H / 359f, 1f, (float)Mathf.Max(80, currentColorHSV.V) / 255f, 1f)
				};
			case ColorPickerPaletteMode.Value:
			case ColorPickerPaletteMode.HSVCircle:
				return new Color[2]
				{
					new Color((float)currentColorHSV.H / 359f, (float)currentColorHSV.S / 255f, 0f, 1f),
					new Color((float)currentColorHSV.H / 359f, (float)currentColorHSV.S / 255f, 1f, 1f)
				};
			default:
				return new Color[2]
				{
					new Color(0f, 0f, 0f, 1f),
					new Color(1f, 1f, 1f, 1f)
				};
			}
		}

		protected Vector2 GetPaletteCoords()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Hue:
				return new Vector2((float)currentColorHSV.S / 255f, (float)currentColorHSV.V / 255f);
			case ColorPickerPaletteMode.Saturation:
				return new Vector2((float)currentColorHSV.H / 359f, (float)currentColorHSV.V / 255f);
			case ColorPickerPaletteMode.Value:
				return new Vector2((float)currentColorHSV.H / 359f, (float)currentColorHSV.S / 255f);
			case ColorPickerPaletteMode.HSVCircle:
			{
				float f = (float)currentColorHSV.H / 359f * (float)Math.PI * 2f;
				float num = (float)currentColorHSV.S / 255f;
				float num2 = Mathf.Sin(f) * num / 2f;
				float num3 = Mathf.Cos(f) * num / 2f;
				return new Vector2(num2 + 0.5f, num3 + 0.5f);
			}
			default:
				return new Vector2(0f, 0f);
			}
		}

		protected Color[] GetPaletteColors()
		{
			switch (paletteMode)
			{
			case ColorPickerPaletteMode.Hue:
				return new Color[4]
				{
					new Color((float)currentColorHSV.H / 359f / 2f, 0f, 0f, 1f),
					new Color((float)currentColorHSV.H / 359f / 2f, 1f, 0f, 1f),
					new Color((float)currentColorHSV.H / 359f / 2f, 0f, 0f, 1f),
					new Color((float)currentColorHSV.H / 359f / 2f, 0f, 1f, 1f)
				};
			case ColorPickerPaletteMode.Saturation:
				return new Color[4]
				{
					new Color(0f, (float)currentColorHSV.S / 255f / 2f, 0f, 1f),
					new Color(1f, (float)currentColorHSV.S / 255f / 2f, 0f, 1f),
					new Color(0f, (float)currentColorHSV.S / 255f / 2f, 0f, 1f),
					new Color(0f, (float)currentColorHSV.S / 255f / 2f, 1f, 1f)
				};
			case ColorPickerPaletteMode.Value:
				return new Color[4]
				{
					new Color(0f, 0f, (float)currentColorHSV.V / 255f / 2f, 1f),
					new Color(1f, 0f, (float)currentColorHSV.V / 255f / 2f, 1f),
					new Color(0f, 0f, (float)currentColorHSV.V / 255f / 2f, 1f),
					new Color(0f, 1f, (float)currentColorHSV.V / 255f / 2f, 1f)
				};
			default:
				return new Color[4]
				{
					new Color(0f, 0f, 1f, 1f),
					new Color(1f, 1f, 1f, 1f),
					new Color(0f, 0f, 1f, 1f),
					new Color(1f, 1f, 1f, 1f)
				};
			}
		}

		protected virtual void UpdateMaterial()
		{
			if (paletteShader != null && palette != null)
			{
				Shader shader = ((!IsCircle) ? paletteShader : circleShader);
				palette.material = new Material(shader);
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
