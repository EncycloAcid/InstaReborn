using UnityEngine;
using UnityEngine.UI;

// Crisp procedural 9-sliced rounded/pill shape for Unity UI Images.
[RequireComponent(typeof(Image))]
public class M3Shape : MonoBehaviour
{
	public enum ShapeMode { Pill, Radius, GroupTop, GroupMiddle, GroupBottom }

	public ShapeMode Mode = ShapeMode.Pill;
	public float RadiusRef = 64f;

	[Range(0.05f, 1.2f)]
	public float MorphScale = 1f;

	private const int CircleRadius = 128;
	private const int SmallRadius = CircleRadius / 4;   // inner corners of connected groups
	private static Sprite circle;
	private static Sprite groupTop;
	private static Sprite groupBottom;
	private Image image;

	public static Sprite Circle => circle != null ? circle : (circle = BuildCircle());
	public static Sprite GroupTopSprite => groupTop != null ? groupTop : (groupTop = BuildRounded("M3GroupTop", CircleRadius, SmallRadius));
	public static Sprite GroupBottomSprite => groupBottom != null ? groupBottom : (groupBottom = BuildRounded("M3GroupBottom", SmallRadius, CircleRadius));

	public static bool IsShapeSprite(Sprite s) => s != null && (s == circle || s == groupTop || s == groupBottom);

	private Sprite SpriteFor(ShapeMode mode)
	{
		switch (mode)
		{
			case ShapeMode.GroupTop: return GroupTopSprite;
			case ShapeMode.GroupBottom: return GroupBottomSprite;
			default: return Circle;
		}
	}

	public static M3Shape Apply(Image img, ShapeMode mode, float radiusRef = 64f)
	{
		if (img == null) return null;
		M3Shape shape = img.GetComponent<M3Shape>() ?? img.gameObject.AddComponent<M3Shape>();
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

	private void Awake() => image = GetComponent<Image>();

	private void OnEnable()
	{
		if (image != null && IsShapeSprite(image.sprite)) Refresh();
	}

	private void OnRectTransformDimensionsChange()
	{
		if (image != null && isActiveAndEnabled) Refresh();
	}

	public void Refresh()
	{
		if (image == null) return;
		Rect r = ((RectTransform)transform).rect;
		float half = Mathf.Min(Mathf.Abs(r.width), Mathf.Abs(r.height)) * 0.5f;
		if (half <= 0.01f) return;

		float radiusLocal;
		switch (Mode)
		{
			case ShapeMode.Pill: radiusLocal = half; break;
			// Middle items: small corners (a quarter of the group radius).
			case ShapeMode.GroupMiddle: radiusLocal = Mathf.Min(half, RadiusRef * RefToLocal(image) * SmallRadius / CircleRadius); break;
			// Ends: the large radius is what the sprite's 128px corner maps to; large + small must fit the height.
			case ShapeMode.GroupTop:
			case ShapeMode.GroupBottom: radiusLocal = Mathf.Min(half * 1.6f, RadiusRef * RefToLocal(image)); break;
			default: radiusLocal = Mathf.Min(half, RadiusRef * RefToLocal(image)); break;
		}
		radiusLocal = Mathf.Max(0.5f, radiusLocal * MorphScale);
		float ppu = image.sprite != null ? image.sprite.pixelsPerUnit / (image.canvas != null ? image.canvas.referencePixelsPerUnit : 100f) : 1f;
		float m = Mathf.Max(0.01f, CircleRadius / (radiusLocal * ppu));
		if (Mathf.Abs(m - image.pixelsPerUnitMultiplier) > image.pixelsPerUnitMultiplier * 0.002f)
		{
			image.pixelsPerUnitMultiplier = m;
		}
	}

	public static float RefToLocal(Graphic g)
	{
		if (g == null) return 1f;
		Canvas root = g.canvas != null ? g.canvas.rootCanvas : null;
		float rootScale = root != null ? root.transform.lossyScale.x : 1f;
		float mine = g.transform.lossyScale.x;
		return (Mathf.Abs(mine) < 1e-5f || Mathf.Abs(rootScale) < 1e-5f) ? 1f : rootScale / mine;
	}

	// Rounded rect with large corners on one side and small on the other (connected list groups).
	private static Sprite BuildRounded(string name, int top, int bottom)
	{
		int size = CircleRadius * 2 + 2;
		Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
		{
			name = name,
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
				float r = y >= size / 2 ? top : bottom;    // rounded-rect signed distance per half
				float qx = Mathf.Abs(x - c) - (c - r);
				float qy = Mathf.Abs(y - c) - (c - r);
				float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
				float d = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
				byte alpha = (byte)(Mathf.Clamp01(0.5f - d) * 255f);
				px[y * size + x] = new Color32(255, 255, 255, alpha);
			}
		}
		tex.SetPixels32(px);
		tex.Apply(true, true);
		Vector4 border = new Vector4(CircleRadius, bottom, CircleRadius, top); // L, B, R, T
		Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
		s.name = name;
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
