using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

// Material 3 Expressive wavy linear progress indicator, replacing the look of a UIWidgets
// Progressbar (stats, relationship, ...). The active part is an animated sine wave with round caps,
// then a gap, a flat track and the stop dot at the end; the value is shown as a label after it.
// The original bar keeps running underneath (hidden with a CanvasGroup), so game code that sets its
// value or fill colour still works: the wave follows Progressbar.Value and FullBar.color.
[RequireComponent(typeof(CanvasRenderer))]
public class M3WavyProgress : MaskableGraphic
{
	public Progressbar Bar;
	public Color TrackColor;
	public Color AccentColor;
	public Text Label;

	private float shown = -1f;   // displayed fraction, eased towards the real one
	private float phase;

	private const int CapSegments = 10;

	public static void Install(Progressbar bar, Color accent, Color track, Color labelColor)
	{
		if (bar == null || bar.Type == ProgressbarTypes.Indeterminate)
		{
			return;
		}
		if (bar.GetComponentInChildren<M3WavyProgress>(true) != null)
		{
			M3WavyProgress existing = bar.GetComponentInChildren<M3WavyProgress>(true);
			existing.TrackColor = track;
			existing.AccentColor = accent;
			return;
		}
		// Hide the original visuals but keep them alive for the game's code.
		Font font = null;
		foreach (Transform child in bar.transform)
		{
			CanvasGroup g = child.GetComponent<CanvasGroup>();
			if (g == null)
			{
				g = child.gameObject.AddComponent<CanvasGroup>();
			}
			g.alpha = 0f;
			g.blocksRaycasts = false;
			g.interactable = false;
			if (font == null)
			{
				Text t = child.GetComponentInChildren<Text>(true);
				if (t != null) font = t.font;
			}
		}
		Image own = bar.GetComponent<Image>();
		if (own != null)
		{
			own.color = new Color(0f, 0f, 0f, 0f);
		}

		RectTransform root = (RectTransform)bar.transform;
		GameObject go = new GameObject("M3Wave", typeof(RectTransform), typeof(CanvasRenderer), typeof(M3WavyProgress), typeof(LayoutElement));
		go.layer = bar.gameObject.layer;
		go.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(root, false);
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = rt.offsetMax = Vector2.zero;
		M3WavyProgress wave = go.GetComponent<M3WavyProgress>();
		wave.Bar = bar;
		wave.TrackColor = track;
		wave.AccentColor = accent;
		wave.raycastTarget = false;

		// Value label after the track.
		GameObject lg = new GameObject("M3WaveLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
		lg.layer = bar.gameObject.layer;
		lg.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform lr = (RectTransform)lg.transform;
		lr.SetParent(root, false);
		lr.anchorMin = new Vector2(1f, 0f);
		lr.anchorMax = new Vector2(1f, 1f);
		lr.pivot = new Vector2(1f, 0.5f);
		float h = root.rect.height > 1f ? root.rect.height : 22f;
		lr.sizeDelta = new Vector2(h * 2.4f, h * 0.4f);
		lr.anchoredPosition = Vector2.zero;
		Text label = lg.GetComponent<Text>();
		label.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		label.fontSize = Mathf.Max(6, Mathf.RoundToInt(h * 0.62f));
		label.alignment = TextAnchor.MiddleRight;
		label.horizontalOverflow = HorizontalWrapMode.Overflow;
		label.verticalOverflow = VerticalWrapMode.Overflow;
		label.color = labelColor;
		label.raycastTarget = false;
		wave.Label = label;
	}

	private float Target
	{
		get { return Bar != null && Bar.Max > 0 ? Mathf.Clamp01((float)Bar.Value / Bar.Max) : 0f; }
	}

	private void Update()
	{
		if (Bar == null)
		{
			return;
		}
		float target = Target;
		shown = shown < 0f ? target : Mathf.Lerp(shown, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 10f));
		if (Mathf.Abs(shown - target) < 0.001f) shown = target;
		phase += Time.unscaledDeltaTime * 0.45f; // wave travels ~half a wavelength a second
		// The bar's fill image is usually plain white (tinted elsewhere); use the accent then, and
		// only follow the fill when the game gave it a real colour (e.g. happiness good/bad).
		Color c = AccentColor;
		if (Bar.FullBar != null)
		{
			Color f = Bar.FullBar.color;
			float h, sat, v;
			Color.RGBToHSV(f, out h, out sat, out v);
			if (sat > 0.15f)
			{
				c = f;
			}
		}
		c.a = 1f;
		if (color != c)
		{
			color = c;
		}
		if (Label != null)
		{
			string text = Mathf.RoundToInt(target * 100f) + "%";
			if (Label.text != text) Label.text = text;
		}
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		Rect r = GetPixelAdjustedRect();
		float h = r.height;
		if (r.width <= h || h <= 0f)
		{
			return;
		}
		float stroke = h * 0.24f;
		float amp = h * 0.16f;
		float wavelength = h * 2.0f;
		float gap = h * 0.32f;
		float labelSpace = h * 2.6f;
		float x0 = r.xMin + stroke * 0.5f;
		float x1 = r.xMax - labelSpace;
		float cy = r.center.y;
		float f = Mathf.Clamp01(shown < 0f ? Target : shown);
		float xActive = Mathf.Lerp(x0, x1, f);
		Color32 active = color;
		Color32 track = TrackColor;

		// Active wave (flattens at very small values so it doesn't look like a squiggle).
		if (f > 0.001f)
		{
			float a = amp * Mathf.Clamp01((xActive - x0) / wavelength * 2f);
			int steps = Mathf.Max(2, Mathf.CeilToInt((xActive - x0) / (wavelength / 10f)));
			Vector2 prev = new Vector2(x0, cy + a * Mathf.Sin(-phase * Mathf.PI * 2f));
			Cap(vh, prev, stroke * 0.5f, active);
			for (int i = 1; i <= steps; i++)
			{
				float x = Mathf.Lerp(x0, xActive, (float)i / steps);
				Vector2 p = new Vector2(x, cy + a * Mathf.Sin(((x - x0) / wavelength - phase) * Mathf.PI * 2f));
				Segment(vh, prev, p, stroke, active, true);
				prev = p;
			}
			Cap(vh, prev, stroke * 0.5f, active);
		}
		// Track after the gap, then the stop dot at the end.
		float trackStart = f > 0.001f ? xActive + gap + stroke : x0;
		if (f < 0.999f && trackStart < x1)
		{
			Vector2 a = new Vector2(trackStart, cy);
			Vector2 b = new Vector2(x1, cy);
			Segment(vh, a, b, stroke, track, false);
			Cap(vh, a, stroke * 0.5f, track);
			Cap(vh, b, stroke * 0.5f, track);
			Cap(vh, b, stroke * 0.32f, active); // stop indicator
		}
	}

