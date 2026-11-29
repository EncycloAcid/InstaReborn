using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Small usability helpers for the M3 skin: a snackbar, a hint when a disabled button is tapped,
// haptic ticks on presses, and full-width list rows.

// A short message at the bottom of the screen, above the navigation bar (M3 snackbar).
public static class M3Snackbar
{
	public static void Show(string message)
	{
		Transform canvas = AchievementsPage.FindCanvas();
		if (canvas == null || string.IsNullOrEmpty(message))
		{
			return;
		}
		Transform old = canvas.Find("M3Snackbar");
		if (old != null)
		{
			Object.Destroy(old.gameObject);
		}
		AchievementsPage.Theme t = AchievementsPage.CurrentTheme();
		RectTransform root = AchievementsPage.NewRect("M3Snackbar", canvas);
		root.anchorMin = new Vector2(0f, 0f);
		root.anchorMax = new Vector2(1f, 0f);
		root.pivot = new Vector2(0.5f, 0f);
		float bottom = M3ScreenFit.BottomReserve + M3ScreenFit.BottomInset + 24f;
		root.offsetMin = new Vector2(40f, bottom);
		root.offsetMax = new Vector2(-40f, bottom + 120f);
		root.SetAsLastSibling();
		CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
		group.blocksRaycasts = false;
		group.interactable = false;
		group.alpha = 0f;
		Image bg = root.gameObject.AddComponent<Image>();
		bg.color = t.OnBackground; // inverse surface
		bg.raycastTarget = false;
		M3Shape.Apply(bg, M3Shape.ShapeMode.Radius, 28f);
		Text text = AchievementsPage.NewText("Message", root, message, 36, t.Background, false, TextAnchor.MiddleLeft);
		AchievementsPage.Stretch(text.rectTransform, 44f, 44f, 0f, 0f);
		root.gameObject.AddComponent<M3SnackbarMotion>();
	}
}

public class M3SnackbarMotion : MonoBehaviour
{
	private IEnumerator Start()
	{
		CanvasGroup group = GetComponent<CanvasGroup>();
		RectTransform rt = (RectTransform)transform;
		Vector2 rest = rt.anchoredPosition;
		for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.22f)
		{
			float e = 1f - Mathf.Pow(1f - t, 3f);
			group.alpha = e;
			rt.anchoredPosition = rest + new Vector2(0f, -32f * (1f - e));
			yield return null;
		}
		group.alpha = 1f;
		rt.anchoredPosition = rest;
		yield return new WaitForSecondsRealtime(2.2f);
		for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.25f)
		{
			group.alpha = 1f - t;
			yield return null;
		}
		Destroy(gameObject);
	}
}

// Tapping a greyed-out button used to do nothing at all; now it says it isn't available.
// (A non-interactable Button ignores the click, but other click handlers on it still get it.)
public class M3DisabledHint : MonoBehaviour, IPointerClickHandler
{
	private static float lastShown;
	private Selectable sel;

	public void OnPointerClick(PointerEventData e)
	{
		if (sel == null)
		{
			sel = GetComponent<Selectable>();
		}
		if (sel == null || sel.IsInteractable() || Time.unscaledTime - lastShown < 1.2f)
		{
			return;
		}
		lastShown = Time.unscaledTime;
		string label = null;
		foreach (Text t in GetComponentsInChildren<Text>())
		{
			if (t.font != M3Icon.IconFont && !string.IsNullOrEmpty(t.text))
			{
				label = t.text.Trim();
				break;
			}
		}
		M3Snackbar.Show(string.IsNullOrEmpty(label) ? "That isn't available right now." : label + " isn't available right now.");
	}
}

// A light haptic tick on presses (Android; follows the phone's touch-feedback setting).
public static class M3Haptics
{
#if UNITY_ANDROID && !UNITY_EDITOR
	private static AndroidJavaObject activity;
	private static AndroidJavaObject view;
	private static bool failed;
#endif

	public static void Tick()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		if (failed)
		{
			return;
		}
		try
		{
			if (activity == null)
			{
				using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					activity = player.GetStatic<AndroidJavaObject>("currentActivity");
				}
				view = activity.Call<AndroidJavaObject>("getWindow").Call<AndroidJavaObject>("getDecorView");
			}
			// HapticFeedbackConstants.VIRTUAL_KEY = 1 (a short, light click).
			activity.Call("runOnUiThread", new AndroidJavaRunnable(() => view.Call<bool>("performHapticFeedback", 1)));
		}
		catch (System.Exception)
		{
			failed = true;
		}
#endif
	}
}

// Marks a list row already widened to the full-width layout.
public class M3Widened : MonoBehaviour
{
	private const float Side = 40f; // ~16dp margins, like the Life page

