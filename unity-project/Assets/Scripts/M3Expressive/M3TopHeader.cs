using System;
using UnityEngine;
using UnityEngine.UI;

// Persistent M3 Expressive Top Status Header:
// Always displays Character Name, Age · Year · Country, formatted Bank Balance pill,
// and live Happiness + Health mini stat bars at a glance across all main screens.
public class M3TopHeader : MonoBehaviour
{
	public const float BarHeight = 204f;

	private Image headerBg;
	private Image divider;
	private Image avatarCircle;
	private Text avatarGlyph;
	private Text nameText;
	private Text subtitleText;
	private Image moneyPillBg;
	private Text moneyGlyph;
	private Text moneyText;

	private Image happyTrack;
	private Image happyFill;
	private Text happyGlyph;
	private Text happyValText;

	private Image healthTrack;
	private Image healthFill;
	private Text healthGlyph;
	private Text healthValText;

	private M3ScreenFit screenFit;
	private string lastName;
	private int lastAge = -1;
	private int lastYear = -1;
	private string lastCountry;
	private long lastMoney = long.MinValue;
	private int lastHappy = -1;
	private int lastHealth = -1;
	private M3Palette palette;

	public static M3TopHeader Install(Transform canvas, M3Palette p)
	{
		if (canvas == null) return null;
		Transform existing = canvas.Find("M3TopHeader");
		M3TopHeader header;
		if (existing != null)
		{
			header = existing.GetComponent<M3TopHeader>();
		}
		else
		{
			GameObject go = new GameObject("M3TopHeader", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			go.layer = canvas.gameObject.layer;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(canvas, false);
			header = go.AddComponent<M3TopHeader>();
			header.BuildUI();
		}
		header.screenFit = canvas.GetComponent<M3ScreenFit>();
		header.ApplyPalette(p);
		header.Layout(M3ScreenFit.SafeTop);
		header.gameObject.SetActive(true);
		return header;
	}

	private void BuildUI()
	{
		RectTransform root = (RectTransform)transform;
		root.anchorMin = new Vector2(0f, 1f);
		root.anchorMax = new Vector2(1f, 1f);
		root.pivot = new Vector2(0.5f, 1f);
		root.anchoredPosition = Vector2.zero;
		root.sizeDelta = new Vector2(0f, BarHeight);
		headerBg = GetComponent<Image>();
		headerBg.raycastTarget = false;

		// Inner content container (always pinned to the bottom BarHeight so status-bar inset sits cleanly above).
		RectTransform inner = MakeRect("Content", root, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, BarHeight));

		// Top row: Avatar + Name/Subtitle on left, Bank Balance pill on right.
		RectTransform topRow = MakeRect("TopRow", inner, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(-56f, 108f));

		RectTransform avatarRt = MakeRect("Avatar", topRow, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(88f, 88f));
		avatarCircle = avatarRt.gameObject.AddComponent<Image>();
		avatarCircle.raycastTarget = false;
		M3Shape.Apply(avatarCircle, M3Shape.ShapeMode.Pill);
		avatarGlyph = MakeIcon("Glyph", avatarRt, "\ue7fd", 48); // person

		RectTransform titleCol = MakeRect("TitleCol", topRow, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
		titleCol.offsetMin = new Vector2(108f, 0f);
		titleCol.offsetMax = new Vector2(-280f, 0f);

		nameText = MakeText("Name", titleCol, M3Palette.BoldFont, 38, TextAnchor.LowerLeft);
		RectTransform nameRt = (RectTransform)nameText.transform;
		nameRt.anchorMin = new Vector2(0f, 0.46f);
		nameRt.anchorMax = new Vector2(1f, 1f);
		nameRt.offsetMin = nameRt.offsetMax = Vector2.zero;
		nameText.resizeTextForBestFit = true;
		nameText.resizeTextMinSize = 24;
		nameText.resizeTextMaxSize = 38;

		subtitleText = MakeText("Subtitle", titleCol, M3Palette.RegularFont, 26, TextAnchor.UpperLeft);
		RectTransform subRt = (RectTransform)subtitleText.transform;
		subRt.anchorMin = new Vector2(0f, 0f);
		subRt.anchorMax = new Vector2(1f, 0.46f);
		subRt.offsetMin = subRt.offsetMax = Vector2.zero;
		subtitleText.resizeTextForBestFit = true;
		subtitleText.resizeTextMinSize = 18;
		subtitleText.resizeTextMaxSize = 26;

		// Bank Balance Pill on right.
		RectTransform pillRt = MakeRect("MoneyPill", topRow, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(264f, 76f));
		moneyPillBg = pillRt.gameObject.AddComponent<Image>();
		moneyPillBg.raycastTarget = false;
		M3Shape.Apply(moneyPillBg, M3Shape.ShapeMode.Pill);

		RectTransform mgRt = MakeRect("MoneyIcon", pillRt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(40f, 40f));
		moneyGlyph = MakeIcon("Glyph", mgRt, "\uef63", 34); // payments

		moneyText = MakeText("MoneyText", pillRt, M3Palette.BoldFont, 31, TextAnchor.MiddleRight);
		RectTransform mtRt = (RectTransform)moneyText.transform;
		mtRt.anchorMin = Vector2.zero;
		mtRt.anchorMax = Vector2.one;
		mtRt.offsetMin = new Vector2(62f, 0f);
		mtRt.offsetMax = new Vector2(-22f, 0f);
		moneyText.resizeTextForBestFit = true;
		moneyText.resizeTextMinSize = 20;
		moneyText.resizeTextMaxSize = 31;

		// Bottom row: Dual sleek mini stat meters (Happiness & Health).
		RectTransform statsRow = MakeRect("StatsRow", inner, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(-56f, 52f));
		BuildStatMeter("Happiness", statsRow, 0f, 0.485f, "\ue815", out happyGlyph, out happyTrack, out happyFill, out happyValText);
		BuildStatMeter("Health", statsRow, 0.515f, 1f, "\ue87d", out healthGlyph, out healthTrack, out healthFill, out healthValText);

		// Bottom hairline divider.
		RectTransform divRt = MakeRect("Divider", inner, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 2f));
		divider = divRt.gameObject.AddComponent<Image>();
		divider.raycastTarget = false;
	}

