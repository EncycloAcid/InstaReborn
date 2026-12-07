using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Clean-slate M3 Expressive 2.0 viewport & safe-area shell manager.
// - Paints an edge-to-edge Surface backdrop behind everything (no camera gaps on tall screens).
// - Bounds all 7 main pages cleanly between the persistent M3TopHeader and floating M3NavBar.
// - Bounds full-screen dashboards inside the phone's safe area with opaque Surface backgrounds.
public class M3ScreenFit : MonoBehaviour
{
	public static float TopInset { get; private set; }
	public static float BottomInset { get; private set; }
	public static float BottomReserve => M3Skin.Active ? M3NavBar.DockSpace : 0f;
	public static float SafeTop { get; private set; }
	public static float SafeBottom { get; private set; }

	public static readonly string[] MainPageNames =
	{
		"Agent / Events Page",
		"Education Page",
		"Work Page",
		"Family Page",
		"Luxury Page",
		"Personal Page",
		"Settings Page",
	};

	private const float BaseReferenceWidth = 1080f;

	private Image backdrop;
	private readonly List<RectTransform> mainPages = new List<RectTransform>();
	private readonly List<RectTransform> dashboards = new List<RectTransform>();
	private bool captured;
	private Rect lastSafeArea;
	private Vector2Int lastScreen;
	private float lastScale;

	public static M3ScreenFit Install(Transform canvas)
	{
		if (canvas == null) return null;
		M3ScreenFit fit = canvas.GetComponent<M3ScreenFit>() ?? canvas.gameObject.AddComponent<M3ScreenFit>();
		fit.EnsureBackdrop();
		fit.CaptureChildren();
		fit.ApplyScale();
		fit.Refresh(force: true);
		return fit;
	}

	public static void SetBackdropColor(Transform canvas, Color32? color)
	{
		if (canvas == null) return;
		M3ScreenFit fit = canvas.GetComponent<M3ScreenFit>();
		if (fit == null || fit.backdrop == null) return;
		if (color.HasValue)
		{
			fit.backdrop.color = color.Value;
			fit.backdrop.enabled = true;
		}
		else
		{
			fit.backdrop.enabled = false;
		}
	}

	public bool AnyDashboardOpen()
	{
		for (int i = 0; i < dashboards.Count; i++)
		{
			if (dashboards[i] != null && dashboards[i].gameObject.activeInHierarchy) return true;
		}
		return false;
	}

