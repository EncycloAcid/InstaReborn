using UnityEngine;
using UnityEngine.UI;

// Gives an Image an M3 shape: a true pill (stadium) or a fixed corner radius, using one procedurally
// generated circle sprite drawn 9-sliced. The slice size is recomputed whenever the rect changes size,
// so corners stay circular at any width/height. MorphScale < 1 shrinks the radius (press shape-morph).
[RequireComponent(typeof(Image))]
public class M3Shape : MonoBehaviour
{
	public enum ShapeMode { Pill, Radius }

	public ShapeMode Mode = ShapeMode.Pill;

	// Corner radius in canvas reference pixels (1080x1920 reference: 1dp ~= 2.6px).
	public float RadiusRef = 72f;

	[Range(0.05f, 1f)]
	public float MorphScale = 1f;

	private const int CircleRadius = 128;
	private static Sprite circle;
	private Image image;

	public static Sprite Circle
	{
		get
		{
			if (circle == null)
			{
				circle = BuildCircle();
			}
			return circle;
		}
	}

	public static M3Shape Apply(Image img, ShapeMode mode, float radiusRef = 72f)
	{
		M3Shape shape = img.GetComponent<M3Shape>();
		if (shape == null)
		{
			shape = img.gameObject.AddComponent<M3Shape>();
		}
		shape.Mode = mode;
		shape.RadiusRef = radiusRef;
		shape.Init();
		return shape;
	}

	private void Init()
	{
		image = GetComponent<Image>();
		image.sprite = Circle;
		image.type = Image.Type.Sliced;
		image.fillCenter = true;
		Refresh();
	}

	private void Awake()
	{
		image = GetComponent<Image>();
	}

	private void OnEnable()
	{
		if (image != null && image.sprite == Circle)
		{
			Refresh();
		}
	}

	private void OnRectTransformDimensionsChange()
	{
		if (image != null && isActiveAndEnabled)
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		if (image == null)
		{
			return;
		}
		Rect r = ((RectTransform)transform).rect;
		float half = Mathf.Min(Mathf.Abs(r.width), Mathf.Abs(r.height)) * 0.5f;
		if (half <= 0.01f)
		{
			return;
		}
		float radiusLocal;
		if (Mode == ShapeMode.Pill)
		{
			radiusLocal = half;
		}
		else
		{
			radiusLocal = Mathf.Min(half, RadiusRef * RefToLocal());
		}
		radiusLocal = Mathf.Max(0.5f, radiusLocal * MorphScale);
		float ppu = image.sprite != null ? image.sprite.pixelsPerUnit / ReferencePpu() : 1f;
		float m = Mathf.Max(0.01f, CircleRadius / (radiusLocal * ppu));
		if (Mathf.Abs(m - image.pixelsPerUnitMultiplier) > image.pixelsPerUnitMultiplier * 0.002f)
		{
			image.pixelsPerUnitMultiplier = m;
		}
	}

	// Converts canvas reference pixels to this element's local units (handles scaled dialogs etc).
	private float RefToLocal()
	{
		return RefToLocal(image);
	}

	public static float RefToLocal(Graphic g)
	{
		Canvas root = g.canvas != null ? g.canvas.rootCanvas : null;
		float rootScale = root != null ? root.transform.lossyScale.x : 1f;
		float mine = g.transform.lossyScale.x;
		if (Mathf.Abs(mine) < 1e-5f || Mathf.Abs(rootScale) < 1e-5f)
		{
			return 1f;
		}
		return rootScale / mine;
	}

	private float ReferencePpu()
	{
		return image.canvas != null ? image.canvas.referencePixelsPerUnit : 100f;
	}

	private static Sprite BuildCircle()
	{
		int size = CircleRadius * 2 + 2;
		Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
		{
			name = "M3Circle",
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Trilinear,
			anisoLevel = 2,
		};
		Color32[] px = new Color32[size * size];
		float c = (size - 1) * 0.5f;
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
				byte a = (byte)(Mathf.Clamp01(CircleRadius - d + 0.5f) * 255f);
				px[y * size + x] = new Color32(255, 255, 255, a);
			}
		}
		tex.SetPixels32(px);
		tex.Apply(true, true);
		Vector4 border = new Vector4(CircleRadius, CircleRadius, CircleRadius, CircleRadius);
		Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
		s.name = "M3Circle";
		return s;
	}
}
