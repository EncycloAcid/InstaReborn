using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerRGBBlock : MonoBehaviour
	{
		[SerializeField]
		private Slider rSlider;

		[SerializeField]
		private Spinner rInput;

		[SerializeField]
		private Image rSliderBackground;

		[SerializeField]
		private Slider gSlider;

		[SerializeField]
		private Spinner gInput;

		[SerializeField]
		private Image gSliderBackground;

		[SerializeField]
		private Slider bSlider;

		[SerializeField]
		private Spinner bInput;

		[SerializeField]
		private Image bSliderBackground;

		[SerializeField]
		private Shader defaultShader;

		private ColorPickerInputMode inputMode;

		private ColorPickerPaletteMode paletteMode;

		public ColorRGBChangedEvent OnChangeRGB = new ColorRGBChangedEvent();

		public ColorHSVChangedEvent OnChangeHSV = new ColorHSVChangedEvent();

		public ColorAlphaChangedEvent OnChangeAlpha = new ColorAlphaChangedEvent();

		private bool isInited;

		protected bool inUpdateMode;

		protected Color32 currentColor;

		public Slider RSlider
		{
			get
			{
				return rSlider;
			}
			set
			{
				SetRSlider(value);
			}
		}

		public Spinner RInput
		{
			get
			{
				return rInput;
			}
			set
			{
				SetRInput(value);
			}
		}

		public Image RSliderBackground
		{
			get
			{
				return rSliderBackground;
			}
			set
			{
				rSliderBackground = value;
				UpdateMaterial();
			}
		}

		public Slider GSlider
		{
			get
			{
				return gSlider;
			}
			set
			{
				SetGSlider(value);
			}
		}

		public Spinner GInput
		{
			get
			{
				return gInput;
			}
			set
			{
				SetGInput(value);
			}
		}

		public Image GSliderBackground
		{
			get
			{
				return gSliderBackground;
			}
			set
			{
				gSliderBackground = value;
				UpdateMaterial();
			}
		}

		public Slider BSlider
		{
			get
			{
				return bSlider;
			}
			set
			{
				SetBSlider(value);
			}
		}

		public Spinner BInput
		{
			get
			{
				return bInput;
			}
			set
			{
				SetBInput(value);
			}
		}

		public Image BSliderBackground
		{
			get
			{
				return bSliderBackground;
			}
			set
			{
				bSliderBackground = value;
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
				base.gameObject.SetActive(inputMode == ColorPickerInputMode.RGB);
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
				RSlider = rSlider;
				RInput = rInput;
				RSliderBackground = rSliderBackground;
				GSlider = gSlider;
				GInput = gInput;
				GSliderBackground = gSliderBackground;
				BSlider = bSlider;
				BInput = bInput;
				BSliderBackground = bSliderBackground;
			}
		}

		protected virtual void OnEnable()
		{
			UpdateMaterial();
		}

		protected virtual void SetRSlider(Slider value)
		{
			if (rSlider != null)
			{
				rSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			rSlider = value;
			if (rSlider != null)
			{
				rSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetRInput(Spinner value)
		{
			if (rInput != null)
			{
				rInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			rInput = value;
			if (rInput != null)
			{
				rInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
		}

		protected virtual void SetGSlider(Slider value)
		{
			if (gSlider != null)
			{
				gSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			gSlider = value;
			if (gSlider != null)
			{
				gSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetGInput(Spinner value)
		{
			if (gInput != null)
			{
				gInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			gInput = value;
			if (gInput != null)
			{
				gInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
		}

		protected virtual void SetBSlider(Slider value)
		{
			if (bSlider != null)
			{
				bSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			bSlider = value;
			if (bSlider != null)
			{
				bSlider.onValueChanged.AddListener(SliderValueChanged);
			}
		}

		protected virtual void SetBInput(Spinner value)
		{
			if (bInput != null)
			{
				bInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			bInput = value;
			if (bInput != null)
			{
				bInput.onValueChangeInt.AddListener(SpinnerValueChanged);
			}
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
				Color32 arg = new Color32(GetRed(isSlider), GetGreen(isSlider), GetBlue(isSlider), currentColor.a);
				OnChangeRGB.Invoke(arg);
			}
		}

		protected byte GetRed(bool isSlider = true)
		{
			if (rSlider != null && isSlider)
			{
				return (byte)rSlider.value;
			}
			if (rInput != null)
			{
				return (byte)rInput.Value;
			}
			return currentColor.r;
		}

		protected byte GetGreen(bool isSlider = true)
		{
			if (gSlider != null && isSlider)
			{
				return (byte)gSlider.value;
			}
			if (gInput != null)
			{
				return (byte)gInput.Value;
			}
			return currentColor.g;
		}

		protected byte GetBlue(bool isSlider = true)
		{
			if (bSlider != null && isSlider)
			{
				return (byte)bSlider.value;
			}
			if (bInput != null)
			{
				return (byte)bInput.Value;
			}
			return currentColor.b;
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
			UpdateViewReal();
			rSlider.gameObject.SetActive(false);
			rSlider.gameObject.SetActive(true);
			gSlider.gameObject.SetActive(false);
			gSlider.gameObject.SetActive(true);
			bSlider.gameObject.SetActive(false);
			bSlider.gameObject.SetActive(true);
		}

		protected virtual void UpdateViewReal()
		{
			inUpdateMode = true;
			if (rSlider != null)
			{
				rSlider.value = (int)currentColor.r;
			}
			if (rInput != null)
			{
				rInput.Value = currentColor.r;
			}
			if (gSlider != null)
			{
				gSlider.value = (int)currentColor.g;
			}
			if (gInput != null)
			{
				gInput.Value = currentColor.g;
			}
			if (bSlider != null)
			{
				bSlider.value = (int)currentColor.b;
			}
			if (bInput != null)
			{
				bInput.Value = currentColor.b;
			}
			if (rSliderBackground != null)
			{
				rSliderBackground.material.SetColor("_ColorLeft", new Color32(0, currentColor.g, currentColor.b, byte.MaxValue));
				rSliderBackground.material.SetColor("_ColorRight", new Color32(byte.MaxValue, currentColor.g, currentColor.b, byte.MaxValue));
			}
			if (gSliderBackground != null)
			{
				gSliderBackground.material.SetColor("_ColorLeft", new Color32(currentColor.r, 0, currentColor.b, byte.MaxValue));
				gSliderBackground.material.SetColor("_ColorRight", new Color32(currentColor.r, byte.MaxValue, currentColor.b, byte.MaxValue));
			}
			if (bSliderBackground != null)
			{
				bSliderBackground.material.SetColor("_ColorLeft", new Color32(currentColor.r, currentColor.g, 0, byte.MaxValue));
				bSliderBackground.material.SetColor("_ColorRight", new Color32(currentColor.r, currentColor.g, byte.MaxValue, byte.MaxValue));
			}
			inUpdateMode = false;
		}

		protected virtual void UpdateMaterial()
		{
			if (!(defaultShader == null))
			{
				if (rSliderBackground != null)
				{
					rSliderBackground.material = new Material(defaultShader);
				}
				if (gSliderBackground != null)
				{
					gSliderBackground.material = new Material(defaultShader);
				}
				if (bSliderBackground != null)
				{
					bSliderBackground.material = new Material(defaultShader);
				}
				UpdateViewReal();
			}
		}

		protected virtual void OnDestroy()
		{
			rSlider = null;
			rInput = null;
			gSlider = null;
			gInput = null;
			bSlider = null;
			bInput = null;
		}

		public virtual void SetStyle(StyleColorPicker styleColorPicker, Style style)
		{
			if (rSlider != null && rSlider.handleRect != null)
			{
				StyleImage styleImage = ((!Utilites.IsHorizontal(rSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage.ApplyTo(rSlider.handleRect.GetComponent<Image>());
			}
			if (gSlider != null && gSlider.handleRect != null)
			{
				StyleImage styleImage2 = ((!Utilites.IsHorizontal(gSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage2.ApplyTo(gSlider.handleRect.GetComponent<Image>());
			}
			if (bSlider != null && bSlider.handleRect != null)
			{
				StyleImage styleImage3 = ((!Utilites.IsHorizontal(bSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage3.ApplyTo(bSlider.handleRect.GetComponent<Image>());
			}
			if (rInput != null)
			{
				rInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
			if (gInput != null)
			{
				gInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
			if (bInput != null)
			{
				bInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
		}
	}
}
