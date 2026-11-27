using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerHSVBlock : MonoBehaviour
	{
		[SerializeField]
		private Slider hSlider;

		[SerializeField]
		private Spinner hInput;

		[SerializeField]
		private Image hSliderBackground;

		[SerializeField]
		private Slider sSlider;

		[SerializeField]
		private Spinner sInput;

		[SerializeField]
		private Image sSliderBackground;

		[SerializeField]
		private Slider vSlider;

		[SerializeField]
		private Spinner vInput;

		[SerializeField]
		private Image vSliderBackground;

		[SerializeField]
		private Shader defaultShader;

		private ColorPickerInputMode inputMode;

		private ColorPickerPaletteMode paletteMode;

		public ColorRGBChangedEvent OnChangeRGB = new ColorRGBChangedEvent();

		public ColorHSVChangedEvent OnChangeHSV = new ColorHSVChangedEvent();

		public ColorAlphaChangedEvent OnChangeAlpha = new ColorAlphaChangedEvent();

		private bool isInited;

		protected bool inUpdateMode;

		protected ColorHSV currentColorHSV;

		public Slider HSlider
		{
			get
			{
				return hSlider;
			}
			set
			{
				SetHSlider(value);
			}
		}

		public Spinner HInput
		{
			get
			{
				return hInput;
			}
			set
			{
				SetHInput(value);
			}
		}

		public Image HSliderBackground
		{
			get
			{
				return hSliderBackground;
			}
			set
			{
				hSliderBackground = value;
				UpdateMaterial();
			}
		}

		public Slider SSlider
		{
			get
			{
				return sSlider;
			}
			set
			{
				SetSSlider(value);
			}
		}

		public Spinner SInput
		{
			get
			{
				return sInput;
			}
			set
			{
				SetSInput(value);
			}
		}

		public Image SSliderBackground
		{
			get
			{
				return sSliderBackground;
			}
			set
			{
				sSliderBackground = value;
				UpdateMaterial();
			}
		}

		public Slider VSlider
		{
			get
			{
				return vSlider;
			}
			set
			{
				SetVSlider(value);
			}
		}

		public Spinner VInput
		{
			get
			{
				return vInput;
			}
			set
			{
				SetVInput(value);
			}
		}

		public Image VSliderBackground
		{
			get
			{
				return vSliderBackground;
			}
			set
			{
				vSliderBackground = value;
				UpdateMaterial();
			}
		}

		public Shader DefaultShader
		{
			get
			{
				return defaultShader;
			}
			set
			{
				defaultShader = value;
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
				base.gameObject.SetActive(inputMode == ColorPickerInputMode.HSV);
				UpdateView();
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
				HSlider = hSlider;
				HInput = hInput;
				HSliderBackground = hSliderBackground;
				SSlider = sSlider;
				SInput = sInput;
				SSliderBackground = sSliderBackground;
				VSlider = vSlider;
				VInput = vInput;
				VSliderBackground = vSliderBackground;
			}
		}

		protected virtual void SetHSlider(Slider value)
		{
			if (hSlider != null)
			{
				hSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			hSlider = value;
			if (hSlider != null)
			{
				hSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetHInput(Spinner value)
		{
			if (hInput != null)
			{
				hInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			hInput = value;
			if (hInput != null)
			{
				hInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
		}

		protected virtual void SetVSlider(Slider value)
		{
			if (vSlider != null)
			{
				vSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			vSlider = value;
			if (vSlider != null)
			{
				vSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetVInput(Spinner value)
		{
			if (vInput != null)
			{
				vInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			vInput = value;
			if (vInput != null)
			{
				vInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
		}

		protected virtual void SetSSlider(Slider value)
		{
			if (sSlider != null)
			{
				sSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			sSlider = value;
			if (sSlider != null)
			{
				sSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetSInput(Spinner value)
		{
			if (sInput != null)
			{
				sInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			sInput = value;
			if (sInput != null)
			{
				sInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
		}

		protected virtual void OnEnable()
		{
			UpdateMaterial();
		}

		private void SpinnerValueChanged(int value)
		{
			ValueChanged(false);
		}

		private void SliderValueChanged(float value)
		{
			ValueChanged();
		}

		protected virtual void ValueChanged(bool isSlider = true)
		{
			if (!inUpdateMode)
			{
				currentColorHSV = new ColorHSV(GetHue(isSlider), GetSaturation(isSlider), GetBrightness(isSlider), currentColorHSV.A);
				OnChangeHSV.Invoke(currentColorHSV);
			}
		}

		protected int GetHue(bool isSlider = true)
		{
			if (hSlider != null && isSlider)
			{
				return (int)hSlider.value;
			}
			if (hInput != null)
			{
				return hInput.Value;
			}
			return currentColorHSV.H;
		}

		protected int GetSaturation(bool isSlider = true)
		{
			if (sSlider != null && isSlider)
			{
				return (int)sSlider.value;
			}
			if (sInput != null)
			{
				return sInput.Value;
			}
			return currentColorHSV.S;
		}

		protected int GetBrightness(bool isSlider = true)
		{
			if (vSlider != null && isSlider)
			{
				return (int)vSlider.value;
			}
			if (vInput != null)
			{
				return vInput.Value;
			}
			return currentColorHSV.V;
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

		protected virtual void UpdateView()
		{
			UpdateViewReal();
			hSlider.gameObject.SetActive(false);
			hSlider.gameObject.SetActive(true);
			sSlider.gameObject.SetActive(false);
			sSlider.gameObject.SetActive(true);
			vSlider.gameObject.SetActive(false);
			vSlider.gameObject.SetActive(true);
		}

		protected virtual void UpdateViewReal()
		{
			inUpdateMode = true;
			if (hSlider != null)
			{
				hSlider.value = currentColorHSV.H;
			}
			if (hInput != null)
			{
				hInput.Value = currentColorHSV.H;
			}
			if (sSlider != null)
			{
				sSlider.value = currentColorHSV.S;
			}
			if (sInput != null)
			{
				sInput.Value = currentColorHSV.S;
			}
			if (vSlider != null)
			{
				vSlider.value = currentColorHSV.V;
			}
			if (vInput != null)
			{
				vInput.Value = currentColorHSV.V;
			}
			byte r = (byte)((float)currentColorHSV.H / 360f * 255f);
			byte g = (byte)currentColorHSV.S;
			byte b = (byte)currentColorHSV.V;
			if (hSliderBackground != null)
			{
				hSliderBackground.material.SetColor("_ColorLeft", new Color32(0, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				hSliderBackground.material.SetColor("_ColorRight", new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			}
			if (sSliderBackground != null)
			{
				sSliderBackground.material.SetColor("_ColorLeft", new Color32(r, 0, (byte)Mathf.Max(80, b), byte.MaxValue));
				sSliderBackground.material.SetColor("_ColorRight", new Color32(r, byte.MaxValue, (byte)Mathf.Max(80, b), byte.MaxValue));
			}
			if (vSliderBackground != null)
			{
				vSliderBackground.material.SetColor("_ColorLeft", new Color32(r, g, 0, byte.MaxValue));
				vSliderBackground.material.SetColor("_ColorRight", new Color32(r, g, byte.MaxValue, byte.MaxValue));
			}
			inUpdateMode = false;
		}

		protected virtual void UpdateMaterial()
		{
			if (!(defaultShader == null))
			{
				if (hSliderBackground != null)
				{
					hSliderBackground.material = new Material(defaultShader);
				}
				if (sSliderBackground != null)
				{
					sSliderBackground.material = new Material(defaultShader);
				}
				if (vSliderBackground != null)
				{
					vSliderBackground.material = new Material(defaultShader);
				}
				UpdateViewReal();
			}
		}

		protected virtual void OnDestroy()
		{
			hSlider = null;
			hInput = null;
			sSlider = null;
			sInput = null;
			vSlider = null;
			vInput = null;
		}

		public virtual void SetStyle(StyleColorPicker styleColorPicker, Style style)
		{
			if (hSlider != null && hSlider.handleRect != null)
			{
				StyleImage styleImage = ((!Utilites.IsHorizontal(hSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage.ApplyTo(hSlider.handleRect.GetComponent<Image>());
			}
			if (sSlider != null && sSlider.handleRect != null)
			{
				StyleImage styleImage2 = ((!Utilites.IsHorizontal(sSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage2.ApplyTo(sSlider.handleRect.GetComponent<Image>());
			}
			if (vSlider != null && vSlider.handleRect != null)
			{
				StyleImage styleImage3 = ((!Utilites.IsHorizontal(vSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage3.ApplyTo(vSlider.handleRect.GetComponent<Image>());
			}
			if (hInput != null)
			{
				hInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
			if (sInput != null)
			{
				sInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
			if (vInput != null)
			{
				vInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
		}
	}
}
