using UnityEngine;
using UnityEngine.UI;

// Replaces a blurry 16px icon sprite with a crisp Material Icons Round glyph drawn as text.
// The original Image stays (invisible) so game code that shows/hides it or swaps its sprite keeps
// working: a sprite swap is picked up and re-mapped automatically.
[RequireComponent(typeof(Image))]
public class M3Icon : MonoBehaviour
{
	private static Font iconFont;

	public Color32 Tint;
	public string Forced; // glyph to use regardless of sprite (nav bar)

	private Image host;
	[SerializeField]
	private Text glyph;
	[System.NonSerialized]
	private bool registered;
	private Sprite lastSprite;
	private bool syncing;

	public static Font IconFont
	{
		get
		{
			if (iconFont == null)
			{
				iconFont = Resources.Load<Font>("M3/MaterialIconsRound-Regular");
			}
			return iconFont;
		}
	}

	public static bool Maps(Image img)
	{
		return img != null && img.sprite != null && M3IconMap.BySprite.ContainsKey(img.sprite.name);
	}

	public static M3Icon Apply(Image img, Color32 color, string forced = null)
	{
		if (img == null || IconFont == null)
		{
			return null;
		}
		M3Icon icon = img.GetComponent<M3Icon>() ?? img.gameObject.AddComponent<M3Icon>();
		icon.Tint = color;
		icon.Forced = forced;
		icon.Init();
		return icon;
	}

	public void SetColor(Color32 color)
	{
		Tint = color;
		if (glyph != null)
		{
			glyph.color = color;
		}
	}

	private void Init()
	{
		host = GetComponent<Image>();
		if (glyph == null)
		{
			GameObject go = new GameObject("M3Glyph", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
			go.layer = gameObject.layer;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(transform, false);
			rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
			rt.pivot = new Vector2(0.5f, 0.5f);
			glyph = go.GetComponent<Text>();
			glyph.font = IconFont;
			glyph.alignment = TextAnchor.MiddleCenter;
			glyph.horizontalOverflow = HorizontalWrapMode.Overflow;
			glyph.verticalOverflow = VerticalWrapMode.Overflow;
			glyph.raycastTarget = false;
			glyph.supportRichText = false;
		}
		Register();
		lastSprite = null;
		Refresh();
	}

	private void Awake()
	{
		host = GetComponent<Image>();
		Register();
	}

	private void Register()
	{
		if (!registered && host != null && glyph != null)
		{
			host.RegisterDirtyVerticesCallback(OnHostChanged);
			registered = true;
		}
	}

	private void OnEnable()
	{
		if (glyph != null)
		{
			Register();
			Refresh();
		}
	}

	private void OnRectTransformDimensionsChange()
	{
		if (glyph != null && isActiveAndEnabled)
		{
			Layout();
		}
	}

	private void OnHostChanged()
	{
		if (syncing || host == null)
		{
			return;
		}
		if (host.sprite != lastSprite || host.color.a > 0.0001f)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (host == null || glyph == null)
		{
			return;
		}
		lastSprite = host.sprite;
		string text = Forced;
		if (text == null && host.sprite != null)
		{
			M3IconMap.BySprite.TryGetValue(host.sprite.name, out text);
		}
		syncing = true;
		Color c = host.color;
		if (text != null)
		{
			glyph.text = text;
			glyph.color = Tint;
			glyph.enabled = true;
			c.a = 0f; // hide the blurry sprite but keep it (and its raycast) in place
		}
		else
		{
			glyph.enabled = false;
			c.a = 1f; // unmapped sprite: show the original
		}
		host.color = c;
		syncing = false;
		Layout();
	}

	// Size the glyph in root-canvas units so it rasterises at full resolution even when the icon's
	// parents are scaled up (that upscaling is what made the old sprites blurry).
	private void Layout()
	{
		Canvas root = host.canvas != null ? host.canvas.rootCanvas : null;
		float rootScale = root != null ? root.transform.lossyScale.x : 1f;
		float f = rootScale > 1e-5f ? transform.lossyScale.x / rootScale : 1f;
		if (f < 1e-4f)
		{
			f = 1f;
		}
		Rect r = ((RectTransform)transform).rect;
		float side = Mathf.Min(Mathf.Abs(r.width), Mathf.Abs(r.height)) * f;
		RectTransform rt = (RectTransform)glyph.transform;
		rt.localScale = new Vector3(1f / f, 1f / f, 1f);
		rt.sizeDelta = new Vector2(side * 1.2f, side * 1.2f);
		glyph.fontSize = Mathf.Max(8, Mathf.RoundToInt(side));
	}

	private void OnDestroy()
	{
		if (host != null)
		{
			host.UnregisterDirtyVerticesCallback(OnHostChanged);
		}
	}
}
