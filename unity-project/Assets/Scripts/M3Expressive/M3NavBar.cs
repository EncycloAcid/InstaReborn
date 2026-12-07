using UnityEngine;
using UnityEngine.UI;

// Floating M3 Expressive Bottom Navigation Dock:
// Transforms InstLife's NavBar into a floating pill dock above the Android gesture bar,
// with Material Icons Round, crisp LabelMedium captions, and a distortion-free springing pill indicator.
public class M3NavBar : MonoBehaviour
{
	public const float BarHeight = 204f;
	public const float BottomMargin = 22f;
	public const float SideMargin = 24f;
	public const float DockSpace = BarHeight + BottomMargin + 14f;

	private const float IconLift = 26f;
	private const float LabelY = -58f;
	private const int LabelSize = 32;
	private const float IconLocal = 22f;
	private const float PillW = 140f;
	private const float PillH = 84f;

	private static readonly string[,] Destinations =
	{
		{ "Events Button", "Agent / Events Page", "Life" },
		{ "Education Button", "Education Page", "School" },
		{ "Job Button", "Work Page", "Work" },
		{ "Romance Button", "Family Page", "Family" },
		{ "Home Button", "Luxury Page", "Assets" },
		{ "Personal Button", "Personal Page", "You" },
		{ "Settings Button", "Settings Page", "Settings" },
	};

	private GameObject[] pages;
	private RectTransform[] pills;
	private Vector2[] pillFullSizes;
	private Image[] pillImages;
	private M3Spring[] springs;
	private M3Icon[] icons;
	private Text[] labels;

	private Color32 pillColor;
	private Color32 iconActive;
	private Color32 iconIdle;
	private Color32 labelActive;
	private Color32 labelIdle;
	private Image barBg;
	private M3ScreenFit screenFit;

