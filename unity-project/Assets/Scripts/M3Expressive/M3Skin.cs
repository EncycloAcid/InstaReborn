using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

// Material 3 Expressive skin for InstLife. Purely visual: shapes, colour roles, motion and type
// emphasis layered over the existing UI. Game logic is untouched. Called by ColourSchemeManager
// right after it applies a colour scheme; only active for the "M3 Expressive" schemes.
public static class M3Skin
{
	// Corner radii in canvas reference pixels (1080 px wide reference, ~2.6 px per dp).
	private const float CardRadius = 72f;   // ~28dp: cards, dialogs
	private const int DialogPad = 20;       // dialog content side padding (dialog units, ~19dp)
	private const float FieldRadius = 40f;  // ~16dp: text fields, dropdowns, text boxes
	private const float ItemGap = 4f;       // vertical inset per stacked item, ~3dp gap between pills

	private static readonly HashSet<string> RectSprites = new HashSet<string> { "UISprite", "Background", "InputFieldBackground" };

	public static bool Active { get; private set; }

	// The palette of the scheme in use (null for the classic schemes).
	public static M3Palette Current { get; private set; }

	public static void OnSchemeApplied(ColourSchemeManager mgr, ColourSchemeManager.ColourScheme cs)
	{
		StripAdLabels();
		Active = cs != null && M3Palette.IsM3(cs.schemeName);
		M3ScreenFit.NavExtra = Active ? M3NavIndicator.LabelSpace : 0f; // labelled M3 nav bar is taller
		M3ScreenFit.NavAtBottom = Active; // M3 Expressive floating nav bar at the bottom
		M3ScreenFit.Install(FindCanvas(mgr));
		if (!Active || mgr == null)
		{
			M3ScreenFit.SetBackdrop(FindCanvas(mgr), null);
			M3EventsFeed.Uninstall();
			return;
		}
		M3Palette p = M3Palette.For(cs.schemeName);
		M3ScreenFit.SetBackdrop(FindCanvas(mgr), p.Surface);
		Current = p;
		Font emphasis = FindFont("Semibold") ?? FindFont("Bold");
		Transform canvas = FindCanvas(mgr);
		HashSet<Button> handled = new HashSet<Button>();
		List<Button> listButtons = new List<Button>();

		HashSet<Button> themed = new HashSet<Button>();
		AddAll(themed, mgr.Buttons);
		AddAll(themed, mgr.listTabs);
		AddAll(themed, mgr.activeTabs);
		HashSet<Button> tabs = new HashSet<Button>();
		AddAll(tabs, mgr.listTabs);
		HashSet<Button> activeTabs = new HashSet<Button>();
		AddAll(activeTabs, mgr.activeTabs);
		foreach (ApplyTheme at in All<ApplyTheme>())
		{
			if (at.UIType == ApplyTheme._UIType.Button || at.UIType == ApplyTheme._UIType.ListTab || at.UIType == ApplyTheme._UIType.ActiveTab)
			{
				Button b = at.GetComponent<Button>();
				if (b != null)
				{
					themed.Add(b);
					if (at.UIType == ApplyTheme._UIType.ListTab) tabs.Add(b);
					if (at.UIType == ApplyTheme._UIType.ActiveTab) activeTabs.Add(b);
				}
			}
		}

		StyleNavBar(canvas, p, handled);
		StyleTabs(p);
		StyleDialogs(p, emphasis, handled);
		StyleHero(canvas, p, emphasis, handled);

		// Every remaining rectangle-backed button becomes a pill with spring press + shape morph.
		foreach (Button b in All<Button>())
		{
			if (handled.Contains(b))
			{
				continue;
			}
			Image img = b.targetGraphic as Image ?? b.GetComponent<Image>();
			if (!IsRect(img))
			{
				continue;
			}
			bool tinted = b.targetGraphic == img;
			M3Surface.Apply(img, M3Shape.ShapeMode.Pill, 0f, ItemGap);
			EmphasiseLabels(b, emphasis);
			if (themed.Contains(b))
			{
				if (tinted)
				{
					img.color = Color.white; // scheme colour comes through the button's colour tint
				}
				else
				{
					// No tint target: the image colour itself is the fill, so give it the M3 role colour.
					img.color = activeTabs.Contains(b) ? cs.TabSelected : tabs.Contains(b) ? cs.TabBackground : cs.NormalButton;
				}
			}
			AddPress(b.gameObject);
			listButtons.Add(b);
		}

		ShapeAll(mgr.Panels, M3Shape.ShapeMode.Radius, CardRadius);
		ShapeAll(mgr.textboxes, M3Shape.ShapeMode.Radius, FieldRadius);
		ShapeAll(mgr.ProgressbarBackgrounds, M3Shape.ShapeMode.Pill, 0f);
		ShapeAll(mgr.Progressbars, M3Shape.ShapeMode.Pill, 0f);
		foreach (ApplyTheme at in All<ApplyTheme>())
		{
			Image img = at.GetComponent<Image>();
			switch (at.UIType)
			{
				case ApplyTheme._UIType.Panel:
					ShapeOne(img, M3Shape.ShapeMode.Radius, CardRadius);
					break;
				case ApplyTheme._UIType.Textbox:
					ShapeOne(img, M3Shape.ShapeMode.Radius, FieldRadius);
					break;
				case ApplyTheme._UIType.ProgressbarBackground:
				case ApplyTheme._UIType.Progressbar:
					ShapeOne(img, M3Shape.ShapeMode.Pill, 0f);
					break;
			}
		}
		foreach (InputField f in All<InputField>())
		{
			ShapeOne(f.targetGraphic as Image ?? f.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
		}
		foreach (Dropdown d in All<Dropdown>())
		{
			ShapeOne(d.targetGraphic as Image ?? d.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			StyleDropdown(d, p);
		}
		foreach (Scrollbar s in All<Scrollbar>())
		{
			ShapeOne(s.targetGraphic as Image, M3Shape.ShapeMode.Pill, 0f);
			ShapeOne(s.GetComponent<Image>(), M3Shape.ShapeMode.Pill, 0f);
		}
		foreach (Progressbar bar in All<Progressbar>())
		{
			// M3 Expressive wavy progress indicator over the original bar.
			M3WavyProgress.Install(bar, p.Primary, p.SecondaryContainer, p.OnSurfaceVariant);
		}

		// List rows become rounded tiles; the list's own highlight/selection colours carry over.
		foreach (ListViewItem row in All<ListViewItem>())
		{
			Image bg = row.GetComponent<Image>();
			if (IsRect(bg))
			{
				M3Surface.Apply(bg, M3Shape.ShapeMode.Radius, FieldRadius, ItemGap * 0.75f);
			}
		}
		// Divider lines in the M3 outline-variant colour.
		foreach (Image img in All<Image>())
		{
			if (img.sprite != null && img.sprite.name == "ui-separator")
			{
				img.color = p.OutlineVariant;
			}
		}
		StyleIcons(canvas, p);
		foreach (Button b in listButtons)
		{
			M3Widened.Widen(b, canvas);
			ListRow(b, p);
			ApplyRole(b, p);
			if (b.GetComponent<M3DisabledFade>() == null)
			{
				b.gameObject.AddComponent<M3DisabledFade>();
			}
			if (b.GetComponent<M3DisabledHint>() == null)
			{
				b.gameObject.AddComponent<M3DisabledHint>();
			}
		}
		GroupLists(listButtons);
		StyleSwitches(p);
		StyleSliders(p);
		EmphasizeHeadings(FindFont("Bold"));
		StyleScrollbars(p);
		StyleLists(p);
		ContainerRows(canvas);
		StyleEventsLog();
		M3EventsFeed.Install(p);
		CleanBackgrounds();
		ClearPageCards(canvas, cs);
		ClearDefaultGreyPanels(canvas);
		CoverPanels(canvas, p);
		foreach (InputField f in All<InputField>())
		{
			StyleInput(f, p);
		}
		AddPageMotion(canvas);
		// Last: re-rasterise text that sits in the old 2x-2.5x scaled containers at full resolution.
		HashSet<Text> keep = new HashSet<Text>();
		foreach (Changelog c in All<Changelog>())
		{
			if (c.changelogLocation != null) keep.Add(c.changelogLocation); // sizes itself from fontSize
		}
		M3SharpText.SharpenAll(canvas, All<Text>(), keep);
	}

	// M3 label emphasis: medium-weight button labels that shrink to fit instead of overflowing.
	private static void EmphasiseLabels(Button b, Font emphasis)
	{
		foreach (Text t in b.GetComponentsInChildren<Text>(true))
		{
			if (t.font == M3Icon.IconFont)
			{
				continue;
			}
			if (t.text != null && t.text != t.text.Trim())
			{
				t.text = t.text.Trim(); // some labels end with a stray "\n", which wrapped and shrank them
			}
			if (emphasis != null)
			{
				t.font = emphasis;
			}
			if (!t.resizeTextForBestFit)
			{
				t.resizeTextMaxSize = t.fontSize;
				t.resizeTextMinSize = Mathf.Max(8, Mathf.RoundToInt(t.fontSize * 0.7f));
				t.resizeTextForBestFit = true;
			}
		}
	}

	private static void StyleNavBar(Transform canvas, M3Palette p, HashSet<Button> handled)
	{
		Transform nav = canvas != null ? canvas.Find("NavBar") : null;
		if (nav == null)
		{
			return;
		}
		foreach (Button b in nav.GetComponentsInChildren<Button>(true))
		{
			handled.Add(b);
			ColorBlock cb = b.colors;
			cb.normalColor = Color.white;
			cb.highlightedColor = Color.white;
			cb.selectedColor = Color.white;
			cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
			b.colors = cb;
			AddPress(b.gameObject);
		}
		FloatingNavSurface(nav.GetComponent<Image>(), p);
		M3NavIndicator indicator = nav.GetComponent<M3NavIndicator>() ?? nav.gameObject.AddComponent<M3NavIndicator>();
		indicator.Setup(canvas, p);
	}

	// Dialog surfaces: 28dp container, on-surface text, tonal pill buttons, bouncy pop-in.
	private static void StyleDialogs(M3Palette p, Font emphasis, HashSet<Button> handled)
	{
		foreach (Dialog dialog in All<Dialog>())
		{
			// M3 dialogs keep their content ~24dp in from the edges; the game's content column had
			// 5 units, so labels sat against the rounded edge.
			Transform content = dialog.transform.Find("Content");
			HorizontalOrVerticalLayoutGroup column = content != null ? content.GetComponent<HorizontalOrVerticalLayoutGroup>() : null;
			if (column != null && column.childControlWidth && column.padding.left < DialogPad)
			{
				column.padding = new RectOffset(DialogPad, DialogPad, column.padding.top, column.padding.bottom);
			}
			Image window = dialog.GetComponent<Image>();
			if (IsRect(window))
			{
				M3Surface.Apply(window, M3Shape.ShapeMode.Radius, CardRadius);
				window.color = p.SurfaceContainerHigh;
			}
			foreach (Text t in dialog.GetComponentsInChildren<Text>(true))
			{
				bool inButton = t.GetComponentInParent<Button>(true) != null;
				bool title = !inButton && t.transform.parent != null && t.transform.parent.name == "Header";
				if (inButton)
				{
					t.color = p.OnSecondaryContainer;
					if (emphasis != null) t.font = emphasis;
				}
				else if (title)
				{
					t.color = p.OnSurface;
					if (emphasis != null) t.font = emphasis;
				}
				else
				{
					t.color = p.OnSurfaceVariant;
				}
			}
			foreach (Button b in dialog.GetComponentsInChildren<Button>(true))
			{
				handled.Add(b);
				Image img = b.targetGraphic as Image;
				if (!IsRect(img))
				{
					img = null;
					foreach (Image child in b.GetComponentsInChildren<Image>(true))
					{
						if (IsRect(child))
						{
							img = child;
							break;
						}
					}
				}
				if (img != null)
				{
					M3Surface.Apply(img, M3Shape.ShapeMode.Pill);
					img.color = p.SecondaryContainer;
				}
				ColorBlock cb = b.colors;
				cb.normalColor = Color.white;
				cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
				cb.selectedColor = Color.white;
				cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
				b.colors = cb;
				AddPress(b.gameObject);
			}
			M3EnterMotion enter = dialog.GetComponent<M3EnterMotion>() ?? dialog.gameObject.AddComponent<M3EnterMotion>();
			enter.FromScale = 0.86f;
			enter.Bouncy = true;
		}
	}

	// The "Age!" button is the game's primary action: primary-filled hero pill.
	private static void StyleHero(Transform canvas, M3Palette p, Font emphasis, HashSet<Button> handled)
	{
		foreach (Button b in All<Button>())
		{
			if (b.name != "Age Button")
			{
				continue;
			}
			handled.Add(b);
			Image img = b.targetGraphic as Image ?? b.GetComponent<Image>();
			if (IsRect(img))
			{
				// M3 Expressive large extended FAB: a rounded square shape, not a pill.
				M3Shape.Apply(img, M3Shape.ShapeMode.Radius, 52f);
				img.color = Color.white;
			}
			Color primary = p.Primary;
			ColorBlock cb = b.colors;
			cb.normalColor = primary;
			cb.highlightedColor = Color.Lerp(primary, p.OnPrimary, 0.08f);
			cb.selectedColor = primary;
			cb.pressedColor = Color.Lerp(primary, p.OnPrimary, 0.18f);
			b.colors = cb;
			foreach (Text t in b.GetComponentsInChildren<Text>(true))
			{
				t.color = p.OnPrimary;
				if (emphasis != null) t.font = emphasis;
			}
			M3PressMotion press = AddPress(b.gameObject);
			press.PressedScale = 0.92f;
			press.PressedMorph = 0.45f;
			RectTransform hero = (RectTransform)b.transform;
			SizeHero(hero, hero.parent != null ? hero.parent.Find("EventsLog2") as RectTransform : null);
			RectTransform heroIcon = hero.Find("AgeButtonImage") as RectTransform;
			if (heroIcon != null)
			{
				heroIcon.anchoredPosition = new Vector2(-96f, heroIcon.anchoredPosition.y); // beside "Age!", not at the far left
			}
		}
	}

	// M3 primary action size: ~50dp tall (was ~34dp) and exactly as wide as the events card above it.
	private const float HeroHeight = 132f;
	private const float HeroBottom = 60f;
	private const float HeroGap = 36f;
	private const float LifeSide = 40f; // ~16dp

	private static void SizeHero(RectTransform hero, RectTransform card)
	{
		// Only once M3ScreenFit has pinned the button to the bottom and stretched the card.
		if (hero == null || card == null || hero.anchorMin.y != 0f || hero.anchorMax.y != 0f || card.anchorMin.y != 0f || card.anchorMax.y != 1f)
		{
			return;
		}
		// Full width with M3 side margins (the old card kept ~90 units a side).
		card.anchorMin = new Vector2(0f, card.anchorMin.y);
		card.anchorMax = new Vector2(1f, card.anchorMax.y);
		card.offsetMin = new Vector2(LifeSide, card.offsetMin.y);
		card.offsetMax = new Vector2(-LifeSide, card.offsetMax.y);
		hero.anchorMin = new Vector2(card.anchorMin.x, 0f);
		hero.anchorMax = new Vector2(card.anchorMax.x, 0f);
		hero.offsetMin = new Vector2(card.offsetMin.x, HeroBottom);
		hero.offsetMax = new Vector2(card.offsetMax.x, HeroBottom + HeroHeight);
		card.offsetMin = new Vector2(card.offsetMin.x, HeroBottom + HeroHeight + HeroGap);
	}

	// M3 list row: wide buttons with a leading icon get a left-aligned label right after the icon
	// (the original centred the label while the icon sat at the far left, which looked unbalanced).
	private static void ListRow(Button b, M3Palette p)
	{
		RectTransform br = (RectTransform)b.transform;
		float w = br.rect.width;
		if (w < 300f)
		{
			return;
		}
		RectTransform icon = null;
		foreach (Transform c in b.transform)
		{
			if (c.GetComponent<M3Icon>() != null)
			{
				icon = (RectTransform)c;
				break;
			}
		}
		if (icon == null || icon.anchorMin != new Vector2(0.5f, 0.5f) || icon.anchorMax != new Vector2(0.5f, 0.5f) || icon.anchoredPosition.x > -w * 0.2f)
		{
			return;
		}
		// Expressive icon badge: the icon sits on a tinted "cookie" shape from the M3 shape library.
		float badge = Mathf.Min(icon.rect.height * icon.localScale.y * 1.5f, br.rect.height - 14f);
		Transform existing = b.transform.Find("M3IconBadge");
		RectTransform br2 = existing != null ? (RectTransform)existing : null;
		if (br2 == null)
		{
			GameObject bg = new GameObject("M3IconBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			bg.layer = b.gameObject.layer;
			bg.GetComponent<LayoutElement>().ignoreLayout = true;
			br2 = (RectTransform)bg.transform;
			br2.SetParent(b.transform, false);
			br2.SetSiblingIndex(icon.GetSiblingIndex());
		}
		br2.anchorMin = br2.anchorMax = new Vector2(0.5f, 0.5f);
		br2.sizeDelta = new Vector2(badge, badge);
		br2.anchoredPosition = icon.anchoredPosition;
		Image badgeImg = br2.GetComponent<Image>();
		badgeImg.sprite = M3Shape.Cookie;
		badgeImg.type = Image.Type.Simple;
		badgeImg.preserveAspect = true;
		badgeImg.raycastTarget = false;
		badgeImg.color = p.SecondaryContainer;
		M3Icon iconComp = icon.GetComponent<M3Icon>();
		if (iconComp != null)
		{
			iconComp.SetColor(p.OnSecondaryContainer);
		}
		float left = w * 0.5f + icon.anchoredPosition.x + badge * 0.5f + 26f;
		foreach (Transform c in b.transform)
		{
			Text t = c.GetComponent<Text>();
			if (t == null || t.font == M3Icon.IconFont)
			{
				continue;
			}
			RectTransform tr = t.rectTransform;
			if (tr.anchorMin != Vector2.zero || tr.anchorMax != Vector2.one)
			{
				continue;
			}
			M3SharpText.Unfit(tr); // sharpened on an earlier pass: work in its on-screen box
			tr.offsetMin = new Vector2(left, tr.offsetMin.y);
			tr.offsetMax = new Vector2(-36f, tr.offsetMax.y);
			M3SharpText.Refit(tr);
			t.alignment = TextAnchor.MiddleLeft;
		}
	}

	// Settings toggles become M3 switches.
	private static void StyleSwitches(M3Palette p)
	{
		foreach (Toggle t in All<Toggle>())
		{
			// Dialog checkboxes and dropdown list items keep their own look.
			if (t.GetComponentInParent<Dialog>(true) == null && t.GetComponentInParent<Dropdown>(true) == null)
			{
				M3Switch.Install(t, p);
			}
		}
	}

	// M3 Expressive sliders: thick rounded track (secondary container), primary active part and a
	// slim upright handle that stands proud of the track.
	private static void StyleSliders(M3Palette p)
	{
		foreach (Slider s in All<Slider>())
		{
			Transform bg = s.transform.Find("Background");
			if (bg != null && bg.GetComponent<Image>() != null)
			{
				RectTransform r = (RectTransform)bg;
				r.anchorMin = new Vector2(r.anchorMin.x, 0.12f);
				r.anchorMax = new Vector2(r.anchorMax.x, 0.88f);
				Image i = bg.GetComponent<Image>();
				M3Shape.Apply(i, M3Shape.ShapeMode.Pill);
				i.color = p.SecondaryContainer;
			}
			if (s.fillRect != null)
			{
				RectTransform area = s.fillRect.parent as RectTransform;
				if (area != null && area != (RectTransform)s.transform)
				{
					area.anchorMin = new Vector2(area.anchorMin.x, 0.12f);
					area.anchorMax = new Vector2(area.anchorMax.x, 0.88f);
				}
				Image f = s.fillRect.GetComponent<Image>();
				if (f != null)
				{
					M3Shape.Apply(f, M3Shape.ShapeMode.Pill);
					f.color = p.Primary;
				}
			}
			if (s.handleRect != null)
			{
				s.handleRect.anchorMin = new Vector2(s.handleRect.anchorMin.x, -0.35f);
				s.handleRect.anchorMax = new Vector2(s.handleRect.anchorMax.x, 1.35f);
				s.handleRect.sizeDelta = new Vector2(6f, 0f);
				Image h = s.handleRect.GetComponent<Image>();
				if (h != null)
				{
					M3Shape.Apply(h, M3Shape.ShapeMode.Pill);
					h.color = p.Primary;
				}
			}
			ColorBlock cb = s.colors;
			cb.normalColor = Color.white;
			cb.highlightedColor = Color.white;
			cb.selectedColor = Color.white;
			cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
			cb.colorMultiplier = 1f;
			s.colors = cb;
		}
	}

	// M3 Expressive emphasized type: large standalone headings ("You have no job!", "Your Finance",
	// page titles) use the heavier weight. Body text, buttons, lists and dialogs are left alone.
	private static void EmphasizeHeadings(Font bold)
	{
		if (bold == null)
		{
			return;
		}
		foreach (Text t in All<Text>())
		{
			if (t.font == M3Icon.IconFont || t.font == bold)
			{
				continue;
			}
			if (t.GetComponentInParent<Selectable>(true) != null || t.GetComponentInParent<Dialog>(true) != null
				|| t.GetComponentInParent<Progressbar>(true) != null || t.GetComponentInParent<ScrollRect>(true) != null)
			{
				continue;
			}
			float visual = t.fontSize / Mathf.Max(0.0001f, M3Shape.RefToLocal(t));
			if (visual >= 50f)
			{
				t.font = bold;
			}
		}
	}

	// M3 Expressive connected lists: buttons stacked directly on top of each other (same parent,
	// same column, small gaps) become one group - large outer corners, small corners between items.
	private const float GroupRadius = 44f;

	private static void GroupLists(List<Button> buttons)
	{
		Dictionary<Transform, List<RectTransform>> byParent = new Dictionary<Transform, List<RectTransform>>();
		foreach (Button b in buttons)
		{
			if (b == null || !b.gameObject.activeSelf || b.transform.parent == null)
			{
				continue;
			}
			M3Role role = b.GetComponent<M3Role>();
			if (role != null && role.Quiet)
			{
				continue; // text buttons sit outside groups
			}
			List<RectTransform> list;
			if (!byParent.TryGetValue(b.transform.parent, out list))
			{
				byParent[b.transform.parent] = list = new List<RectTransform>();
			}
			list.Add((RectTransform)b.transform);
		}
		foreach (List<RectTransform> siblings in byParent.Values)
		{
			// Columns (x position), then top to bottom.
			siblings.Sort((a, c) =>
			{
				float dx = a.localPosition.x - c.localPosition.x;
				if (Mathf.Abs(dx) > 20f) return dx < 0f ? -1 : 1;
				return c.localPosition.y.CompareTo(a.localPosition.y);
			});
			List<RectTransform> run = new List<RectTransform>();
			for (int i = 0; i <= siblings.Count; i++)
			{
				RectTransform cur = i < siblings.Count ? siblings[i] : null;
				if (cur != null && run.Count > 0 && Joins(run[run.Count - 1], cur))
				{
					run.Add(cur);
					continue;
				}
				ShapeGroup(run);
				run.Clear();
				if (cur != null)
				{
					run.Add(cur);
				}
			}
		}
	}

	private static bool Joins(RectTransform above, RectTransform below)
	{
		Vector3 sa = above.localScale;
		Vector3 sb = below.localScale;
		float ha = above.rect.height * sa.y;
		float hb = below.rect.height * sb.y;
		if (Mathf.Abs(above.localPosition.x - below.localPosition.x) > 20f || Mathf.Abs(above.rect.width * sa.x - below.rect.width * sb.x) > 30f)
		{
			return false;
		}
		float gap = (above.localPosition.y - ha * above.pivot.y) - (below.localPosition.y + hb * (1f - below.pivot.y));
		return gap > -5f && gap < Mathf.Min(ha, hb) * 0.45f;
	}

	private static void ShapeGroup(List<RectTransform> run)
	{
		if (run.Count < 2)
		{
			return;
		}
		for (int i = 0; i < run.Count; i++)
		{
			M3Shape shape = M3Surface.ShapeOf(run[i].gameObject);
			if (shape == null)
			{
				continue;
			}
			M3Shape.ShapeMode mode = i == 0 ? M3Shape.ShapeMode.GroupTop : i == run.Count - 1 ? M3Shape.ShapeMode.GroupBottom : M3Shape.ShapeMode.GroupMiddle;
			shape.SetMode(mode, GroupRadius);
		}
	}

	// Colour by meaning (M3 emphasis): "Close"/"Cancel" become quiet text buttons in the primary
	// colour; destructive actions use the error container colours.
	private static readonly string[] Destructive =
	{
		"Quit Job", "Force Quit Job", "Dropout", "Abandon", "Kick Out", "Assault", "Leave Partner", "End Game",
		"Suicide", "Exit Game", "Disband", "AWOL", "Start a Riot", "Attempt to Escape", "Retire", "Divorce", "Break Up"
	};

	private static void ApplyRole(Button b, M3Palette p)
	{
		string label = LabelOf(b);
		if (string.IsNullOrEmpty(label))
		{
			return;
		}
		bool quiet = label.StartsWith("Close") || label == "Cancel" || label == "Back";
		bool danger = false;
		foreach (string d in Destructive)
		{
			danger |= label.StartsWith(d);
		}
		if (!quiet && !danger)
		{
			return;
		}
		// Quiet: transparent text button in the accent. Destructive: the normal tonal button with
		// error-coloured label and icon (a solid red container clashed with the rest of the UI).
		Color fill = new Color(1f, 1f, 1f, 0f);
		Color ink = quiet ? (Color)p.Primary : (Color)p.Error;
		M3Role role = b.GetComponent<M3Role>();
		if (role == null)
		{
			role = b.gameObject.AddComponent<M3Role>();
		}
		role.Fill = fill;
		role.Ink = ink;
		role.Quiet = quiet;
		Transform badgeT = b.transform.Find("M3IconBadge");
		if (badgeT != null && quiet)
		{
			badgeT.gameObject.SetActive(false); // text buttons stay flat
		}
		role.Apply();
	}

	// Paints a button for its role. Kept on the button so it can be re-applied after the game's own
	// ApplyTheme.Start, which resets button colours the first time a page opens.
	public static void PaintRole(Button b, Color fill, Color ink, bool quiet)
	{
		PaintInk(b, ink);
		if (!quiet)
		{
			return; // destructive keeps the normal button fill
		}
		Color overlay = new Color(ink.r, ink.g, ink.b, 0.12f);
		ColorBlock cb = b.colors;
		cb.normalColor = fill;
		cb.selectedColor = fill;
		cb.highlightedColor = overlay;
		cb.pressedColor = overlay;
		cb.colorMultiplier = 1f;
		b.colors = cb;
		Image img = b.targetGraphic as Image;
		if (img != null)
		{
			img.color = Color.white; // the colour block above is the fill
		}
	}

	private static void PaintInk(Button b, Color ink)
	{
		foreach (Text t in b.GetComponentsInChildren<Text>(true))
		{
			if (t.font != M3Icon.IconFont)
			{
				t.color = ink;
			}
		}
		foreach (M3Icon icon in b.GetComponentsInChildren<M3Icon>(true))
		{
			icon.SetColor(ink);
		}
	}

	// The floating nav bar: an elevated surface (lighter than the page) with large rounded corners.
	private static void FloatingNavSurface(Image bar, M3Palette p)
	{
		if (bar == null || !M3ScreenFit.NavAtBottom)
		{
			return;
		}
		M3Shape.Apply(bar, M3Shape.ShapeMode.Pill); // floating toolbar: fully rounded ends
		bar.color = p.SurfaceContainerHigh;
		// The old top bar's notch strip would show as a band inside the floating pill.
		Transform notch = bar.transform.Find("NotchBufferGFX");
		if (notch != null)
		{
			notch.gameObject.SetActive(false);
		}
	}

	// Called by ApplyTheme.Start (which runs when a page first opens, after this skin).
	public static void AfterApplyTheme(ApplyTheme at)
	{
		if (Active && Current != null && at.UIType == ApplyTheme._UIType.NavBar)
		{
			FloatingNavSurface(at.GetComponent<Image>(), Current); // ApplyTheme just reset its colour
		}
		M3EventsFeed.AfterApplyTheme(at);
		if (Active && Current != null && at.UIType == ApplyTheme._UIType.Dropdown)
		{
			StyleDropdown(at.GetComponent<Dropdown>(), Current); // ApplyTheme just reset its colours
		}
		if (Active && Current != null && (at.UIType == ApplyTheme._UIType.Textfield || at.UIType == ApplyTheme._UIType.Textbox))
		{
			StyleInput(at.GetComponent<InputField>(), Current);
		}
		if (Active && (at.UIType == ApplyTheme._UIType.Panel || at.GetComponent<M3ClearedCard>() != null))
		{
			// ApplyTheme just repainted it in the panel colour.
			Transform canvas = at.GetComponentInParent<Canvas>() != null ? at.GetComponentInParent<Canvas>().rootCanvas.transform : null;
			if (at.GetComponent<M3ClearedCard>() != null)
			{
				M3ClearedCard.Clear(at.GetComponent<Image>());
			}
			else if (canvas != null && OnNavPage(at.transform, canvas) && ColourSchemeManager.instance != null)
			{
				TryClearCard(at.GetComponent<Image>(), ColourSchemeManager.instance.selectedScheme.PanelBackground, canvas.lossyScale.x);
			}
		}
		M3Role role = at.GetComponent<M3Role>();
		if (role != null)
		{
			role.Apply();
		}
		if (!Active || at.UIType != ApplyTheme._UIType.Page)
		{
			return;
		}
		// A few inner boxes use the "Page" colour and drew a darker sharp-cornered rectangle on top
		// of their card. Listed by name: dialogs and covering panels use the same colour on purpose.
		if (System.Array.IndexOf(InnerBoxes, at.name) >= 0)
		{
			Image img = at.GetComponent<Image>();
			if (img != null)
			{
				img.color = new Color(0f, 0f, 0f, 0f);
			}
		}
	}

	// The pages drew their content on a big rounded "card" in the panel colour, a box inside the
	// page. M3 pages put content straight on the surface (like the Leisure screen), so those cards
	// take the page colour: the box disappears, but the card still covers anything beneath it.
	private static void ClearPageCards(Transform canvas, ColourSchemeManager.ColourScheme cs)
	{
		if (canvas == null || cs == null)
		{
			return;
		}
		float rootScale = canvas.lossyScale.x;
		// Cards blended earlier follow the new scheme's page colour.
		foreach (M3ClearedCard done in canvas.GetComponentsInChildren<M3ClearedCard>(true))
		{
			M3ClearedCard.Clear(done.GetComponent<Image>());
		}
		foreach (Transform page in canvas)
		{
			if (System.Array.IndexOf(M3ScreenFit.NavPages, page.name) < 0)
			{
				continue;
			}
			foreach (Image img in page.GetComponentsInChildren<Image>(true))
			{
				TryClearCard(img, cs.PanelBackground, rootScale);
			}
		}
	}

	// Text and number fields: M3 filled field colours (some spinners were solid black).
	private static void StyleInput(InputField f, M3Palette p)
	{
		if (f == null)
		{
			return;
		}
		if (f.targetGraphic != null)
		{
			f.targetGraphic.color = Color.white; // colour comes from the tint
		}
		ColorBlock cb = f.colors;
		cb.normalColor = p.SurfaceContainerHighest;
		cb.highlightedColor = Color.Lerp(p.SurfaceContainerHighest, p.OnSurface, 0.06f);
		cb.pressedColor = Color.Lerp(p.SurfaceContainerHighest, p.OnSurface, 0.1f);
		cb.selectedColor = Color.Lerp(p.SurfaceContainerHighest, p.Primary, 0.12f);
		cb.disabledColor = Color.Lerp(p.SurfaceContainerHighest, p.Surface, 0.5f);
		cb.colorMultiplier = 1f;
		f.colors = cb;
		if (f.textComponent != null)
		{
			f.textComponent.color = p.OnSurface;
		}
		Text hint = f.placeholder as Text;
		if (hint != null)
		{
			hint.color = p.OnSurfaceVariant;
		}
		f.selectionColor = new Color(p.Primary.r / 255f, p.Primary.g / 255f, p.Primary.b / 255f, 0.35f);
		f.caretColor = p.Primary;
		f.customCaretColor = true;
	}

	// Some panels were never themed by the game and kept Unity's default light grey (e.g. the
	// Settings > Settings card), which in the dark scheme put pale text on a light box. Paint those
	// in the page colour; they stay opaque, so anything they covered stays covered.
	private static void ClearDefaultGreyPanels(Transform canvas)
	{
		if (canvas == null)
		{
			return;
		}
		float rootScale = canvas.lossyScale.x;
		foreach (Image img in canvas.GetComponentsInChildren<Image>(true))
		{
			Mask mask = img.GetComponent<Mask>();
			if (img.GetComponent<ApplyTheme>() != null || img.GetComponent<Selectable>() != null || (mask != null && !mask.showMaskGraphic)
				|| img.name.StartsWith("M3") || img.GetComponentInParent<ListViewItem>(true) != null
				|| img.GetComponentInParent<Dialog>(true) != null || img.GetComponentInParent<Dropdown>(true) != null)
			{
				continue;
			}
			M3Surface ms = img.GetComponent<M3Surface>();
			Color c = ms != null && ms.Surface != null ? ms.Surface.color : img.color;
			// Untouched panels are a pure, light grey (no theme tint): Unity's default 0.878 or similar.
			// White with Unity's built-in grey "Background" sprite renders the same light grey.
			string sprite = img.sprite != null ? img.sprite.name : "";
			bool defaultSprite = sprite == "Background" || sprite == "UISprite" || sprite == "UIMask" || sprite == "";
			bool pureGrey = Mathf.Abs(c.r - c.g) < 0.01f && Mathf.Abs(c.g - c.b) < 0.01f && c.r >= 0.65f && c.a >= 0.99f
				&& (c.r <= 0.95f || defaultSprite);
			if (img.GetComponent<M3ClearedCard>() == null && !pureGrey)
			{
				continue;
			}
			float k = rootScale > 1e-6f ? Mathf.Abs(img.transform.lossyScale.x) / rootScale : 1f;
			Vector2 size = img.rectTransform.rect.size * k;
			if (size.x < 300f || size.y < 300f)
			{
				continue;
			}
			if (img.GetComponent<M3ClearedCard>() == null)
			{
				img.gameObject.AddComponent<M3ClearedCard>();
			}
			M3ClearedCard.Clear(img);
		}
	}

	// M3 menus: a tonal field with a muted arrow; the open list is a rounded surface with on-surface
	// items, a tinted highlight/selection and a primary check mark.
	private static void StyleDropdown(Dropdown d, M3Palette p)
	{
		if (d == null)
		{
			return;
		}
		Graphic field = d.targetGraphic;
		if (field != null)
		{
			field.color = Color.white; // the colour comes from the tint below
		}
		ColorBlock cb = d.colors;
		cb.normalColor = p.SurfaceContainerHighest;
		cb.highlightedColor = Color.Lerp(p.SurfaceContainerHighest, p.OnSurface, 0.08f);
		cb.pressedColor = Color.Lerp(p.SurfaceContainerHighest, p.OnSurface, 0.14f);
		cb.selectedColor = p.SurfaceContainerHighest;
		cb.disabledColor = Color.Lerp(p.SurfaceContainerHighest, p.Surface, 0.5f);
		cb.colorMultiplier = 1f;
		d.colors = cb;
		if (d.captionText != null)
		{
			d.captionText.color = p.OnSurface;
		}
		Transform arrow = d.transform.Find("Arrow");
		if (arrow != null && arrow.GetComponent<Image>() != null)
		{
			arrow.GetComponent<Image>().color = p.OnSurfaceVariant;
		}
		RectTransform tpl = d.template;
		if (tpl == null)
		{
			return;
		}
		Image list = tpl.GetComponent<Image>();
		if (list != null)
		{
			list.color = p.SurfaceContainerHigh;
			M3Shape.Apply(list, M3Shape.ShapeMode.Radius, FieldRadius);
		}
		if (d.itemText != null)
		{
			d.itemText.color = p.OnSurface;
		}
		foreach (Toggle item in tpl.GetComponentsInChildren<Toggle>(true))
		{
			if (item.targetGraphic != null)
			{
				item.targetGraphic.color = Color.white;
			}
			ColorBlock ic = item.colors;
			ic.normalColor = p.SurfaceContainerHigh;
			ic.highlightedColor = Color.Lerp(p.SurfaceContainerHigh, p.OnSurface, 0.08f);
			ic.pressedColor = p.SecondaryContainer;
			ic.selectedColor = p.SurfaceContainerHigh;
			ic.colorMultiplier = 1f;
			item.colors = ic;
			if (item.graphic != null)
			{
				item.graphic.color = p.Primary; // check mark
			}
		}
		foreach (Scrollbar sb in tpl.GetComponentsInChildren<Scrollbar>(true))
		{
			Image bar = sb.GetComponent<Image>();
			if (bar != null) bar.color = new Color(0f, 0f, 0f, 0f);
			if (sb.targetGraphic != null)
			{
				Color h = p.OnSurfaceVariant;
				h.a = 0.4f;
				sb.targetGraphic.color = h;
			}
		}
	}

	// A few dashboards (social media, beggar) are a 1080x1920 panel centred on the screen; on taller
	// phones the page underneath showed above and below them. Give them a full-screen backdrop.
	private static void CoverPanels(Transform canvas, M3Palette p)
	{
		RectTransform cr = canvas as RectTransform;
		if (cr == null)
		{
			return;
		}
		float rootScale = canvas.lossyScale.x;
		foreach (Transform t in canvas)
		{
			RectTransform r = t as RectTransform;
			if (r == null || r.anchorMin != r.anchorMax || t.name.StartsWith("M3") || t.GetComponent<Image>() == null)
			{
				continue;
			}
			float k = rootScale > 1e-6f ? Mathf.Abs(r.lossyScale.x) / rootScale : 1f;
			Vector2 visual = r.rect.size * k;
			if (k < 1e-4f || visual.x < cr.rect.width * 0.9f || visual.y < 1700f)
			{
				continue;
			}
			Transform existing = t.Find("M3PanelBackdrop");
			Image bg;
			if (existing == null)
			{
				GameObject go = new GameObject("M3PanelBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
				go.layer = t.gameObject.layer;
				go.GetComponent<LayoutElement>().ignoreLayout = true;
				RectTransform br = (RectTransform)go.transform;
				br.SetParent(t, false);
				br.SetAsFirstSibling();
				br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.5f);
				br.sizeDelta = new Vector2(cr.rect.width * 3f, cr.rect.height * 3f) / k; // well past every edge
				bg = go.GetComponent<Image>();
				bg.raycastTarget = true; // taps don't fall through to the page beneath
			}
			else
			{
				bg = existing.GetComponent<Image>();
			}
			bg.color = p.Surface;
		}
	}

	private static bool OnNavPage(Transform t, Transform canvas)
	{
		for (Transform p = t; p != null && p != canvas; p = p.parent)
		{
			if (p.parent == canvas)
			{
				return System.Array.IndexOf(M3ScreenFit.NavPages, p.name) >= 0;
			}
		}
		return false;
	}

	private static void TryClearCard(Image img, Color panel, float rootScale)
	{
		if (img == null || img.name.StartsWith("M3") || img.GetComponent<Mask>() != null
			|| img.GetComponent<Selectable>() != null || img.GetComponentInParent<ListViewItem>(true) != null)
		{
			return;
		}
		ApplyTheme at = img.GetComponent<ApplyTheme>();
		if (at != null && at.UIType != ApplyTheme._UIType.Panel)
		{
			return;
		}
		float k = rootScale > 1e-6f ? img.transform.lossyScale.x / rootScale : 1f;
		Vector2 size = img.rectTransform.rect.size * k;
		if (size.x < 700f || size.y < 450f)
		{
			return;
		}
		M3Surface ms = img.GetComponent<M3Surface>();
		Color c = ms != null && ms.Surface != null ? ms.Surface.color : img.color;
		if (c.a < 0.5f || Mathf.Abs(c.r - panel.r) > 0.03f || Mathf.Abs(c.g - panel.g) > 0.03f || Mathf.Abs(c.b - panel.b) > 0.03f)
		{
			return;
		}
		if (img.GetComponent<M3ClearedCard>() == null)
		{
			img.gameObject.AddComponent<M3ClearedCard>();
		}
		M3ClearedCard.Clear(img);
	}

	private static readonly string[] InnerBoxes = { "QualSpec", "RelationshipOptionsPanel", "ChildrenOptionsPanel" };

	private static string LabelOf(Button b)
	{
		foreach (Text t in b.GetComponentsInChildren<Text>(true))
		{
			if (t.font != M3Icon.IconFont && !string.IsNullOrEmpty(t.text))
			{
				return t.text.Trim();
			}
		}
		return null;
	}

	// Every list in M3 surface colours. The scheme code only themed some lists, so others (e.g.
	// siblings) kept the library's white rows with pale text.
	private static void StyleLists(M3Palette p)
	{
		foreach (ListView lv in All<ListView>())
		{
			lv.BackgroundColor = p.SurfaceContainerHigh;
			lv.TextColor = p.OnSurface;
			lv.HighlightedBackgroundColor = p.SurfaceContainerHighest;
			lv.HighlightedTextColor = p.OnSurface;
			lv.SelectedBackgroundColor = p.SecondaryContainer;
			lv.SelectedTextColor = p.OnSecondaryContainer;
		}
		// The generic UIWidgets lists (ListViewString, ListViewIcons, ...) keep their colours under
		// other names; set them by name. One of them holds the whole Settings > Settings page as a
		// single giant row: a list like that is a container, so its row takes the page colour.
		foreach (ListViewBase lb in All<ListViewBase>())
		{
			if (lb is ListView)
			{
				continue;
			}
			bool container = false;
			foreach (ListViewItem item in lb.GetComponentsInChildren<ListViewItem>(true))
			{
				container |= ((RectTransform)item.transform).rect.height * Mathf.Abs(item.transform.lossyScale.y) >
					((RectTransform)lb.transform).rect.height * Mathf.Abs(lb.transform.lossyScale.y) * 0.6f;
			}
			Color bg = container ? (Color)p.Surface : p.SurfaceContainerHigh;
			SetListColour(lb, "DefaultBackgroundColor", bg);
			SetListColour(lb, "DefaultColor", p.OnSurface);
			SetListColour(lb, "HighlightedBackgroundColor", container ? bg : (Color)p.SurfaceContainerHighest);
			SetListColour(lb, "HighlightedColor", p.OnSurface);
			SetListColour(lb, "SelectedBackgroundColor", container ? bg : (Color)p.SecondaryContainer);
			SetListColour(lb, "SelectedColor", container ? (Color)p.OnSurface : p.OnSecondaryContainer);
		}
	}

	// List rows taller than most of the screen are containers (the whole Settings > Settings tab is
	// one such row), not list items: keep their background in the page colour, whatever the list
	// does with it.
	private static void ContainerRows(Transform canvas)
	{
		if (canvas == null)
		{
			return;
		}
		float rootScale = canvas.lossyScale.x;
		foreach (ListViewItem item in canvas.GetComponentsInChildren<ListViewItem>(true))
		{
			float k = rootScale > 1e-6f ? Mathf.Abs(item.transform.lossyScale.y) / rootScale : 1f;
			if (((RectTransform)item.transform).rect.height * k < 900f)
			{
				continue;
			}
			Image img = item.GetComponent<Image>();
			if (img != null && img.GetComponent<M3PageColour>() == null)
			{
				img.gameObject.AddComponent<M3PageColour>();
			}
		}
	}

	private static void SetListColour(object list, string name, Color c)
	{
		System.Type t = list.GetType();
		System.Reflection.PropertyInfo prop = t.GetProperty(name);
		if (prop != null && prop.CanWrite && prop.PropertyType == typeof(Color))
		{
			prop.SetValue(list, c, null);
			return;
		}
		System.Reflection.FieldInfo field = t.GetField(name);
		if (field != null && field.FieldType == typeof(Color))
		{
			field.SetValue(list, c);
		}
	}

	// Scrollbars: a subtle handle with no track, hidden when the content fits (they showed as a
	// full-height light bar on lists that don't scroll).
	private static void StyleScrollbars(M3Palette p)
	{
		foreach (ScrollRect sr in All<ScrollRect>())
		{
			if (sr.verticalScrollbar != null && sr.verticalScrollbarVisibility == ScrollRect.ScrollbarVisibility.Permanent)
			{
				sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
			}
			if (sr.horizontalScrollbar != null && sr.horizontalScrollbarVisibility == ScrollRect.ScrollbarVisibility.Permanent)
			{
				sr.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
			}
		}
		Color handle = p.OnSurfaceVariant;
		handle.a = 0.4f;
		foreach (Scrollbar s in All<Scrollbar>())
		{
			ColorBlock cb = s.colors;
			cb.normalColor = Color.white;
			cb.highlightedColor = Color.white;
			cb.selectedColor = Color.white;
			cb.pressedColor = Color.white;
			cb.disabledColor = Color.white;
			s.colors = cb;
			foreach (Image img in s.GetComponentsInChildren<Image>(true))
			{
				if (img.GetComponentInParent<M3Surface>() != null && img.GetComponent<M3Surface>() == null && img.name == "M3Surface")
				{
					continue; // shape layer: follows its host
				}
				bool isHandle = s.handleRect != null && (img.rectTransform == s.handleRect || img.transform.IsChildOf(s.handleRect));
				img.color = isHandle ? handle : new Color(0f, 0f, 0f, 0f);
			}
		}
	}

	// Events log: a little more line height (M3 body text is ~1.5x its size) for easier reading.
	private const float EventsLineSpacing = 1.12f;

	private static void StyleEventsLog()
	{
		foreach (EventHandler eh in All<EventHandler>())
		{
			if (eh.textTemplate != null)
			{
				foreach (Text t in eh.textTemplate.GetComponentsInChildren<Text>(true))
				{
					t.lineSpacing = EventsLineSpacing;
				}
			}
			if (eh.events != null)
			{
				foreach (Text t in eh.events.GetComponentsInChildren<Text>(true))
				{
					if (t != eh.events)
					{
						t.lineSpacing = EventsLineSpacing;
					}
				}
			}
		}
	}

	// Swap the blurry 16px Fugue icons for crisp Material Icons Round glyphs (nav bar handled separately).
	private static void StyleIcons(Transform canvas, M3Palette p)
	{
		Transform nav = canvas != null ? canvas.Find("NavBar") : null;
		foreach (Image img in All<Image>())
		{
			if (!M3Icon.Maps(img) || (nav != null && img.transform.IsChildOf(nav)))
			{
				continue;
			}
			Button owner = img.GetComponentInParent<Button>(true);
			// One accent: icons on ordinary buttons are muted like their labels' surroundings;
			// only the primary action (Age!) carries an accent-coloured icon.
			Color32 color = owner != null && owner.name == "Age Button" ? p.OnPrimary : p.OnSurfaceVariant;
			M3Icon.Apply(img, color);
		}
	}

	// Tabs (UIWidgets): unselected tabs are text-only, the selected tab is a filled tonal pill.
	// The game shows the selected tab as a non-interactable button, so its "disabled" tint is the fill.
	private static void StyleTabs(M3Palette p)
	{
		foreach (Tabs tabs in All<Tabs>())
		{
			List<Button> idle = new List<Button>();
			List<Button> active = new List<Button>();
			if (tabs.DefaultTabButton != null) idle.Add(tabs.DefaultTabButton);
			if (tabs.ActiveTabButton != null) active.Add(tabs.ActiveTabButton);
			if (tabs.Container != null)
			{
				foreach (Transform t in tabs.Container)
				{
					Button b = t.GetComponent<Button>();
					if (b == null) continue;
					(t.name.StartsWith("Active") ? active : idle).Add(b);
				}
			}
			Color clear = new Color(1f, 1f, 1f, 0f);
			Color hover = p.SurfaceContainerHigh;
			foreach (Button b in idle)
			{
				ColorBlock cb = b.colors;
				cb.normalColor = clear;
				cb.highlightedColor = hover;
				cb.selectedColor = clear;
				cb.pressedColor = p.SurfaceContainerHighest;
				cb.disabledColor = clear;
				cb.colorMultiplier = 1f;
				b.colors = cb;
			}
			foreach (Button b in active)
			{
				ColorBlock cb = b.colors;
				cb.normalColor = p.SecondaryContainer;
				cb.highlightedColor = p.SecondaryContainer;
				cb.selectedColor = p.SecondaryContainer;
				cb.pressedColor = p.SecondaryContainer;
				cb.disabledColor = p.SecondaryContainer;
				cb.colorMultiplier = 1f;
				b.colors = cb;
				foreach (Text t in b.GetComponentsInChildren<Text>(true))
				{
					t.color = p.OnSecondaryContainer;
				}
			}
			foreach (Button b in idle)
			{
				if (b.targetGraphic is Image tg && IsRect(tg))
				{
					tg.color = Color.white;
				}
			}
			foreach (Button b in active)
			{
				if (b.targetGraphic is Image tg && IsRect(tg))
				{
					tg.color = Color.white;
				}
			}
		}
	}

	// The built-in "Background" sprite is light grey, not white, which muddies M3 surface colours.
	// For plain (unshaped, not laid-out) fills, draw a clean quad so the colour is exact.
	private static void CleanBackgrounds()
	{
		foreach (Image img in All<Image>())
		{
			if (img.sprite == null || img.sprite.name != "Background" || img.GetComponent<M3Surface>() != null)
			{
				continue;
			}
			Transform parent = img.transform.parent;
			if ((parent != null && parent.GetComponent<LayoutGroup>() != null) || img.GetComponent<ContentSizeFitter>() != null)
			{
				continue;
			}
			if (img.GetComponent<Mask>() != null)
			{
				continue;
			}
			img.sprite = null;
		}
	}

	private static void AddPageMotion(Transform canvas)
	{
		if (canvas == null)
		{
			return;
		}
		foreach (Transform child in canvas)
		{
			if (child.name == "NavBar" || child.GetComponent<Dialog>() != null)
			{
				continue;
			}
			if (child.name.Contains("Page") || child.name.Contains("Dashboard"))
			{
				M3EnterMotion m = child.GetComponent<M3EnterMotion>() ?? child.gameObject.AddComponent<M3EnterMotion>();
				m.FromScale = 0.975f;
			}
		}
	}

	private static void StripAdLabels()
	{
		foreach (Text t in All<Text>())
		{
			if (t.text != null && t.text.Contains("(Ad)"))
			{
				t.text = t.text.Replace(" (Ad)", "").Replace("(Ad)", "").TrimEnd();
			}
		}
	}

	private static M3PressMotion AddPress(GameObject go)
	{
		return go.GetComponent<M3PressMotion>() ?? go.AddComponent<M3PressMotion>();
	}

	private static void ShapeAll(Image[] images, M3Shape.ShapeMode mode, float radius)
	{
		if (images == null)
		{
			return;
		}
		foreach (Image img in images)
		{
			ShapeOne(img, mode, radius);
		}
	}

	private static void ShapeOne(Image img, M3Shape.ShapeMode mode, float radius)
	{
		if (IsRect(img))
		{
			M3Surface.Apply(img, mode, radius);
		}
	}

	// Only restyle plain rectangle backgrounds (built-in UI sprites or no sprite), never icons or fills.
	private static bool IsRect(Image img)
	{
		if (img == null || img.type == Image.Type.Filled)
		{
			return false;
		}
		return img.sprite == null || RectSprites.Contains(img.sprite.name) || M3Shape.IsShapeSprite(img.sprite);
	}

	private static void AddAll<T>(HashSet<T> set, T[] items) where T : Object
	{
		if (items == null)
		{
			return;
		}
		foreach (T t in items)
		{
			if (t != null)
			{
				set.Add(t);
			}
		}
	}

	private static T[] All<T>() where T : Object
	{
		return Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
	}

	private static Transform FindCanvas(ColourSchemeManager mgr)
	{
		foreach (Canvas c in All<Canvas>())
		{
			if (c.isRootCanvas && c.name == "Canvas")
			{
				return c.transform;
			}
		}
		return null;
	}

	private static Font FindFont(string weight)
	{
		foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
		{
			if (f.name.Contains("OpenSans") && f.name.Contains(weight))
			{
				return f;
			}
		}
		return null;
	}
}

// A button's M3 role colours (see M3Skin.ApplyRole).
public class M3Role : MonoBehaviour
{
	public Color Fill;
	public Color Ink;
	public bool Quiet;

	private bool pending = true;

	// Re-apply once at the end of the frame a page opens, after every ApplyTheme.Start has run
	// (text labels have their own ApplyTheme that resets their colour too).
	private void OnEnable()
	{
		pending = true;
	}

	private void LateUpdate()
	{
		if (pending)
		{
			pending = false;
			Apply();
		}
	}

	public void Apply()
	{
		Button b = GetComponent<Button>();
		if (b != null && M3Skin.Active)
		{
			M3Skin.PaintRole(b, Fill, Ink, Quiet);
		}
	}
}

// M3 disabled state: a button that can't be pressed fades (the original drew it like an enabled
// one, so e.g. "Quit Job" looked tappable with no job). Follows interactable changes live.
public class M3DisabledFade : MonoBehaviour
{
	private const float DisabledAlpha = 0.42f;
	private Selectable sel;
	private CanvasGroup group;
	private int state = -1;

	private void Awake()
	{
		sel = GetComponent<Selectable>();
	}

	private void LateUpdate()
	{
		if (sel == null)
		{
			return;
		}
		int now = sel.IsInteractable() ? 1 : 0;
		if (now == state)
		{
			return;
		}
		state = now;
		if (group == null)
		{
			group = GetComponent<CanvasGroup>();
			if (group == null)
			{
				group = gameObject.AddComponent<CanvasGroup>();
			}
		}
		group.alpha = now == 1 ? 1f : DisabledAlpha;
	}
}

// Marks a page "card" that the M3 skin blended into the page: it is painted in the page colour, so
// the box disappears but it still covers what's beneath (sub-pages like Partner or Medical sit on
// top of another page and rely on their card for that). Re-applied after the game repaints it.
public class M3ClearedCard : MonoBehaviour
{
	public static void Clear(Image img)
	{
		if (img == null)
		{
			return;
		}
		Color page;
		if (M3Skin.Current != null)
		{
			page = M3Skin.Current.Surface; // the resolved palette (handles the Auto scheme)
		}
		else if (ColourSchemeManager.instance != null && ColourSchemeManager.instance.selectedScheme != null)
		{
			page = ColourSchemeManager.instance.selectedScheme.PageBackground;
		}
		else
		{
			return;
		}
		page.a = 1f;
		M3Surface ms = img.GetComponent<M3Surface>();
		if (ms != null && ms.Surface != null)
		{
			Color h = img.color;
			h.a = 0f;
			img.color = h;
			ms.Surface.color = page;
		}
		else
		{
			img.color = page;
		}
		SideCover(img, page);
	}

	// A covering panel narrower than the screen (e.g. the Leisure dashboard, 900 of 1080 units)
	// let the page beneath show at the sides once rows there went full width. While such a panel
	// is open, a page-coloured screen-sized cover sits just behind it (as its sibling, outside any
	// scaled layout), hiding the page beneath.
	private static void SideCover(Image img, Color page)
	{
		Canvas c = img.GetComponentInParent<Canvas>(true);
		while (c != null && c.transform.parent != null && c.transform.parent.GetComponentInParent<Canvas>(true) != null)
		{
			c = c.transform.parent.GetComponentInParent<Canvas>(true);
		}
		RectTransform root = c != null ? c.transform as RectTransform : null;
		if (root == null || img.transform.parent == null)
		{
			return;
		}
		float k = root.lossyScale.x > 1e-6f ? Mathf.Abs(img.transform.lossyScale.x) / root.lossyScale.x : 1f;
		float visual = img.rectTransform.rect.width * k;
		Debug.Log("M3 SideCover " + img.name + " k=" + k + " visual=" + visual + " root=" + root.rect.width);
		if (k < 1e-4f || visual >= root.rect.width - 2f || visual < root.rect.width * 0.6f)
		{
			return;
		}
		M3OverlayCover oc = img.GetComponent<M3OverlayCover>() ?? img.gameObject.AddComponent<M3OverlayCover>();
		oc.Colour = page;
		oc.Root = root;
		oc.Sync();
	}
}

// Keeps an image (and its M3 surface) in the page colour every frame, for containers that a list
// or other code keeps recolouring.
public class M3PageColour : MonoBehaviour
{
	private Image img;

	private void LateUpdate()
	{
		if (img == null)
		{
			img = GetComponent<Image>();
			if (img == null)
			{
				enabled = false;
				return;
			}
		}
		if (!M3Skin.Active || M3Skin.Current == null)
		{
			return;
		}
		Color page = M3Skin.Current.Surface;
		M3Surface ms = img.GetComponent<M3Surface>();
		Graphic target = ms != null && ms.Surface != null ? (Graphic)ms.Surface : img;
		if (target.color != page)
		{
			target.color = page;
		}
		if (ms != null && ms.Surface != null && img.color.a > 0f)
		{
			Color h = img.color;
			h.a = 0f;
			img.color = h;
		}
		if (target.canvasRenderer.GetColor() != Color.white)
		{
			target.canvasRenderer.SetColor(Color.white); // no highlight tint on a container
		}
	}
}

// Keeps a page-coloured, screen-sized cover right behind an overlay panel while it is open.
public class M3OverlayCover : MonoBehaviour
{
	public Color Colour;
	public RectTransform Root;
	private Image cover;

	private void OnEnable()
	{
		Sync();
	}

	private void OnDisable()
	{
		if (cover != null)
		{
			cover.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		if (cover != null)
		{
			Destroy(cover.gameObject);
		}
	}

	public void Sync()
	{
		Transform parent = transform.parent;
		if (parent == null || Root == null)
		{
			return;
		}
		if (cover == null)
		{
			GameObject go = new GameObject("M3OverlayCover " + name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			go.layer = gameObject.layer;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			cover = go.GetComponent<Image>();
			cover.raycastTarget = true; // taps around the panel don't reach the page beneath
			go.transform.SetParent(parent, false);
		}
		RectTransform cr = cover.rectTransform;
		float pk = Root.lossyScale.x > 1e-6f ? Mathf.Abs(parent.lossyScale.x) / Root.lossyScale.x : 1f;
		if (pk < 1e-4f) pk = 1f;
		cr.anchorMin = cr.anchorMax = new Vector2(0.5f, 0.5f);
		cr.pivot = new Vector2(0.5f, 0.5f);
		cr.sizeDelta = new Vector2(Root.rect.width * 2f, Root.rect.height * 2f) / pk;
		// Centre it on the screen, in the parent's space.
		Vector3 centre = Root.TransformPoint(Root.rect.center);
		Vector3 local = ((RectTransform)parent).InverseTransformPoint(centre);
		cr.localPosition = new Vector3(local.x, local.y, 0f);
		cover.color = Colour;
		bool on = isActiveAndEnabled;
		if (cover.gameObject.activeSelf != on)
		{
			cover.gameObject.SetActive(on);
		}
		int i = transform.GetSiblingIndex();
		if (cover.transform.GetSiblingIndex() != i - 1)
		{
			cover.transform.SetSiblingIndex(Mathf.Max(0, cover.transform.GetSiblingIndex() < i ? i - 1 : i));
		}
	}
}
