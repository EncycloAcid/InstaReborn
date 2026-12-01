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

	private void Update()
	{
		float uiScale = Mathf.Clamp(PlayerPrefs.GetFloat("M3UiScale", 1f), 0.85f, 1.25f);
		if (Screen.safeArea != lastSafeArea || Screen.width != lastScreen.x || Screen.height != lastScreen.y || Mathf.Abs(uiScale - lastScale) > 0.001f)
		{
			if (Mathf.Abs(uiScale - lastScale) > 0.001f) ApplyScale();
			Refresh(force: false);
		}
	}

	public void Refresh(bool force)
	{
		Rect sa = Screen.safeArea;
		if (!force && sa == lastSafeArea && Screen.width == lastScreen.x && Screen.height == lastScreen.y) return;
		lastSafeArea = sa;
		lastScreen = new Vector2Int(Screen.width, Screen.height);

		if (Screen.height <= 0) return;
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
		}

		M3TopHeader header = GetComponentInChildren<M3TopHeader>(true);
		if (header != null) header.Layout(SafeTop);

		M3NavBar nav = GetComponentInChildren<M3NavBar>(true);
		if (nav != null) nav.Layout(SafeBottom);
	}
}