	// overlap: extend both ends slightly so consecutive wave segments join without gaps.
	private static void Segment(VertexHelper vh, Vector2 a, Vector2 b, float width, Color32 c, bool overlap)
	{
		Vector2 d = b - a;
		if (d.sqrMagnitude < 1e-6f)
		{
			return;
		}
		if (overlap)
		{
			Vector2 e = d.normalized * (width * 0.35f);
			a -= e;
			b += e;
		}
		Vector2 n = new Vector2(-d.y, d.x).normalized * (width * 0.5f);
		int i = vh.currentVertCount;
		vh.AddVert(a - n, c, Vector2.zero);
		vh.AddVert(a + n, c, Vector2.zero);
		vh.AddVert(b + n, c, Vector2.zero);
		vh.AddVert(b - n, c, Vector2.zero);
		vh.AddTriangle(i, i + 1, i + 2);
		vh.AddTriangle(i + 2, i + 3, i);
	}

	private static void Cap(VertexHelper vh, Vector2 center, float radius, Color32 c)
	{
		int i = vh.currentVertCount;
		vh.AddVert(center, c, Vector2.zero);
		for (int k = 0; k <= CapSegments; k++)
		{
			float ang = k * Mathf.PI * 2f / CapSegments;
			vh.AddVert(center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * radius, c, Vector2.zero);
			if (k > 0)
			{
				vh.AddTriangle(i, i + k, i + k + 1);
			}
		}
	}
}
