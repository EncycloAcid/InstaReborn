using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

// Sharp text on modern screens. The game was laid out for small phones: most of its UI sits in
// containers scaled 2x-2.5x, so their labels were rasterised at half resolution and then stretched,
// which is what made text look soft and smeary. Each such label is redrawn at full resolution:
// font size x k, box x k, scale / k, so it keeps the same size and place on screen.
//
// - Free-standing labels are changed in place (box grown around its pivot).
// - Labels whose box a layout or size fitter controls keep their original Text untouched (so the
//   layout sees exactly what it always did) but invisible; a full-resolution copy drawn over it
//   mirrors its text, colour, font and alignment every frame.
//
// Rich-text <size=N> tags the game writes at runtime are scaled to match.
public class M3SharpText : MonoBehaviour
{
	private const float MinScale = 1.2f;
	private const float Slack = 1.04f; // mirrored label box, relative

	private static readonly Regex SizeTag = new Regex(@"<size=(\d+)>", RegexOptions.Compiled);

	public float K = 1f;
	public Text Mirror; // set in mirror mode

	private Text text;
	private string lastIn;
	private string lastOut;

	public static void SharpenAll(Transform canvas, Text[] texts, HashSet<Text> skip)
	{
		if (canvas == null)
		{
			return;
		}
		float rootScale = canvas.lossyScale.x;
		if (rootScale <= 1e-6f)
		{
			return;
		}
		int direct = 0, mirrored = 0, small = 0, skipped = 0;
		string examples = "";
		foreach (Text t in texts)
		{
			if (t == null || (skip != null && skip.Contains(t)) || !t.transform.IsChildOf(canvas))
			{
				continue;
			}
			string result = Sharpen(t, rootScale);
			if (result == "direct") direct++;
			else if (result == "mirror") mirrored++;
			else if (result == "small") small++;
			else if (result != "done")
			{
				skipped++;
				if (skipped <= 8) examples += " " + t.name + "(" + result + ")";
			}
		}
		Debug.Log("M3SharpText: sharpened " + direct + " in place, " + mirrored + " mirrored, already sharp " + small + ", skipped " + skipped + ":" + examples);
	}

	private static string Sharpen(Text t, float rootScale)
	{
		if (t.GetComponent<M3SharpText>() != null || t.name.StartsWith("M3"))
		{
			return "done";
		}
		float k = Mathf.Abs(t.transform.lossyScale.x) / rootScale;
		if (k < MinScale)
		{
			return "small";
		}
		if (Mathf.Abs(Mathf.Abs(t.transform.lossyScale.y) / rootScale - k) > 0.01f)
		{
			return "uneven";
		}
		if (t.GetComponentInParent<InputField>(true) != null || t.GetComponentInParent<Dropdown>(true) != null)
		{
			return "input";
		}
		RectTransform rt = t.rectTransform;
		Transform parent = rt.parent;
		LayoutGroup group = parent != null ? parent.GetComponent<LayoutGroup>() : null;
		LayoutElement le = t.GetComponent<LayoutElement>();
		bool controlled = (group != null && group.enabled) || t.GetComponent<ContentSizeFitter>() != null
			|| (le != null && !le.ignoreLayout);
		M3SharpText sharp = t.gameObject.AddComponent<M3SharpText>();
		sharp.K = k;
		if (controlled)
		{
			sharp.BuildMirror(t);
			return "mirror";
		}
		// Grow the box around its pivot, then scale it down: same place and size on screen.
		rt.sizeDelta += rt.rect.size * (k - 1f);
		rt.localScale = new Vector3(rt.localScale.x / k, rt.localScale.y / k, rt.localScale.z);
		t.fontSize = Mathf.Max(1, Mathf.FloorToInt(t.fontSize * k));
		if (t.resizeTextForBestFit)
		{
			t.resizeTextMinSize = Mathf.Max(1, Mathf.FloorToInt(t.resizeTextMinSize * k));
			t.resizeTextMaxSize = Mathf.Max(1, Mathf.FloorToInt(t.resizeTextMaxSize * k));
		}
		foreach (Shadow s in t.GetComponents<Shadow>())
		{
			s.effectDistance *= k; // Outline derives from Shadow
		}
		return "direct";
	}

