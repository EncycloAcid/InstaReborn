using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Personal > Life Timeline: the life so far, year by year (newest first), with charts of happiness,
// health and net worth over time. Built in code with the trophy page's helpers.
public class TimelinePage : MonoBehaviour
{
	private const string CloseGlyph = "";   // close
	private const string TimelineGlyph = ""; // history

	private static TimelinePage open;

	private AchievementsPage.Theme t;

	// Adds a "Life Timeline" button to Personal > Personal Stats (a clone of "Leisure Time").
	public static void InstallEntry()
	{
		GameObject canvas = GameObject.Find("Canvas");
		Transform leisure = canvas != null ? canvas.transform.Find("Personal Page/Tabs/Personal Stats/Leisure Time") : null;
		if (leisure == null || leisure.parent.Find("Life Timeline") != null)
		{
			return;
		}
		GameObject clone = Object.Instantiate(leisure.gameObject, leisure.parent, false);
		clone.name = "Life Timeline";
		clone.transform.SetSiblingIndex(leisure.GetSiblingIndex() + 1);
		Button button = clone.GetComponent<Button>();
		if (button != null)
		{
			button.onClick = new Button.ButtonClickedEvent();
			button.onClick.AddListener(Show);
		}
		foreach (Text text in clone.GetComponentsInChildren<Text>(true))
		{
			if (text.font != M3Icon.IconFont)
			{
				text.text = "Life Timeline";
				break;
			}
		}
		Transform iconT = clone.transform.Find("Image");
		M3Icon icon = iconT != null ? iconT.GetComponent<M3Icon>() : null;
		if (icon != null)
		{
			M3Icon.Apply(iconT.GetComponent<Image>(), icon.Tint, TimelineGlyph);
		}
	}

