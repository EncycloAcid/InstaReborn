using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

// Brand-new M3 Expressive Life Timeline + Hero Extended FAB:
// Replaces the 2019 scrolling text wall on "Agent / Events Page" with grouped Year Cards
// (elevated tonal cards, year pill badges, category icons, crisp typography) and a floating
// M3 Expressive Extended FAB for "Age Up".
public class M3EventsFeed : MonoBehaviour
{
	private static readonly Regex TagRegex = new Regex("<[^>]+>", RegexOptions.Compiled);
	private static readonly Regex AgeHeaderRegex = new Regex(@"^\s*(\d+)\s+Years\s+Old(?:\s*-\s*(\d{4}))?", RegexOptions.Compiled | RegexOptions.IgnoreCase);

	private static M3EventsFeed instance;

	private ScrollRect scrollRect;
	private RectTransform content;
	private M3Palette palette;
	private bool dirty;
	private bool scrollToBottom;
	private readonly List<GameObject> cards = new List<GameObject>();

	public static void Install(Transform canvas, M3Palette p)
	{
		if (canvas == null) return;
		Transform page = M3Skin.ChildNamed(canvas, "Agent / Events Page"); // Find() treats "/" as a path separator
		if (page == null) return;

		// Hide the legacy 2019 text wall scroll views while keeping them alive for game logic.
		HideLegacy(page, "EventsLog");
		HideLegacy(page, "EventsLog2");

		// Dock the Age Button as a bold M3 Expressive Extended FAB at bottom-right.
		StyleAgeFab(page, p);

		Transform existing = page.Find("M3LifeTimeline");
		if (existing != null)
		{
			instance = existing.GetComponent<M3EventsFeed>();
		}
		else
		{
			GameObject go = new GameObject("M3LifeTimeline", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask), typeof(ScrollRect));
			go.layer = page.gameObject.layer;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(page, false);
			rt.SetAsFirstSibling();
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = Vector2.zero;
			rt.offsetMax = Vector2.zero;

			Image maskImg = go.GetComponent<Image>();
			maskImg.color = new Color(1f, 1f, 1f, 0.01f);
			go.GetComponent<Mask>().showMaskGraphic = false;

			GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
			contentGo.layer = go.layer;
			RectTransform cRt = (RectTransform)contentGo.transform;
			cRt.SetParent(rt, false);
			cRt.anchorMin = new Vector2(0f, 1f);
			cRt.anchorMax = new Vector2(1f, 1f);
			cRt.pivot = new Vector2(0.5f, 1f);
			cRt.anchoredPosition = Vector2.zero;
			cRt.sizeDelta = Vector2.zero;

			VerticalLayoutGroup vlg = contentGo.GetComponent<VerticalLayoutGroup>();
			vlg.padding = new RectOffset(28, 28, 24, 190); // bottom padding clears the floating Age FAB
			vlg.spacing = 22f;
			vlg.childControlWidth = true;
			vlg.childControlHeight = true;
			vlg.childForceExpandWidth = true;
			vlg.childForceExpandHeight = false;

			ContentSizeFitter csf = contentGo.GetComponent<ContentSizeFitter>();
			csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

			ScrollRect sr = go.GetComponent<ScrollRect>();
			sr.content = cRt;
			sr.viewport = rt;
			sr.horizontal = false;
			sr.vertical = true;
			sr.movementType = ScrollRect.MovementType.Elastic;
			sr.elasticity = 0.1f;
			sr.scrollSensitivity = 40f;
			sr.decelerationRate = 0.12f;

			instance = go.AddComponent<M3EventsFeed>();
			instance.scrollRect = sr;
			instance.content = cRt;
		}
		instance.palette = p;
		instance.dirty = true;
		instance.scrollToBottom = true;
		instance.gameObject.SetActive(true);
	}

	public static void Uninstall()
	{
		if (instance != null) instance.gameObject.SetActive(false);
	}

	public static void Changed(bool reset)
	{
		if (instance == null || !M3Skin.Active) return;
		instance.dirty = true;
		instance.scrollToBottom = true;
	}

	private static void HideLegacy(Transform page, string name)
	{
		Transform t = page.Find(name);
		if (t == null) return;
		CanvasGroup cg = t.GetComponent<CanvasGroup>() ?? t.gameObject.AddComponent<CanvasGroup>();
		cg.alpha = 0f;
		cg.blocksRaycasts = false;
		cg.interactable = false;
	}

	private static void StyleAgeFab(Transform page, M3Palette p)
	{
		Transform ageT = page.Find("Age Button");
		if (ageT == null) return;
		ageT.SetAsLastSibling();
		RectTransform rt = (RectTransform)ageT;
		rt.anchorMin = new Vector2(1f, 0f);
		rt.anchorMax = new Vector2(1f, 0f);
		rt.pivot = new Vector2(1f, 0f);
		rt.anchoredPosition = new Vector2(-32f, 28f);
		rt.sizeDelta = new Vector2(310f, 128f);

		Button b = ageT.GetComponent<Button>();
		Image img = b != null ? (b.targetGraphic as Image ?? ageT.GetComponent<Image>()) : ageT.GetComponent<Image>();
		if (img != null)
		{
			M3Shape.Apply(img, M3Shape.ShapeMode.Radius, 44f); // M3 Expressive large squircle FAB
			img.color = Color.white;
		}
		if (b != null)
		{
			Color primary = p.Primary;
			ColorBlock cb = b.colors;
			cb.normalColor = primary;
			cb.highlightedColor = Color.Lerp(primary, p.OnPrimary, 0.08f);
			cb.selectedColor = primary;
			cb.pressedColor = Color.Lerp(primary, p.OnPrimary, 0.18f);
			cb.disabledColor = p.SurfaceContainerHighest;
			cb.colorMultiplier = 1f;
			b.colors = cb;
		}
		foreach (Text t in ageT.GetComponentsInChildren<Text>(true))
		{
			if (t.font == M3Icon.IconFont) continue;
			t.color = p.OnPrimary;
			t.font = M3Palette.BoldFont;
			t.fontSize = 38;
			t.resizeTextForBestFit = false;
			t.alignment = TextAnchor.MiddleCenter;
			if (!string.IsNullOrEmpty(t.text) && t.text.Trim().Equals("Age!", System.StringComparison.OrdinalIgnoreCase))
			{
				t.text = "Age Up";
			}
		}
		// Icon inside the FAB, before the label (it stayed at the old 900-wide button's x).
		Transform iconT = ageT.Find("AgeButtonImage");
		if (iconT != null)
		{
			RectTransform ir = (RectTransform)iconT;
			ir.anchorMin = ir.anchorMax = new Vector2(0f, 0.5f);
			ir.pivot = new Vector2(0.5f, 0.5f);
			ir.anchoredPosition = new Vector2(68f, 0f);
			ir.sizeDelta = new Vector2(56f, 56f);
			foreach (Text t in ageT.GetComponentsInChildren<Text>(true))
			{
				if (t.font == M3Icon.IconFont || t.transform.parent != ageT) continue;
				RectTransform tr = t.rectTransform;
				tr.anchorMin = Vector2.zero;
				tr.anchorMax = Vector2.one;
				tr.offsetMin = new Vector2(108f, 0f);
				tr.offsetMax = new Vector2(-28f, 0f);
				t.alignment = TextAnchor.MiddleLeft;
			}
		}
		M3PressMotion press = ageT.GetComponent<M3PressMotion>() ?? ageT.gameObject.AddComponent<M3PressMotion>();
		press.PressedScale = 0.92f;
		press.PressedMorph = 0.48f;
	}

	private void LateUpdate()
	{
		if (!dirty || !M3Skin.Active || palette == null) return;
		dirty = false;
		Rebuild();
		if (scrollToBottom && scrollRect != null)
		{
			scrollToBottom = false;
			Canvas.ForceUpdateCanvases();
			scrollRect.verticalNormalizedPosition = 0f;
		}
	}

	private struct YearGroup
	{
		public string Header;
		public List<string> Events;
	}

	private void Rebuild()
	{
		for (int i = 0; i < cards.Count; i++)
		{
			if (cards[i] != null) Destroy(cards[i]);
		}
		cards.Clear();

		List<YearGroup> groups = CollectGroups();
		if (groups.Count == 0) return;

		for (int i = 0; i < groups.Count; i++)
		{
			bool isLatest = i == groups.Count - 1;
			cards.Add(BuildYearCard(groups[i], isLatest));
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
	}

	private List<YearGroup> CollectGroups()
	{
		List<YearGroup> groups = new List<YearGroup>();
		EventHandler eh = EventHandler.instance;
		if (eh == null) return groups;

		List<string> rawLines = new List<string>();
		if (eh.EventLogTextObjects != null && eh.EventLogTextObjects.Count > 0)
		{
			foreach (GameObject go in eh.EventLogTextObjects)
			{
				if (go == null) continue;
				Text t = go.GetComponent<Text>();
				if (t != null && !string.IsNullOrEmpty(t.text))
				{
					string[] split = t.text.Split('\n');
					for (int k = 0; k < split.Length; k++) rawLines.Add(split[k]);
				}
			}
		}
		if (rawLines.Count == 0 && eh.events != null && !string.IsNullOrEmpty(eh.events.text))
		{
			string[] split = eh.events.text.Split('\n');
			for (int k = 0; k < split.Length; k++) rawLines.Add(split[k]);
		}
		if (rawLines.Count == 0 && eh.eventLog != null)
		{
			rawLines.AddRange(eh.eventLog);
		}

		YearGroup current = new YearGroup { Header = "Early Life", Events = new List<string>() };
		bool hasHeader = false;

		for (int i = 0; i < rawLines.Count; i++)
		{
			string clean = TagRegex.Replace(rawLines[i], "").Trim();
			if (string.IsNullOrEmpty(clean)) continue;

			Match m = AgeHeaderRegex.Match(clean);
			if (m.Success)
			{
				if (hasHeader || current.Events.Count > 0) groups.Add(current);
				string ageStr = "Age " + m.Groups[1].Value;
				string yrStr = m.Groups[2].Success ? "  ·  " + m.Groups[2].Value : "";
				current = new YearGroup { Header = ageStr + yrStr, Events = new List<string>() };
				hasHeader = true;
			}
			else
			{
				current.Events.Add(clean);
			}
		}
		if (hasHeader || current.Events.Count > 0) groups.Add(current);
		return groups;
	}

	private GameObject BuildYearCard(YearGroup group, bool isLatest)
	{
		GameObject card = new GameObject("YearCard", typeof(RectTransform), typeof(VerticalLayoutGroup));
		card.layer = gameObject.layer;
		RectTransform rt = (RectTransform)card.transform;
		rt.SetParent(content, false);

		// The background sits on a non-layout child: an Image on the card itself reports its sprite's
		// size as a preferred height, which padded short years out into tall empty cards.
		GameObject bgGo = new GameObject("Bg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
		bgGo.layer = card.layer;
		bgGo.GetComponent<LayoutElement>().ignoreLayout = true;
		RectTransform bgRt = (RectTransform)bgGo.transform;
		bgRt.SetParent(rt, false);
		bgRt.anchorMin = Vector2.zero;
		bgRt.anchorMax = Vector2.one;
		bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;
		Image bg = bgGo.GetComponent<Image>();
		bg.raycastTarget = false;
		M3Shape.Apply(bg, M3Shape.ShapeMode.Radius, 56f);
		bg.color = isLatest ? palette.SurfaceContainer : palette.SurfaceContainerLow;

		VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
		vlg.padding = new RectOffset(32, 32, 26, 28);
		vlg.spacing = 16f;
		vlg.childControlWidth = true;
		vlg.childControlHeight = true;
		vlg.childForceExpandWidth = true;
		vlg.childForceExpandHeight = false;

		// Header pill row.
		GameObject headerRow = new GameObject("HeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
		headerRow.layer = card.layer;
		headerRow.transform.SetParent(rt, false);
		HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
		hlg.childControlWidth = true;  // the badge sizes to its label (it fell back to 100x100)
		hlg.childControlHeight = true;
		hlg.childAlignment = TextAnchor.MiddleLeft;
		hlg.childForceExpandWidth = false;
		hlg.childForceExpandHeight = false;

		GameObject badge = new GameObject("Badge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
		badge.layer = card.layer;
		badge.transform.SetParent(headerRow.transform, false);
		Image badgeImg = badge.GetComponent<Image>();
		badgeImg.raycastTarget = false;
		M3Shape.Apply(badgeImg, M3Shape.ShapeMode.Pill);
		badgeImg.color = isLatest ? palette.PrimaryContainer : palette.SecondaryContainer;

		// Size the pill from its label (the nested layout + fitter left it at a default square).
		badge.GetComponent<HorizontalLayoutGroup>().enabled = false;
		badge.GetComponent<ContentSizeFitter>().enabled = false;
		GameObject bTxtGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		bTxtGo.layer = card.layer;
		bTxtGo.transform.SetParent(badge.transform, false);
		RectTransform bTxtRt = (RectTransform)bTxtGo.transform;
		bTxtRt.anchorMin = Vector2.zero;
		bTxtRt.anchorMax = Vector2.one;
		bTxtRt.offsetMin = bTxtRt.offsetMax = Vector2.zero;
		Text bTxt = bTxtGo.GetComponent<Text>();
		bTxt.font = M3Palette.BoldFont;
		bTxt.fontSize = 34;
		bTxt.alignment = TextAnchor.MiddleCenter;
		bTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
		bTxt.color = isLatest ? palette.OnPrimaryContainer : palette.OnSecondaryContainer;
		bTxt.text = group.Header;
		bTxt.raycastTarget = false;
		LayoutElement ble = badge.GetComponent<LayoutElement>() ?? badge.AddComponent<LayoutElement>();
		ble.preferredWidth = ble.minWidth = Mathf.Max(160f, bTxt.preferredWidth + 56f);
		ble.preferredHeight = ble.minHeight = 64f;

		// Event rows inside the year card.
		for (int i = 0; i < group.Events.Count; i++)
		{
			BuildEventRow(rt, group.Events[i], isLatest);
		}
		return card;
	}

	private void BuildEventRow(Transform parent, string text, bool isLatest)
	{
		GameObject row = new GameObject("EventRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
		row.layer = parent.gameObject.layer;
		row.transform.SetParent(parent, false);

		HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
		hlg.spacing = 18f;
		hlg.childAlignment = TextAnchor.UpperLeft;
		hlg.childControlWidth = true;
		hlg.childControlHeight = true;
		hlg.childForceExpandWidth = false;
		hlg.childForceExpandHeight = false;

		string glyph = InferGlyph(text, out Color32 tint);

		GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
		iconGo.layer = row.layer;
		iconGo.transform.SetParent(row.transform, false);
		LayoutElement iconLe = iconGo.GetComponent<LayoutElement>();
		iconLe.minWidth = 46f;
		iconLe.preferredWidth = 46f;
		iconLe.minHeight = 50f;
		Text iconTxt = iconGo.GetComponent<Text>();
		iconTxt.font = M3Icon.IconFont;
		iconTxt.text = glyph;
		iconTxt.fontSize = 38;
		iconTxt.color = tint;
		iconTxt.alignment = TextAnchor.UpperCenter;
		iconTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
		iconTxt.verticalOverflow = VerticalWrapMode.Overflow;
		iconTxt.raycastTarget = false;

		GameObject txtGo = new GameObject("Body", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
		txtGo.layer = row.layer;
		txtGo.transform.SetParent(row.transform, false);
		LayoutElement txtLe = txtGo.GetComponent<LayoutElement>();
		txtLe.flexibleWidth = 1f;
		Text body = txtGo.GetComponent<Text>();
		body.font = M3Palette.RegularFont;
		body.fontSize = 40;
		body.lineSpacing = 1.15f;
		body.color = isLatest ? palette.OnSurface : palette.OnSurfaceVariant;
		body.text = text;
		body.horizontalOverflow = HorizontalWrapMode.Wrap;
		body.verticalOverflow = VerticalWrapMode.Overflow;
		body.raycastTarget = false;
	}

	private string InferGlyph(string text, out Color32 color)
	{
		string low = text.ToLowerInvariant();
		if (low.Contains("died") || low.Contains("arrested") || low.Contains("prison") || low.Contains("diagnosed") || low.Contains("fired") || low.Contains("broke up") || low.Contains("divorce"))
		{
			color = palette.Error;
			return "\ue160"; // report
		}
		if (low.Contains("job") || low.Contains("promoted") || low.Contains("salary") || low.Contains("hired") || low.Contains("company") || low.Contains("business") || low.Contains("work"))
		{
			color = palette.Primary;
			return "\ue8f9"; // work
		}
		if (low.Contains("school") || low.Contains("college") || low.Contains("university") || low.Contains("graduated") || low.Contains("degree") || low.Contains("exam") || low.Contains("gcse"))
		{
			color = palette.Tertiary;
			return "\ue80c"; // school
		}
		if (low.Contains("married") || low.Contains("engaged") || low.Contains("dating") || low.Contains("born") || low.Contains("baby") || low.Contains("love") || low.Contains("child"))
		{
			color = palette.Tertiary;
			return "\ue87d"; // favorite
		}
		if (low.Contains("bought") || low.Contains("sold") || low.Contains("house") || low.Contains("car") || low.Contains("money") || low.Contains("$") || low.Contains("won") || low.Contains("inherited"))
		{
			color = palette.Success;
			return "\uef63"; // payments
		}
		if (low.Contains("sick") || low.Contains("ill") || low.Contains("hospital") || low.Contains("doctor") || low.Contains("cured") || low.Contains("recovered"))
		{
			color = palette.Warning;
			return "\ue3f3"; // healing
		}
		color = palette.Primary;
		return "\uea65"; // celebration / milestone
	}
}
