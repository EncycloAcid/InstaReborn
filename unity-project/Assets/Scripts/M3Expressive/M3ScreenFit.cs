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
	private Rect lastSafe;
	private RectTransform navBar;
	private float navBaseY;
	private Image navImage;
	private Image statusFill;

	// Extra nav-bar height (M3 labels under the icons); the main pages start that much lower.
	public static float NavExtra;

	// M3 Expressive floating navigation bar at the bottom (set by M3Skin for the M3 schemes).
	public static bool NavAtBottom;
	public const float FloatSide = 30f;   // gap to the screen sides (~11dp)
	public const float FloatGap = 34f;    // gap above the gesture bar / screen bottom
	// The game runs full screen, so Android reports no bottom inset even though the gesture handle
	// still sits there: always leave at least this much below the floating bar.
	private const float GestureMin = 44f;

	// Distance from the screen bottom to the floating bar.
	private static float NavBottom
	{
		get { return Mathf.Max(BottomInset, GestureMin) + FloatGap; }
	}
	private const float FloatAbovePages = 18f;

	// Height taken at the bottom by the floating nav bar (0 when the nav is at the top), so
	// snackbars etc. can sit above it.
	public static float BottomReserve { get; private set; }

	private RectTransform navShadow;

	// The pages the nav bar switches between (they sit under the nav bar).
	internal static readonly string[] NavPages = { "Agent / Events Page", "Education Page", "Work Page", "Family Page", "Luxury Page", "Personal Page", "Settings Page" };
	private float navBaseH;

	// Notch / status bar (top) and gesture bar (bottom) in canvas units, from Screen.safeArea.
	public static float TopInset { get; private set; }
	public static float BottomInset { get; private set; }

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
			FitOverlay(child as RectTransform);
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
		navBar = transform.Find("NavBar") as RectTransform;
		if (navBar != null)
		{
			navBaseY = navBar.anchoredPosition.y;
			navBaseH = navBar.sizeDelta.y;
			navImage = navBar.GetComponent<Image>();
		}
	}

	private void LateUpdate()
	{
		if (statusFill != null && navImage != null)
		{
			statusFill.color = navImage.color; // follows the nav bar's scheme colour
		}
		// Rotation, split screen and foldables change the screen size at runtime.
		Fit(false);
	}

	private void Fit(bool force)
	{
		int w = Screen.width;
		int h = Screen.height;
		Rect safe = Screen.safeArea;
		if (rt == null || w <= 0 || h <= 0 || (!force && w == lastW && h == lastH && safe == lastSafe))
		{
			return;
		}
		lastW = w;
		lastH = h;
		lastSafe = safe;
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
		float unitsPerPixel = height / h;
		TopInset = Mathf.Max(0f, TopPixels(h, safe) * unitsPerPixel);
		BottomInset = Mathf.Max(0f, safe.yMin * unitsPerPixel);
		ApplyInsets();
	}

	// Pixels to keep clear at the top. With the status bar hidden (full screen), Android's safe area
	// still reserves the whole status-bar height for a camera cutout; only the cutout itself needs
	// avoiding, so use the bottom of the actual cutout shapes (plus a small margin) when that's less.
	private static float TopPixels(int h, Rect safe)
	{
		float top = h - safe.yMax;
		if (top <= 0f || !Screen.fullScreen)
		{
			return top;
		}
		Rect[] cuts = Screen.cutouts;
		if (cuts == null || cuts.Length == 0)
		{
			return top;
		}
		// Android reports cutouts with a top-left origin on some devices and bottom-left (like
		// safeArea) on others; a top cutout is near y = 0 in the first and near y = h in the second.
		float hole = 0f;
		foreach (Rect c in cuts)
		{
			float bottom = c.center.y > h * 0.5f ? h - c.yMin : c.yMax;
			if (bottom > 0f && bottom <= top + 1f)
			{
				hole = Mathf.Max(hole, bottom);
			}
		}
		if (hole <= 0f)
		{
			return top;
		}
		return Mathf.Min(top, hole + h * 0.008f);
	}

	// Keeps the UI clear of the notch/status bar and gesture bar automatically (replaces the old
	// manual "Notch Buffer" setting): full-screen pages and dashboards are inset, the nav bar moves
	// down below the notch and a strip in the nav bar's colour fills the space above it.
	private void ApplyInsets()
	{
		foreach (Transform child in transform)
		{
			RectTransform r = child as RectTransform;
			if (r == null || r == navBar)
			{
				continue;
			}
			if (r.anchorMin == Vector2.zero && r.anchorMax == Vector2.one && r != navShadow && r.name != "M3Backdrop")
			{
				bool navPage = System.Array.IndexOf(NavPages, r.name) >= 0;
				float top = TopInset + (navPage ? NavExtra : 0f);
				float bottom = BottomInset;
				if (navPage && NavAtBottom && navBar != null)
				{
					// The pages were laid out under a top bar of navBaseH: start them that much above
					// the safe top (the empty band goes off-screen) and end them above the floating bar.
					top = TopInset - navBaseH;
					bottom = NavBottom + navBaseH + NavExtra + FloatAbovePages;
				}
				r.offsetMin = new Vector2(r.offsetMin.x, bottom);
				r.offsetMax = new Vector2(r.offsetMax.x, -top);
			}
		}
		if (navBar == null)
		{
			return;
		}
		float navH = navBaseH + NavExtra;
		if (NavAtBottom)
		{
			FloatNavBar(navH);
			return;
		}
		BottomReserve = 0f;
		navBar.sizeDelta = new Vector2(navBar.sizeDelta.x, navH);
		navBar.anchoredPosition = new Vector2(navBar.anchoredPosition.x, navBaseY - TopInset - NavExtra * 0.5f);
		if (statusFill == null && TopInset > 0f)
		{
			GameObject go = new GameObject("M3StatusBarFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			go.layer = navBar.gameObject.layer;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			RectTransform fill = (RectTransform)go.transform;
			fill.SetParent(navBar, false);
			fill.SetAsFirstSibling();
			fill.anchorMin = new Vector2(0f, 1f);
			fill.anchorMax = new Vector2(1f, 1f);
			fill.pivot = new Vector2(0.5f, 0f);
			fill.anchoredPosition = Vector2.zero;
			statusFill = go.GetComponent<Image>();
			statusFill.raycastTarget = false;
		}
		if (statusFill != null)
		{
			RectTransform fill = statusFill.rectTransform;
			fill.sizeDelta = new Vector2(0f, TopInset + 2f);
			statusFill.color = navImage != null ? navImage.color : Color.black;
		}
	}

	// M3 Expressive floating navigation bar: a rounded bar at the bottom, inset from the sides and
	// above the gesture bar, with a soft shadow underneath.
	private void FloatNavBar(float navH)
	{
		navBar.anchorMin = new Vector2(0f, 0f);
		navBar.anchorMax = new Vector2(1f, 0f);
		navBar.pivot = new Vector2(0.5f, 0f);
		navBar.offsetMin = new Vector2(FloatSide, navBar.offsetMin.y);
		navBar.offsetMax = new Vector2(-FloatSide, navBar.offsetMax.y);
		navBar.sizeDelta = new Vector2(navBar.sizeDelta.x, navH);
		navBar.anchoredPosition = new Vector2(0f, NavBottom);
		BottomReserve = navH + NavBottom - BottomInset + FloatAbovePages; // callers add BottomInset
		if (statusFill != null)
		{
			statusFill.gameObject.SetActive(false);
		}
		if (navShadow == null)
		{
			// Soft elevation: a few stacked, faint, slightly larger rounded layers (no blur in uGUI).
			GameObject go = new GameObject("M3NavShadow", typeof(RectTransform), typeof(LayoutElement));
			go.layer = navBar.gameObject.layer;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			navShadow = (RectTransform)go.transform;
			navShadow.SetParent(transform, false);
			navShadow.SetSiblingIndex(navBar.GetSiblingIndex()); // drawn just before (under) the bar
			for (int k = 0; k < ShadowLayers; k++)
			{
				GameObject layer = new GameObject("Layer" + k, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
				layer.layer = go.layer;
				RectTransform lr = (RectTransform)layer.transform;
				lr.SetParent(navShadow, false);
				float grow = 2f + 5f * k;
				lr.anchorMin = Vector2.zero;
				lr.anchorMax = Vector2.one;
				lr.offsetMin = new Vector2(-grow, -grow - 3f - 2f * k);
				lr.offsetMax = new Vector2(grow, grow - 3f - 2f * k);
				Image img = layer.GetComponent<Image>();
				img.raycastTarget = false;
				img.color = new Color(0f, 0f, 0f, 0.075f - 0.015f * k);
				M3Shape.Apply(img, M3Shape.ShapeMode.Pill); // matches the pill-shaped bar
			}
		}
		navShadow.anchorMin = navBar.anchorMin;
		navShadow.anchorMax = navBar.anchorMax;
		navShadow.pivot = navBar.pivot;
		navShadow.offsetMin = new Vector2(FloatSide, 0f);
		navShadow.offsetMax = new Vector2(-FloatSide, 0f);
		navShadow.sizeDelta = new Vector2(navShadow.sizeDelta.x, navH);
		navShadow.anchoredPosition = navBar.anchoredPosition;
	}

	private const int ShadowLayers = 4;

	// M3 schemes: a full-screen backdrop in the scheme's background colour, so the strip around the
	// floating nav bar (below the pages) isn't the camera's clear colour. null removes it.
	public static void SetBackdrop(Transform canvas, Color? colour)
	{
		if (canvas == null)
		{
			return;
		}
		M3ScreenFit fit = canvas.GetComponent<M3ScreenFit>();
		Transform existing = canvas.Find("M3Backdrop");
		if (colour == null)
		{
			if (existing != null) existing.gameObject.SetActive(false);
			if (fit != null && fit.cam != null && fit.hasCamColour) fit.cam.backgroundColor = fit.camColour;
			return;
		}
		RectTransform bd;
		if (existing == null)
		{
			GameObject go = new GameObject("M3Backdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			go.layer = canvas.gameObject.layer;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			go.GetComponent<Image>().raycastTarget = false;
			bd = (RectTransform)go.transform;
			bd.SetParent(canvas, false);
		}
		else
		{
			bd = (RectTransform)existing;
			bd.gameObject.SetActive(true);
		}
		bd.SetAsFirstSibling();
		bd.anchorMin = Vector2.zero;
		bd.anchorMax = Vector2.one;
		bd.offsetMin = bd.offsetMax = Vector2.zero;
		bd.GetComponent<Image>().color = colour.Value;
		if (fit != null && fit.cam != null)
		{
			if (!fit.hasCamColour)
			{
				fit.camColour = fit.cam.backgroundColor;
				fit.hasCamColour = true;
			}
			fit.cam.backgroundColor = colour.Value;
		}
	}

	private Color camColour;
	private bool hasCamColour;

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
		LayoutGroup layout = page.GetComponent<LayoutGroup>();
		if (layout != null && layout.enabled)
		{
			// The page's layout places its children; only stop scaled stretched cards growing with
			// the taller page (they'd grow by their scale too and push the rest off the screen).
			foreach (Transform t in page)
			{
				RectTransform child = t as RectTransform;
				if (child != null && !Mathf.Approximately(child.anchorMin.y, child.anchorMax.y) && Mathf.Abs(child.localScale.y - 1f) > 0.01f)
				{
					FreezeHeight(child);
				}
			}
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

	// Full-screen dashboards (career dashboards, character designer, obituary...) stretch over the
	// canvas, but their content was laid out for the 1920-high design: a stretched 2.5x box grew by
	// 2.5x the extra height on tall phones and pushed the buttons off the bottom. Pin their children
	// like a page's: scaled boxes keep their design height, buttons stay at the edge they were near.
	private static void FitOverlay(RectTransform o)
	{
		if (o == null || o.GetComponent<M3FittedOverlay>() != null || o.anchorMin != Vector2.zero || o.anchorMax != Vector2.one
			|| System.Array.IndexOf(NavPages, o.name) >= 0 || o.name == "NavBar" || o.name.StartsWith("M3")
			|| Mathf.Abs(o.localScale.y - 1f) > 0.01f)
		{
			return;
		}
		LayoutGroup layout = o.GetComponent<LayoutGroup>();
		if (layout != null && layout.enabled)
		{
			// Most dashboards stack their children with a layout: only stop the scaled content box
			// growing with the taller screen (it pushed the buttons below it off the bottom).
			foreach (Transform t in o)
			{
				RectTransform child = t as RectTransform;
				if (child != null && !Mathf.Approximately(child.anchorMin.y, child.anchorMax.y) && Mathf.Abs(child.localScale.y - 1f) > 0.01f)
				{
					FreezeHeight(child);
				}
			}
			o.gameObject.AddComponent<M3FittedOverlay>();
			return;
		}
		foreach (Transform t in o)
		{
			RectTransform child = t as RectTransform;
			if (child == null || child.name.StartsWith("M3"))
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
		o.gameObject.AddComponent<M3FittedOverlay>();
	}

	private static void PinToEdge(RectTransform c)
	{
		const float D = DesignHeight;
		InsetFullWidth(c);
		bool scaled = Mathf.Abs(c.localScale.y - 1f) > 0.01f;
		if (!Mathf.Approximately(c.anchorMin.y, c.anchorMax.y) && scaled)
		{
			// A stretched element drawn at a scale (e.g. 2.5x cards on the country page): growing its
			// rect would grow it by that scale too, so freeze its design height and pin it instead.
			FreezeHeight(c);
		}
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

	// Turns a vertically stretched element into a fixed-height one at the same design position.
	private static void FreezeHeight(RectTransform c)
	{
		const float D = DesignHeight;
		float h = (c.anchorMax.y - c.anchorMin.y) * D + c.sizeDelta.y;
		float bottom = c.anchorMin.y * D + c.offsetMin.y;
		float pivotAt = bottom + c.pivot.y * h;
		c.anchorMin = new Vector2(c.anchorMin.x, 0.5f);
		c.anchorMax = new Vector2(c.anchorMax.x, 0.5f);
		c.sizeDelta = new Vector2(c.sizeDelta.x, h);
		c.anchoredPosition = new Vector2(c.anchoredPosition.x, pivotAt - D * 0.5f);
	}

	// Panels exactly as wide as the 1080px design (e.g. the partner page) touch both screen edges;
	// shrink them slightly so they keep the same side margins as the other cards.
	private static void InsetFullWidth(RectTransform c)
	{
		if (!Mathf.Approximately(c.anchorMin.x, c.anchorMax.x))
		{
			return;
		}
		float visual = c.sizeDelta.x * c.localScale.x;
		if (visual < DesignWidth - 2f)
		{
			return;
		}
		float k = (DesignWidth - 2f * 40f) / visual;
		c.localScale = new Vector3(c.localScale.x * k, c.localScale.y * k, c.localScale.z);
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
			// Floating bar: keep the outer labels clear of its rounded ends.
			float pad = NavAtBottom ? 0.035f : 0f; // pill ends are rounder than the old corners
			float x = pad + (1f - 2f * pad) * (i + 0.5f) / n;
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

// Marks a full-screen dashboard whose children M3ScreenFit has already pinned.
public class M3FittedOverlay : MonoBehaviour
{
}
