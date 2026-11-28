using UnityEngine;
using UnityEngine.UI;

// Gives an Image an M3 shape: a true pill (stadium) or a fixed corner radius, using one procedurally
// generated circle sprite drawn 9-sliced. The slice size is recomputed whenever the rect changes size,
// so corners stay circular at any width/height. MorphScale < 1 shrinks the radius (press shape-morph).
[RequireComponent(typeof(Image))]
public class M3Shape : MonoBehaviour
{
	// GroupTop/Middle/Bottom: M3 Expressive connected list items. Outer corners use RadiusRef, the
	// corners between items a quarter of it (large outside, small inside).
	public enum ShapeMode { Pill, Radius, GroupTop, GroupMiddle, GroupBottom }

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

	// Connected-group sprites: large radius CircleRadius, small radius a quarter of it.
	private const int SmallRadius = CircleRadius / 4;
	private static Sprite groupTop, groupMiddle, groupBottom, cookie;

	public static Sprite SpriteFor(ShapeMode mode)
	{
		switch (mode)
		{
		case ShapeMode.GroupTop:
			return groupTop != null ? groupTop : (groupTop = BuildRounded("M3GroupTop", CircleRadius, SmallRadius));
		case ShapeMode.GroupMiddle:
			return groupMiddle != null ? groupMiddle : (groupMiddle = BuildRounded("M3GroupMiddle", SmallRadius, SmallRadius));
		case ShapeMode.GroupBottom:
			return groupBottom != null ? groupBottom : (groupBottom = BuildRounded("M3GroupBottom", SmallRadius, CircleRadius));
		default:
			return Circle;
		}
	}

	public static bool IsShapeSprite(Sprite s)
	{
		return s != null && (s == circle || s == groupTop || s == groupMiddle || s == groupBottom);
	}

	// Switch an existing shape to another mode (used to join list items into groups).
	public void SetMode(ShapeMode mode, float radiusRef)
	{
		Mode = mode;
		RadiusRef = radiusRef;
		Init();
	}

	// M3 shape-library "cookie" (8 soft scallops) for icon badges; drawn simple, not sliced.
	public static Sprite Cookie
	{
		get
		{
			if (cookie == null)
			{
				cookie = BuildCookie();
			}
			return cookie;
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
		image.sprite = SpriteFor(Mode);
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
		if (image != null && IsShapeSprite(image.sprite))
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
		if (Mode == ShapeMode.GroupMiddle)
		{
			// Only small corners: scale so they come out at a quarter of RadiusRef.
			radiusLocal = Mathf.Min(half * 4f, RadiusRef * RefToLocal());
		}
		else if (Mode == ShapeMode.GroupTop || Mode == ShapeMode.GroupBottom)
		{
			radiusLocal = Mathf.Min(half * 1.6f, RadiusRef * RefToLocal());
		}
		else if (Mode == ShapeMode.Pill)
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

	// Rounded rectangle with top corners radius top and bottom corners radius bottom (texture px),
	// 9-sliced so the corners keep their shape at any size.
	private static Sprite BuildRounded(string name, int top, int bottom)
	{
		int side = Mathf.Max(top, bottom);
		int w = side * 2 + 2;
		int h = top + bottom + 2;
		Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, true)
		{
			name = name,
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Trilinear,
			anisoLevel = 2,
		};
		Color32[] px = new Color32[w * h];
		float hw = w * 0.5f;
		float hh = h * 0.5f;
		for (int y = 0; y < h; y++)
		{
			for (int x = 0; x < w; x++)
			{
				float px0 = x + 0.5f - hw;
				float py0 = y + 0.5f - hh;
				float r = py0 >= 0f ? top : bottom;
				float qx = Mathf.Abs(px0) - (hw - r);
				float qy = Mathf.Abs(py0) - (hh - r);
				float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
				float d = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
				px[y * w + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - d) * 255f));
			}
		}
		tex.SetPixels32(px);
		tex.Apply(true, true);
		// border: left, bottom, right, top
		Vector4 border = new Vector4(side, bottom, side, top);
		Sprite s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
		s.name = name;
		return s;
	}

	private static Sprite BuildCookie()
	{
		const int size = 192;
		Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
		{
			name = "M3Cookie",
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Trilinear,
			anisoLevel = 2,
		};
		Color32[] px = new Color32[size * size];
		float c = (size - 1) * 0.5f;
		float baseR = size * 0.45f;
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dx = x - c;
				float dy = y - c;
				float ang = Mathf.Atan2(dy, dx);
				float r = baseR * (1f + 0.065f * Mathf.Cos(8f * ang)) / 1.065f;
				float d = Mathf.Sqrt(dx * dx + dy * dy);
				px[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d + 0.5f) * 255f));
			}
		}
		tex.SetPixels32(px);
		tex.Apply(true, true);
		Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
		s.name = "M3Cookie";
		return s;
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