	public static void Show()
	{
		Transform canvas = AchievementsPage.FindCanvas();
		if (canvas == null)
		{
			return;
		}
		if (open != null)
		{
			Destroy(open.gameObject);
		}
		RectTransform root = AchievementsPage.NewRect("TimelinePage", canvas);
		AchievementsPage.Stretch(root, 0f, 0f, M3ScreenFit.BottomInset, M3ScreenFit.TopInset);
		root.SetAsLastSibling();
		open = root.gameObject.AddComponent<TimelinePage>();
		open.Build();
		root.gameObject.AddComponent<M3EnterMotion>().FromScale = 0.975f;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Destroy(gameObject);
		}
	}

	private void OnDestroy()
	{
		if (open == this)
		{
			open = null;
		}
	}

	private void Build()
	{
		t = AchievementsPage.CurrentTheme();
		gameObject.AddComponent<Image>().color = t.Background;

		RectTransform bar = AchievementsPage.NewRect("Bar", transform);
		bar.anchorMin = new Vector2(0f, 1f);
		bar.anchorMax = new Vector2(1f, 1f);
		bar.pivot = new Vector2(0.5f, 1f);
		bar.sizeDelta = new Vector2(0f, AchievementsPage.BarHeight);
		string who = You.instance != null ? You.instance.fullName : "Life";
		Text title = AchievementsPage.NewText("Title", bar, who, 56, t.OnBackground, true, TextAnchor.MiddleLeft);
		AchievementsPage.Stretch(title.rectTransform, AchievementsPage.Margin + 8f, 180f, 0f, 0f);
		RectTransform close = AchievementsPage.NewRect("Close", bar);
		close.anchorMin = close.anchorMax = new Vector2(1f, 0.5f);
		close.pivot = new Vector2(1f, 0.5f);
		close.sizeDelta = new Vector2(132f, 132f);
		close.anchoredPosition = new Vector2(-AchievementsPage.Margin + 12f, 0f);
		Image closeImg = close.gameObject.AddComponent<Image>();
		closeImg.color = new Color(t.OnBackground.r, t.OnBackground.g, t.OnBackground.b, 0.08f);
		M3Shape.Apply(closeImg, M3Shape.ShapeMode.Pill);
		Button closeButton = close.gameObject.AddComponent<Button>();
		closeButton.targetGraphic = closeImg;
		closeButton.onClick.AddListener(() => Destroy(gameObject));
		close.gameObject.AddComponent<M3PressMotion>();
		AchievementsPage.Stretch(AchievementsPage.NewGlyph(close, CloseGlyph, 64, t.OnBackground).rectTransform);

		RectTransform viewport = AchievementsPage.NewRect("Viewport", transform);
		viewport.anchorMin = Vector2.zero;
		viewport.anchorMax = Vector2.one;
		viewport.offsetMin = Vector2.zero;
		viewport.offsetMax = new Vector2(0f, -AchievementsPage.BarHeight);
		viewport.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
		viewport.gameObject.AddComponent<RectMask2D>();
		RectTransform content = AchievementsPage.NewRect("Content", viewport);
		content.anchorMin = new Vector2(0f, 1f);
		content.anchorMax = new Vector2(1f, 1f);
		content.pivot = new Vector2(0.5f, 1f);
		content.anchoredPosition = Vector2.zero;
		content.sizeDelta = Vector2.zero;
		VerticalLayoutGroup list = content.gameObject.AddComponent<VerticalLayoutGroup>();
		list.padding = new RectOffset((int)AchievementsPage.Margin, (int)AchievementsPage.Margin, 8, 96);
		list.spacing = 20f;
		list.childControlWidth = true;
		list.childControlHeight = true;
		list.childForceExpandWidth = true;
		list.childForceExpandHeight = false;
		content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		ScrollRect scroll = gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.scrollSensitivity = 40f;

		List<LifeSnapshot> snaps = LifeTimeline.Snapshots;
		if (snaps.Count >= 2)
		{
			AchievementsPage.SectionHeader(content, "Over the years", t);
			ChartCard(content, "Happiness", snaps, (LifeSnapshot s) => s.happiness, (float v) => Mathf.RoundToInt(v) + "%");
			ChartCard(content, "Health", snaps, (LifeSnapshot s) => s.health, (float v) => Mathf.RoundToInt(v) + "%");
			ChartCard(content, "Net worth", snaps, (LifeSnapshot s) => s.netWorth, (float v) => ((long)v).ToString("N0"));
		}

		AchievementsPage.SectionHeader(content, "Year by year", t);
		List<TimelineEntry> entries = LifeTimeline.Entries;
		if (entries.Count == 0)
		{
			YearCard(content, "Nothing recorded yet", "Events from now on will appear here, grouped by year.");
			return;
		}
		// Group consecutive entries by year, newest year first.
		int i = entries.Count - 1;
		int cards = 0;
		while (i >= 0 && cards < 150)
		{
			int year = entries[i].year;
			int age = entries[i].age;
			int start = i;
			while (start > 0 && entries[start - 1].year == year)
			{
				start--;
			}
			StringBuilder sb = new StringBuilder();
			for (int k = start; k <= i; k++)
			{
				if (sb.Length > 0) sb.Append('\n');
				sb.Append("•  ").Append(entries[k].text);
			}
			YearCard(content, "Age " + age + "  ·  " + year, sb.ToString());
			i = start - 1;
			cards++;
		}
	}

	private void YearCard(Transform parent, string header, string body)
	{
		RectTransform card = AchievementsPage.NewRect("Year", parent);
		Image img = card.gameObject.AddComponent<Image>();
		img.color = t.Card;
		img.raycastTarget = false;
		M3Surface.Apply(img, M3Shape.ShapeMode.Radius, 48f);
		VerticalLayoutGroup v = card.gameObject.AddComponent<VerticalLayoutGroup>();
		v.padding = new RectOffset(40, 40, 32, 36);
		v.spacing = 10f;
		v.childControlWidth = true;
		v.childControlHeight = true;
		v.childForceExpandWidth = true;
		v.childForceExpandHeight = false;
		AchievementsPage.NewText("Header", card, header, 36, t.Accent, true, TextAnchor.UpperLeft);
		Text b = AchievementsPage.NewText("Body", card, body, 33, t.OnBackground, false, TextAnchor.UpperLeft);
		b.lineSpacing = 1.1f;
	}

	private delegate float Pick(LifeSnapshot s);
	private delegate string Format(float v);

	private void ChartCard(Transform parent, string label, List<LifeSnapshot> snaps, Pick pick, Format format)
	{
		RectTransform card = AchievementsPage.Card(parent, label, 330f, t);
		List<float> values = new List<float>(snaps.Count);
		foreach (LifeSnapshot s in snaps)
		{
			values.Add(pick(s));
		}
		Text labelText = AchievementsPage.NewText("Label", card, label, 36, t.OnBackground, true, TextAnchor.UpperLeft);
		labelText.rectTransform.anchorMin = new Vector2(0f, 1f);
		labelText.rectTransform.anchorMax = new Vector2(0.6f, 1f);
		labelText.rectTransform.pivot = new Vector2(0f, 1f);
		labelText.rectTransform.offsetMin = new Vector2(40f, -84f);
		labelText.rectTransform.offsetMax = new Vector2(0f, -28f);
		Text now = AchievementsPage.NewText("Now", card, format(values[values.Count - 1]), 36, t.Accent, true, TextAnchor.UpperRight);
		now.rectTransform.anchorMin = new Vector2(0.4f, 1f);
		now.rectTransform.anchorMax = new Vector2(1f, 1f);
		now.rectTransform.pivot = new Vector2(1f, 1f);
		now.rectTransform.offsetMin = new Vector2(0f, -84f);
		now.rectTransform.offsetMax = new Vector2(-40f, -28f);
		Text range = AchievementsPage.NewText("Ages", card, "Age " + snaps[0].age + " → " + snaps[snaps.Count - 1].age, 26, t.OnBackgroundDim, false, TextAnchor.LowerLeft);
		AchievementsPage.Stretch(range.rectTransform, 40f, 40f, 16f, 280f);

		RectTransform area = AchievementsPage.NewRect("Chart", card);
		AchievementsPage.Stretch(area, 40f, 40f, 56f, 100f);
		LineChartGraphic chart = area.gameObject.AddComponent<LineChartGraphic>();
		chart.raycastTarget = false;
		chart.color = t.Accent;
		chart.Values = values;
	}
}

