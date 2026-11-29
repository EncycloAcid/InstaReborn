using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

// Sharp text on modern screens. The game was laid out for small phones: most of its UI sits in
// containers scaled 2x-2.5x, so their labels were rasterised at half resolution and then stretched,
// which is what made text look soft and smeary. For each such label this raises the font size by the
// container's scale and shrinks the label by the same factor (keeping its pivot and on-screen box),
// so it looks the same size but is drawn at full screen resolution.
//
// Rich-text <size=N> tags the game writes at runtime are scaled to match.
public class M3SharpText : MonoBehaviour
{
	private const float MinScale = 1.2f;

	private static readonly Regex SizeTag = new Regex(@"<size=(\d+)>", RegexOptions.Compiled);

	public float K = 1f;
	private Text text;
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
		foreach (Text t in texts)
		{
			if (t != null && (skip == null || !skip.Contains(t)) && t.transform.IsChildOf(canvas))
			{
				Sharpen(t, rootScale);
			}
		}
	}

	private static void Sharpen(Text t, float rootScale)
	{
		if (t.GetComponent<M3SharpText>() != null || t.name.StartsWith("M3"))
		{
			return;
		}
		float k = Mathf.Abs(t.transform.lossyScale.x) / rootScale;
		if (k < MinScale || Mathf.Abs(t.transform.lossyScale.y / rootScale - k) > 0.01f)
		{
			return;
		}
		RectTransform rt = t.rectTransform;
		// Labels whose box a layout controls would be laid out at the enlarged size: leave them.
		Transform parent = rt.parent;
		LayoutGroup group = parent != null ? parent.GetComponent<LayoutGroup>() : null;
		if ((group != null && group.enabled) || t.GetComponent<ContentSizeFitter>() != null
			|| t.GetComponentInParent<InputField>(true) != null || t.GetComponentInParent<Dropdown>(true) != null)
		{
			return;
		}
		// Grow the box around its pivot, then scale it down: same place and size on screen.
		Vector2 size = rt.rect.size;
		rt.sizeDelta += size * (k - 1f);
		rt.localScale = new Vector3(rt.localScale.x / k, rt.localScale.y / k, rt.localScale.z);
		t.fontSize = Mathf.Max(1, Mathf.RoundToInt(t.fontSize * k));
		if (t.resizeTextForBestFit)
		{
			t.resizeTextMinSize = Mathf.Max(1, Mathf.RoundToInt(t.resizeTextMinSize * k));
			t.resizeTextMaxSize = Mathf.Max(1, Mathf.RoundToInt(t.resizeTextMaxSize * k));
		}
		foreach (Shadow s in t.GetComponents<Shadow>())
		{
			s.effectDistance *= k; // Outline derives from Shadow
		}
		M3SharpText sharp = t.gameObject.AddComponent<M3SharpText>();
		sharp.K = k;
	}

	// For code that sets a sharpened label's offsets: Unfit gives back its on-screen box (in the
	// parent's units), Refit grows it again around the pivot after the change.
	public static void Unfit(RectTransform rt)
	{
		M3SharpText s = rt != null ? rt.GetComponent<M3SharpText>() : null;
		if (s != null && s.K > 1f)
		{
			rt.sizeDelta -= rt.rect.size * (1f - 1f / s.K);
		}
	}

	public static void Refit(RectTransform rt)
	{
		M3SharpText s = rt != null ? rt.GetComponent<M3SharpText>() : null;
		if (s != null && s.K > 1f)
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
		string s = text.text;
		if (ReferenceEquals(s, lastOut) || s == lastOut)
		{
			return;
		}
		if (s != null && s.Contains("<size="))
		{
			// Text appended to what was already adjusted only needs its new part scaled.
			int from = lastOut != null && lastOut.Length > 0 && s.StartsWith(lastOut) ? lastOut.Length : 0;
			float k = K;
			string tail = SizeTag.Replace(s.Substring(from), m => "<size=" + Mathf.RoundToInt(int.Parse(m.Groups[1].Value) * k) + ">");
			s = s.Substring(0, from) + tail;
			text.text = s;
		}
		lastOut = s;
	}
}
