using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

// Extra M3 Expressive touches on top of the M3 Expressive 2.0 skin:
// - Connected button groups: wide buttons stacked in a column become one group with large outer
//   corners and small inner ones (M3 Expressive "connected" lists), instead of separate pills.
// - List rows: the icon sits on a tonal circle and the label lines up after it, left-aligned.
// - Emphasized type: large standalone headings use the bold weight.
public static class M3ExpressiveExtras
{
	private const float GroupRadius = 56f;   // ~21dp outer corners
	private const float WideRow = 600f;      // canvas units: rows narrower than this stay pills

	public static void Apply(Transform canvas, M3Palette p)
	{
		if (canvas == null || p == null) return;
		float rootScale = canvas.lossyScale.x;
		if (rootScale <= 1e-6f) return;
		List<Button> rows = new List<Button>();
		Transform nav = canvas.Find("NavBar");
		Transform header = canvas.Find("M3TopHeader");
		foreach (Button b in canvas.GetComponentsInChildren<Button>(true))
		{
			if (b.GetComponentInParent<Dialog>(true) != null) continue;
			Tabs tabs = b.GetComponentInParent<Tabs>(true);
			if (tabs != null && tabs.Container != null && b.transform.IsChildOf(tabs.Container)) continue; // tab headers
			if ((nav != null && b.transform.IsChildOf(nav)) || (header != null && b.transform.IsChildOf(header))) continue;
			if (b.name == "Age Button" || b.GetComponentInParent<ListViewItem>(true) != null) continue;
			Image img = b.targetGraphic as Image ?? b.GetComponent<Image>();
			M3Shape shape = img != null ? M3Surface.ShapeOf(img.gameObject) ?? ShapeOfSurface(img) : null;
			if (shape == null) continue;
			if (Visual(b.transform as RectTransform, rootScale).width < WideRow) continue;
			rows.Add(b);
			ListRow(b, p, rootScale);
		}
		Group(rows, rootScale);
		EmphasizeHeadings(canvas, rootScale);
	}

	private static M3Shape ShapeOfSurface(Image img)
	{
		M3Surface s = img.GetComponentInParent<M3Surface>();
		return s != null && s.Host == img ? s.Shape : null;
	}

	private static Rect Visual(RectTransform rt, float rootScale)
	{
		if (rt == null) return Rect.zero;
		Vector3[] c = new Vector3[4];
		rt.GetWorldCorners(c);
		return new Rect(c[0].x / rootScale, c[0].y / rootScale, (c[2].x - c[0].x) / rootScale, (c[2].y - c[0].y) / rootScale);
	}

	// ---- Connected groups ----

	private static void Group(List<Button> rows, float rootScale)
	{
		Dictionary<Transform, List<Button>> byParent = new Dictionary<Transform, List<Button>>();
		foreach (Button b in rows)
		{
			Transform parent = b.transform.parent;
			if (parent == null) continue;
			if (!byParent.TryGetValue(parent, out List<Button> list)) byParent[parent] = list = new List<Button>();
			list.Add(b);
		}
		foreach (List<Button> list in byParent.Values)
		{
			list.Sort((a, b) => Visual(b.transform as RectTransform, rootScale).yMax.CompareTo(Visual(a.transform as RectTransform, rootScale).yMax));
			List<Button> run = new List<Button>();
			for (int i = 0; i < list.Count; i++)
			{
				if (run.Count > 0 && !Joins(run[run.Count - 1], list[i], rootScale))
				{
					Shape(run);
					run.Clear();
				}
				run.Add(list[i]);
			}
			Shape(run);
		}
	}

	private static bool Joins(Button upper, Button lower, float rootScale)
	{
		Rect a = Visual(upper.transform as RectTransform, rootScale);
		Rect b = Visual(lower.transform as RectTransform, rootScale);
		float gap = a.yMin - b.yMax;
		return Mathf.Abs(a.center.x - b.center.x) < 24f && Mathf.Abs(a.width - b.width) < 40f && gap > -6f && gap < a.height * 0.5f;
	}

