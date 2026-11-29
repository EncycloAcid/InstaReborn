using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

// Material 3 Expressive life feed for the Life page (M3 schemes). The game still writes its events
// log as long rich-text "pages" (that's what gets saved); this reads those pages and draws them as
// one card per year instead: an age badge on an expressive shape, "6 years old" / "2022 · 3 events",
// then each event as its own paragraph with a dot. The newest year is emphasised and new cards
// spring in. The original text list is hidden while the feed is shown and comes back for the
// classic schemes.
public class M3EventsFeed : MonoBehaviour
{
	private static M3EventsFeed instance;

	// Header written by AgeHandler: "\n\n<b><color=#hex>6 Years Old  - 2022</color></b>".
	// Event written by EventHandler.GenericEvent: "\n<color=#hex>message</color>".
	private static readonly Regex Segment = new Regex(
		@"\n*<b><color=#[0-9A-Fa-f]{6,8}>(?<h>.*?)</color></b>|\n<color=#[0-9A-Fa-f]{6,8}>(?<e>.*?)</color>(?=\n|$)",
		RegexOptions.Singleline | RegexOptions.Compiled);
	private static readonly Regex SubItem = new Regex(@"^(?<tags>(?:\s*<[^>]+>)*)\s*-\s+", RegexOptions.Compiled);
	private static readonly Regex HeaderParts = new Regex(@"^\s*(?<age>\d+)[^-]*?(?:-\s*(?<year>\d{3,4}))?\s*$", RegexOptions.Compiled);

	private const float CardRadius = 56f;
	private const float CardPadX = 40f;
	private const float CardPadY = 34f;
	private const float Badge = 92f;
	private const int TitleSize = 40;
	private const int MetaSize = 29;
	private const int BodySize = 36;
	private const float BodyLineSpacing = 1.1f;

	private EventHandler handler;
	private ScrollRect scroll;
	private RectTransform oldContent;
	private RectTransform feed;
	private M3Palette p;
	private Font regular;
	private Font strong;

	// Parse position: which page, and how far into its text, has been turned into cards.
	private int pageIndex;
	private int pageOffset;
	private Card current;
	private readonly List<Card> cards = new List<Card>();

	private bool shown;
	private float scrollTimer;   // >0 while easing to the newest entry
	private bool jumpToEnd;

	private class Card
	{
		public RectTransform Root;
		public Image Fill;
		public Image BadgeImg;
		public Text BadgeText;
		public Text Title;
		public Text Meta;
		public RectTransform Body;
		public string Year;
		public bool Birth;
		public int Events;
	}

