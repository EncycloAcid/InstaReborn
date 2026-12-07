using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

// True M3 Expressive animated Toggle Switch: pill track, sliding thumb that expands when checked,
// and a crisp Material check glyph inside the active thumb.
[RequireComponent(typeof(Toggle))]
public class M3Switch : MonoBehaviour, IM3Animated
{
	private Toggle toggle;
	private Image track;
	private RectTransform thumbRt;
	private Image thumbImg;
	private Text checkGlyph;
	private M3Spring spring;
	private M3Palette palette;
	private bool built;
	private bool checkbox;   // stays a compact M3 checkbox (lists, dialogs, narrow rows)
	private Color innerColor;

	public static M3Switch Install(Toggle toggle, M3Palette p)
	{
		if (toggle == null) return null;
		M3Switch sw = toggle.GetComponent<M3Switch>() ?? toggle.gameObject.AddComponent<M3Switch>();
		sw.Setup(toggle, p);
		return sw;
	}

	private void Setup(Toggle t, M3Palette p)
	{
		toggle = t;
		palette = p;
		if (!built)
		{
			built = true;
			Image bg = toggle.targetGraphic as Image;
			if (bg != null)
			{
				checkbox = !Reshape(bg.rectTransform) && IsSquare(bg.rectTransform);
				if (checkbox) M3Surface.Apply(bg, M3Shape.ShapeMode.Radius, Mathf.Abs(bg.rectTransform.rect.height) * 0.2f);
				else M3Surface.Apply(bg, M3Shape.ShapeMode.Pill);
				track = bg;
			}
			if (toggle.graphic != null)
			{
				Color c = toggle.graphic.color;
				c.a = 0f;
				toggle.graphic.color = c;
			}

			RectTransform host = bg != null ? bg.rectTransform : (RectTransform)transform;
			Transform existingThumb = host.Find("M3SwitchThumb");
			GameObject thumbGo = existingThumb != null
				? existingThumb.gameObject
				: new GameObject("M3SwitchThumb", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			thumbGo.layer = gameObject.layer;
			thumbGo.GetComponent<LayoutElement>().ignoreLayout = true;
			thumbRt = (RectTransform)thumbGo.transform;
			thumbRt.SetParent(host, false);
			thumbRt.anchorMin = new Vector2(0.5f, 0.5f);
			thumbRt.anchorMax = new Vector2(0.5f, 0.5f);
			thumbRt.pivot = new Vector2(0.5f, 0.5f);
			thumbImg = thumbGo.GetComponent<Image>();
			thumbImg.raycastTarget = false;
			if (checkbox) M3Shape.Apply(thumbImg, M3Shape.ShapeMode.Radius, Mathf.Abs(bg.rectTransform.rect.height) * 0.12f);
			else M3Shape.Apply(thumbImg, M3Shape.ShapeMode.Pill);

			Transform existingCheck = thumbRt.Find("Check");
			GameObject checkGo = existingCheck != null
				? existingCheck.gameObject
				: new GameObject("Check", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
			checkGo.layer = gameObject.layer;
			RectTransform cRt = (RectTransform)checkGo.transform;
			cRt.SetParent(thumbRt, false);
			cRt.anchorMin = Vector2.zero;
			cRt.anchorMax = Vector2.one;
			cRt.offsetMin = cRt.offsetMax = Vector2.zero;
			checkGlyph = checkGo.GetComponent<Text>();
			checkGlyph.font = M3Icon.IconFont;
			checkGlyph.text = "\ue5ca"; // check
			checkGlyph.alignment = TextAnchor.MiddleCenter;
			checkGlyph.raycastTarget = false;
			checkGlyph.horizontalOverflow = HorizontalWrapMode.Overflow;
			checkGlyph.verticalOverflow = VerticalWrapMode.Overflow;

			toggle.onValueChanged.AddListener(OnToggleChanged);
		}

		ColorBlock cb = toggle.colors;
		cb.normalColor = Color.white;
		cb.highlightedColor = Color.white;
		cb.selectedColor = Color.white;
		cb.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
		cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
		toggle.colors = cb;

		innerColor = toggle.GetComponentInParent<Dialog>(true) != null ? p.SurfaceContainerHigh : p.Surface;
		spring = M3Spring.FastSpatial(toggle.isOn ? 1f : 0f);
		Paint();
	}

	// The old toggles are a small square checkbox left of the label: as a track that's a circle
	// the thumb can't travel in. In a wide row, make it a 52x32dp-proportioned track at the row's
	// right end and let the label fill the left, left-aligned (M3 list item with trailing switch).
	private static bool IsSquare(RectTransform box)
	{
		Rect r = box.rect;
		return r.height > 1f && Mathf.Abs(r.width / r.height - 1f) < 0.35f;
	}

	private bool Reshape(RectTransform box)
	{
		RectTransform row = (RectTransform)toggle.transform;
		if (box == null || box.parent != row || box.anchorMin != box.anchorMax) return false;
		// Pick-lists (Wedding Planner guests, dialogs) keep checkboxes: a switch per row crowds them.
		if (row.GetComponentInParent<Dialog>(true) != null || row.GetComponentInParent<ListViewItem>(true) != null) return false;
		Canvas c = row.GetComponentInParent<Canvas>(true);
		float rootScale = c != null ? c.rootCanvas.transform.lossyScale.x : 0f;
		float k = rootScale > 1e-6f ? Mathf.Abs(row.lossyScale.x) / rootScale : 1f;
		if (k < 1e-4f || row.rect.width * k < 400f) return false;
		float h = 60f / k;          // track height, ~23dp
		float w = h * 1.65f;
		float pad = 36f / k;
		box.anchorMin = box.anchorMax = new Vector2(1f, 0.5f);
		box.pivot = new Vector2(1f, 0.5f);
		box.sizeDelta = new Vector2(w, h);
		box.anchoredPosition = new Vector2(-pad, 0f);
		foreach (Transform t in row)
		{
			Text label = t.GetComponent<Text>();
			if (label == null) continue;
			RectTransform lr = label.rectTransform;
			lr.anchorMin = Vector2.zero;
			lr.anchorMax = Vector2.one;
			lr.pivot = new Vector2(0.5f, 0.5f);
			lr.offsetMin = new Vector2(pad, 0f);
			lr.offsetMax = new Vector2(-(pad + w + 24f / k), 0f);
			label.alignment = TextAnchor.MiddleLeft;
		}
		return true;
	}

	private void OnToggleChanged(bool isOn)
	{
		spring.Target = isOn ? 1f : 0f;
		M3MotionDriver.HapticTick();
		M3MotionDriver.Run(this);
	}

	public bool Tick(float dt)
	{
		if (this == null || !isActiveAndEnabled) return false;
		bool moving = spring.Step(dt);
		Paint();
		return moving;
	}

	private void OnRectTransformDimensionsChange()
	{
		if (built && isActiveAndEnabled) Paint();
	}

	private void Paint()
	{
		if (palette == null || thumbRt == null) return;
		float v = Mathf.Clamp01(spring.Value);
		if (checkbox)
		{
			// M3 checkbox: 2dp outline box that fills with Primary and shows an OnPrimary check.
			Rect br = ((RectTransform)thumbRt.parent).rect;
			float s = Mathf.Max(8f, Mathf.Min(Mathf.Abs(br.width), Mathf.Abs(br.height)));
			float border = Mathf.Max(2f, s * 0.11f);
			if (track != null) track.color = Color32.Lerp(palette.OnSurfaceVariant, palette.Primary, v);
			float inner = s - 2f * border;
			thumbRt.anchoredPosition = Vector2.zero;
			thumbRt.sizeDelta = new Vector2(inner, inner);
			Color ic = innerColor;
			ic.a = 1f - v;
			thumbImg.color = ic;
			if (checkGlyph != null)
			{
				checkGlyph.fontSize = Mathf.Max(8, Mathf.RoundToInt(s * 0.8f));
				Color c = palette.OnPrimary;
				c.a = v;
				checkGlyph.color = c;
			}
			return;
		}
		if (track != null)
		{
			track.color = Color32.Lerp(palette.SurfaceContainerHighest, palette.Primary, v);
		}
		Rect r = ((RectTransform)thumbRt.parent).rect;
		float h = Mathf.Max(8f, Mathf.Abs(r.height));
		float w = Mathf.Max(h, Mathf.Abs(r.width));
		float d = Mathf.Lerp(h * 0.58f, h * 0.78f, v);
		thumbRt.sizeDelta = new Vector2(d, d);
		float travel = Mathf.Max(0f, (w - h) * 0.5f);
		thumbRt.anchoredPosition = new Vector2(Mathf.Lerp(-travel, travel, spring.Value), 0f);
		thumbImg.color = Color32.Lerp(palette.Outline, palette.OnPrimary, v);
		if (checkGlyph != null)
		{
			checkGlyph.fontSize = Mathf.Max(8, Mathf.RoundToInt(d * 0.7f));
			Color c = palette.Primary;
			c.a = v;
			checkGlyph.color = c;
		}
	}
}

// Semantic M3 Expressive progress bar with high-contrast text on both filled and unfilled sides.
[RequireComponent(typeof(Progressbar))]
public class M3ProgressBar : MonoBehaviour
{
	private Progressbar bar;
	private int lastValue = int.MinValue;
	private int lastMax = int.MinValue;
	private M3Palette lastPalette;

	private void Awake() => bar = GetComponent<Progressbar>();

	private void OnEnable()
	{
		lastValue = int.MinValue;
		Refresh();
	}

	private void LateUpdate()
	{
		if (bar == null || !M3Skin.Active) return;
		if (bar.Value != lastValue || bar.Max != lastMax || lastPalette != M3Skin.Current)
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		if (bar == null) bar = GetComponent<Progressbar>();
		if (bar == null || !M3Skin.Active || M3Skin.Current == null) return;
		M3Palette p = M3Skin.Current;
		lastValue = bar.Value;
		lastMax = bar.Max;
		lastPalette = p;

		float ratio = bar.Max > 0 ? Mathf.Clamp01((float)bar.Value / bar.Max) : 1f;
		Color32 fill = ratio < 0.25f ? p.Error : ratio < 0.45f ? p.Warning : p.Primary;
		Color32 onFill = ratio < 0.25f ? p.OnError : ratio < 0.45f ? p.OnWarning : p.OnPrimary;

		if (bar.FullBar != null) bar.FullBar.color = fill;
		if (bar.EmptyBar != null) bar.EmptyBar.color = p.SurfaceContainerHighest;
		if (bar.FullBarText != null)
		{
			bar.FullBarText.color = onFill;
			bar.FullBarText.font = M3Palette.SemiboldFont;
		}
		if (bar.EmptyBarText != null)
		{
			bar.EmptyBarText.color = p.OnSurfaceVariant;
			bar.EmptyBarText.font = M3Palette.SemiboldFont;
		}
	}
}

// Applies M3 Expressive button hierarchy to UIWidgets Dialogs once CreateButtons() populates them:
// - Primary / confirm / single-action buttons -> Filled Primary pill
// - Destructive actions -> ErrorContainer pill
// - Secondary / cancel actions -> SecondaryContainer tonal pill
public class M3DialogStyler : MonoBehaviour
{
	private static readonly string[] DestructiveLabels =
	{
		"delete", "kill", "murder", "divorce", "drop out", "fire", "surrender",
		"quit", "reset", "abort", "break up", "euthanize", "put down", "abandon"
	};

	private static readonly string[] SecondaryLabels =
	{
		"no", "cancel", "close", "nevermind", "back", "ignore", "decline", "refuse", "later", "skip"
	};

	private static readonly string[] PrimaryLabels =
	{
		"okay", "ok", "yes", "confirm", "apply", "buy", "continue", "accept",
		"random", "start", "agree", "save", "hire", "marry", "enroll", "proceed"
	};

	private bool dirty;

	private void OnEnable() => dirty = true;

	private void LateUpdate()
	{
		if (!dirty) return;
		dirty = false;
		RefreshNow();
	}

	public void RefreshNow()
	{
		if (!M3Skin.Active || M3Skin.Current == null) return;
		StyleButtons(M3Skin.Current);
	}

	private void StyleButtons(M3Palette p)
	{
		List<Button> activeButtons = new List<Button>();
		foreach (Button b in GetComponentsInChildren<Button>(false))
		{
			if (b != null && b.gameObject.activeInHierarchy) activeButtons.Add(b);
		}
		if (activeButtons.Count == 0) return;

		bool hasExplicitPrimary = false;
		if (activeButtons.Count > 1)
		{
			for (int i = 0; i < activeButtons.Count; i++)
			{
				if (MatchesAny(GetLabel(activeButtons[i]), PrimaryLabels))
				{
					hasExplicitPrimary = true;
					break;
				}
			}
		}

		for (int i = 0; i < activeButtons.Count; i++)
		{
			Button b = activeButtons[i];
			string lbl = GetLabel(b);
			Color32 fill;
			Color32 onFill;

			if (MatchesAny(lbl, DestructiveLabels))
			{
				fill = p.ErrorContainer;
				onFill = p.OnErrorContainer;
			}
			else if (activeButtons.Count == 1 || MatchesAny(lbl, PrimaryLabels) || (!hasExplicitPrimary && i == 0 && !MatchesAny(lbl, SecondaryLabels)))
			{
				fill = p.Primary;
				onFill = p.OnPrimary;
			}
			else
			{
				fill = p.SecondaryContainer;
				onFill = p.OnSecondaryContainer;
			}

			Image img = FindButtonImage(b);
			if (img != null)
			{
				M3Surface.Apply(img, M3Shape.ShapeMode.Pill);
				img.color = fill;
			}

			ColorBlock cb = b.colors;
			cb.normalColor = Color.white;
			cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
			cb.selectedColor = Color.white;
			cb.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
			cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
			b.colors = cb;

			foreach (Text t in b.GetComponentsInChildren<Text>(true))
			{
				if (t.font == M3Icon.IconFont) continue;
				t.color = onFill;
				t.font = M3Palette.SemiboldFont;
			}

			if (b.GetComponent<M3PressMotion>() == null) b.gameObject.AddComponent<M3PressMotion>();
		}
	}

	private static Image FindButtonImage(Button b)
	{
		M3Surface surf = b.GetComponent<M3Surface>();
		if (surf != null && surf.Host != null) return surf.Host;
		Image img = b.targetGraphic as Image;
		if (img != null && img.name != "M3Surface") return img;
		return b.GetComponent<Image>();
	}

	private static string GetLabel(Button b)
	{
		Text t = b.GetComponentInChildren<Text>(true);
		return t != null && t.text != null ? t.text.Trim().ToLowerInvariant() : string.Empty;
	}

	private static bool MatchesAny(string label, string[] candidates)
	{
		if (string.IsNullOrEmpty(label)) return false;
		for (int i = 0; i < candidates.Length; i++)
		{
			if (label == candidates[i] || label.StartsWith(candidates[i] + " ")) return true;
		}
		return false;
	}
}
