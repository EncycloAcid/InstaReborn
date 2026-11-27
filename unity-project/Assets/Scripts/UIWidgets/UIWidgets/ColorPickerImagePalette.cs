using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorPickerImagePalette : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("The texture must have the Read/Write Enabled flag set in the import settings, otherwise this function will fail.")]
		private Image image;

		private RectTransform imageRect;

		private OnDragListener dragListener;

		private ClickListener clickListener;

		[SerializeField]
		private RectTransform imageCursor;

		private ColorPickerInputMode inputMode;

		private ColorPickerPaletteMode paletteMode;

		public ColorRGBChangedEvent OnChangeRGB = new ColorRGBChangedEvent();

		public ColorHSVChangedEvent OnChangeHSV = new ColorHSVChangedEvent();

		public ColorAlphaChangedEvent OnChangeAlpha = new ColorAlphaChangedEvent();

		private bool isInited;

		protected bool inUpdateMode;

		protected Color32 currentColor;

		public bool CacheTextureData = true;

		protected int CachedTextureId;

		protected Color[] CachedTexturePixels = new Color[0];

		public Image Image
		{
			get
			{
				return image;
			}
			set
			{
				SetImage(value);
			}
		}

		public RectTransform ImageCursor
		{
			get
			{
				return imageCursor;
			}
			set
			{
				imageCursor = value;
				if (imageCursor != null)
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
				Image = image;
			}
		}

		protected virtual void OnEnable()
		{
			UpdateMaterial();
		}

		protected virtual void SetImage(Image value)
		{
			if (dragListener != null)
			{
				dragListener.OnDragEvent.RemoveListener(OnDrag);
			}
			image = value;
			if (image != null)
			{
				imageRect = image.transform as RectTransform;
				dragListener = Utilites.GetOrAddComponent<OnDragListener>(image);
				dragListener.OnDragEvent.AddListener(OnDrag);
				clickListener = Utilites.GetOrAddComponent<ClickListener>(image);
				clickListener.ClickEvent.AddListener(OnDrag);
			}
			else
			{
				imageRect = null;
			}
		}

		protected virtual void SetPaletteMode(ColorPickerPaletteMode value)
		{
			paletteMode = value;
			bool flag = paletteMode == ColorPickerPaletteMode.Image;
			base.gameObject.SetActive(flag);
			if (flag)
			{
				UpdateView();
			}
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
			if (!imageCursor.gameObject.activeSelf)
			{
				imageCursor.gameObject.SetActive(true);
			}
			Vector2 size = imageRect.rect.size;
			Vector2 localPoint;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(imageRect, eventData.position, eventData.pressEventCamera, out localPoint);
			localPoint.x = Mathf.Clamp(localPoint.x, 0f, size.x);
			localPoint.y = Mathf.Clamp(localPoint.y, 0f - size.y, 0f);
			imageCursor.localPosition = localPoint;
			ValueChanged();
		}

		protected Color32 GetColor()
		{
			ColorPickerPaletteMode colorPickerPaletteMode = paletteMode;
			if (colorPickerPaletteMode == ColorPickerPaletteMode.Image)
			{
				return GetPixelColorUnderCursor();
			}
			return currentColor;
		}

		protected virtual Color GetPixelColorUnderCursor()
		{
			Vector3 localPosition = imageCursor.localPosition;
			Vector2 size = imageRect.rect.size;
			Texture2D texture = Image.sprite.texture;
			int x = Mathf.RoundToInt(localPosition.x / size.x * (float)texture.width);
			int y = texture.height - Mathf.RoundToInt((0f - localPosition.y) / size.y * (float)texture.height);
			return texture.GetPixel(x, y);
		}

		protected virtual void UpdateView()
		{
			UpdateViewReal();
		}

		protected virtual float ColorDelta(Color x, Color y)
		{
			return Mathf.Abs(x.r - y.r) + Mathf.Abs(x.g - y.g) + Mathf.Abs(x.b - y.b);
		}

		protected int[] Color2TextureCoords(Color color, Texture2D texture, float diff = 0f)
		{
			if (CacheTextureData)
			{
				if (CachedTextureId != texture.GetHashCode() || CachedTexturePixels.Length == 0)
				{
					CachedTexturePixels = texture.GetPixels();
				}
				int num = Array.IndexOf(CachedTexturePixels, color);
				if (num != -1)
				{
					int num2 = num / texture.width;
					int num3 = num - num2 * texture.width;
					return new int[2] { num3, num2 };
				}
				return new int[2] { -1, -1 };
			}
			Color[] pixels = texture.GetPixels();
			int num4 = 0;
			float num5 = ColorDelta(color, pixels[0]);
			for (int i = 1; i < pixels.Length; i++)
			{
				float num6 = ((!(diff > 0f)) ? ((float)((!(color == pixels[i])) ? 1 : 0)) : ColorDelta(color, pixels[i]));
				if (num6 < num5)
				{
					num5 = num6;
					num4 = i;
					if (num5 == 0f)
					{
						break;
					}
				}
			}
			if (num5 <= diff)
			{
				int num7 = num4 / texture.width;
				int num8 = num4 - num7 * texture.width;
				return new int[2] { num8, num7 };
			}
			return new int[2] { -1, -1 };
		}

		protected virtual void UpdateViewReal()
		{
			if (Image.sprite == null)
			{
				return;
			}
			inUpdateMode = true;
			if (imageCursor != null && image != null && imageRect != null && GetPixelColorUnderCursor() != currentColor)
			{
				Texture2D texture = Image.sprite.texture;
				int[] array = Color2TextureCoords(currentColor, texture);
				if (array[0] == -1 && array[1] == -1)
				{
					imageCursor.gameObject.SetActive(false);
				}
				else
				{
					Vector2 size = imageRect.rect.size;
					float num = (float)array[0] / (float)texture.width;
					float num2 = (float)array[1] / (float)texture.height;
					imageCursor.gameObject.SetActive(true);
					imageCursor.localPosition = new Vector3(num * size.x, (num2 - 1f) * size.y, 0f);
				}
			}
			inUpdateMode = false;
		}

		protected virtual void UpdateMaterial()
		{
			UpdateViewReal();
		}

		protected virtual void OnDestroy()
		{
			dragListener = null;
		}

		public virtual void SetStyle(StyleColorPicker styleColorPicker, Style style)
		{
			styleColorPicker.PaletteBorder.ApplyTo(image.transform.parent.GetComponent<Image>());
			if (imageCursor != null)
			{
				styleColorPicker.PaletteCursor.ApplyTo(imageCursor.GetComponent<Image>());
			}
		}
	}
}
