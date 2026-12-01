using UnityEngine;
using UnityEngine.UI;

// M3 navigation-bar active indicator: a pill behind the current tab's icon that springs open
// (expressive width + fade) when its page becomes the visible one.
public class M3NavIndicator : MonoBehaviour
{
	private static readonly string[,] NavToPage =
	{
		{ "Events Button", "Agent / Events Page", "Life" },
		{ "Education Button", "Education Page", "School" },
		{ "Job Button", "Work Page", "Work" },
		{ "Romance Button", "Family Page", "Family" },
		{ "Home Button", "Luxury Page", "Assets" },
		{ "Personal Button", "Personal Page", "You" },
		{ "Settings Button", "Settings Page", "Settings" },
	};

	// Extra nav-bar height for the M3 labels under the icons (canvas units). The floating bar is
	// 150 + 40 = 190 units (~72dp): a 32dp-tall indicator pill, a 4dp gap and a 12sp label, centred
	// with equal space above and below.
	public const float LabelSpace = 40f;
	private const float IconLift = 22f;     // icon + pill centre, above the bar's centre
	private const float LabelY = -47f;      // label centre, relative to the bar's centre
	private const int LabelSize = 30;       // ~12sp, M3 "label medium"
	private const float IconLocal = 21f;    // icon box in the 3x-scaled button: 63 units = 24dp
	private const float PillW = 132f;       // active indicator, canvas units (button is 120 x 90)
	private const float PillH = 80f;

	private Text[] labels;
	private Color32 labelActive;
	private Color32 labelIdle;

	private GameObject[] pages;
	private RectTransform[] pills;
	private Vector2[] pillFullSizes;
	private Image[] pillImages;
	private M3Spring[] springs;
	private M3Icon[] icons;
	private Color32 pillColor;
	private Color32 iconActive;
	private Color32 iconIdle;

