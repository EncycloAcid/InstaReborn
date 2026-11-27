using System.Collections.Generic;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class ColorPicker : MonoBehaviour, IStylable
	{
		public const int ValueLimit = 80;

		[SerializeField]
		private ColorPickerRGBPalette rgbPalette;

		[SerializeField]
		private ColorPickerRGBBlock rgbBlock;

		[SerializeField]
		private ColorPickerHSVPalette hsvPalette;

		[SerializeField]
		private ColorPickerHSVBlock hsvBlock;

		[SerializeField]
		private ColorPickerABlock aBlock;

		[SerializeField]
		private ColorPickerHexBlockBase hexBlock;

		[SerializeField]
		private ColorPickerColorBlock colorView;

		[SerializeField]
		private ColorPickerImagePalette imagePalette;

		[SerializeField]
		private ColorPickerInputMode inputMode;

		[SerializeField]
		private ColorPickerPaletteMode paletteMode;

		[SerializeField]
		private Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		[DataBindEvent(new string[] { "Color", "Color32" })]
		public ColorRGBChangedEvent OnChange = new ColorRGBChangedEvent();

		private static List<ColorPickerPaletteMode> rgbPaletteModes = new List<ColorPickerPaletteMode>
		{
			ColorPickerPaletteMode.Red,
			ColorPickerPaletteMode.Green,
			ColorPickerPaletteMode.Blue
		};

		private static List<ColorPickerPaletteMode> hsvPaletteModes = new List<ColorPickerPaletteMode>
		{
			ColorPickerPaletteMode.Hue,
			ColorPickerPaletteMode.Saturation,
			ColorPickerPaletteMode.Value,
			ColorPickerPaletteMode.HSVCircle
		};

		private static List<ColorPickerPaletteMode> imagePaletteModes = new List<ColorPickerPaletteMode> { ColorPickerPaletteMode.Image };

		public ColorPickerRGBPalette RGBPalette
		{
			get
			{
				return rgbPalette;
			}
			set
			{
				if (rgbPalette != null)
				{
					rgbPalette.OnChangeRGB.RemoveListener(ColorChanged);
				}
				rgbPalette = value;
				if (rgbPalette != null)
				{
					rgbPalette.OnChangeRGB.AddListener(ColorChanged);
				}
			}
		}

		public ColorPickerRGBBlock RGBBlock
		{
			get
			{
				return rgbBlock;
			}
			set
			{
				if (rgbBlock != null)
				{
					rgbBlock.OnChangeRGB.RemoveListener(ColorChanged);
				}
				rgbBlock = value;
				if (rgbBlock != null)
				{
					rgbBlock.OnChangeRGB.AddListener(ColorChanged);
				}
			}
		}

		public ColorPickerHSVPalette HSVPalette
		{
			get
			{
				return hsvPalette;
			}
			set
			{
				if (hsvPalette != null)
				{
					hsvPalette.OnChangeHSV.RemoveListener(ColorHSVChanged);
				}
				hsvPalette = value;
				if (hsvPalette != null)
				{
					hsvPalette.OnChangeHSV.AddListener(ColorHSVChanged);
				}
			}
		}

		public ColorPickerHSVBlock HSVBlock
		{
			get
			{
				return hsvBlock;
			}
			set
			{
				if (hsvBlock != null)
				{
					hsvBlock.OnChangeHSV.RemoveListener(ColorHSVChanged);
				}
				hsvBlock = value;
				if (hsvBlock != null)
				{
					hsvBlock.OnChangeHSV.AddListener(ColorHSVChanged);
				}
			}
		}

		public ColorPickerABlock ABlock
		{
			get
			{
				return aBlock;
			}
			set
			{
				if (aBlock != null)
				{
					aBlock.OnChangeAlpha.RemoveListener(ColorAlphaChanged);
				}
				aBlock = value;
				if (aBlock != null)
				{
					aBlock.OnChangeAlpha.AddListener(ColorAlphaChanged);
				}
			}
		}

		public ColorPickerHexBlockBase HexBlock
		{
			get
			{
				return hexBlock;
			}
			set
			{
				if (hexBlock != null)
				{
					hexBlock.OnChangeRGB.RemoveListener(ColorChanged);
				}
				hexBlock = value;
				if (hexBlock != null)
				{
					hexBlock.OnChangeRGB.AddListener(ColorChanged);
				}
			}
		}

		public ColorPickerColorBlock ColorView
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
					colorView.SetColor(color);
				}
			}
		}

		public ColorPickerImagePalette ImagePalette
		{
			get
			{
				return imagePalette;
			}
			set
			{
				if (imagePalette != null)
				{
					imagePalette.OnChangeRGB.RemoveListener(ColorChanged);
				}
				imagePalette = value;
				if (imagePalette != null)
				{
					imagePalette.OnChangeRGB.AddListener(ColorChanged);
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
				if (rgbPalette != null)
				{
					rgbPalette.InputMode = inputMode;
				}
				if (hsvPalette != null)
				{
					hsvPalette.InputMode = inputMode;
				}
				if (imagePalette != null)
				{
					imagePalette.InputMode = inputMode;
				}
				if (rgbBlock != null)
				{
					rgbBlock.InputMode = inputMode;
				}
				if (hsvBlock != null)
				{
					hsvBlock.InputMode = inputMode;
				}
				if (aBlock != null)
				{
					aBlock.InputMode = inputMode;
				}
				if (hexBlock != null)
				{
					hexBlock.InputMode = inputMode;
				}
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
				if (rgbPalette != null)
				{
					rgbPalette.PaletteMode = paletteMode;
				}
				if (hsvPalette != null)
				{
					hsvPalette.PaletteMode = paletteMode;
				}
				if (imagePalette != null)
				{
					imagePalette.PaletteMode = paletteMode;
				}
				if (rgbBlock != null)
				{
					rgbBlock.PaletteMode = paletteMode;
				}
				if (hsvBlock != null)
				{
					hsvBlock.PaletteMode = paletteMode;
				}
				if (aBlock != null)
				{
					aBlock.PaletteMode = paletteMode;
				}
				if (hexBlock != null)
				{
					hexBlock.PaletteMode = paletteMode;
				}
			}
		}

		public Color32 Color32
		{
			get
			{
				return color;
			}
			set
			{
				bool flag = (Color)color != (Color)value;
				color = value;
				UpdateBlocks(color);
				if (flag)
				{
					OnChange.Invoke(color);
				}
			}
		}

		[DataBindField]
		public Color Color
		{
			get
			{
				return Color32;
			}
			set
			{
				Color32 = value;
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (rgbPalette != null)
			{
				RGBPalette = rgbPalette;
				rgbPalette.Init();
			}
			if (hsvPalette != null)
			{
				HSVPalette = hsvPalette;
				hsvPalette.Init();
			}
			if (imagePalette != null)
			{
				ImagePalette = imagePalette;
				imagePalette.Init();
			}
			if (rgbBlock != null)
			{
				RGBBlock = rgbBlock;
				rgbBlock.Init();
			}
			if (hsvBlock != null)
			{
				HSVBlock = hsvBlock;
				hsvBlock.Init();
			}
			if (aBlock != null)
			{
				ABlock = aBlock;
				aBlock.Init();
			}
			if (hexBlock != null)
			{
				HexBlock = hexBlock;
				hexBlock.Init();
			}
			InputMode = inputMode;
			PaletteMode = paletteMode;
			UpdateBlocks(color);
		}

		protected virtual void OnEnable()
		{
			UpdateBlocks(color);
		}

		protected virtual void ColorChanged(Color32 newColor)
		{
			color = newColor;
			UpdateBlocks(color);
			OnChange.Invoke(color);
		}

		protected virtual void ColorHSVChanged(ColorHSV newColor)
		{
			color = newColor;
			UpdateBlocks(newColor);
			OnChange.Invoke(color);
		}

		protected virtual void ColorAlphaChanged(byte alpha)
		{
			color.a = alpha;
			UpdateBlocks(color);
			OnChange.Invoke(color);
		}

		protected virtual void UpdateBlocks(Color32 newColor)
		{
			if (colorView != null)
			{
				colorView.SetColor(newColor);
			}
			if (rgbPalette != null)
			{
				rgbPalette.SetColor(newColor);
			}
			if (hsvPalette != null)
			{
				hsvPalette.SetColor(newColor);
			}
			if (imagePalette != null)
			{
				imagePalette.SetColor(newColor);
			}
			if (rgbBlock != null)
			{
				rgbBlock.SetColor(newColor);
			}
			if (hsvBlock != null)
			{
				hsvBlock.SetColor(newColor);
			}
			if (aBlock != null)
			{
				aBlock.SetColor(newColor);
			}
			if (hexBlock != null)
			{
				hexBlock.SetColor(newColor);
			}
		}

		protected virtual void UpdateBlocks(ColorHSV newColor)
		{
			if (colorView != null)
			{
				colorView.SetColor(newColor);
			}
			if (rgbPalette != null)
			{
				rgbPalette.SetColor(newColor);
			}
			if (hsvPalette != null)
			{
				hsvPalette.SetColor(newColor);
			}
			if (imagePalette != null)
			{
				imagePalette.SetColor(newColor);
			}
			if (hsvBlock != null)
			{
				hsvBlock.SetColor(newColor);
			}
			if (rgbBlock != null)
			{
				rgbBlock.SetColor(newColor);
			}
			if (aBlock != null)
			{
				aBlock.SetColor(newColor);
			}
			if (hexBlock != null)
			{
				hexBlock.SetColor(newColor);
			}
		}

		public void ToggleInputMode()
		{
			InputMode = ((InputMode == ColorPickerInputMode.RGB) ? ColorPickerInputMode.HSV : ColorPickerInputMode.RGB);
		}

		public void TogglePaletteMode()
		{
			List<ColorPickerPaletteMode> list = new List<ColorPickerPaletteMode>();
			if (rgbPalette != null)
			{
				list.AddRange(rgbPaletteModes);
			}
			if (hsvPalette != null)
			{
				list.AddRange(hsvPaletteModes);
			}
			if (imagePalette != null && imagePalette.Image.sprite != null)
			{
				list.AddRange(imagePaletteModes);
			}
			if (list.Count != 0)
			{
				int num = list.IndexOf(PaletteMode) + 1;
				if (num == list.Count)
				{
					num = 0;
				}
				PaletteMode = list[num];
			}
		}

		protected virtual void OnDestroy()
		{
			RGBPalette = null;
			HSVPalette = null;
			ImagePalette = null;
			RGBBlock = null;
			HSVBlock = null;
			ABlock = null;
			HexBlock = null;
			ColorView = null;
		}

		public virtual bool SetStyle(Style style)
		{
			style.ColorPicker.Background.ApplyTo(GetComponent<Image>());
			if (rgbPalette != null)
			{
				rgbPalette.SetStyle(style.ColorPicker, style);
			}
			if (rgbBlock != null)
			{
				rgbBlock.SetStyle(style.ColorPicker, style);
			}
			if (hsvPalette != null)
			{
				hsvPalette.SetStyle(style.ColorPicker, style);
			}
			if (hsvBlock != null)
			{
				hsvBlock.SetStyle(style.ColorPicker, style);
			}
			if (aBlock != null)
			{
				aBlock.SetStyle(style.ColorPicker, style);
			}
			if (imagePalette != null)
			{
				imagePalette.SetStyle(style.ColorPicker, style);
			}
			if (hexBlock != null)
			{
				hexBlock.SetStyle(style.ColorPicker, style);
			}
			return true;
		}
	}
}
