using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// School > Grades & Trades: the report card (GPA per stage and every school year), the student
// loan, and trade school / apprenticeship programmes. Built in code with the trophy page's helpers.
public class EducationPlusPage : MonoBehaviour
{
	private const string CloseGlyph = "";   // close
	private const string EntryGlyph = "";   // school
	private const float ListTop = AchievementsPage.BarHeight + 20f;

	private static EducationPlusPage open;

	private AchievementsPage.Theme t;
	private RectTransform content;

	// Adds a "Grades & Trades" button to the School tab (a clone of "Go Back To University").
	public static void InstallEntry()
	{
		GameObject canvas = GameObject.Find("Canvas");
		Transform uni = canvas != null ? canvas.transform.Find("Education Page/Tab1/Go Back To University") : null;
		if (uni == null || uni.parent.Find("Grades & Trades") != null)
		{
			return;
		}
		GameObject clone = Object.Instantiate(uni.gameObject, uni.parent, false);
		clone.name = "Grades & Trades";
		clone.transform.SetSiblingIndex(uni.GetSiblingIndex() + 1);
		Button button = clone.GetComponent<Button>();
		if (button != null)
		{
			button.onClick = new Button.ButtonClickedEvent();
			button.onClick.AddListener(Show);
			button.interactable = true;
		}
		foreach (Text text in clone.GetComponentsInChildren<Text>(true))
		{
			if (text.font != M3Icon.IconFont)
			{
				text.text = "Grades & Trades";
				break;
			}
		}
		Transform iconT = clone.transform.Find("Image");
		M3Icon icon = iconT != null ? iconT.GetComponent<M3Icon>() : null;
		if (icon != null)
		{
			M3Icon.Apply(iconT.GetComponent<Image>(), icon.Tint, EntryGlyph);
		}
		// The game toggles the original's interactability; this one is always available.
		clone.AddComponent<KeepInteractable>();
	}

	private class KeepInteractable : MonoBehaviour
	{
		private void LateUpdate()
		{
			Button b = GetComponent<Button>();
			if (b != null && !b.interactable) b.interactable = true;
		}
	}