	private void BuildMirror(Text t)
	{
		text = t;
		GameObject go = new GameObject("M3SharpLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
		go.layer = t.gameObject.layer;
		go.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform mr = (RectTransform)go.transform;
		mr.SetParent(t.transform, false);
		mr.anchorMin = Vector2.zero;
		mr.anchorMax = Vector2.one;
		mr.anchoredPosition = Vector2.zero;
		Mirror = go.GetComponent<Text>();
		Mirror.raycastTarget = false;
		foreach (Shadow s in t.GetComponents<Shadow>())
		{
			if (!s.enabled)
			{
				continue; // switched off by the game: don't bring it back on the copy
			}
			Shadow copy = (Shadow)go.AddComponent(s.GetType());
			copy.effectColor = s.effectColor;
			copy.effectDistance = s.effectDistance * K;
			copy.useGraphicAlpha = s.useGraphicAlpha;
			s.enabled = false; // the original is hidden; its shadow would still draw
		}
		SyncMirror();
	}

	// For code that sets an in-place sharpened label's offsets: Unfit gives back its on-screen box
	// (in the parent's units), Refit grows it again around the pivot after the change.
	public static void Unfit(RectTransform rt)
	{
		M3SharpText s = rt != null ? rt.GetComponent<M3SharpText>() : null;
		if (s != null && s.Mirror == null && s.K > 1f)
		{
			rt.sizeDelta -= rt.rect.size * (1f - 1f / s.K);
		}
	}

	public static void Refit(RectTransform rt)
	{
		M3SharpText s = rt != null ? rt.GetComponent<M3SharpText>() : null;
		if (s != null && s.Mirror == null && s.K > 1f)
		{
			rt.sizeDelta += rt.rect.size * (s.K - 1f);
		}
	}

	private void LateUpdate()
	{
		if (text == null)
		{
			text = GetComponent<Text>();
			if (text == null)
			{
				enabled = false;
				return;
			}
		}
		if (Mirror != null)
		{
			SyncMirror();
			return;
		}
		string s = text.text;
		if (ReferenceEquals(s, lastOut) || s == lastOut)
		{
			return;
		}
		if (s != null && s.Contains("<size="))
		{
			// Text appended to what was already adjusted only needs its new part scaled.
			int from = lastOut != null && lastOut.Length > 0 && s.StartsWith(lastOut) ? lastOut.Length : 0;
			s = s.Substring(0, from) + ScaleTags(s.Substring(from), K);
			text.text = s;
		}
		lastOut = s;
	}

	private void OnDisable()
	{
		if (Mirror != null && text != null)
		{
			text.canvasRenderer.SetAlpha(1f);
		}
	}

	// 0..1 position of the text's alignment within its box (x: left..right, y: bottom..top).
	private static Vector2 AlignFraction(TextAnchor a)
	{
		int i = (int)a; // UpperLeft=0 .. LowerRight=8
		return new Vector2((i % 3) * 0.5f, 1f - (i / 3) * 0.5f);
	}

	private static string ScaleTags(string s, float k)
	{
		return SizeTag.Replace(s, m => "<size=" + Mathf.RoundToInt(int.Parse(m.Groups[1].Value) * k) + ">");
	}

	private void SyncMirror()
	{
		Text o = text;
		Text m = Mirror;
		// Same box as the original, k times larger, scaled back down around the same pivot.
		RectTransform orr = o.rectTransform;
		RectTransform mr = m.rectTransform;
		// A little slack: glyph widths at the larger size don't scale exactly, and a word that just
		// fitted could otherwise wrap its last letters out of view ("Okay" -> "Oka").
		Vector2 grow = orr.rect.size * (K * Slack - 1f);
		if (mr.sizeDelta != grow) mr.sizeDelta = grow;
		if (mr.pivot != orr.pivot) mr.pivot = orr.pivot;
		Vector3 scale = new Vector3(1f / K, 1f / K, 1f);
		if (mr.localScale != scale) mr.localScale = scale;
		// Keep the edge the text is aligned to where the original's was, so the slack only extends
		// away from it (centred slack pushed left-aligned labels past the edge of their pop-up).
		Vector2 align = AlignFraction(o.alignment);
		Vector2 osize = orr.rect.size;
		Vector2 shift = new Vector2((align.x - orr.pivot.x) * osize.x * (1f - Slack), (align.y - orr.pivot.y) * osize.y * (1f - Slack));
		if (mr.anchoredPosition != shift) mr.anchoredPosition = shift;

		string s = o.text;
		if (!ReferenceEquals(s, lastIn))
		{
			lastIn = s;
			string shown = s != null && s.Contains("<size=") ? ScaleTags(s, K) : s;
			if (m.text != shown) m.text = shown;
		}
		if (m.font != o.font) m.font = o.font;
		if (m.fontStyle != o.fontStyle) m.fontStyle = o.fontStyle;
		int size = Mathf.Max(1, Mathf.FloorToInt(o.fontSize * K));
		if (m.fontSize != size) m.fontSize = size;
		if (m.alignment != o.alignment) m.alignment = o.alignment;
		if (m.alignByGeometry != o.alignByGeometry) m.alignByGeometry = o.alignByGeometry;
		if (m.lineSpacing != o.lineSpacing) m.lineSpacing = o.lineSpacing;
		if (m.supportRichText != o.supportRichText) m.supportRichText = o.supportRichText;
		if (m.horizontalOverflow != o.horizontalOverflow) m.horizontalOverflow = o.horizontalOverflow;
		if (m.verticalOverflow != o.verticalOverflow) m.verticalOverflow = o.verticalOverflow;
		if (m.resizeTextForBestFit != o.resizeTextForBestFit) m.resizeTextForBestFit = o.resizeTextForBestFit;
		if (o.resizeTextForBestFit)
		{
			int min = Mathf.Max(1, Mathf.FloorToInt(o.resizeTextMinSize * K));
			int max = Mathf.Max(1, Mathf.FloorToInt(o.resizeTextMaxSize * K));
			if (m.resizeTextMinSize != min) m.resizeTextMinSize = min;
			if (m.resizeTextMaxSize != max) m.resizeTextMaxSize = max;
		}
		// Colour: the game's colour and any tint/fade on the original (minus the hiding below).
		Color tint = o.canvasRenderer.GetColor();
		Color c = o.color * new Color(tint.r, tint.g, tint.b, 1f);
		if (m.color != c) m.color = c;
		if (m.enabled != o.enabled) m.enabled = o.enabled;
		// Hide the original (it still lays out and sizes things as before).
		if (o.canvasRenderer.GetAlpha() != 0f) o.canvasRenderer.SetAlpha(0f);
	}
}
