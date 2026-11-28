using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Full-screen trophy page (Settings > View Achievements / View Leaderboards) and the
// "Achievement unlocked" snackbar. Built in code on top of the main canvas, in the current
// colour scheme (M3 roles for the M3 schemes, the scheme's own colours for classic ones).
// Sizes are canvas units (1080 wide, ~2.6 per dp).
public class AchievementsPage : MonoBehaviour
{
	private const string TrophyGlyph = ""; // emoji_events
	private const string LockGlyph = "";   // lock
	private const string CloseGlyph = "";  // close

	internal const float Margin = 40f;
	internal const float BarHeight = 168f;

	private static AchievementsPage open;

	internal struct Theme
	{
		public Color Background, Card, OnBackground, OnBackgroundDim, Accent, IconOn, IconOnGlyph, IconOff, IconOffGlyph, Track, Selected, OnSelected;
	}

	public static void Show()
	{
		Transform canvas = FindCanvas();
		if (canvas == null)
		{
			return;
		}
		if (open != null)
		{
			Destroy(open.gameObject);
		}
		RectTransform root = NewRect("AchievementsPage", canvas);
		Stretch(root, 0f, 0f, M3ScreenFit.BottomInset, M3ScreenFit.TopInset);
		root.SetAsLastSibling();
		open = root.gameObject.AddComponent<AchievementsPage>();
		open.Build(CurrentTheme());
		M3EnterMotion enter = root.gameObject.AddComponent<M3EnterMotion>();
		enter.FromScale = 0.975f;
	}