	public static void Show()
	{
		Transform canvas = AchievementsPage.FindCanvas();
		if (canvas == null || You.instance == null)
		{
			return;
		}
		if (open != null)
		{
			Destroy(open.gameObject);
		}
		RectTransform root = AchievementsPage.NewRect("EducationPlusPage", canvas);
		AchievementsPage.Stretch(root, 0f, 0f, M3ScreenFit.BottomInset, M3ScreenFit.TopInset);
		root.SetAsLastSibling();
		open = root.gameObject.AddComponent<EducationPlusPage>();
		open.Build();
		root.gameObject.AddComponent<M3EnterMotion>().FromScale = 0.975f;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Destroy(gameObject);
		}
	}

	private void OnDestroy()
	{
		if (open == this)
		{
			open = null;
		}
	}

	private void Build()
	{
		t = AchievementsPage.CurrentTheme();
		gameObject.AddComponent<Image>().color = t.Background;

		RectTransform bar = AchievementsPage.NewRect("Bar", transform);
		bar.anchorMin = new Vector2(0f, 1f);
		bar.anchorMax = new Vector2(1f, 1f);
		bar.pivot = new Vector2(0.5f, 1f);
		bar.sizeDelta = new Vector2(0f, AchievementsPage.BarHeight);
		Text title = AchievementsPage.NewText("Title", bar, "Grades & Trades", 60, t.OnBackground, true, TextAnchor.MiddleLeft);
		AchievementsPage.Stretch(title.rectTransform, AchievementsPage.Margin + 8f, 180f, 0f, 0f);
		RectTransform close = AchievementsPage.NewRect("Close", bar);
		close.anchorMin = close.anchorMax = new Vector2(1f, 0.5f);
		close.pivot = new Vector2(1f, 0.5f);
		close.sizeDelta = new Vector2(132f, 132f);
		close.anchoredPosition = new Vector2(-AchievementsPage.Margin + 12f, 0f);
		Image closeImg = close.gameObject.AddComponent<Image>();
		closeImg.color = new Color(t.OnBackground.r, t.OnBackground.g, t.OnBackground.b, 0.08f);
		M3Shape.Apply(closeImg, M3Shape.ShapeMode.Pill);
		Button closeButton = close.gameObject.AddComponent<Button>();
		closeButton.targetGraphic = closeImg;
		closeButton.onClick.AddListener(() => Destroy(gameObject));
		close.gameObject.AddComponent<M3PressMotion>();
		AchievementsPage.Stretch(AchievementsPage.NewGlyph(close, CloseGlyph, 64, t.OnBackground).rectTransform);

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
			old.SetActive(false);
			Destroy(old);
		}
		EduRecord d = EducationPlus.Data;

		// ---- Report card ----
		AchievementsPage.SectionHeader(content, "Report card", t);
		if (!EducationPlus.HasRecord())
		{
			Info("No reports yet. You get a report card every year you're at school, college, university or trade school.");
		}
		else
		{
			float gpa = EducationPlus.Gpa();
			RectTransform head = AchievementsPage.Card(content, "GPA", 196f, t);
			Text big = AchievementsPage.NewText("GPA", head, gpa.ToString("0.00"), 84, t.Accent, true, TextAnchor.MiddleLeft);
			AchievementsPage.Stretch(big.rectTransform, 44f, 600f, 0f, 0f);
			string stages = "";
			foreach (string s in new[] { "School", "College", "University", EducationPlus.TradeSchool })
			{
				if (!EducationPlus.HasRecord(s)) continue;
				stages += (stages.Length > 0 ? "\n" : "") + s + "  ·  " + EducationPlus.Gpa(s).ToString("0.0");
			}
			Text by = AchievementsPage.NewText("Stages", head, "Overall GPA\n" + stages, 32, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
			AchievementsPage.Stretch(by.rectTransform, 330f, 40f, 0f, 0f);

			// Newest first, a compact row per year.
			List<EduYear> years = d.years;
			for (int i = years.Count - 1; i >= 0 && i >= years.Count - 12; i--)
			{
				EduYear y = years[i];
				Row(y.stage + ", age " + y.age, y.year + "  ·  score " + y.score, EducationPlus.Letter(y.score));
			}
		}

		// ---- Student loan ----
		if (d.loanBalance > 0 || d.studentLoan || d.scholarship > 0)
		{
			AchievementsPage.SectionHeader(content, "University fees", t);
			if (d.scholarship > 0)
			{
				Info("Scholarship: " + d.scholarship + "% of your university fees.");
			}
			if (d.loanBalance > 0)
			{
				int monthly = EducationPlus.LoanMonthlyRepayment();
				string repay = monthly > 0 ? "Repaying " + monthly.ToString("N0") + " a month from your salary."
					: "No repayments until you earn over " + EducationPlus.LoanThreshold().ToString("N0") + " a year.";
				RectTransform card = Row("Student loan", "Owed " + d.loanBalance.ToString("N0") + "\n" + repay, null);
				Button pay = Pill(card, "Pay off", () => { if (EducationPlus.PayOffLoan()) Populate(); });
				RectTransform pr = (RectTransform)pay.transform;
				pr.anchorMin = pr.anchorMax = new Vector2(1f, 0.5f);
				pr.pivot = new Vector2(1f, 0.5f);
				pr.sizeDelta = new Vector2(200f, 100f);
				pr.anchoredPosition = new Vector2(-32f, 0f);
				Info("Loans gain 3% interest a year. Anything left after 30 years is written off.");
			}
		}

		// ---- Trades ----
		AchievementsPage.SectionHeader(content, "Trades & apprenticeships", t);
		if (d.program.Length > 0)
		{
			EducationPlus.Trade cur = EducationPlus.TradeNamed(d.program);
			Row((d.programType == EducationPlus.TradeSchool ? "Studying " : "Apprentice in ") + d.program.ToLowerInvariant(),
				d.programYearsLeft + (d.programYearsLeft == 1 ? " year" : " years") + " to go" + (cur != null ? "  ·  then " + cur.Qualified.ToLowerInvariant() : ""), null);
		}
		if (d.certificates.Count > 0)
		{
			Info("Qualified in: " + string.Join(", ", d.certificates.ToArray()) + ".");
		}
		string reason = EducationPlus.CannotTrainReason();
		Info(reason ?? "Trade school: 2 years, paid fees. Apprenticeship: 3 years, paid a wage while you learn. Either way, trade jobs open up when you qualify.");
		foreach (EducationPlus.Trade tr in EducationPlus.Trades)
		{
			EducationPlus.Trade trade = tr;
			bool have = d.certificates.Contains(tr.Name);
			string detail = have ? "Qualified  ·  " + tr.Qualified
				: "School " + Economy.Price(tr.SchoolFee).ToString("N0") + "/yr  ·  Apprentice wage " + Economy.Price(tr.BaseWage).ToString("N0") + "/yr";
			bool canTrain = !have && reason == null;
			RectTransform card = Row(tr.Name, detail, null, canTrain ? 220f : 150f); // no button row: compact card
			if (!canTrain)
			{
				continue;
			}
			Button school = Pill(card, "School", () => { EducationPlus.EnrollTradeSchool(trade); Populate(); }, false);
			Button apprentice = Pill(card, "Apprentice", () => { EducationPlus.ApplyApprenticeship(trade); Populate(); }, true);
			Place(school, 1, 230f);
			Place(apprentice, 0, 260f);
		}
	}

	private void Place(Button b, int fromRight, float width)
	{
		RectTransform r = (RectTransform)b.transform;
		r.anchorMin = r.anchorMax = new Vector2(1f, 0f);
		r.pivot = new Vector2(1f, 0f);
		r.sizeDelta = new Vector2(width, 88f);
		r.anchoredPosition = new Vector2(-32f - fromRight * 280f, 24f);
	}

	private void Info(string text)
	{
		Text msg = AchievementsPage.NewText("Info", content, text, 32, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
		msg.horizontalOverflow = HorizontalWrapMode.Wrap;
		msg.gameObject.AddComponent<LayoutElement>().minHeight = 60f;
	}

	// A card with a title and a detail line; an optional grade badge at the right.
	private RectTransform Row(string title, string detail, string badge, float height = 168f)
	{
		RectTransform row = AchievementsPage.Card(content, title, height, t);
		bool tall = height > 180f;
		Text titleText = AchievementsPage.NewText("Title", row, title, 40, t.OnBackground, true, TextAnchor.UpperLeft);
		titleText.rectTransform.anchorMin = new Vector2(0f, 1f);
		titleText.rectTransform.anchorMax = new Vector2(1f, 1f);
		titleText.rectTransform.pivot = new Vector2(0.5f, 1f);
		titleText.rectTransform.offsetMin = new Vector2(40f, -76f);
		titleText.rectTransform.offsetMax = new Vector2(badge != null ? -200f : -40f, -24f);
		Text sub = AchievementsPage.NewText("Detail", row, detail, 30, t.OnBackgroundDim, false, TextAnchor.UpperLeft);
		sub.rectTransform.anchorMin = new Vector2(0f, 0f);
		sub.rectTransform.anchorMax = new Vector2(1f, 1f);
		sub.rectTransform.offsetMin = new Vector2(40f, tall ? 120f : 12f);
		sub.rectTransform.offsetMax = new Vector2(badge != null ? -200f : -40f, -82f);
		sub.horizontalOverflow = HorizontalWrapMode.Wrap;
		if (badge != null)
		{
			RectTransform b = AchievementsPage.NewRect("Grade", row);
			b.anchorMin = b.anchorMax = new Vector2(1f, 0.5f);
			b.pivot = new Vector2(1f, 0.5f);
			b.sizeDelta = new Vector2(112f, 112f);
			b.anchoredPosition = new Vector2(-36f, 0f);
			Image img = b.gameObject.AddComponent<Image>();
			img.sprite = M3Shape.Circle;
			img.preserveAspect = true;
			img.color = t.Selected;
			Text g = AchievementsPage.NewText("Letter", b, badge, 40, t.OnSelected, true, TextAnchor.MiddleCenter);
			AchievementsPage.Stretch(g.rectTransform);
		}
		return row;
	}

	private Button Pill(Transform parent, string label, UnityEngine.Events.UnityAction onClick, bool filled = true)
	{
		RectTransform rt = AchievementsPage.NewRect(label, parent);
		Image img = rt.gameObject.AddComponent<Image>();
		img.color = filled ? t.Accent : t.Selected;
		M3Shape.Apply(img, M3Shape.ShapeMode.Pill);
		Button b = rt.gameObject.AddComponent<Button>();
		b.targetGraphic = img;
		b.onClick.AddListener(onClick);
		rt.gameObject.AddComponent<M3PressMotion>();
		Text text = AchievementsPage.NewText("Label", rt, label, 34, filled ? t.Background : t.OnSelected, true, TextAnchor.MiddleCenter);
		AchievementsPage.Stretch(text.rectTransform, 12f, 12f, 0f, 0f);
		return b;
	}
}
