using UnityEngine;
using UnityEngine.UI;

// Material 3 switch drawn over a Unity Toggle row (Settings): the old checkbox is hidden (kept for
// the game's code), the label moves left and a switch sits at the right. Off: outlined track with a
// small thumb. On: filled primary track, the thumb grows and slides across with a check mark.
// The thumb springs between states (M3 Expressive motion) and squeezes while pressed.
public class M3Switch : MonoBehaviour
{
	private const float TrackH = 64f;
	private const float TrackW = 104f;
	private const float Pad = 40f;
	private const string CheckGlyph = ""; // check

	private Toggle toggle;
	private Image outline;
	private Image fill;
	private RectTransform thumb;
	private Image thumbImg;
	private Text check;
	private M3Palette p;
	private float unit = 1f; // row units per screen unit (rows in scaled panels)
	private float pos;     // 0 off .. 1 on (spring)
	private float vel;

	public static void Install(Toggle t, M3Palette palette)
	{
		if (t == null || t.GetComponent<M3Switch>() != null)
		{
			return;
		}
		RectTransform row = (RectTransform)t.transform;
		Text label = null;
		foreach (Transform c in t.transform)
		{
			if (c.GetComponent<Text>() != null) label = c.GetComponent<Text>();
		}
		// Rows inside the old 2.5x-scaled panels: draw the switch in screen units, not the row's.
		Canvas canvas = t.GetComponentInParent<Canvas>();
		float rootScale = canvas != null ? canvas.rootCanvas.transform.lossyScale.x : 0f;
		float k = rootScale > 1e-6f ? Mathf.Abs(row.lossyScale.x) / rootScale : 1f;
		if (k < 0.05f) k = 1f;
		float u = 1f / k;
		if (label == null || row.rect.width * k < 300f)
		{
			return;
		}
		// Hide the old checkbox (the toggle still uses it).
		if (t.targetGraphic != null)
		{
			CanvasGroup g = t.targetGraphic.gameObject.GetComponent<CanvasGroup>();
			if (g == null) g = t.targetGraphic.gameObject.AddComponent<CanvasGroup>();
			g.alpha = 0f;
			g.blocksRaycasts = false;
		}
		RectTransform lr = label.rectTransform;
		if (lr.anchorMin == Vector2.zero && lr.anchorMax == Vector2.one)
		{
			lr.offsetMin = new Vector2(Pad * u, lr.offsetMin.y);
			lr.offsetMax = new Vector2(-(Pad + TrackW + 28f) * u, lr.offsetMax.y);
			label.alignment = TextAnchor.MiddleLeft;
		}
		M3Switch s = t.gameObject.AddComponent<M3Switch>();
		s.toggle = t;
		s.p = palette;
		s.unit = u;
		s.Build(row);
	}

	private void Build(RectTransform row)
	{
		RectTransform track = NewRect("M3SwitchTrack", transform);
		track.anchorMin = track.anchorMax = new Vector2(1f, 0.5f);
		track.pivot = new Vector2(1f, 0.5f);
		track.sizeDelta = new Vector2(TrackW, TrackH);
		track.anchoredPosition = new Vector2(-Pad * unit, 0f);
		track.localScale = new Vector3(unit, unit, 1f);
		outline = track.gameObject.AddComponent<Image>();
		outline.raycastTarget = false;
		M3Shape.Apply(outline, M3Shape.ShapeMode.Pill);

		RectTransform inner = NewRect("M3SwitchFill", track);
		inner.anchorMin = Vector2.zero;
		inner.anchorMax = Vector2.one;
		inner.offsetMin = new Vector2(5f, 5f);
		inner.offsetMax = new Vector2(-5f, -5f);
		fill = inner.gameObject.AddComponent<Image>();
		fill.raycastTarget = false;
		M3Shape.Apply(fill, M3Shape.ShapeMode.Pill);

		thumb = NewRect("M3SwitchThumb", track);
		thumb.anchorMin = thumb.anchorMax = new Vector2(0f, 0.5f);
		thumbImg = thumb.gameObject.AddComponent<Image>();
		thumbImg.raycastTarget = false;
		M3Shape.Apply(thumbImg, M3Shape.ShapeMode.Pill);

		RectTransform cr = NewRect("M3SwitchCheck", thumb);
		cr.anchorMin = Vector2.zero;
		cr.anchorMax = Vector2.one;
		cr.offsetMin = cr.offsetMax = Vector2.zero;
		check = cr.gameObject.AddComponent<Text>();
		check.font = M3Icon.IconFont;
		check.alignment = TextAnchor.MiddleCenter;
		check.horizontalOverflow = HorizontalWrapMode.Overflow;
		check.verticalOverflow = VerticalWrapMode.Overflow;
		check.raycastTarget = false;
		check.text = CheckGlyph;
		check.fontSize = 30;

		pos = toggle.isOn ? 1f : 0f;
		Paint();
	}

	private static RectTransform NewRect(string name, Transform parent)
	{
		GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(LayoutElement));
		go.layer = parent.gameObject.layer;
		go.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(parent, false);
		return rt;
	}

	private void Update()
	{
		if (toggle == null)
		{
			return;
		}
		// Critically-damped-ish spring towards the toggle's state.
		float target = toggle.isOn ? 1f : 0f;
		float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		float k = 260f;
		float d = 2f * Mathf.Sqrt(k) * 0.72f;
		vel += (k * (target - pos) - d * vel) * dt;
		pos += vel * dt;
		if (Mathf.Abs(target - pos) < 0.0005f && Mathf.Abs(vel) < 0.001f)
		{
			pos = target;
			vel = 0f;
		}
		Paint();
	}

	private void Paint()
	{
		if (p == null || thumb == null)
		{
			return;
		}
		float on = Mathf.Clamp01(pos);
		// Track: outlined when off, primary when on.
		outline.color = Color.Lerp(p.Outline, p.Primary, on);
		fill.color = Color.Lerp(p.SurfaceContainerHighest, p.Primary, on);
		// Thumb: small outline-coloured dot when off, large on-primary disc when on.
		float size = Mathf.Lerp(TrackH * 0.42f, TrackH * 0.72f, on);
		thumb.sizeDelta = new Vector2(size, size);
		float x = Mathf.Lerp(TrackH * 0.5f, TrackW - TrackH * 0.5f, pos);
		thumb.anchoredPosition = new Vector2(x, 0f);
		thumbImg.color = Color.Lerp(p.Outline, p.OnPrimary, on);
		Color ink = p.OnPrimaryContainer;
		ink.a = Mathf.Clamp01((on - 0.5f) * 2f);
		check.color = ink;
	}
}
