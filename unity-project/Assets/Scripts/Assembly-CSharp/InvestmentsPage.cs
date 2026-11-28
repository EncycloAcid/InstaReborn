using UnityEngine;
using UnityEngine.UI;

// Personal > Misc Actions > Investments: a full-screen page to buy and sell shares in any public
// company (and Bitcoin once it exists). Buying uses a share of your cash (10/25/50/100%), selling a
// share of a holding, so there's no number typing. Built in code with the trophy page's helpers.
public class InvestmentsPage : MonoBehaviour
{
	private const string CloseGlyph = "";      // close
	private const string InvestGlyph = "";     // trending_up
	private const float ListTop = AchievementsPage.BarHeight + 150f;

	private static InvestmentsPage open;

	private AchievementsPage.Theme t;
	private Color loss;
	private RectTransform content;
	private RectTransform sheet;
	private Text summary;
	private Text marketLine;

	// ---- Entry point ----

	// Adds an "Investments" button to Personal > Misc Actions (a clone of "Play the Lottery").
	public static void InstallEntry()
	{
		GameObject canvas = GameObject.Find("Canvas");
		Transform lottery = canvas != null ? canvas.transform.Find("Personal Page/Tabs/Misc Actions/Play the Lottery") : null;
		if (lottery == null || lottery.parent.Find("Investments") != null)
		{
			return;
		}
		GameObject clone = Object.Instantiate(lottery.gameObject, lottery.parent, false);
		clone.name = "Investments";
		clone.transform.SetSiblingIndex(lottery.GetSiblingIndex()); // alphabetical: before the lottery
		Button button = clone.GetComponent<Button>();
		if (button != null)
		{
			button.onClick = new Button.ButtonClickedEvent(); // drops the cloned lottery action
			button.onClick.AddListener(Show);
		}
		Transform label = clone.transform.Find("Text");
		if (label != null && label.GetComponent<Text>() != null)
		{
			label.GetComponent<Text>().text = "Investments";
		}
		Transform iconT = clone.transform.Find("Image");
		M3Icon icon = iconT != null ? iconT.GetComponent<M3Icon>() : null;
		if (icon != null)
		{
			M3Icon.Apply(iconT.GetComponent<Image>(), icon.Tint, InvestGlyph);
		}
	}

