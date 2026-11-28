using System;
using UnityEngine;
using UnityEngine.UI;

// Save Game / Load Game slot picker: three slots showing who's in each (name, age, country, year,
// when saved). Saving over a different life asks for a second tap; empty slots can't be loaded.
public class SaveSlotsPage : MonoBehaviour
{
	private const string CloseGlyph = "";

	private static SaveSlotsPage open;

	private bool saving;
	private int armedSlot;
	private AchievementsPage.Theme t;
	private RectTransform list;

	public static void Show(bool saving)
	{
		Transform canvas = AchievementsPage.FindCanvas();
		if (canvas == null || SaveHandler.instance == null)
		{
			return;
		}
		if (open != null)
		{
			Destroy(open.gameObject);
		}
		RectTransform root = AchievementsPage.NewRect("SaveSlotsPage", canvas);
		AchievementsPage.Stretch(root, 0f, 0f, M3ScreenFit.BottomInset, M3ScreenFit.TopInset);
		root.SetAsLastSibling();
		open = root.gameObject.AddComponent<SaveSlotsPage>();
		open.saving = saving;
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
		Text title = AchievementsPage.NewText("Title", bar, saving ? "Save Game" : "Load Game", 60, t.OnBackground, true, TextAnchor.MiddleLeft);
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

		Text hint = AchievementsPage.NewText("Hint", transform, saving ? "Pick a slot to save this life to." : "Pick a life to continue.", 34, t.OnBackgroundDim, false, TextAnchor.MiddleLeft);
		AchievementsPage.TopBand(hint.rectTransform, AchievementsPage.BarHeight, 60f);

		list = AchievementsPage.NewRect("Slots", transform);
		list.anchorMin = new Vector2(0f, 1f);
		list.anchorMax = new Vector2(1f, 1f);
		list.pivot = new Vector2(0.5f, 1f);
		list.anchoredPosition = new Vector2(0f, -(AchievementsPage.BarHeight + 80f));
		list.sizeDelta = new Vector2(0f, 0f);
		VerticalLayoutGroup v = list.gameObject.AddComponent<VerticalLayoutGroup>();
		v.padding = new RectOffset((int)AchievementsPage.Margin, (int)AchievementsPage.Margin, 8, 8);
		v.spacing = 24f;
		v.childControlWidth = true;
		v.childControlHeight = true;
		v.childForceExpandWidth = true;
		v.childForceExpandHeight = false;
		list.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		Populate();
	}

	private void Populate()
	{
		for (int i = list.childCount - 1; i >= 0; i--)
		{
			GameObject old = list.GetChild(i).gameObject;
			old.SetActive(false);
			Destroy(old);
		}
		for (int slot = 1; slot <= SaveHandler.SlotCount; slot++)
		{
			SlotCard(slot);
		}
	}

	private void SlotCard(int slot)
	{
		SaveHandler sh = SaveHandler.instance;
		bool exists = sh.SlotExists(slot);
		SaveHandler.SlotMeta meta = exists ? sh.ReadMeta(slot) : null;
		bool current = slot == SaveHandler.CurrentSlot;
		bool usable = saving || exists;

		RectTransform card = AchievementsPage.NewRect("Slot" + slot, list);
		Image img = card.gameObject.AddComponent<Image>();
		img.color = current && saving ? t.Selected : t.Card;
		M3Surface.Apply(img, M3Shape.ShapeMode.Radius, 56f);
		LayoutElement le = card.gameObject.AddComponent<LayoutElement>();
		le.preferredHeight = 236f;
		le.minHeight = 236f;
		if (usable)
		{
			Button b = card.gameObject.AddComponent<Button>();
			b.targetGraphic = img;
			int s = slot;
			b.onClick.AddListener(() => Choose(s, meta));
			card.gameObject.AddComponent<M3PressMotion>();
		}
		CanvasGroup group = card.gameObject.AddComponent<CanvasGroup>();
		group.alpha = usable ? 1f : 0.45f;

		string head = "Slot " + slot + (current ? "  ·  Current" : "");
		Text h = AchievementsPage.NewText("Head", card, head, 32, t.Accent, true, TextAnchor.UpperLeft);
		AchievementsPage.Stretch(h.rectTransform, 44f, 44f, 150f, 30f);
		string who;
		string detail;
		if (!exists)
		{
			who = "Empty";
			detail = saving ? "Save here" : "Nothing saved yet";
		}
		else if (meta == null)
		{
			who = "Saved life";
			detail = "Details unavailable";
		}
		else
		{
			who = meta.name + ", " + meta.age;
			string when = new DateTime(meta.savedUtcTicks, DateTimeKind.Utc).ToLocalTime().ToString("d MMM yyyy, HH:mm");
			detail = meta.country + "  ·  " + meta.year + "  ·  saved " + when;
		}
		if (armedSlot == slot)
		{
			detail = "Tap again to replace this life with your current one";
		}
		Text w = AchievementsPage.NewText("Who", card, who, 44, t.OnBackground, true, TextAnchor.MiddleLeft);
		AchievementsPage.Stretch(w.rectTransform, 44f, 44f, 78f, 84f);
		Text d = AchievementsPage.NewText("Detail", card, detail, 30, armedSlot == slot ? t.Accent : t.OnBackgroundDim, false, TextAnchor.LowerLeft);
		AchievementsPage.Stretch(d.rectTransform, 44f, 44f, 30f, 150f);
	}

	private void Choose(int slot, SaveHandler.SlotMeta meta)
	{
		SaveHandler sh = SaveHandler.instance;
		if (!saving)
		{
			Destroy(gameObject);
			sh.LoadSlot(slot);
			return;
		}
		// Overwriting a different life needs a second tap.
		bool otherLife = meta != null && You.instance != null && meta.name != You.instance.fullName;
		if (otherLife && armedSlot != slot)
		{
			armedSlot = slot;
			Populate();
			return;
		}
		Destroy(gameObject);
		sh.SaveToSlot(slot);
	}
}
