using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerABlock : MonoBehaviour
	{
		[SerializeField]
		private Slider aSlider;

		[SerializeField]
		private Spinner aInput;

		[SerializeField]
		private Image aSliderBackground;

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

		public Slider ASlider
		{
			get
			{
				return aSlider;
			}
			set
			{
				SetASlider(value);
			}
		}

		public Spinner AInput
		{
			get
			{
				return aInput;
			}
			set
			{
				SetAInput(value);
			}
		}

		public Image ASliderBackground
		{
			get
			{
				return aSliderBackground;
			}
			set
			{
				aSliderBackground = value;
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
				ASlider = aSlider;
				AInput = aInput;
				ASliderBackground = aSliderBackground;
			}
		}

		protected virtual void SetASlider(Slider value)
		{
			if (aSlider != null)
			{
				aSlider.onValueChanged.RemoveListener(SliderValueChanged);
			}
			aSlider = value;
			if (aSlider != null)
			{
				aSlider.onValueChanged.AddListener(SliderValueChanged);
				UpdateView();
			}
		}

		protected virtual void SetAInput(Spinner value)
		{
			if (aInput != null)
			{
				aInput.onValueChangeInt.RemoveListener(SpinnerValueChanged);
			}
			aInput = value;
			if (aInput != null)
			{
				aInput.onValueChangeInt.AddListener(SpinnerValueChanged);
				UpdateView();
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
				OnChangeAlpha.Invoke(GetAlpha(isSlider));
			}
		}

		protected byte GetAlpha(bool isSlider = true)
		{
			if (aSlider != null && isSlider)
			{
				return (byte)aSlider.value;
			}
			if (aInput != null)
			{
				return (byte)aInput.Value;
			}
			return currentColor.a;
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
			inUpdateMode = true;
			if (aSlider != null)
			{
				aSlider.value = (int)currentColor.a;
			}
			if (aInput != null)
			{
				aInput.Value = currentColor.a;
			}
			inUpdateMode = false;
		}

		protected virtual void UpdateMaterial()
		{
			if (!(defaultShader == null) && !(aSliderBackground == null))
			{
				Material material = new Material(defaultShader);
				material.SetColor("_ColorLeft", Color.black);
				material.SetColor("_ColorRight", Color.white);
				aSliderBackground.material = material;
			}
		}

		protected virtual void OnDestroy()
		{
			aSlider = null;
			aInput = null;
		}

		public virtual void SetStyle(StyleColorPicker styleColorPicker, Style style)
		{
			if (aSlider != null && aSlider.handleRect != null)
			{
				StyleImage styleImage = ((!Utilites.IsHorizontal(aSlider)) ? styleColorPicker.SliderHorizontalHandle : styleColorPicker.SliderVerticalHandle);
				styleImage.ApplyTo(aSlider.handleRect.GetComponent<Image>());
			}
			if (aInput != null)
			{
				aInput.SetStyle(styleColorPicker.InputSpinner, style);
			}
		}
	}
}