	public void Close()
	{
		Destroy(gameObject);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape)) // Android back
		{
			Close();
		}
	}

	private void OnDestroy()
	{
		if (open == this)
		{
			open = null;
		}
	}

	private void Build(Theme t)
	{
		Image bg = gameObject.AddComponent<Image>();
		bg.color = t.Background; // also blocks taps reaching the page underneath

		// Top app bar: title + close.
		RectTransform bar = NewRect("Bar", transform);
		bar.anchorMin = new Vector2(0f, 1f);
		bar.anchorMax = new Vector2(1f, 1f);
		bar.pivot = new Vector2(0.5f, 1f);
		bar.sizeDelta = new Vector2(0f, BarHeight);
		bar.anchoredPosition = Vector2.zero;
		Text title = NewText("Title", bar, "Achievements", 60, t.OnBackground, true, TextAnchor.MiddleLeft);
		Stretch(title.rectTransform, Margin + 8f, 180f, 0f, 0f);

		RectTransform close = NewRect("Close", bar);
		close.anchorMin = close.anchorMax = new Vector2(1f, 0.5f);
		close.pivot = new Vector2(1f, 0.5f);
		close.sizeDelta = new Vector2(132f, 132f);
		close.anchoredPosition = new Vector2(-Margin + 12f, 0f);
		Image closeBg = close.gameObject.AddComponent<Image>();
		closeBg.color = new Color(t.OnBackground.r, t.OnBackground.g, t.OnBackground.b, 0.08f);
		M3Shape.Apply(closeBg, M3Shape.ShapeMode.Pill);
		Button closeButton = close.gameObject.AddComponent<Button>();
		closeButton.targetGraphic = closeBg;
		closeButton.onClick.AddListener(Close);
		close.gameObject.AddComponent<M3PressMotion>();
		Text closeGlyph = NewGlyph(close, CloseGlyph, 64, t.OnBackground);
		Stretch(closeGlyph.rectTransform);

		// Summary: "12 of 27 unlocked" + progress bar.
		int unlocked = LocalAchievements.UnlockedCount();
		int total = LocalAchievements.Achievements.Length;
		Text summary = NewText("Summary", transform, unlocked + " of " + total + " unlocked", 36, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
		TopBand(summary.rectTransform, BarHeight, 60f);
		RectTransform track = NewRect("Progress", transform);
		TopBand(track, BarHeight + 76f, 18f);
		Image trackImg = track.gameObject.AddComponent<Image>();
		trackImg.color = t.Track;
		M3Shape.Apply(trackImg, M3Shape.ShapeMode.Pill);
		if (unlocked > 0)
		{
			RectTransform fill = NewRect("Fill", track);
			fill.anchorMin = Vector2.zero;
			fill.anchorMax = new Vector2(Mathf.Max(0.04f, (float)unlocked / total), 1f);
			fill.offsetMin = fill.offsetMax = Vector2.zero;
			Image fillImg = fill.gameObject.AddComponent<Image>();
			fillImg.color = t.Accent;
			M3Shape.Apply(fillImg, M3Shape.ShapeMode.Pill);
		}

		// Scrolling list.
		const float listTop = BarHeight + 130f;
		RectTransform viewport = NewRect("Viewport", transform);
		viewport.anchorMin = Vector2.zero;
		viewport.anchorMax = Vector2.one;
		viewport.offsetMin = Vector2.zero;
		viewport.offsetMax = new Vector2(0f, -listTop);
		Image hit = viewport.gameObject.AddComponent<Image>();
		hit.color = new Color(0f, 0f, 0f, 0f); // drag target
		viewport.gameObject.AddComponent<RectMask2D>();

		RectTransform content = NewRect("Content", viewport);
		content.anchorMin = new Vector2(0f, 1f);
		content.anchorMax = new Vector2(1f, 1f);
		content.pivot = new Vector2(0.5f, 1f);
		content.anchoredPosition = Vector2.zero;
		content.sizeDelta = Vector2.zero;
		VerticalLayoutGroup list = content.gameObject.AddComponent<VerticalLayoutGroup>();
		list.padding = new RectOffset((int)Margin, (int)Margin, 8, 96);
		list.spacing = 20f;
		list.childControlWidth = true;
		list.childControlHeight = true;
		list.childForceExpandWidth = true;
		list.childForceExpandHeight = false;
		ContentSizeFitter fit = content.gameObject.AddComponent<ContentSizeFitter>();
		fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

		ScrollRect scroll = gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.vertical = true;
		scroll.movementType = ScrollRect.MovementType.Elastic;
		scroll.scrollSensitivity = 40f;

		// Unlocked first (newest first), then locked, in the list's own order.
		System.Collections.Generic.List<LocalAchievements.Def> ordered = new System.Collections.Generic.List<LocalAchievements.Def>(LocalAchievements.Achievements);
		ordered.Sort((a, b) =>
		{
			System.DateTime ta, tb;
			bool ua = LocalAchievements.TryGetUnlockTime(a.Id, out ta);
			bool ub = LocalAchievements.TryGetUnlockTime(b.Id, out tb);
			if (ua != ub) return ua ? -1 : 1;
			if (ua) return tb.CompareTo(ta);
			return System.Array.IndexOf(LocalAchievements.Achievements, a).CompareTo(System.Array.IndexOf(LocalAchievements.Achievements, b));
		});
		foreach (LocalAchievements.Def def in ordered)
		{
			AchievementRow(content, def, t);
		}

		SectionHeader(content, "Personal records", t);
		foreach (LocalAchievements.RecordDef rec in LocalAchievements.Records)
		{
			RecordRow(content, rec, t);
		}
	}

	private static void AchievementRow(Transform parent, LocalAchievements.Def def, Theme t)
	{
		System.DateTime when;
		bool done = LocalAchievements.TryGetUnlockTime(def.Id, out when);
		RectTransform row = Card(parent, def.Title, 176f, t);

		RectTransform icon = NewRect("Icon", row);
		icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
		icon.pivot = new Vector2(0f, 0.5f);
		icon.sizeDelta = new Vector2(104f, 104f);
		icon.anchoredPosition = new Vector2(36f, 0f);
		Image circle = icon.gameObject.AddComponent<Image>();
		circle.color = done ? t.IconOn : t.IconOff;
		circle.raycastTarget = false;
		M3Shape.Apply(circle, M3Shape.ShapeMode.Pill);
		Text glyph = NewGlyph(icon, done ? TrophyGlyph : LockGlyph, 56, done ? t.IconOnGlyph : t.IconOffGlyph);
		Stretch(glyph.rectTransform);

		Color titleColor = done ? t.OnBackground : Color.Lerp(t.OnBackground, t.Card, 0.35f);
		Text title = NewText("Title", row, def.Title, 42, titleColor, true, TextAnchor.LowerLeft);
		title.rectTransform.anchorMin = new Vector2(0f, 0.5f);
		title.rectTransform.anchorMax = new Vector2(1f, 1f);
		title.rectTransform.offsetMin = new Vector2(172f, 4f);
		title.rectTransform.offsetMax = new Vector2(-32f, -18f);

		string detail = done ? def.Description + "  ·  " + when.ToString("d MMM yyyy") : def.Description;
		Text desc = NewText("Description", row, detail, 32, t.OnBackgroundDim, false, TextAnchor.UpperLeft);
		desc.rectTransform.anchorMin = new Vector2(0f, 0f);
		desc.rectTransform.anchorMax = new Vector2(1f, 0.5f);
		desc.rectTransform.offsetMin = new Vector2(172f, 14f);
		desc.rectTransform.offsetMax = new Vector2(-32f, -4f);
	}

	private static void RecordRow(Transform parent, LocalAchievements.RecordDef rec, Theme t)
	{
		long value;
		bool has = LocalAchievements.TryGetRecord(rec.Id, out value);
		RectTransform row = Card(parent, rec.Title, 136f, t);
		Text label = NewText("Label", row, rec.Title, 38, t.OnBackground, false, TextAnchor.MiddleLeft);
		Stretch(label.rectTransform, 40f, 360f, 0f, 0f);
		Text val = NewText("Value", row, has ? LocalAchievements.FormatRecord(rec, value) : "—", 40, has ? t.Accent : t.OnBackgroundDim, true, TextAnchor.MiddleRight);
		Stretch(val.rectTransform, 560f, 40f, 0f, 0f);
	}

	internal static void SectionHeader(Transform parent, string text, Theme t)
	{
		Text h = NewText("Section", parent, text, 36, t.Accent, true, TextAnchor.LowerLeft);
		LayoutElement le = h.gameObject.AddComponent<LayoutElement>();
		le.preferredHeight = 110f;
	}

	internal static RectTransform Card(Transform parent, string name, float height, Theme t)
	{
		RectTransform row = NewRect(name, parent);
		Image img = row.gameObject.AddComponent<Image>();
		img.color = t.Card;
		img.raycastTarget = false;
		M3Surface.Apply(img, M3Shape.ShapeMode.Radius, 48f); // laid-out image: shape on a layout-ignored layer
		LayoutElement le = row.gameObject.AddComponent<LayoutElement>();
		le.preferredHeight = height;
		le.minHeight = height;
		return row;
	}

	// ---- Snackbar ----

	public static void Toast(string achievementTitle)
	{
		Transform canvas = FindCanvas();
		if (canvas == null)
		{
			return;
		}
		Transform old = canvas.Find("AchievementToast");
		if (old != null)
		{
			Destroy(old.gameObject);
		}
		Theme t = CurrentTheme();
		RectTransform root = NewRect("AchievementToast", canvas);
		root.anchorMin = new Vector2(0f, 0f);
		root.anchorMax = new Vector2(1f, 0f);
		root.pivot = new Vector2(0.5f, 0f);
		float bottom = (M3ScreenFit.BottomReserve > 0f ? M3ScreenFit.BottomReserve + 236f : 236f) + M3ScreenFit.BottomInset;
		root.offsetMin = new Vector2(Margin, bottom);
		root.offsetMax = new Vector2(-Margin, bottom + 136f);
		root.SetAsLastSibling();
		CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
		group.blocksRaycasts = false;
		group.interactable = false;
		group.alpha = 0f;
		Image bg = root.gameObject.AddComponent<Image>();
		bg.color = t.OnBackground; // inverse surface
		M3Shape.Apply(bg, M3Shape.ShapeMode.Radius, 32f);

		RectTransform icon = NewRect("Icon", root);
		icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
		icon.pivot = new Vector2(0f, 0.5f);
		icon.sizeDelta = new Vector2(88f, 88f);
		icon.anchoredPosition = new Vector2(28f, 0f);
		Image circle = icon.gameObject.AddComponent<Image>();
		circle.color = t.IconOn;
		M3Shape.Apply(circle, M3Shape.ShapeMode.Pill);
		Text glyph = NewGlyph(icon, TrophyGlyph, 48, t.IconOnGlyph);
		Stretch(glyph.rectTransform);

		Text small = NewText("Kicker", root, "Achievement unlocked", 28, Color.Lerp(t.Background, t.OnBackground, 0.3f), false, TextAnchor.LowerLeft);
		small.rectTransform.anchorMin = new Vector2(0f, 0.5f);
		small.rectTransform.anchorMax = new Vector2(1f, 1f);
		small.rectTransform.offsetMin = new Vector2(140f, 0f);
		small.rectTransform.offsetMax = new Vector2(-28f, -16f);
		Text nameText = NewText("Name", root, achievementTitle, 40, t.Background, true, TextAnchor.UpperLeft);
		nameText.rectTransform.anchorMin = new Vector2(0f, 0f);
		nameText.rectTransform.anchorMax = new Vector2(1f, 0.5f);
		nameText.rectTransform.offsetMin = new Vector2(140f, 12f);
		nameText.rectTransform.offsetMax = new Vector2(-28f, 0f);

		root.gameObject.AddComponent<AchievementToast>();
	}

	// ---- Helpers ----

	internal static Theme CurrentTheme()
	{
		ColourSchemeManager mgr = ColourSchemeManager.instance;
		ColourSchemeManager.ColourScheme cs = mgr != null ? mgr.selectedScheme : null;
		if (cs == null || string.IsNullOrEmpty(cs.schemeName) || M3Palette.IsM3(cs.schemeName))
		{
			M3Palette p = M3Palette.For(cs != null ? cs.schemeName : M3Palette.DarkName);
			return new Theme
			{
				Background = p.Surface,
				Card = p.SurfaceContainer,
				OnBackground = p.OnSurface,
				OnBackgroundDim = p.OnSurfaceVariant,
				Accent = p.Primary,
				IconOn = p.PrimaryContainer,
				IconOnGlyph = p.OnPrimaryContainer,
				IconOff = p.SurfaceContainerHighest,
				IconOffGlyph = p.OnSurfaceVariant,
				Track = p.SurfaceContainerHighest,
				Selected = p.SecondaryContainer,
				OnSelected = p.OnSecondaryContainer,
			};
		}
		return new Theme
		{
			Background = cs.PageBackground,
			Card = cs.PanelBackground,
			OnBackground = cs._text,
			OnBackgroundDim = Color.Lerp(cs._text, cs.PageBackground, 0.3f),
			Accent = cs.eventLogHeader,
			IconOn = cs.BarMain,
			IconOnGlyph = cs.PageBackground,
			IconOff = cs.BarBackground,
			IconOffGlyph = cs._text,
			Track = cs.BarBackground,
			Selected = cs.TabSelected,
			OnSelected = cs._text,
		};
	}

	internal static Transform FindCanvas()
	{
		foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
		{
			if (c.isRootCanvas && c.name == "Canvas")
			{
				return c.transform;
			}
		}
		return null;
	}

	private static Font regular;
	private static Font semibold;

	internal static Font GetFont(bool bold)
	{
		if (regular == null)
		{
			foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
			{
				if (!f.name.Contains("OpenSans")) continue;
				if (f.name.Contains("Semibold")) semibold = f;
				else if (f.name.Contains("Regular") || regular == null && !f.name.Contains("Bold") && !f.name.Contains("Italic") && !f.name.Contains("Light")) regular = f;
			}
			if (regular == null)
			{
				regular = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			}
		}
		return bold && semibold != null ? semibold : regular;
	}

	internal static RectTransform NewRect(string name, Transform parent)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.layer = parent.gameObject.layer;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(parent, false);
		rt.localScale = Vector3.one;
		return rt;
	}

	internal static Text NewText(string name, Transform parent, string text, int size, Color color, bool bold, TextAnchor align)
	{
		RectTransform rt = NewRect(name, parent);
		Text t = rt.gameObject.AddComponent<Text>();
		t.font = GetFont(bold);
		t.fontSize = size;
		t.color = color;
		t.alignment = align;
		t.text = text;
		t.horizontalOverflow = HorizontalWrapMode.Wrap;
		t.verticalOverflow = VerticalWrapMode.Overflow;
		t.raycastTarget = false;
		t.supportRichText = false;
		return t;
	}

	internal static Text NewGlyph(Transform parent, string glyph, int size, Color color)
	{
		RectTransform rt = NewRect("Glyph", parent);
		Text t = rt.gameObject.AddComponent<Text>();
		t.font = M3Icon.IconFont != null ? M3Icon.IconFont : GetFont(false);
		t.fontSize = size;
		t.color = color;
		t.alignment = TextAnchor.MiddleCenter;
		t.horizontalOverflow = HorizontalWrapMode.Overflow;
		t.verticalOverflow = VerticalWrapMode.Overflow;
		t.raycastTarget = false;
		t.supportRichText = false;
		t.text = glyph;
		return t;
	}

	internal static void Stretch(RectTransform rt, float left = 0f, float right = 0f, float bottom = 0f, float top = 0f)
	{
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = new Vector2(left, bottom);
		rt.offsetMax = new Vector2(-right, -top);
	}

	// A full-width band (inside the side margins) at a fixed distance from the top.
	internal static void TopBand(RectTransform rt, float fromTop, float height)
	{
		rt.anchorMin = new Vector2(0f, 1f);
		rt.anchorMax = new Vector2(1f, 1f);
		rt.pivot = new Vector2(0.5f, 1f);
		rt.offsetMin = new Vector2(Margin + 8f, -fromTop - height);
		rt.offsetMax = new Vector2(-Margin - 8f, -fromTop);
	}
}

// Slides the snackbar in, holds it, fades it out.
public class AchievementToast : MonoBehaviour
{
	private IEnumerator Start()
	{
		CanvasGroup group = GetComponent<CanvasGroup>();
		RectTransform rt = (RectTransform)transform;
		Vector2 rest = rt.anchoredPosition;
		for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.25f)
		{
			float e = 1f - Mathf.Pow(1f - t, 3f);
			group.alpha = e;
			rt.anchoredPosition = rest + new Vector2(0f, -40f * (1f - e));
			yield return null;
		}
		group.alpha = 1f;
		rt.anchoredPosition = rest;
		yield return new WaitForSecondsRealtime(3f);
		for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.3f)
		{
			group.alpha = 1f - t;
			yield return null;
		}
		Destroy(gameObject);
	}
}