	public void Setup(Transform canvas, M3Palette palette)
	{
		enabled = true;
		pillColor = palette.SecondaryContainer;
		iconActive = palette.OnSecondaryContainer;
		iconIdle = palette.OnSurfaceVariant;
		labelActive = palette.OnSurface;
		labelIdle = palette.OnSurfaceVariant;
		int n = NavToPage.GetLength(0);
		labels = new Text[n];
		Font font = LabelFont();
		icons = new M3Icon[n];
		pages = new GameObject[n];
		pills = new RectTransform[n];
		pillFullSizes = new Vector2[n];
		pillImages = new Image[n];
		springs = new M3Spring[n];
		for (int i = 0; i < n; i++)
		{
			Transform button = transform.Find(NavToPage[i, 0]);
			pages[i] = FindChild(canvas, NavToPage[i, 1]);
			if (button == null)
			{
				continue;
			}
			Image bg = button.GetComponent<Image>();
			if (bg != null)
			{
				bg.color = new Color(1f, 1f, 1f, 0f); // keep it as the tap target, hide the box
			}
			Transform existing = button.Find("M3NavIndicator");
			GameObject pill;
			if (existing != null)
			{
				pill = existing.gameObject;
				pill.SetActive(true);
			}
			else
			{
				pill = new GameObject("M3NavIndicator", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
				pill.GetComponent<LayoutElement>().ignoreLayout = true;
				RectTransform newRt = (RectTransform)pill.transform;
				newRt.SetParent(button, false);
				newRt.SetAsFirstSibling();
			}
			RectTransform rt = (RectTransform)pill.transform;
			// Centred pill of PillW x PillH canvas units; the button is scaled 3x, so size it locally.
			RectTransform br = (RectTransform)button;
			float bs = Mathf.Abs(br.localScale.x) > 1e-4f ? br.localScale.x : 1f;
			rt.localScale = Vector3.one;
			rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.anchoredPosition = Vector2.zero;
			pillFullSizes[i] = new Vector2(PillW / bs, PillH / bs);
			rt.sizeDelta = pillFullSizes[i];
			Image img = pill.GetComponent<Image>();
			img.raycastTarget = false;
			M3Shape.Apply(img, M3Shape.ShapeMode.Pill);
			pills[i] = rt;
			pillImages[i] = img;
			Transform iconT = button.Find("Image");
			string glyph;
			if (iconT != null && M3IconMap.ByNavButton.TryGetValue(NavToPage[i, 0], out glyph))
			{
				((RectTransform)iconT).sizeDelta = new Vector2(IconLocal, IconLocal); // 24dp icon
				icons[i] = M3Icon.Apply(iconT.GetComponent<Image>(), iconIdle, glyph);
			}
			labels[i] = Label(button as RectTransform, NavToPage[i, 2], font);
			bool active = pages[i] != null && pages[i].activeInHierarchy;
			springs[i] = M3Spring.FastSpatial(active ? 1f : 0f);
			Paint(i);
		}
	}

	// Label under a destination's icon. A child of the bar (not the 3x-scaled button) so the text
	// is rasterised at its real size and stays sharp; it shares the button's horizontal anchor.
	private Text Label(RectTransform button, string text, Font font)
	{
		if (button == null)
		{
			return null;
		}
		button.anchoredPosition = new Vector2(button.anchoredPosition.x, IconLift);
		Transform existing = transform.Find("M3NavLabel " + text);
		GameObject go = existing != null ? existing.gameObject : new GameObject("M3NavLabel " + text, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
		go.layer = gameObject.layer;
		go.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(transform, false);
		rt.anchorMin = new Vector2(button.anchorMin.x, 0.5f);
		rt.anchorMax = new Vector2(button.anchorMax.x, 0.5f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.sizeDelta = new Vector2(170f, 44f);
		rt.anchoredPosition = new Vector2(0f, LabelY);
		Text t = go.GetComponent<Text>();
		t.font = font;
		t.fontSize = LabelSize;
		t.alignment = TextAnchor.MiddleCenter;
		t.horizontalOverflow = HorizontalWrapMode.Overflow;
		t.verticalOverflow = VerticalWrapMode.Overflow;
		t.raycastTarget = false;
		t.text = text;
		return t;
	}

	private static Font LabelFont()
	{
		Font fallback = null;
		foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
		{
			if (!f.name.Contains("OpenSans")) continue;
			if (f.name.Contains("Semibold")) return f;
			if (fallback == null && !f.name.Contains("Italic")) fallback = f;
		}
		return fallback != null ? fallback : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
	}

	private static GameObject FindChild(Transform parent, string name)
	{
		foreach (Transform t in parent)
		{
			if (t.name == name)
			{
				return t.gameObject;
			}
		}
		return null;
	}

	private void Update()
	{
		if (pills == null)
		{
			return;
		}
		float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 20f);
		for (int i = 0; i < pills.Length; i++)
		{
			if (pills[i] == null)
			{
				continue;
			}
			float target = pages[i] != null && pages[i].activeInHierarchy ? 1f : 0f;
			if (Mathf.Abs(springs[i].Target - target) > 0.001f)
			{
				springs[i].Target = target;
			}
			if (springs[i].Step(dt))
			{
				Paint(i);
			}
		}
	}

	private static float Width(float v)
	{
		return Mathf.Clamp(Mathf.LerpUnclamped(0.35f, 1f, v), 0.15f, 1.15f);
	}

	private void Paint(int i)
	{
		float v = springs[i].Value;
		// Animate sizeDelta.x instead of localScale.x so the 9-sliced pill caps stay circular.
		Vector2 full = pillFullSizes[i];
		pills[i].sizeDelta = new Vector2(full.x * Width(v), full.y);
		Color c = pillColor;
		c.a = Mathf.Clamp01(v);
		pillImages[i].color = c;
		if (icons[i] != null)
		{
			icons[i].SetColor(Color32.Lerp(iconIdle, iconActive, Mathf.Clamp01(v)));
		}
		if (labels != null && labels[i] != null)
		{
			labels[i].color = Color32.Lerp(labelIdle, labelActive, Mathf.Clamp01(v));
		}
	}
}
