using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Modern Android edge-to-edge & safe-area adapter for InstLife's root Canvas.
// - Paints a full-screen M3 Surface backdrop behind all pages (no black/camera gaps on 20:9+ phones).
// - Paints a status-bar fill matching NavBar behind the top camera cutout / notch and shifts NavBar below it.
// - Shifts bottom-anchored pages above the bottom gesture bar, and insets full-screen dashboards.
public class M3SafeArea : MonoBehaviour
{
	private static readonly string[] MainPages =
	{
		"Agent / Events Page",
		"Education Page",
		"Work Page",
		"Family Page",
		"Luxury Page",
		"Personal Page",
		"Settings Page",
	};

	private Image surfaceBackdrop;
	private Image statusBarFill;
	private RectTransform navBar;
	private float navBarBaseY;
	private bool navBarCaptured;

	private readonly List<RectTransform> bottomPages = new List<RectTransform>();
	private readonly List<float> bottomPageBaseY = new List<float>();
	private readonly List<RectTransform> fullscreenDashboards = new List<RectTransform>();
	private bool layoutCaptured;

	private Rect lastSafeArea;
	private Vector2Int lastScreen;

	public void Apply(Color32 surfaceColor, Color32 navBarColor)
	{
		EnsureOverlays();
		CaptureLayout();
		if (surfaceBackdrop != null)
		{
			surfaceBackdrop.color = surfaceColor;
		}
		if (statusBarFill != null)
		{
			statusBarFill.color = navBarColor;
		}
		Refresh(force: true);
	}

	private void EnsureOverlays()
	{
		Transform existingBg = transform.Find("M3SurfaceBackdrop");
		if (existingBg != null)
		{
			surfaceBackdrop = existingBg.GetComponent<Image>();
		}
		else
		{
			GameObject go = new GameObject("M3SurfaceBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			go.layer = gameObject.layer;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(transform, false);
			rt.SetAsFirstSibling();
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = Vector2.zero;
			rt.offsetMax = Vector2.zero;
			surfaceBackdrop = go.GetComponent<Image>();
			surfaceBackdrop.raycastTarget = false;
		}

		Transform existingStatus = transform.Find("M3StatusBarFill");
		if (existingStatus != null)
		{
			statusBarFill = existingStatus.GetComponent<Image>();
		}
		else
		{
			GameObject go = new GameObject("M3StatusBarFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			go.layer = gameObject.layer;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(transform, false);
			rt.anchorMin = new Vector2(0f, 1f);
			rt.anchorMax = new Vector2(1f, 1f);
			rt.pivot = new Vector2(0.5f, 1f);
			rt.anchoredPosition = Vector2.zero;
			rt.sizeDelta = Vector2.zero;
			statusBarFill = go.GetComponent<Image>();
			statusBarFill.raycastTarget = false;
		}
	}

	private void CaptureLayout()
	{
		if (layoutCaptured)
		{
			return;
		}
		layoutCaptured = true;

		Transform nav = transform.Find("NavBar");
		if (nav is RectTransform navRt)
		{
			navBar = navRt;
			navBarBaseY = navRt.anchoredPosition.y;
			navBarCaptured = true;
			if (statusBarFill != null)
			{
				// Place status bar fill right behind NavBar so it sits above pages but never covers dialogs.
				statusBarFill.transform.SetSiblingIndex(Mathf.Max(1, nav.GetSiblingIndex()));
			}
		}

		HashSet<string> mainPageSet = new HashSet<string>(MainPages);
		foreach (Transform child in transform)
		{
			if (child.name == "M3SurfaceBackdrop" || child.name == "M3StatusBarFill" || child.name == "NavBar")
			{
				continue;
			}
			RectTransform rt = child as RectTransform;
			if (rt == null)
			{
				continue;
			}
			if (mainPageSet.Contains(child.name))
			{
				bottomPages.Add(rt);
				bottomPageBaseY.Add(rt.anchoredPosition.y);
			}
			else if (rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one)
			{
				fullscreenDashboards.Add(rt);
			}
		}
	}

	private void Update()
	{
		if (Screen.safeArea != lastSafeArea || Screen.width != lastScreen.x || Screen.height != lastScreen.y)
		{
			Refresh(force: false);
		}
	}

	private void Refresh(bool force)
	{
		Rect sa = Screen.safeArea;
		if (!force && sa == lastSafeArea && Screen.width == lastScreen.x && Screen.height == lastScreen.y)
		{
			return;
		}
		lastSafeArea = sa;
		lastScreen = new Vector2Int(Screen.width, Screen.height);

		if (Screen.height <= 0)
		{
			return;
		}
		RectTransform canvasRt = (RectTransform)transform;
		float canvasH = canvasRt.rect.height;
		if (canvasH <= 0f)
		{
			return;
		}
		float pxToCanvas = canvasH / Screen.height;
		float topInset = Mathf.Max(0f, (Screen.height - (sa.y + sa.height)) * pxToCanvas);
		float bottomInset = Mathf.Max(0f, sa.y * pxToCanvas);

		if (statusBarFill != null)
		{
			RectTransform rt = (RectTransform)statusBarFill.transform;
			rt.sizeDelta = new Vector2(0f, topInset);
			statusBarFill.enabled = topInset > 0.5f;
		}

		if (navBarCaptured && navBar != null)
		{
			Vector2 pos = navBar.anchoredPosition;
			pos.y = navBarBaseY - topInset;
			navBar.anchoredPosition = pos;
		}

		for (int i = 0; i < bottomPages.Count; i++)
		{
			RectTransform rt = bottomPages[i];
			if (rt == null) continue;
			Vector2 pos = rt.anchoredPosition;
			pos.y = bottomPageBaseY[i] + bottomInset;
			rt.anchoredPosition = pos;
		}

		for (int i = 0; i < fullscreenDashboards.Count; i++)
		{
			RectTransform rt = fullscreenDashboards[i];
			if (rt == null) continue;
			rt.offsetMin = new Vector2(0f, bottomInset);
			rt.offsetMax = new Vector2(0f, -topInset);
		}
	}
}
