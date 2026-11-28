using EasyLayoutNS;
using UnityEngine;
using UnityEngine.UI;

// Fits the game's UI to the phone's screen.
//
// The scene's canvas is a World Space 1080x1920 rect framed by an orthographic camera sized to its
// height, so CanvasScaler settings have no effect. On anything taller than 16:9 the camera crops the
// sides: a 20:9 phone only shows the middle ~864 of the 1080 design pixels. 900px-wide cards and
// buttons spill off both edges, and everything looks about 25% too big.
//
// Instead, the canvas is resized to the screen's aspect at the full design width and the camera is
// refit to show all of it. Full-height pages are re-anchored so the extra height goes to their
// content: top content stays under the nav bar, bottom actions (the Age! button) stay at the bottom,
// and stretched areas such as the events log grow into the space between.
[RequireComponent(typeof(Canvas))]
public class M3ScreenFit : MonoBehaviour
{
	public const float DesignWidth = 1080f;
	public const float DesignHeight = 1920f;

	// PlayerPrefs "M3UiScale" > 1 makes the UI smaller (more design pixels across the screen).
	// Below 1 the 1080px-wide design would no longer fit across the screen, so 1 is the largest size.
	private const string ScalePref = "M3UiScale";
	public const float MinUiScale = 1f;
	public const float MaxUiScale = 1.34f;

	public static float UiScale
	{
		get { return Mathf.Clamp(PlayerPrefs.GetFloat(ScalePref, 1f), MinUiScale, MaxUiScale); }
	}

	private RectTransform rt;
	private CanvasScaler scaler;
	private Camera cam;
	private float canvasScale;
	private float uiScale = 1f;
	private int lastW;
	private int lastH;

	public static void Install(Transform canvas)
	{
		if (canvas == null || canvas.GetComponent<Canvas>() == null)
		{
			return;
		}
		M3ScreenFit fit = canvas.GetComponent<M3ScreenFit>();
		if (fit == null)
		{
			fit = canvas.gameObject.AddComponent<M3ScreenFit>();
		}
		fit.uiScale = UiScale;
		fit.Init();
		foreach (Transform child in canvas)
		{
			FitPage(child as RectTransform);
		}
		SpreadNavBar(canvas.Find("NavBar"));
		fit.Fit(true);
		M3UiSizeSetting.Install();
	}

	// Saves and applies a new UI scale (Settings > Interface Size) without restarting.
	public static void SetUiScale(float scale)
	{
		scale = Mathf.Clamp(scale, MinUiScale, MaxUiScale);
		PlayerPrefs.SetFloat(ScalePref, scale);
		foreach (M3ScreenFit fit in Object.FindObjectsByType<M3ScreenFit>(FindObjectsSortMode.None))
		{
			fit.uiScale = scale;
			fit.Fit(true);
		}
	}

	private void Init()
	{
		if (rt != null)
		{
			return;
		}
		rt = (RectTransform)transform;
		scaler = GetComponent<CanvasScaler>();
		Canvas canvas = GetComponent<Canvas>();
		cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
		canvasScale = rt.localScale.y;
	}

	private void LateUpdate()
	{
		// Rotation, split screen and foldables change the screen size at runtime.
		Fit(false);
	}

	private void Fit(bool force)
	{
		int w = Screen.width;
		int h = Screen.height;
		if (rt == null || w <= 0 || h <= 0 || (!force && w == lastW && h == lastH))
		{
			return;
		}
		lastW = w;
		lastH = h;
		float aspect = (float)w / h;
		float width = DesignWidth * uiScale;
		float height = width / aspect;
		if (height < DesignHeight)
		{
			// Wider than 16:9 (tablets): keep the full design height and widen instead.
			height = DesignHeight;
			width = height * aspect;
		}
		rt.sizeDelta = new Vector2(width, height);
		if (cam != null && cam.orthographic && canvasScale > 0f)
		{
			cam.orthographicSize = height * canvasScale * 0.5f;
		}
		if (scaler != null && GetComponent<Canvas>().renderMode == RenderMode.WorldSpace)
		{
			// Rasterise text at the real screen density so it stays sharp.
			scaler.dynamicPixelsPerUnit = Mathf.Max(1f, h / height);
		}
		// The events log's text width depends on the canvas width.
		PadEventsLog(transform);
	}

	// A "page" fills the 1920px design height, pinned to the bottom of its parent.
	private static bool IsFullPage(RectTransform r)
	{
		return r != null
			&& Mathf.Approximately(r.anchorMin.x, 0f) && Mathf.Approximately(r.anchorMax.x, 1f)
			&& Mathf.Approximately(r.anchorMin.y, 0f) && Mathf.Approximately(r.anchorMax.y, 0f)
			&& Mathf.Abs(r.sizeDelta.y - DesignHeight) < 1f
			&& Mathf.Abs(r.localScale.y - 1f) < 0.01f;
	}