	// Wide, centred buttons (list rows, menu buttons) get the same full width as the Life page;
	// their icons move out with the left edge. Narrow buttons and two-column grids are left alone.
	public static void Widen(Button b, Transform canvas)
	{
		RectTransform br = b != null ? b.transform as RectTransform : null;
		RectTransform cr = canvas as RectTransform;
		if (br == null || cr == null || br.GetComponent<M3Widened>() != null || br.anchorMin != br.anchorMax)
		{
			return;
		}
		// Rows a layout places are fine as long as the layout leaves their width alone.
		LayoutGroup lg = br.parent != null ? br.parent.GetComponent<LayoutGroup>() : null;
		if (lg != null && lg.enabled)
		{
			HorizontalOrVerticalLayoutGroup hv = lg as HorizontalOrVerticalLayoutGroup;
			EasyLayoutNS.EasyLayout easy = lg as EasyLayoutNS.EasyLayout;
			bool widthFree = (hv != null && !hv.childControlWidth)
				|| (easy != null && easy.ChildrenWidth == EasyLayoutNS.ChildrenSize.DoNothing);
			if (!widthFree)
			{
				return;
			}
		}
		float rootScale = canvas.lossyScale.x;
		float k = rootScale > 1e-6f ? br.lossyScale.x / rootScale : 1f;
		if (k <= 1e-4f)
		{
			return;
		}
		float canvasWidth = cr.rect.width;
		float visual = br.rect.width * k;
		float target = canvasWidth - 2f * Side;
		if (visual < canvasWidth * 0.7f || visual >= target - 2f)
		{
			return;
		}
		// Only rows centred on the screen.
		Vector3 local = cr.InverseTransformPoint(br.TransformPoint(br.rect.center));
		if (Mathf.Abs(local.x - cr.rect.center.x) > 40f)
		{
			return;
		}
		float delta = (target - visual) / k;
		Grow(br, delta);
		// A layout that lines rows up from the left would push the wider row to the right: move its
		// left margin out by half the extra width (once per layout) so the rows stay centred.
		if (lg != null && lg.enabled && lg.GetComponent<M3WidenedLayout>() == null)
		{
			float shift = delta * br.localScale.x * 0.5f; // in the layout's units
			HorizontalOrVerticalLayoutGroup hv = lg as HorizontalOrVerticalLayoutGroup;
			EasyLayoutNS.EasyLayout easy = lg as EasyLayoutNS.EasyLayout;
			if (hv != null && !hv.childAlignment.ToString().Contains("Center"))
			{
				hv.padding.left -= Mathf.RoundToInt(shift);
				LayoutRebuilder.MarkLayoutForRebuild((RectTransform)hv.transform);
			}
			else if (easy != null && !easy.GroupPosition.ToString().Contains("Center"))
			{
				if (easy.Symmetric)
				{
					// Symmetric margins ignore MarginLeft: switch to per-side margins, same values.
					float ml = easy.GetMarginLeft(), mr = easy.GetMarginRight(), mt = easy.GetMarginTop(), mb = easy.GetMarginBottom();
					easy.Symmetric = false;
					easy.MarginLeft = ml;
					easy.MarginRight = mr;
					easy.MarginTop = mt;
					easy.MarginBottom = mb;
				}
				easy.MarginLeft -= shift;
			}
			else
			{
				shift = 0f; // centred layout: nothing moved
			}
			lg.gameObject.AddComponent<M3WidenedLayout>();
			if (shift > 0f)
			{
				// The margin moved for everything in this layout: give the other wide items (cards,
				// stat rows, labels) the same extra width so they stay centred too.
				float parentDelta = delta * br.localScale.x;
				float layoutWidth = ((RectTransform)lg.transform).rect.width;
				foreach (Transform t in lg.transform)
				{
					RectTransform rs = t as RectTransform;
					if (rs == null || rs == br || rs.GetComponent<M3Widened>() != null || Mathf.Abs(rs.localScale.x) < 1e-4f)
					{
						continue;
					}
					LayoutElement le = rs.GetComponent<LayoutElement>();
					if (le != null && le.ignoreLayout)
					{
						continue;
					}
					if (rs.rect.width * rs.localScale.x >= layoutWidth * 0.55f)
					{
						Grow(rs, parentDelta / rs.localScale.x);
					}
				}
			}
		}
	}

	// Adds width to an element around its centre; children pinned left/right of centre move out.
	private static void Grow(RectTransform r, float delta)
	{
		if (r.anchorMin.x == r.anchorMax.x)
		{
			r.sizeDelta += new Vector2(delta, 0f);
		}
		else
		{
			r.offsetMin -= new Vector2(delta * 0.5f, 0f);
			r.offsetMax += new Vector2(delta * 0.5f, 0f);
		}
		foreach (Transform c in r)
		{
			RectTransform rc = c as RectTransform;
			if (rc == null || rc.anchorMin.x != rc.anchorMax.x || Mathf.Abs(rc.anchorMin.x - 0.5f) > 0.001f)
			{
				continue; // stretched and edge-anchored children follow the new width by themselves
			}
			float x = rc.anchoredPosition.x;
			if (Mathf.Abs(x) > 1f)
			{
				rc.anchoredPosition = new Vector2(x + Mathf.Sign(x) * delta * 0.5f, rc.anchoredPosition.y);
			}
		}
		r.gameObject.AddComponent<M3Widened>();
	}
}

// Marks a layout whose left margin was adjusted for widened rows.
public class M3WidenedLayout : MonoBehaviour
{
}