	private void BuildStatMeter(string label, RectTransform parent, float minX, float maxX, string glyph, out Text iconTxt, out Image trackImg, out Image fillImg, out Text valTxt)
	{
		RectTransform slot = MakeRect(label, parent, new Vector2(minX, 0f), new Vector2(maxX, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

		RectTransform iconRt = MakeRect("Icon", slot, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(36f, 36f));
		iconTxt = MakeIcon("Glyph", iconRt, glyph, 30);

		RectTransform trackRt = MakeRect("Track", slot, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 16f));
		trackRt.offsetMin = new Vector2(46f, -8f);
		trackRt.offsetMax = new Vector2(-78f, 8f);
		trackImg = trackRt.gameObject.AddComponent<Image>();
		trackImg.raycastTarget = false;
		M3Shape.Apply(trackImg, M3Shape.ShapeMode.Pill);

		RectTransform fillRt = MakeRect("Fill", trackRt, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
		fillImg = fillRt.gameObject.AddComponent<Image>();
		fillImg.raycastTarget = false;
		M3Shape.Apply(fillImg, M3Shape.ShapeMode.Pill);

		valTxt = MakeText("Val", slot, M3Palette.SemiboldFont, 24, TextAnchor.MiddleRight);
		RectTransform vRt = (RectTransform)valTxt.transform;
		vRt.anchorMin = new Vector2(1f, 0f);
		vRt.anchorMax = new Vector2(1f, 1f);
		vRt.pivot = new Vector2(1f, 0.5f);
		vRt.sizeDelta = new Vector2(70f, 0f);
		vRt.anchoredPosition = Vector2.zero;
	}

	public void ApplyPalette(M3Palette p)
	{
		palette = p;
		if (p == null) return;
		headerBg.color = p.SurfaceContainerLow;
		divider.color = p.OutlineVariant;
		avatarCircle.color = p.PrimaryContainer;
		avatarGlyph.color = p.OnPrimaryContainer;
		nameText.color = p.OnSurface;
		subtitleText.color = p.OnSurfaceVariant;
		moneyPillBg.color = p.SurfaceContainerHigh;
		happyTrack.color = p.SurfaceContainerHighest;
		healthTrack.color = p.SurfaceContainerHighest;
		happyValText.color = p.OnSurfaceVariant;
		healthValText.color = p.OnSurfaceVariant;
		lastMoney = long.MinValue;
		lastHappy = -1;
		lastHealth = -1;
		SyncPlayer(force: true);
	}

	public void Layout(float safeTop)
	{
		RectTransform rt = (RectTransform)transform;
		rt.sizeDelta = new Vector2(0f, BarHeight + safeTop);
	}

	private void LateUpdate()
	{
		if (!M3Skin.Active || palette == null) return;
		bool hide = screenFit != null && screenFit.AnyDashboardOpen();
		if (headerBg.gameObject.activeSelf && hide)
		{
			SetVisible(false);
			return;
		}
		if (!hide)
		{
			SetVisible(true);
			SyncPlayer(force: false);
		}
	}

	private void SetVisible(bool visible)
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			GameObject child = transform.GetChild(i).gameObject;
			if (child.activeSelf != visible) child.SetActive(visible);
		}
		headerBg.enabled = visible;
	}

