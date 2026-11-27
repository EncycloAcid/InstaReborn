using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public abstract class ColorPickerHexBlockBase : MonoBehaviour
	{
		[SerializeField]
		protected IInputFieldProxy InputProxyHex;

		[SerializeField]
		protected bool withAlpha = true;

		private ColorPickerInputMode inputMode;

		private ColorPickerPaletteMode paletteMode;

		public ColorRGBChangedEvent OnChangeRGB = new ColorRGBChangedEvent();

		private bool isInited;

		protected Color32 currentColor;

		public bool WithAlpha
		{
			get
			{
				return withAlpha;
			}
			set
			{
				withAlpha = value;
				UpdateInputs();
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
				InitInput();
				AddListeners();
				UpdateInputs();
			}
		}

		protected abstract void InitInput();

		protected virtual void AddListeners()
		{
			InputProxyHex.onEndEdit.AddListener(InputChanged);
		}

		protected virtual void RemoveListeners()
		{
			InputProxyHex.onEndEdit.RemoveListener(InputChanged);
		}

		protected virtual void UpdateInputs()
		{
			if (InputProxyHex != null)
			{
				InputProxyHex.text = ((!WithAlpha) ? Utilites.RGB2Hex(currentColor) : Utilites.RGBA2Hex(currentColor));
			}
		}

		protected virtual void InputChanged(string input)
		{
			Color32 result;
			if (Utilites.TryHexToRGBA(input, out result))
			{
				if (!WithAlpha)
				{
					result.a = currentColor.a;
				}
				currentColor = result;
				OnChangeRGB.Invoke(currentColor);
			}
		}

		public void SetColor(Color32 color)
		{
			currentColor = color;
			UpdateInputs();
		}

		public void SetColor(ColorHSV color)
		{
			currentColor = color;
			UpdateInputs();
		}

		protected virtual void OnDestroy()
		{
			RemoveListeners();
		}

		public abstract void SetStyle(StyleColorPicker styleColorPicker, Style style);
	}
}