	private void EnsureBackdrop()
	{
		if (backdrop != null) return;
		Transform existing = transform.Find("M3SurfaceBackdrop");
		GameObject go = existing != null
			? existing.gameObject
			: new GameObject("M3SurfaceBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		go.layer = gameObject.layer;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(transform, false);
		rt.SetAsFirstSibling();
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = rt.offsetMax = Vector2.zero;
		backdrop = go.GetComponent<Image>();
		backdrop.raycastTarget = false;
	}

	private void CaptureChildren()
	{
		if (captured) return;
		captured = true;
		HashSet<string> mainSet = new HashSet<string>(MainPageNames);
		foreach (Transform child in transform)
		{
			if (child.name == "M3SurfaceBackdrop" || child.name == "M3TopHeader" || child.name == "NavBar") continue;
			RectTransform rt = child as RectTransform;
			if (rt == null) continue;
			if (mainSet.Contains(child.name))
			{
				mainPages.Add(rt);
			}
			else if (rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one)
			{
				dashboards.Add(rt);
			}
		}
	}

	public void ApplyScale()
	{
		CanvasScaler scaler = GetComponent<CanvasScaler>();
		if (scaler == null || scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) return;
		float uiScale = Mathf.Clamp(PlayerPrefs.GetFloat("M3UiScale", 1f), 0.85f, 1.25f);
		lastScale = uiScale;
		scaler.referenceResolution = new Vector2(BaseReferenceWidth / uiScale, 1920f / uiScale);
		scaler.matchWidthOrHeight = 0f;
	}

	private readonly HashSet<Transform> pinned = new HashSet<Transform>();

	// The old pages placed their content around the centre of a 1920-unit page whose top 150 units
	// were under the old top bar. Stretched between the new header and dock (and taller on long
	// phones) that left a big empty band above the content. Pin each centre-anchored child to the
	// edge it sat nearer to, at the same distance from that edge as in the old design.
	private void PinPageContent(RectTransform page)
	{
		const float D = 1920f;
		const float OldTopBar = 150f;
		foreach (Transform t in page)
		{
			RectTransform c = t as RectTransform;
			if (c == null || pinned.Contains(c) || c.name.StartsWith("M3")) continue;
			// Sub-pages (Partner, Siblings, Medical...) are full 1920-high panels anchored to the
			// bottom: stretch them over the page and pin their own content the same way.
			if (Mathf.Approximately(c.anchorMin.y, 0f) && Mathf.Approximately(c.anchorMax.y, 0f)
				&& Mathf.Abs(c.sizeDelta.y - D) < 1f && Mathf.Abs(c.localScale.y - 1f) < 0.01f)
			{
				pinned.Add(c);
				c.anchorMin = new Vector2(c.anchorMin.x, 0f);
				c.anchorMax = new Vector2(c.anchorMax.x, 1f);
				c.pivot = new Vector2(c.pivot.x, 0.5f);
				c.offsetMin = new Vector2(c.offsetMin.x, 0f);
				c.offsetMax = new Vector2(c.offsetMax.x, 0f);
				continue; // their own content keeps its layout (pinning parts of it misaligned them)
			}
			if (c.anchorMin != new Vector2(0.5f, 0.5f) || c.anchorMax != new Vector2(0.5f, 0.5f)) continue;
			pinned.Add(c);
			float y = c.anchoredPosition.y;                                   // from the old page centre
			float top = y + (1f - c.pivot.y) * c.sizeDelta.y * c.localScale.y;  // its visual top
			if (top > 0f)
			{
				c.anchorMin = new Vector2(0.5f, 1f);
				c.anchorMax = new Vector2(0.5f, 1f);
				c.anchoredPosition = new Vector2(c.anchoredPosition.x, y - (D * 0.5f - OldTopBar));
			}
			else
			{
				c.anchorMin = new Vector2(0.5f, 0f);
				c.anchorMax = new Vector2(0.5f, 0f);
				c.anchoredPosition = new Vector2(c.anchoredPosition.x, y + D * 0.5f);
			}
		}
	}

	// Career dashboards were laid out for a 1920-unit screen: their content box is stretched AND
	// drawn at 2.5x, so on a taller canvas it grew 2.5x the extra height and pushed the buttons
	// (Close included) off the bottom. Keep such boxes at their design height; with no layout to
	// place things, pin the other children to the edge they sat nearer.
	private void FitDashboard(RectTransform dash)
	{
		if (pinned.Contains(dash)) return;
		pinned.Add(dash);
		const float D = 1920f;
		LayoutGroup layout = dash.GetComponent<LayoutGroup>();
		bool laidOut = layout != null && layout.enabled;
		foreach (Transform t in dash)
		{
			RectTransform c = t as RectTransform;
			if (c == null || c.name.StartsWith("M3")) continue;
			bool stretchedY = !Mathf.Approximately(c.anchorMin.y, c.anchorMax.y);
			bool scaled = Mathf.Abs(c.localScale.y - 1f) > 0.01f;
			if (stretchedY && scaled)
			{
				float h = (c.anchorMax.y - c.anchorMin.y) * D + c.sizeDelta.y;
				float bottom = c.anchorMin.y * D + c.offsetMin.y;
				float pivotAt = bottom + c.pivot.y * h;
				c.anchorMin = new Vector2(c.anchorMin.x, 0.5f);
				c.anchorMax = new Vector2(c.anchorMax.x, 0.5f);
				c.sizeDelta = new Vector2(c.sizeDelta.x, h);
				c.anchoredPosition = new Vector2(c.anchoredPosition.x, pivotAt - D * 0.5f);
			}
			if (laidOut || !Mathf.Approximately(c.anchorMin.y, c.anchorMax.y) || !Mathf.Approximately(c.anchorMin.y, 0.5f)) continue;
			float y = c.anchoredPosition.y;
			float top = y + (1f - c.pivot.y) * c.sizeDelta.y * c.localScale.y;
			float edge = top > 0f ? 1f : 0f;
			c.anchorMin = new Vector2(c.anchorMin.x, edge);
			c.anchorMax = new Vector2(c.anchorMax.x, edge);
			c.anchoredPosition = new Vector2(c.anchoredPosition.x, y + (edge > 0f ? -D * 0.5f : D * 0.5f));
		}
	}

	private const float DesignWidth = 1080f;
	private const float DesignHeight = 1920f;

	// The game's canvas is World Space: a fixed 1080x1920 rect framed by an orthographic camera, so
	// the CanvasScaler does nothing. On phones taller than 16:9 the camera showed only the middle
	// ~860 units of the width and cropped both sides. Size the canvas to the screen's shape (full
	// 1080 width, taller as needed; wider on tablets) and frame it exactly with the camera.
	private void FitWorldCanvas()
	{
		Canvas canvas = GetComponent<Canvas>();
		if (canvas == null || canvas.renderMode != RenderMode.WorldSpace) return;
		RectTransform rt = (RectTransform)transform;
		float uiScale = Mathf.Clamp(PlayerPrefs.GetFloat("M3UiScale", 1f), 0.85f, 1.25f);
		lastScale = uiScale;
		float aspect = (float)Screen.width / Screen.height;
		float width = DesignWidth / uiScale;   // bigger UI scale = fewer units across = larger UI
		float height = width / aspect;
		if (height < DesignHeight / uiScale)
		{
			height = DesignHeight / uiScale;   // wider than 16:9 (tablets): keep the height, widen
			width = height * aspect;
		}
		rt.sizeDelta = new Vector2(width, height);
		Camera cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
		float scale = rt.localScale.y;
		if (cam != null && cam.orthographic && scale > 0f)
		{
			cam.orthographicSize = height * scale * 0.5f;
			Vector3 c = rt.TransformPoint(rt.rect.center);
			cam.transform.position = new Vector3(c.x, c.y, cam.transform.position.z);
		}
		CanvasScaler scaler = GetComponent<CanvasScaler>();
		if (scaler != null)
		{
			scaler.dynamicPixelsPerUnit = Mathf.Max(1f, Screen.height / height); // crisp text
		}
	}

	private void Update()
	{
		float uiScale = Mathf.Clamp(PlayerPrefs.GetFloat("M3UiScale", 1f), 0.85f, 1.25f);
		if (Screen.safeArea != lastSafeArea || Screen.width != lastScreen.x || Screen.height != lastScreen.y || Mathf.Abs(uiScale - lastScale) > 0.001f)
		{
			bool scaleChanged = Mathf.Abs(uiScale - lastScale) > 0.001f;
			if (scaleChanged) ApplyScale();
			Refresh(force: scaleChanged);
		}
	}

	public void Refresh(bool force)
	{
		Rect sa = Screen.safeArea;
		if (!force && sa == lastSafeArea && Screen.width == lastScreen.x && Screen.height == lastScreen.y) return;
		lastSafeArea = sa;
		lastScreen = new Vector2Int(Screen.width, Screen.height);

		if (Screen.height <= 0) return;
		FitWorldCanvas();
		RectTransform canvasRt = (RectTransform)transform;
		float canvasH = canvasRt.rect.height;
		if (canvasH <= 0f) return;

		float pxToCanvas = canvasH / Screen.height;
		SafeTop = Mathf.Max(0f, (Screen.height - (sa.y + sa.height)) * pxToCanvas);
		SafeBottom = Mathf.Max(0f, sa.y * pxToCanvas);

		if (M3Skin.Active)
		{
			TopInset = SafeTop + M3TopHeader.BarHeight;
			BottomInset = SafeBottom + M3NavBar.DockSpace;
		}
		else
		{
			TopInset = SafeTop + 150f;
			BottomInset = SafeBottom;
		}

		// Stretch every main page cleanly between TopInset and BottomInset so nothing overlaps header or nav.
		for (int i = 0; i < mainPages.Count; i++)
		{
			RectTransform rt = mainPages[i];
			if (rt == null) continue;
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.offsetMin = new Vector2(0f, BottomInset);
			rt.offsetMax = new Vector2(0f, -TopInset);
			PinPageContent(rt);
		}

		// Inset full-screen dashboards safely and ensure opaque background so pages never bleed through.
		for (int i = 0; i < dashboards.Count; i++)
		{
			RectTransform rt = dashboards[i];
			if (rt == null) continue;
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = new Vector2(0f, SafeBottom);
			rt.offsetMax = new Vector2(0f, -SafeTop);
			FitDashboard(rt);
		}

		M3TopHeader header = GetComponentInChildren<M3TopHeader>(true);
		if (header != null) header.Layout(SafeTop);

		M3NavBar nav = GetComponentInChildren<M3NavBar>(true);
		if (nav != null) nav.Layout(SafeBottom);
	}
}