	public static void Show()
	{
		string reason = StockMarket.CannotTradeReason();
		if (reason != null)
		{
			EventHandler.instance.GeneralAlert("Investments", reason);
			return;
		}
		Transform canvas = AchievementsPage.FindCanvas();
		if (canvas == null)
		{
			return;
		}
		if (open != null)
		{
			Destroy(open.gameObject);
		}
		RectTransform root = AchievementsPage.NewRect("InvestmentsPage", canvas);
		AchievementsPage.Stretch(root, 0f, 0f, M3ScreenFit.BottomInset, M3ScreenFit.TopInset);
		root.SetAsLastSibling();
		open = root.gameObject.AddComponent<InvestmentsPage>();
		open.Build();
		root.gameObject.AddComponent<M3EnterMotion>().FromScale = 0.975f;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape)) // Android back
		{
			if (sheet != null) CloseSheet();
			else Destroy(gameObject);
		}
	}

	private void OnDestroy()
	{
		if (open == this)
		{
			open = null;
		}
	}

	// ---- Layout ----

	private void Build()
	{
		t = AchievementsPage.CurrentTheme();
		bool dark = t.Background.grayscale < 0.5f;
		loss = dark ? new Color32(0xFF, 0xB4, 0xAB, 0xFF) : new Color32(0xBA, 0x1A, 0x1A, 0xFF);

		Image bg = gameObject.AddComponent<Image>();
		bg.color = t.Background;

		RectTransform bar = AchievementsPage.NewRect("Bar", transform);
		bar.anchorMin = new Vector2(0f, 1f);
		bar.anchorMax = new Vector2(1f, 1f);
		bar.pivot = new Vector2(0.5f, 1f);
		bar.sizeDelta = new Vector2(0f, AchievementsPage.BarHeight);
		Text title = AchievementsPage.NewText("Title", bar, "Investments", 60, t.OnBackground, true, TextAnchor.MiddleLeft);
		AchievementsPage.Stretch(title.rectTransform, AchievementsPage.Margin + 8f, 180f, 0f, 0f);
		RectTransform close = IconButton(bar, CloseGlyph, () => Destroy(gameObject));
		close.anchorMin = close.anchorMax = new Vector2(1f, 0.5f);
		close.pivot = new Vector2(1f, 0.5f);
		close.anchoredPosition = new Vector2(-AchievementsPage.Margin + 12f, 0f);

		summary = AchievementsPage.NewText("Summary", transform, "", 40, t.OnBackground, true, TextAnchor.MiddleLeft);
		AchievementsPage.TopBand(summary.rectTransform, AchievementsPage.BarHeight, 64f);
		marketLine = AchievementsPage.NewText("Market", transform, "", 32, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
		AchievementsPage.TopBand(marketLine.rectTransform, AchievementsPage.BarHeight + 64f, 56f);

		RectTransform viewport = AchievementsPage.NewRect("Viewport", transform);
		viewport.anchorMin = Vector2.zero;
		viewport.anchorMax = Vector2.one;
		viewport.offsetMin = Vector2.zero;
		viewport.offsetMax = new Vector2(0f, -ListTop);
		viewport.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
		viewport.gameObject.AddComponent<RectMask2D>();
		content = AchievementsPage.NewRect("Content", viewport);
		content.anchorMin = new Vector2(0f, 1f);
		content.anchorMax = new Vector2(1f, 1f);
		content.pivot = new Vector2(0.5f, 1f);
		content.anchoredPosition = Vector2.zero;
		content.sizeDelta = Vector2.zero;
		VerticalLayoutGroup list = content.gameObject.AddComponent<VerticalLayoutGroup>();
		list.padding = new RectOffset((int)AchievementsPage.Margin, (int)AchievementsPage.Margin, 8, 96);
		list.spacing = 20f;
		list.childControlWidth = true;
		list.childControlHeight = true;
		list.childForceExpandWidth = true;
		list.childForceExpandHeight = false;
		content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		ScrollRect scroll = gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.scrollSensitivity = 40f;

		Populate();
	}

	private void Populate()
	{
		for (int i = content.childCount - 1; i >= 0; i--)
		{
			GameObject old = content.GetChild(i).gameObject;
			old.SetActive(false); // out of the layout now; destroyed at end of frame
			Destroy(old);
		}
		summary.text = "Invested " + Money(StockMarket.PortfolioValue()) + "   ·   Cash " + Money(You.instance.bankBalance);
		float m = StockMarket.LastMarketReturn;
		marketLine.text = "Stock market last year: " + (m >= 0f ? "+" : "") + Mathf.RoundToInt(m * 100f) + "%";

		AchievementsPage.SectionHeader(content, "Your investments", t);
		if (StockMarket.Holdings.Count == 0)
		{
			RectTransform empty = AchievementsPage.Card(content, "Empty", 136f, t);
			Text msg = AchievementsPage.NewText("Text", empty, "Nothing yet. Pick a company below to buy shares.", 34, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
			AchievementsPage.Stretch(msg.rectTransform, 40f, 40f, 0f, 0f);
		}
		foreach (StockHolding h in StockMarket.Holdings.ToArray())
		{
			HoldingRow(h);
		}
		if (StockMarket.CryptoAvailable)
		{
			AchievementsPage.SectionHeader(content, "Crypto", t);
			Row(StockMarket.BitcoinName, "BTC  ·  " + Price(StockMarket.BitcoinPrice), t.OnBackgroundDim, "Buy",
				() => BuySheet(StockMarket.BitcoinName + " (BTC)", StockMarket.BitcoinPrice, StockMarket.BuyBitcoin));
		}
		AchievementsPage.SectionHeader(content, "Stock market", t);
		foreach (JobsHandler.Company c in StockMarket.ListedCompanies())
		{
			JobsHandler.Company company = c;
			Row(c.name, c.stockTicker + "  ·  " + Price(c.sharePrice), t.OnBackgroundDim, "Buy",
				() => BuySheet(company.name + " (" + company.stockTicker + ")", company.sharePrice, (long amount) => StockMarket.BuyStock(company, amount)));
		}
	}

	private void HoldingRow(StockHolding h)
	{
		double value = StockMarket.ValueOf(h);
		double gain = h.invested > 0 ? (value - h.invested) / h.invested : 0;
		string pct = (gain >= 0 ? "+" : "") + (gain * 100).ToString("0.0") + "%";
		string label = h.crypto ? h.company : h.company + " (" + h.ticker + ")";
		StockHolding holding = h;
		Row(label, "Worth " + Money(value) + "  ·  " + pct, gain >= 0 ? t.Accent : loss, "Sell", () => SellSheet(holding));
	}

	private void Row(string title, string detail, Color detailColor, string action, UnityEngine.Events.UnityAction onAction)
	{
		RectTransform row = AchievementsPage.Card(content, title, 168f, t);
		Text titleText = AchievementsPage.NewText("Title", row, title, 40, t.OnBackground, true, TextAnchor.LowerLeft);
		titleText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
		titleText.rectTransform.anchorMax = new Vector2(1f, 1f);
		titleText.rectTransform.offsetMin = new Vector2(40f, 2f);
		titleText.rectTransform.offsetMax = new Vector2(-240f, -16f);
		Text sub = AchievementsPage.NewText("Detail", row, detail, 32, detailColor, false, TextAnchor.UpperLeft);
		sub.rectTransform.anchorMin = new Vector2(0f, 0f);
		sub.rectTransform.anchorMax = new Vector2(1f, 0.5f);
		sub.rectTransform.offsetMin = new Vector2(40f, 12f);
		sub.rectTransform.offsetMax = new Vector2(-240f, -2f);
		RectTransform button = Pill(row, action, onAction, true);
		button.anchorMin = button.anchorMax = new Vector2(1f, 0.5f);
		button.pivot = new Vector2(1f, 0.5f);
		button.sizeDelta = new Vector2(180f, 100f);
		button.anchoredPosition = new Vector2(-32f, 0f);
	}

	// ---- Buy / sell sheets ----

	private void BuySheet(string title, double price, System.Func<long, bool> buy)
	{
		long cash = You.instance.bankBalance;
		if (cash <= 0)
		{
			EventHandler.instance.GeneralAlert("Investments", "You don't have any cash to invest.");
			return;
		}
		RectTransform card = OpenSheet(title, "Price " + Price(price) + "   ·   Cash " + Money(cash));
		float[] parts = { 0.1f, 0.25f, 0.5f, 1f };
		string[] labels = { "10%", "25%", "50%", "All" };
		for (int i = 0; i < parts.Length; i++)
		{
			long amount = (long)(cash * (double)parts[i]);
			SheetOption(card, i, labels[i] + "  (" + Money(amount) + ")", () =>
			{
				if (buy(amount))
				{
					CloseSheet();
					Populate();
				}
			});
		}
	}

	private void SellSheet(StockHolding h)
	{
		RectTransform card = OpenSheet("Sell " + (h.crypto ? h.company : h.company + " (" + h.ticker + ")"), "Worth " + Money(StockMarket.ValueOf(h)));
		float[] parts = { 0.25f, 0.5f, 1f };
		string[] labels = { "A quarter", "Half", "All" };
		for (int i = 0; i < parts.Length; i++)
		{
			double fraction = parts[i];
			SheetOption(card, i, labels[i] + "  (" + Money(StockMarket.ValueOf(h) * fraction) + ")", () =>
			{
				StockMarket.Sell(h, fraction);
				CloseSheet();
				Populate();
			});
		}
	}

	private RectTransform OpenSheet(string title, string detail)
	{
		CloseSheet();
		sheet = AchievementsPage.NewRect("Sheet", transform);
		AchievementsPage.Stretch(sheet);
		Image scrim = sheet.gameObject.AddComponent<Image>();
		scrim.color = new Color(0f, 0f, 0f, 0.5f);
		sheet.gameObject.AddComponent<Button>().onClick.AddListener(CloseSheet); // tap outside to cancel

		RectTransform card = AchievementsPage.NewRect("Card", sheet);
		card.anchorMin = new Vector2(0f, 0f);
		card.anchorMax = new Vector2(1f, 0f);
		card.pivot = new Vector2(0.5f, 0f);
		card.offsetMin = new Vector2(0f, 0f);
		card.offsetMax = new Vector2(0f, 760f);
		Image cardImg = card.gameObject.AddComponent<Image>();
		cardImg.color = t.Card;
		M3Shape.Apply(cardImg, M3Shape.ShapeMode.Radius, 72f);
		card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None; // swallow taps on the card

		Text head = AchievementsPage.NewText("Title", card, title, 46, t.OnBackground, true, TextAnchor.MiddleLeft);
		AchievementsPage.TopBand(head.rectTransform, 48f, 70f);
		Text sub = AchievementsPage.NewText("Detail", card, detail, 32, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
		AchievementsPage.TopBand(sub.rectTransform, 122f, 50f);
		M3EnterMotion enter = card.gameObject.AddComponent<M3EnterMotion>();
		enter.FromScale = 0.94f;
		return card;
	}

	private void SheetOption(RectTransform card, int index, string label, UnityEngine.Events.UnityAction action)
	{
		RectTransform b = Pill(card, label, action, index == 0);
		b.anchorMin = new Vector2(0f, 1f);
		b.anchorMax = new Vector2(1f, 1f);
		b.pivot = new Vector2(0.5f, 1f);
		b.offsetMin = new Vector2(AchievementsPage.Margin + 8f, -200f - index * 132f - 112f);
		b.offsetMax = new Vector2(-AchievementsPage.Margin - 8f, -200f - index * 132f);
	}

	private void CloseSheet()
	{
		if (sheet != null)
		{
			Destroy(sheet.gameObject);
			sheet = null;
		}
	}

	// ---- Small helpers ----

	private RectTransform Pill(Transform parent, string label, UnityEngine.Events.UnityAction onClick, bool filled)
	{
		RectTransform rt = AchievementsPage.NewRect(label, parent);
		Image img = rt.gameObject.AddComponent<Image>();
		img.color = filled ? t.Accent : t.Selected;
		M3Shape.Apply(img, M3Shape.ShapeMode.Pill);
		Button b = rt.gameObject.AddComponent<Button>();
		b.targetGraphic = img;
		b.onClick.AddListener(onClick);
		rt.gameObject.AddComponent<M3PressMotion>();
		Text text = AchievementsPage.NewText("Label", rt, label, 36, filled ? t.Background : t.OnSelected, true, TextAnchor.MiddleCenter);
		AchievementsPage.Stretch(text.rectTransform, 16f, 16f, 0f, 0f);
		return rt;
	}

	private RectTransform IconButton(Transform parent, string glyph, UnityEngine.Events.UnityAction onClick)
	{
		RectTransform rt = AchievementsPage.NewRect("Close", parent);
		rt.sizeDelta = new Vector2(132f, 132f);
		Image img = rt.gameObject.AddComponent<Image>();
		img.color = new Color(t.OnBackground.r, t.OnBackground.g, t.OnBackground.b, 0.08f);
		M3Shape.Apply(img, M3Shape.ShapeMode.Pill);
		Button b = rt.gameObject.AddComponent<Button>();
		b.targetGraphic = img;
		b.onClick.AddListener(onClick);
		rt.gameObject.AddComponent<M3PressMotion>();
		Text g = AchievementsPage.NewGlyph(rt, glyph, 64, t.OnBackground);
		AchievementsPage.Stretch(g.rectTransform);
		return rt;
	}

	private static string Money(double v)
	{
		return ((long)System.Math.Round(v)).ToString("N0");
	}

	private static string Price(double p)
	{
		return p >= 1000 ? p.ToString("N0") : p.ToString("N2");
	}
}