// A simple line chart drawn as a mesh: one thick polyline scaled to the rect, plus a faint baseline.
public class LineChartGraphic : MaskableGraphic
{
	public List<float> Values;
	public float Thickness = 6f;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (Values == null || Values.Count < 2)
		{
			return;
		}
		Rect r = GetPixelAdjustedRect();
		float min = float.MaxValue, max = float.MinValue;
		foreach (float v in Values)
		{
			min = Mathf.Min(min, v);
			max = Mathf.Max(max, v);
		}
		if (max - min < 1e-3f)
		{
			max = min + 1f;
		}
		Color32 baseline = color;
		baseline.a = 50;
		AddSegment(vh, new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), 2f, baseline);
		Vector2 prev = Point(r, 0, min, max);
		for (int i = 1; i < Values.Count; i++)
		{
			Vector2 p = Point(r, i, min, max);
			AddSegment(vh, prev, p, Thickness, color);
			prev = p;
		}
	}

	private Vector2 Point(Rect r, int i, float min, float max)
	{
		float x = r.xMin + r.width * i / (Values.Count - 1);
		float y = r.yMin + r.height * (Values[i] - min) / (max - min);
		return new Vector2(x, y);
	}

	private static void AddSegment(VertexHelper vh, Vector2 a, Vector2 b, float width, Color32 c)
	{
		Vector2 dir = b - a;
		if (dir.sqrMagnitude < 1e-6f)
		{
			return;
		}
		Vector2 n = new Vector2(-dir.y, dir.x).normalized * (width * 0.5f);
		// Extend slightly along the line so joints between segments don't show gaps.
		Vector2 e = dir.normalized * (width * 0.5f);
		int idx = vh.currentVertCount;
		vh.AddVert(a - e - n, c, Vector2.zero);
		vh.AddVert(a - e + n, c, Vector2.zero);
		vh.AddVert(b + e + n, c, Vector2.zero);
		vh.AddVert(b + e - n, c, Vector2.zero);
		vh.AddTriangle(idx, idx + 1, idx + 2);
		vh.AddTriangle(idx + 2, idx + 3, idx);
	}
}