	// Stretch a page to its parent's full height and pin each child to the nearer edge. Idempotent:
	// once stretched, the page no longer matches IsFullPage.
	private static void FitPage(RectTransform page)
	{
		if (!IsFullPage(page))
		{
			return;
		}
		float bottom = page.anchoredPosition.y - page.pivot.y * DesignHeight;
		float top = bottom + DesignHeight;
		Vector2 oMin = page.offsetMin;
		Vector2 oMax = page.offsetMax;
		page.anchorMax = new Vector2(page.anchorMax.x, 1f);
		page.offsetMin = new Vector2(oMin.x, bottom);
		page.offsetMax = new Vector2(oMax.x, top - DesignHeight);
		if (page.GetComponent<LayoutGroup>() != null)
		{
			return;
		}
		foreach (Transform t in page)
		{
			RectTransform child = t as RectTransform;
			if (child == null)
			{
				continue;
			}
			if (IsFullPage(child))
			{
				FitPage(child);
			}
			else
			{
				PinToEdge(child);
			}
		}
	}

	private static void PinToEdge(RectTransform c)
	{
		const float D = DesignHeight;
		if (!Mathf.Approximately(c.anchorMin.y, c.anchorMax.y))
		{
			// Vertically stretched area: keep its top and bottom gaps, let it grow in between.
			Vector2 oMin = c.offsetMin;
			Vector2 oMax = c.offsetMax;
			float yMin = c.anchorMin.y * D + oMin.y;
			float yMax = c.anchorMax.y * D + oMax.y;
			c.anchorMin = new Vector2(c.anchorMin.x, 0f);
			c.anchorMax = new Vector2(c.anchorMax.x, 1f);
			c.offsetMin = new Vector2(oMin.x, yMin);
			c.offsetMax = new Vector2(oMax.x, yMax - D);
			return;
		}
		// Fixed-height element: pin to the bottom if it sits wholly in the lower half, else to the top.
		float pivotY = c.anchorMin.y * D + c.anchoredPosition.y;
		float visualTop = pivotY + (1f - c.pivot.y) * c.sizeDelta.y * c.localScale.y;
		float edge = visualTop <= D * 0.5f + 1f ? 0f : 1f;
		c.anchorMin = new Vector2(c.anchorMin.x, edge);
		c.anchorMax = new Vector2(c.anchorMax.x, edge);
		c.anchoredPosition = new Vector2(c.anchoredPosition.x, pivotY - edge * D);
	}

	// M3 navigation bar: destinations share the bar width equally instead of a fixed 130px pitch.
	private static void SpreadNavBar(Transform nav)
	{
		if (nav == null)
		{
			return;
		}
		int n = 0;
		foreach (Transform t in nav)
		{
			if (t.GetComponent<Button>() != null) n++;
		}
		if (n == 0)
		{
			return;
		}
		EasyLayout layout = nav.GetComponent<EasyLayout>();
		if (layout != null)
		{
			layout.enabled = false;
		}
		int i = 0;
		foreach (Transform t in nav)
		{
			RectTransform b = t as RectTransform;
			if (b == null || b.GetComponent<Button>() == null)
			{
				continue;
			}
			float x = (i + 0.5f) / n;
			b.anchorMin = new Vector2(x, b.anchorMin.y);
			b.anchorMax = new Vector2(x, b.anchorMax.y);
			b.anchoredPosition = new Vector2(0f, b.anchoredPosition.y);
			i++;
		}
	}

	// Events log card: M3 card padding (16dp) so text doesn't hug the card edge.
	private static void PadEventsLog(Transform canvas)
	{
		Transform list = FindPath(canvas, "Agent / Events Page", "EventsLog2", "EventsLogScrollView2", "Viewport", "List");
		EasyLayout layout = list != null ? list.GetComponent<EasyLayout>() : null;
		if (layout == null)
		{
			return;
		}
		const float left = 30f;
		const float right = 14f;
		layout.Symmetric = false;
		layout.MarginLeft = left;
		layout.MarginRight = right;
		layout.MarginTop = 24f;
		layout.MarginBottom = 24f;
		// The log's text blocks have a fixed width (cloned from a template child), so narrow them to
		// the padded width; later blocks are cloned from the already-narrowed template.
		float width = ((RectTransform)list).rect.width - left - right;
		if (width < 100f)
		{
			return;
		}
		foreach (Transform t in list)
		{
			RectTransform block = t as RectTransform;
			if (block != null && block.GetComponent<Text>() != null)
			{
				block.sizeDelta = new Vector2(width, block.sizeDelta.y);
			}
		}
	}

	// Transform.Find can't be used: "Agent / Events Page" contains slashes.
	private static Transform FindPath(Transform root, params string[] names)
	{
		Transform cur = root;
		foreach (string name in names)
		{
			Transform next = null;
			foreach (Transform t in cur)
			{
				if (t.name == name)
				{
					next = t;
					break;
				}
			}
			if (next == null)
			{
				return null;
			}
			cur = next;
		}
		return cur;
	}
}