	public static void Install(M3Palette palette)
	{
		EventHandler eh = EventHandler.instance != null ? EventHandler.instance : Object.FindAnyObjectByType<EventHandler>();
		if (eh == null || eh.events == null)
		{
			return;
		}
		ScrollRect sr = eh.events.GetComponentInParent<ScrollRect>(true);
		if (sr == null || eh.events.transform.parent == null)
		{
			Debug.LogWarning("M3EventsFeed: events log scroll view not found");
			return;
		}
		if (instance == null)
		{
			GameObject go = new GameObject("M3EventsFeed", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
			go.layer = sr.gameObject.layer;
			instance = go.AddComponent<M3EventsFeed>();
			instance.handler = eh;
			instance.scroll = sr;
			instance.oldContent = (RectTransform)eh.events.transform;
			instance.Build();
		}
		instance.p = palette;
		instance.Show(true);
		instance.Rebuild();
	}

	public static void Uninstall()
	{
		if (instance != null)
		{
			instance.Show(false);
		}
	}

	// Called by EventHandler after it adds to, loads or clears the log.
	public static void Changed(bool reset)
	{
		// The Life page may be closed (feed inactive): build anyway so nothing is missed.
		if (instance == null || !instance.shown)
		{
			return;
		}
		if (reset)
		{
			instance.Rebuild();
		}
		else
		{
			instance.Sync(true);
		}
	}

	private void Build()
	{
		feed = (RectTransform)transform;
		// The scene's ScrollRect has no viewport set; the old list's parent ("Viewport") is the mask.
		feed.SetParent(scroll.viewport != null ? scroll.viewport : oldContent.parent, false);
		feed.anchorMin = new Vector2(0f, 1f);
		feed.anchorMax = new Vector2(1f, 1f);
		feed.pivot = new Vector2(0.5f, 1f);
		feed.anchoredPosition = Vector2.zero;
		feed.sizeDelta = Vector2.zero;
		VerticalLayoutGroup v = GetComponent<VerticalLayoutGroup>();
		v.padding = new RectOffset(0, 0, 0, 40);
		v.spacing = 22f;
		v.childControlWidth = true;
		v.childControlHeight = true;
		v.childForceExpandWidth = true;
		v.childForceExpandHeight = false;
		GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		regular = FindFont("Regular") ?? (handler.textTemplate != null ? handler.textTemplate.GetComponent<Text>().font : null);
		strong = FindFont("Semibold") ?? FindFont("Bold") ?? regular;
		Debug.Log("M3EventsFeed: installed");
	}

	private void Show(bool on)
	{
		shown = on;
		gameObject.SetActive(on);
		// Keep the old list active (EventHandler reads its pages with GetComponentInChildren, which
		// skips inactive objects) but invisible and out of the way.
		CanvasGroup g = oldContent.GetComponent<CanvasGroup>();
		if (g == null) g = oldContent.gameObject.AddComponent<CanvasGroup>();
		g.alpha = on ? 0f : 1f;
		g.blocksRaycasts = !on;
		g.interactable = !on;
		scroll.content = on ? feed : oldContent;
		// The cards sit directly on the page; the old single card behind the log goes away.
		if (on)
		{
			ClearBox(scroll.transform.parent);
			ClearBox(scroll.transform);
		}
	}

	// The old card behind the log (and the scroll view's own fill) would box the year cards in.
	private static void ClearBox(Transform t)
	{
		Image bg = t != null ? t.GetComponent<Image>() : null;
		if (bg == null || bg.GetComponent<Mask>() != null)
		{
			return;
		}
		bg.color = new Color(0f, 0f, 0f, 0f);
		M3Surface s = bg.GetComponent<M3Surface>();
		if (s != null && s.Surface != null)
		{
			s.Surface.color = new Color(0f, 0f, 0f, 0f);
		}
	}

	// ApplyTheme resets the old card's colour the first time the page opens.
	public static void AfterApplyTheme(ApplyTheme at)
	{
		if (instance != null && instance.shown && instance.scroll != null
			&& (at.transform == instance.scroll.transform.parent || at.transform == instance.scroll.transform))
		{
			ClearBox(at.transform);
		}
	}

	private void Rebuild()
	{
		foreach (Card c in cards)
		{
			c.Root.gameObject.SetActive(false);
			Destroy(c.Root.gameObject);
		}
		cards.Clear();
		current = null;
		pageIndex = 0;
		pageOffset = 0;
		Sync(false);
		jumpToEnd = true;
	}

	// Turn any page text not yet read into cards (pages are only ever appended to).
	private void Sync(bool animate)
	{
		List<GameObject> pages = handler.EventLogTextObjects;
		bool added = false;
		while (pageIndex < pages.Count)
		{
			Text t = pages[pageIndex] != null ? pages[pageIndex].GetComponent<Text>() : null;
			string text = t != null ? t.text : string.Empty;
			if (pageOffset < text.Length)
			{
				added |= Parse(text, pageOffset, animate);
				pageOffset = text.Length;
			}
			if (pageIndex == pages.Count - 1)
			{
				break; // the last page may still grow
			}
			pageIndex++;
			pageOffset = 0;
		}
		RefreshEmphasis();
		if (added && animate)
		{
			scrollTimer = 0.45f;
		}
	}

	private bool Parse(string text, int start, bool animate)
	{
		bool added = false;
		int pos = start;
		Match m = Segment.Match(text, start);
		while (m.Success)
		{
			Loose(text.Substring(pos, m.Index - pos), animate);
			if (m.Groups["h"].Success)
			{
				Header(StripTags(m.Groups["h"].Value), animate);
			}
			else
			{
				AddEvent(m.Groups["e"].Value, animate);
			}
			added = true;
			pos = m.Index + m.Length;
			m = m.NextMatch();
		}
		Loose(text.Substring(pos), animate);
		return added;
	}

	// Text outside the known formats (older saves): show it as an event rather than lose it.
	private void Loose(string s, bool animate)
	{
		string clean = s.Trim('\n', ' ');
		if (clean.Length > 0 && StripTags(clean).Trim().Length > 0)
		{
			AddEvent(clean, animate);
		}
	}

	private void Header(string header, bool animate)
	{
		Match hm = HeaderParts.Match(header);
		string age = hm.Success ? hm.Groups["age"].Value : header.Trim();
		string year = hm.Success && hm.Groups["year"].Success ? hm.Groups["year"].Value : null;
		current = age == "0" ? NewCard(null, year, true, animate) : NewCard(age, year, false, animate); // "0 Years Old" = born
	}

	private void AddEvent(string message, bool animate)
	{
		if (current == null)
		{
			// Events before the first birthday: the birth card.
			string year = null;
			if (YearHandler.instance != null && You.instance != null)
			{
				year = (YearHandler.instance.currentYear - You.instance.age).ToString();
			}
			current = NewCard(null, year, true, animate);
		}
		string body = message.Trim('\n');
		if (body.Length == 0)
		{
			return;
		}
		// "-  In the military" lines continue the event before them (a list): indent, no dot,
		// and don't count them as events of their own.
		Match sub = SubItem.Match(body);
		bool isSub = sub.Success && current.Events > 0;
		if (isSub)
		{
			body = sub.Groups["tags"].Value + body.Substring(sub.Length);
		}
		EventRow(current, body, isSub);
		if (!isSub)
		{
			current.Events++;
		}
		UpdateMeta(current);
	}

	private Card NewCard(string age, string year, bool birth, bool animate)
	{
		Card c = new Card { Year = year, Birth = birth };
		RectTransform root = NewRect(birth ? "Born" : "Age " + age, feed);
		c.Root = root;
		c.Fill = root.gameObject.AddComponent<Image>();
		c.Fill.raycastTarget = false;
		M3Surface.Apply(c.Fill, M3Shape.ShapeMode.Radius, CardRadius);
		VerticalLayoutGroup v = root.gameObject.AddComponent<VerticalLayoutGroup>();
		v.padding = new RectOffset((int)CardPadX, (int)CardPadX, (int)CardPadY, (int)CardPadY);
		v.spacing = 20f;
		v.childControlWidth = true;
		v.childControlHeight = true;
		v.childForceExpandWidth = true;
		v.childForceExpandHeight = false;

		// Header: expressive badge with the age, then title and meta line.
		RectTransform head = NewRect("Header", root);
		HorizontalLayoutGroup h = head.gameObject.AddComponent<HorizontalLayoutGroup>();
		h.spacing = 28f;
		h.childAlignment = TextAnchor.MiddleLeft;
		h.childControlWidth = true;
		h.childControlHeight = true;
		h.childForceExpandWidth = false;
		h.childForceExpandHeight = false;

		RectTransform badge = NewRect("Badge", head);
		LayoutElement ble = badge.gameObject.AddComponent<LayoutElement>();
		ble.minWidth = ble.preferredWidth = Badge;
		ble.minHeight = ble.preferredHeight = Badge;
		c.BadgeImg = badge.gameObject.AddComponent<Image>();
		c.BadgeImg.sprite = M3Shape.Cookie;
		c.BadgeImg.type = Image.Type.Simple;
		c.BadgeImg.preserveAspect = true;
		c.BadgeImg.raycastTarget = false;
		RectTransform bt = NewRect("Label", badge);
		Stretch(bt);
		if (birth)
		{
			c.BadgeText = NewText(bt, "", 46, M3Icon.IconFont, TextAnchor.MiddleCenter); // cake
		}
		else
		{
			c.BadgeText = NewText(bt, age, age.Length > 2 ? 34 : 42, strong, TextAnchor.MiddleCenter);
		}
		bt.GetComponent<LayoutElement>().ignoreLayout = true;

		RectTransform titles = NewRect("Titles", head);
		VerticalLayoutGroup tv = titles.gameObject.AddComponent<VerticalLayoutGroup>();
		tv.spacing = 2f;
		tv.childControlWidth = true;
		tv.childControlHeight = true;
		tv.childForceExpandWidth = true;
		tv.childForceExpandHeight = false;
		titles.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
		string title = birth ? "Born" : age + (age == "1" ? " year old" : " years old");
		c.Title = NewText(NewRect("Title", titles), title, TitleSize, strong, TextAnchor.MiddleLeft);
		c.Meta = NewText(NewRect("Meta", titles), string.Empty, MetaSize, regular, TextAnchor.MiddleLeft);

		c.Body = NewRect("Events", root);
		VerticalLayoutGroup bv = c.Body.gameObject.AddComponent<VerticalLayoutGroup>();
		bv.spacing = 18f;
		bv.childControlWidth = true;
		bv.childControlHeight = true;
		bv.childForceExpandWidth = true;
		bv.childForceExpandHeight = false;
		c.Body.gameObject.SetActive(false); // until the year has events

		cards.Add(c);
		UpdateMeta(c);
		Paint(c, false);
		if (animate)
		{
			root.gameObject.AddComponent<M3EnterMotion>().FromScale = 0.94f;
		}
		return c;
	}

	private void EventRow(Card c, string message, bool sub)
	{
		c.Body.gameObject.SetActive(true);
		RectTransform row = NewRect("Event", c.Body);
		HorizontalLayoutGroup h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
		if (sub)
		{
			h.padding = new RectOffset(34, 0, -8, 0); // nested under the line above, a little tighter
		}
		h.spacing = 22f;
		h.childAlignment = TextAnchor.UpperLeft;
		h.childControlWidth = true;
		h.childControlHeight = true;
		h.childForceExpandWidth = false;
		h.childForceExpandHeight = false;
		// Dot centred on the first line (hanging indent for wrapped lines).
		RectTransform cell = NewRect("Dot", row);
		LayoutElement le = cell.gameObject.AddComponent<LayoutElement>();
		float line = BodySize * 1.36f * BodyLineSpacing;
		float d = sub ? 9f : 12f;
		le.minWidth = le.preferredWidth = 12f;
		le.minHeight = le.preferredHeight = line;
		RectTransform dot = NewRect("Shape", cell);
		dot.anchorMin = dot.anchorMax = new Vector2(0.5f, 0.5f);
		dot.sizeDelta = new Vector2(d, d);
		Image di = dot.gameObject.AddComponent<Image>();
		di.sprite = M3Shape.Circle;
		di.raycastTarget = false;
		di.color = sub ? (Color)p.Outline : (Color)p.Primary;
		Text t = NewText(NewRect("Text", row), message, BodySize, regular, TextAnchor.UpperLeft);
		t.horizontalOverflow = HorizontalWrapMode.Wrap;
		t.lineSpacing = BodyLineSpacing;
		t.color = p.OnSurface;
		t.GetComponent<LayoutElement>().flexibleWidth = 1f;
	}

	private void UpdateMeta(Card c)
	{
		string count = c.Events == 0 ? (c.Birth ? "" : "Quiet year") : c.Events == 1 ? "1 event" : c.Events + " events";
		string meta = c.Year;
		if (count.Length > 0)
		{
			meta = string.IsNullOrEmpty(meta) ? count : meta + "  ·  " + count;
		}
		c.Meta.text = meta ?? string.Empty;
		c.Meta.gameObject.SetActive(c.Meta.text.Length > 0);
	}

	// The newest year stands out: tonal card and a filled primary badge.
	private void RefreshEmphasis()
	{
		for (int i = 0; i < cards.Count; i++)
		{
			Paint(cards[i], i == cards.Count - 1);
		}
	}

	private void Paint(Card c, bool latest)
	{
		c.Fill.color = latest ? p.SurfaceContainerHigh : p.SurfaceContainer;
		c.BadgeImg.color = latest ? p.Primary : p.SecondaryContainer;
		c.BadgeText.color = latest ? p.OnPrimary : p.OnSecondaryContainer;
		c.Title.color = p.OnSurface;
		c.Meta.color = p.OnSurfaceVariant;
		// Quiet years are compact and a little lighter.
		VerticalLayoutGroup v = c.Root.GetComponent<VerticalLayoutGroup>();
		int padY = c.Events == 0 && !c.Birth ? (int)(CardPadY * 0.6f) : (int)CardPadY;
		if (v.padding.top != padY)
		{
			v.padding = new RectOffset((int)CardPadX, (int)CardPadX, padY, padY);
		}
	}

	private void LateUpdate()
	{
		if (scroll == null)
		{
			return;
		}
		if (jumpToEnd)
		{
			Canvas.ForceUpdateCanvases();
			scroll.verticalNormalizedPosition = 0f;
			scroll.velocity = Vector2.zero;
			jumpToEnd = false;
			return;
		}
		if (scrollTimer > 0f)
		{
			if (Input.GetMouseButton(0) || Input.touchCount > 0)
			{
				// The player is touching the log: let them scroll.
				scrollTimer = 0f;
				return;
			}
			scrollTimer -= Time.unscaledDeltaTime;
			float k = 1f - Mathf.Exp(-Time.unscaledDeltaTime * 9f);
			scroll.velocity = Vector2.zero;
			scroll.verticalNormalizedPosition = Mathf.Lerp(scroll.verticalNormalizedPosition, 0f, scrollTimer <= 0f ? 1f : k);
		}
	}

	private RectTransform NewRect(string name, Transform parent)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.layer = gameObject.layer;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(parent, false);
		return rt;
	}

	private static void Stretch(RectTransform rt)
	{
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = rt.offsetMax = Vector2.zero;
	}

	private static Text NewText(RectTransform rt, string text, int size, Font font, TextAnchor align)
	{
		rt.gameObject.AddComponent<CanvasRenderer>();
		Text t = rt.gameObject.AddComponent<Text>();
		if (rt.GetComponent<LayoutElement>() == null) rt.gameObject.AddComponent<LayoutElement>();
		t.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		t.fontSize = size;
		t.alignment = align;
		t.supportRichText = true;
		t.horizontalOverflow = HorizontalWrapMode.Wrap;
		t.verticalOverflow = VerticalWrapMode.Overflow;
		t.raycastTarget = false;
		t.text = text;
		return t;
	}

	private static string StripTags(string s)
	{
		return Regex.Replace(s, "<.*?>", string.Empty);
	}

	private static Font FindFont(string weight)
	{
		foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
		{
			if (f.name.Contains("OpenSans") && f.name.Contains(weight) && !f.name.Contains("Italic"))
			{
				return f;
			}
		}
		return null;
	}

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;
		}
	}
}
