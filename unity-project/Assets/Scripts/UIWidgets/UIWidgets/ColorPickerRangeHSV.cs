using System.Collections.Generic;
using System.Linq;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class ColorPickerRangeHSV : MonoBehaviour, IStylable
	{
		[SerializeField]
		private Slider slider;

		[SerializeField]
		private Image sliderBackground;

		[SerializeField]
		private Shader defaultShaderHorizontal;

		[SerializeField]
		private Shader defaultShaderVertical;

		[SerializeField]
		private ColorHSV colorLeft = new ColorHSV(UnityEngine.Color.black);

		[SerializeField]
		private ColorHSV colorRight = new ColorHSV(UnityEngine.Color.white);

		[SerializeField]
		private ColorHSV color = new ColorHSV(UnityEngine.Color.white);

		[SerializeField]
		[DataBindEvent(new string[] { "Color", "ColorRGB" })]
		public ColorHSVChangedEvent OnChange = new ColorHSVChangedEvent();

		private bool isInited;

		protected bool inUpdateMode;

		protected List<float> Diffs = new List<float>();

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

		public Shader DefaultShaderHorizontal
		{
			get
			{
				return defaultShaderHorizontal;
			}
			set
			{
				defaultShaderHorizontal = value;
				UpdateMaterial();
			}
		}

		public Shader DefaultShaderVertical
		{
			get
			{
				return defaultShaderVertical;
			}
			set
			{
				defaultShaderVertical = value;
				UpdateMaterial();
			}
		}

		public ColorHSV ColorLeft
		{
			get
			{
				return colorLeft;
			}
			set
			{
				colorLeft = value;
				UpdateView();
				ValueChanged();
			}
		}

		public Color ColorLeftRGB
		{
			get
			{
				return colorLeft;
			}
			set
			{
				colorLeft = new ColorHSV(value);
				UpdateView();
				ValueChanged();
			}
		}

		public ColorHSV ColorRight
		{
			get
			{
				return colorRight;
			}
			set
			{
				colorRight = value;
				UpdateView();
				ValueChanged();
			}
		}

		public Color ColorRightRGB
		{
			get
			{
				return colorRight;
			}
			set
			{
				colorRight = new ColorHSV(value);
				UpdateView();
				ValueChanged();
			}
		}

		[DataBindField]
		public ColorHSV Color
		{
			get
			{
				return color;
			}
			set
			{
				inUpdateMode = true;
				SetColor(value);
				UpdateView();
				OnChange.Invoke(color);
				inUpdateMode = false;
			}
		}

		[DataBindField]
		public Color ColorRGB
		{
			get
			{
				return color;
			}
			set
			{
				inUpdateMode = true;
				SetColor(new ColorHSV(value));
				UpdateView();
				OnChange.Invoke(color);
				inUpdateMode = false;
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
				Slider = slider;
				Slider.minValue = 0f;
				Slider.maxValue = 359f;
				Slider.wholeNumbers = true;
				UpdateMaterial();
			}
		}

		protected virtual void OnEnable()
		{
			UpdateMaterial();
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

		protected virtual void SetColor(ColorHSV value)
		{
			Diffs.Clear();
			if ((float)(ColorRight.H - ColorLeft.H) != 0f)
			{
				Diffs.Add(Mathf.Abs((value.H - ColorLeft.H) / (ColorRight.H - ColorLeft.H)));
			}
			if ((float)(ColorRight.S - ColorLeft.S) != 0f)
			{
				Diffs.Add(Mathf.Abs((value.S - ColorLeft.S) / (ColorRight.S - ColorLeft.S)));
			}
			if ((float)(ColorRight.V - ColorLeft.V) != 0f)
			{
				Diffs.Add(Mathf.Abs((value.V - ColorLeft.V) / (ColorRight.V - ColorLeft.V)));
			}
			if ((float)(ColorRight.A - ColorLeft.A) != 0f)
			{
				Diffs.Add(Mathf.Abs((value.A - ColorLeft.A) / (ColorRight.A - ColorLeft.A)));
			}
			float num = ((Diffs.Count != 0) ? (Diffs.Sum() / (float)Diffs.Count) : 1f);
			color = ColorHSV.Lerp(ColorLeft, ColorRight, num);
			Slider.value = num * (Slider.maxValue - Slider.minValue);
		}

		protected virtual void ValueChanged()
		{
			if (!inUpdateMode)
			{
				color = ColorHSV.Lerp(ColorLeft, ColorRight, Slider.value / (Slider.maxValue - Slider.minValue));
				OnChange.Invoke(color);
			}
		}

		protected virtual void UpdateMaterial()
		{
			Shader shader = ((!Utilites.IsHorizontal(slider)) ? DefaultShaderVertical : defaultShaderHorizontal);
			if (!(shader == null))
			{
				sliderBackground.material = new Material(shader);
				UpdateViewReal();
			}
		}

		public virtual void DirectionChanged()
		{
			UpdateMaterial();
		}

		protected virtual void UpdateView()
		{
			UpdateViewReal();
			slider.gameObject.SetActive(false);
			slider.gameObject.SetActive(true);
		}

		protected virtual void UpdateViewReal()
		{
			inUpdateMode = true;
			SetColor(color);
			if (slider.direction == Slider.Direction.LeftToRight || slider.direction == Slider.Direction.RightToLeft)
			{
				sliderBackground.material.SetColor("_ColorLeft", ColorLeft.ShaderColor);
				sliderBackground.material.SetColor("_ColorRight", ColorRight.ShaderColor);
			}
			else
			{
				sliderBackground.material.SetColor("_ColorBottom", ColorLeft.ShaderColor);
				sliderBackground.material.SetColor("_ColorTop", ColorRight.ShaderColor);
			}
			inUpdateMode = false;
		}

		public virtual bool SetStyle(Style style)
		{
			if (slider != null)
			{
				StyleColorPickerRange styleColorPickerRange = ((!Utilites.IsHorizontal(slider)) ? style.ColorPickerRangeVertical : style.ColorPickerRangeHorizontal);
				styleColorPickerRange.Background.ApplyTo(GetComponent<Image>());
				if (slider.handleRect != null)
				{
					styleColorPickerRange.Handle.ApplyTo(slider.handleRect.GetComponent<Image>());
				}
			}
			return true;
		}
	}
}