	private static void Shape(List<Button> run)
	{
		for (int i = 0; i < run.Count; i++)
		{
			Image img = run[i].targetGraphic as Image ?? run[i].GetComponent<Image>();
			M3Shape shape = img != null ? (M3Surface.ShapeOf(img.gameObject) ?? ShapeOfSurface(img)) : null;
			if (shape == null) continue;
			M3Shape.ShapeMode mode = run.Count == 1 ? M3Shape.ShapeMode.Pill
				: i == 0 ? M3Shape.ShapeMode.GroupTop
				: i == run.Count - 1 ? M3Shape.ShapeMode.GroupBottom
				: M3Shape.ShapeMode.GroupMiddle;
			M3Shape.Apply(shape.GetComponent<Image>(), mode, GroupRadius);
		}
	}

	// ---- List rows ----

	private static void ListRow(Button b, M3Palette p, float rootScale)
	{
		RectTransform br = (RectTransform)b.transform;
		M3Icon icon = null;
		foreach (Transform c in b.transform)
		{
			icon = c.GetComponent<M3Icon>();
			if (icon != null) break;
		}
		if (icon == null) return;
		RectTransform ir = (RectTransform)icon.transform;
		float k = Mathf.Abs(br.lossyScale.x) / rootScale;
		if (k < 1e-4f) return;
		// Tonal circle behind the icon.
		Transform existing = b.transform.Find("M3IconBadge");
		RectTransform badge = existing as RectTransform;
		if (badge == null)
		{
			GameObject go = new GameObject("M3IconBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			go.layer = b.gameObject.layer;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			badge = (RectTransform)go.transform;
			badge.SetParent(b.transform, false);
			badge.SetSiblingIndex(ir.GetSiblingIndex());
		}
		float iconSize = Mathf.Max(ir.rect.width * Mathf.Abs(ir.localScale.x), ir.rect.height * Mathf.Abs(ir.localScale.y));
		float size = Mathf.Min(iconSize * 1.7f, br.rect.height * 0.86f);
		badge.anchorMin = ir.anchorMin;
		badge.anchorMax = ir.anchorMax;
		badge.pivot = new Vector2(0.5f, 0.5f);
		badge.sizeDelta = new Vector2(size, size);
		badge.anchoredPosition = ir.anchoredPosition;
		Image bi = badge.GetComponent<Image>();
		bi.sprite = M3Shape.Circle;
		bi.type = Image.Type.Simple;
		bi.preserveAspect = true;
		bi.raycastTarget = false;
		bi.color = p.SecondaryContainer;
		icon.SetColor(p.OnSecondaryContainer);
		// Label: left-aligned, starting after the badge.
		float iconRight = ir.anchoredPosition.x + br.rect.width * (ir.anchorMin.x - 0.5f) + size * 0.5f + br.rect.width * 0.5f;
		foreach (Transform c in b.transform)
		{
			Text t = c.GetComponent<Text>();
			if (t == null || t.font == M3Icon.IconFont) continue;
			RectTransform tr = t.rectTransform;
			if (tr.anchorMin != Vector2.zero || tr.anchorMax != Vector2.one) continue;
			tr.offsetMin = new Vector2(Mathf.Max(tr.offsetMin.x, iconRight + 24f), tr.offsetMin.y);
			tr.offsetMax = new Vector2(Mathf.Min(tr.offsetMax.x, -32f), tr.offsetMax.y);
			t.alignment = TextAnchor.MiddleLeft;
		}
	}

	// ---- Emphasized headings ----

	private static void EmphasizeHeadings(Transform canvas, float rootScale)
	{
		foreach (Text t in canvas.GetComponentsInChildren<Text>(true))
		{
			if (t.font == M3Icon.IconFont || t.GetComponentInParent<Button>(true) != null || t.GetComponentInParent<Dialog>(true) != null
				|| t.GetComponentInParent<InputField>(true) != null || t.GetComponentInParent<Dropdown>(true) != null) continue;
			if (string.IsNullOrEmpty(t.text) || t.text.Length > 40 || t.text.Contains("\n")) continue;
			float k = Mathf.Abs(t.transform.lossyScale.y) / rootScale;
			if (t.fontSize * k >= 52f)
			{
				t.font = M3Palette.BoldFont;
			}
		}
	}
}
