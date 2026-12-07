using UnityEngine;
using UnityEngine.UI;

// Crisp procedural 9-sliced rounded/pill shape for Unity UI Images.
[RequireComponent(typeof(Image))]
public class M3Shape : MonoBehaviour
{
	public enum ShapeMode { Pill, Radius }

	public ShapeMode Mode = ShapeMode.Pill;
	public float RadiusRef = 64f;

	[Range(0.05f, 1.2f)]
	public float MorphScale = 1f;

	private const int CircleRadius = 128;
	private static Sprite circle;
	private Image image;

	public static Sprite Circle => circle != null ? circle : (circle = BuildCircle());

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
		image.sprite = Circle;
		image.type = Image.Type.Sliced;
		image.fillCenter = true;
		Refresh();
	}

	private void Awake() => image = GetComponent<Image>();

	private void OnEnable()
	{
		if (image != null && image.sprite == Circle) Refresh();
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

		float radiusLocal = Mode == ShapeMode.Pill ? half : Mathf.Min(half, RadiusRef * RefToLocal(image));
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