	private void SyncPlayer(bool force)
	{
		You p = You.instance;
		if (p == null || palette == null) return;

		int yr = YearHandler.instance != null ? YearHandler.instance.currentYear : 0;
		string country = p.CountryLivingIn != null ? p.CountryLivingIn.countryName : "";
		if (force || p.fullName != lastName || p.age != lastAge || yr != lastYear || country != lastCountry)
		{
			lastName = p.fullName;
			lastAge = p.age;
			lastYear = yr;
			lastCountry = country;
			nameText.text = string.IsNullOrEmpty(p.fullName) ? "New Life" : p.fullName;
			string sub = "Age " + p.age;
			if (yr > 0) sub += "  ·  " + yr;
			if (!string.IsNullOrEmpty(country)) sub += "  ·  " + country;
			subtitleText.text = sub;
		}

		if (force || p.bankBalance != lastMoney)
		{
			lastMoney = p.bankBalance;
			moneyText.text = FormatMoney(p.bankBalance);
			Color32 col = p.bankBalance < 0 ? palette.Error : palette.Success;
			moneyText.color = col;
			moneyGlyph.color = col;
		}

		int happy = Mathf.Clamp(p.happiness, 0, 100);
		if (force || happy != lastHappy)
		{
			lastHappy = happy;
			UpdateMeter(happy, happyFill, happyGlyph, happyValText);
		}

		int health = Mathf.Clamp(p.health, 0, 100);
		if (force || health != lastHealth)
		{
			lastHealth = health;
			UpdateMeter(health, healthFill, healthGlyph, healthValText);
		}
	}

	private void UpdateMeter(int value, Image fill, Text icon, Text label)
	{
		float ratio = Mathf.Clamp01(value / 100f);
		RectTransform rt = (RectTransform)fill.transform;
		rt.anchorMax = new Vector2(Mathf.Max(0.06f, ratio), 1f);
		Color32 col = value < 25 ? palette.Error : value < 45 ? palette.Warning : palette.Primary;
		fill.color = col;
		icon.color = col;
		label.text = value + "%";
	}

	private static string FormatMoney(long amount)
	{
		string sign = amount < 0 ? "-" : "";
		long abs = amount < 0 ? (amount == long.MinValue ? long.MaxValue : -amount) : amount;
		if (abs >= 1_000_000_000L) return sign + "$" + (abs / 1_000_000_000d).ToString("0.##") + "B";
		if (abs >= 1_000_000L) return sign + "$" + (abs / 1_000_000d).ToString("0.##") + "M";
		if (abs >= 100_000L) return sign + "$" + (abs / 1_000d).ToString("0.#") + "K";
		return sign + "$" + abs.ToString("N0");
	}

	private static RectTransform MakeRect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 pivot, Vector2 pos, Vector2 size)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.layer = parent.gameObject.layer;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(parent, false);
		rt.anchorMin = min;
		rt.anchorMax = max;
		rt.pivot = pivot;
		rt.anchoredPosition = pos;
		rt.sizeDelta = size;
		return rt;
	}

	private static Text MakeText(string name, Transform parent, Font font, int size, TextAnchor align)
	{
		GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		go.layer = parent.gameObject.layer;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(parent, false);
		Text t = go.GetComponent<Text>();
		t.font = font;
		t.fontSize = size;
		t.alignment = align;
		t.raycastTarget = false;
		t.horizontalOverflow = HorizontalWrapMode.Wrap;
		t.verticalOverflow = VerticalWrapMode.Truncate;
		return t;
	}

	private static Text MakeIcon(string name, Transform parent, string glyph, int size)
	{
		GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		go.layer = parent.gameObject.layer;
		RectTransform rt = (RectTransform)go.transform;
		rt.SetParent(parent, false);
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = rt.offsetMax = Vector2.zero;
		Text t = go.GetComponent<Text>();
		t.font = M3Icon.IconFont;
		t.text = glyph;
		t.fontSize = size;
		t.alignment = TextAnchor.MiddleCenter;
		t.horizontalOverflow = HorizontalWrapMode.Overflow;
		t.verticalOverflow = VerticalWrapMode.Overflow;
		t.raycastTarget = false;
		return t;
	}
}