	public void Setup(Transform canvas, M3Palette palette)
	{
		enabled = true;
		screenFit = canvas != null ? canvas.GetComponent<M3ScreenFit>() : null;
		pillColor = palette.SecondaryContainer;
		iconActive = palette.OnSecondaryContainer;
		iconIdle = palette.OnSurfaceVariant;
		labelActive = palette.OnSurface;
		labelIdle = palette.OnSurfaceVariant;

		// Style NavBar container as a floating M3 Expressive pill dock.
		barBg = GetComponent<Image>();
		if (barBg != null)
		{
			M3Shape.Apply(barBg, M3Shape.ShapeMode.Radius, 56f);
			barBg.color = palette.SurfaceContainerHigh;
		}
		Layout(M3ScreenFit.SafeBottom);
		// The old bar's layout spaced buttons 130 units apart and kept overriding the even
		// distribution below, so icons bunched up while the labels spread out.
		foreach (LayoutGroup lg in GetComponents<LayoutGroup>()) lg.enabled = false;

		int n = Destinations.GetLength(0);
		pages = new GameObject[n];
		pills = new RectTransform[n];
		pillFullSizes = new Vector2[n];
		pillImages = new Image[n];
		springs = new M3Spring[n];
		icons = new M3Icon[n];
		labels = new Text[n];

		Font font = M3Palette.SemiboldFont;
		for (int i = 0; i < n; i++)
		{
			Transform button = transform.Find(Destinations[i, 0]);
			pages[i] = FindChild(canvas, Destinations[i, 1]);
			if (button == null) continue;

			// Evenly distribute all 7 buttons horizontally inside the floating dock.
			RectTransform br = (RectTransform)button;
			float xCenter = (i + 0.5f) / n;
			br.anchorMin = new Vector2(xCenter, 0.5f);
			br.anchorMax = new Vector2(xCenter, 0.5f);
			br.anchoredPosition = new Vector2(0f, IconLift);

			Image bg = button.GetComponent<Image>();
			if (bg != null) bg.color = new Color(1f, 1f, 1f, 0f);

			Button btn = button.GetComponent<Button>();
			if (btn != null)
			{
				ColorBlock cb = btn.colors;
				cb.normalColor = Color.white;
				cb.highlightedColor = Color.white;
				cb.selectedColor = Color.white;
				cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
				btn.colors = cb;
			}
			if (button.GetComponent<M3PressMotion>() == null) button.gameObject.AddComponent<M3PressMotion>();

			Transform existing = button.Find("M3NavIndicator");
			GameObject pill = existing != null
				? existing.gameObject
				: new GameObject("M3NavIndicator", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			pill.SetActive(true);
			pill.GetComponent<LayoutElement>().ignoreLayout = true;
			RectTransform rt = (RectTransform)pill.transform;
			rt.SetParent(button, false);
			rt.SetAsFirstSibling();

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
			if (iconT != null && M3IconMap.ByNavButton.TryGetValue(Destinations[i, 0], out string glyph))
			{
				((RectTransform)iconT).sizeDelta = new Vector2(IconLocal, IconLocal);
				icons[i] = M3Icon.Apply(iconT.GetComponent<Image>(), iconIdle, glyph);
			}

			labels[i] = EnsureLabel(xCenter, Destinations[i, 2], font);
			bool active = pages[i] != null && pages[i].activeInHierarchy;
			springs[i] = M3Spring.FastSpatial(active ? 1f : 0f);
			Paint(i);
		}
	}

	public void Layout(float safeBottom)
	{
		RectTransform rt = (RectTransform)transform;
		rt.anchorMin = new Vector2(0f, 0f);
		rt.anchorMax = new Vector2(1f, 0f);
		rt.pivot = new Vector2(0.5f, 0f);
		rt.offsetMin = new Vector2(SideMargin, safeBottom + BottomMargin);
		rt.offsetMax = new Vector2(-SideMargin, safeBottom + BottomMargin + BarHeight);
	}

	private Text EnsureLabel(float xCenter, string text, Font font)
	{
		string name = "M3NavLabel_" + text;
		Transform existing = transform.Find(name);
		GameObject go = existing != null
			? existing.gameObject
			: new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
		go.layer = gameObject.layer;
		go.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(transform, false);
		rt.anchorMin = new Vector2(xCenter, 0.5f);
		rt.anchorMax = new Vector2(xCenter, 0.5f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.sizeDelta = new Vector2(150f, 46f);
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

	private void Update()
	{
		if (pills == null) return;
		bool hide = screenFit != null && screenFit.AnyDashboardOpen();
		if (barBg != null) barBg.enabled = !hide;
		for (int c = 0; c < transform.childCount; c++)
		{
			GameObject child = transform.GetChild(c).gameObject;
			if (child.activeSelf == hide) child.SetActive(!hide);
		}
		if (hide) return;

		float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 20f);
		for (int i = 0; i < pills.Length; i++)
		{
			if (pills[i] == null) continue;
			float target = pages[i] != null && pages[i].activeInHierarchy ? 1f : 0f;
			if (Mathf.Abs(springs[i].Target - target) > 0.001f) springs[i].Target = target;
			if (springs[i].Step(dt)) Paint(i);
		}
	}

	private void Paint(int i)
	{
		float v = springs[i].Value;
		float w = Mathf.Clamp(Mathf.LerpUnclamped(0.35f, 1f, v), 0.15f, 1.15f);
		Vector2 full = pillFullSizes[i];
		pills[i].sizeDelta = new Vector2(full.x * w, full.y);
		Color c = pillColor;
		c.a = Mathf.Clamp01(v);
		pillImages[i].color = c;
		if (icons[i] != null) icons[i].SetColor(Color32.Lerp(iconIdle, iconActive, Mathf.Clamp01(v)));
		if (labels != null && labels[i] != null) labels[i].color = Color32.Lerp(labelIdle, labelActive, Mathf.Clamp01(v));
	}

	private static GameObject FindChild(Transform parent, string name)
	{
		if (parent == null) return null;
		foreach (Transform t in parent)
		{
			if (t.name == name) return t.gameObject;
		}
		return null;
	}
}
