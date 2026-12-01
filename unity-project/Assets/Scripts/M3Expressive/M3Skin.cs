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
	private const float FieldRadius = 40f;  // ~16dp: text fields, dropdowns, text boxes
	private const float ItemGap = 4f;       // vertical inset per stacked item, ~3dp gap between pills

	private static readonly HashSet<string> RectSprites = new HashSet<string> { "UISprite", "Background", "InputFieldBackground" };

	public static bool Active { get; private set; }
	public static M3Palette CurrentPalette { get; private set; }
	public static Font EmphasisFont { get; private set; }

	public static void OnSchemeApplied(ColourSchemeManager mgr, ColourSchemeManager.ColourScheme cs)
	{
		StripAdLabels();
		Transform canvas = FindCanvas(mgr);
		ApplyUiScale(canvas);
		Active = cs != null && M3Palette.IsM3(cs.schemeName);
		if (!Active || mgr == null)
		{
			CurrentPalette = null;
			if (canvas != null)
			{
				Transform nav = canvas.Find("NavBar");
				M3NavIndicator indicator = nav != null ? nav.GetComponent<M3NavIndicator>() : null;
				if (indicator != null) indicator.Deactivate();
				if (cs != null)
				{
					M3SafeArea safe = canvas.GetComponent<M3SafeArea>();
					if (safe != null) safe.Apply(cs.PageBackground, cs.NavBar);
				}
			}
			return;
		}
		M3Palette p = M3Palette.For(cs.schemeName);
		CurrentPalette = p;
		Font emphasis = FindFont("Semibold") ?? FindFont("Bold");
		EmphasisFont = emphasis;
		HashSet<Button> handled = new HashSet<Button>();

		if (canvas != null)
		{
			M3SafeArea safe = canvas.GetComponent<M3SafeArea>() ?? canvas.gameObject.AddComponent<M3SafeArea>();
			safe.Apply(p.Surface, cs.NavBar);
		}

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

		StyleInputFields(p);
		StyleDropdowns(p);
		StyleToggles(p);
		StyleSliders(p);
		StyleSpinners(p);

		foreach (Scrollbar s in All<Scrollbar>())
		{
			ShapeOne(s.targetGraphic as Image, M3Shape.ShapeMode.Pill, 0f);
			ShapeOne(s.GetComponent<Image>(), M3Shape.ShapeMode.Pill, 0f);
		}
		foreach (Progressbar bar in All<Progressbar>())
		{
			foreach (Mask m in bar.GetComponentsInChildren<Mask>(true))
			{
				ShapeOne(m.GetComponent<Image>(), M3Shape.ShapeMode.Pill, 0f);
			}
			M3ProgressBarTint tint = bar.GetComponent<M3ProgressBarTint>() ?? bar.gameObject.AddComponent<M3ProgressBarTint>();
			tint.Refresh();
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
		CleanBackgrounds();
		AddPageMotion(canvas);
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
		M3NavIndicator indicator = nav.GetComponent<M3NavIndicator>() ?? nav.gameObject.AddComponent<M3NavIndicator>();
		indicator.Setup(canvas, p);
	}

	// Dialog surfaces: 28dp container, on-surface text, tonal pill buttons, bouncy pop-in.
	private static void StyleDialogs(M3Palette p, Font emphasis, HashSet<Button> handled)
	{
		foreach (Dialog dialog in All<Dialog>())
		{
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
			M3DialogStyler styler = dialog.GetComponent<M3DialogStyler>() ?? dialog.gameObject.AddComponent<M3DialogStyler>();
			if (dialog.gameObject.activeInHierarchy)
			{
				styler.RefreshNow();
			}
		}
	}

	private static void StyleInputFields(M3Palette p)
	{
		foreach (InputField f in All<InputField>())
		{
			ShapeOne(f.targetGraphic as Image ?? f.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			if (f.textComponent != null)
			{
				f.textComponent.color = p.OnSurface;
			}
			if (f.placeholder != null)
			{
				Color ph = p.OnSurfaceVariant;
				ph.a = 0.62f;
				f.placeholder.color = ph;
			}
		}
	}

	private static void StyleDropdowns(M3Palette p)
	{
		foreach (Dropdown d in All<Dropdown>())
		{
			ShapeOne(d.targetGraphic as Image ?? d.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			if (d.captionText != null)
			{
				d.captionText.color = p.OnSurface;
			}
			if (d.itemText != null)
			{
				d.itemText.color = p.OnSurface;
			}
			if (d.template != null)
			{
				Image popupBg = d.template.GetComponent<Image>();
				if (IsRect(popupBg))
				{
					M3Surface.Apply(popupBg, M3Shape.ShapeMode.Radius, FieldRadius);
					popupBg.color = p.SurfaceContainerHigh;
				}
			}
		}
	}

	// Checkboxes / toggles: rounded M3 box with primary checkmark and spring press.
	private static void StyleToggles(M3Palette p)
	{
		foreach (Toggle t in All<Toggle>())
		{
			Image bg = t.targetGraphic as Image ?? t.GetComponentInChildren<Image>(true);
			if (IsRect(bg))
			{
				M3Surface.Apply(bg, M3Shape.ShapeMode.Radius, FieldRadius * 0.45f);
				bg.color = Color.white;
			}
			ColorBlock cb = t.colors;
			cb.normalColor = p.SurfaceContainerHighest;
			cb.highlightedColor = p.SecondaryContainer;
			cb.selectedColor = p.SurfaceContainerHighest;
			cb.pressedColor = p.PrimaryContainer;
			cb.disabledColor = p.SurfaceContainerLow;
			cb.colorMultiplier = 1f;
			t.colors = cb;
			if (t.graphic != null)
			{
				t.graphic.color = p.Primary;
			}
			AddPress(t.gameObject);
		}
	}

	// Sliders: pill track, primary fill, circular primary handle with press feedback.
	private static void StyleSliders(M3Palette p)
	{
		foreach (Slider s in All<Slider>())
		{
			Transform bgT = s.transform.Find("Background");
			Image bg = bgT != null ? bgT.GetComponent<Image>() : null;
			if (IsRect(bg))
			{
				M3Surface.Apply(bg, M3Shape.ShapeMode.Pill);
				bg.color = p.SurfaceContainerHighest;
			}
			if (s.fillRect != null)
			{
				Image fill = s.fillRect.GetComponent<Image>();
				if (IsRect(fill))
				{
					M3Surface.Apply(fill, M3Shape.ShapeMode.Pill);
					fill.color = p.Primary;
				}
			}
			if (s.handleRect != null)
			{
				Image handle = s.handleRect.GetComponent<Image>();
				if (IsRect(handle))
				{
					M3Surface.Apply(handle, M3Shape.ShapeMode.Pill);
					handle.color = Color.white;
				}
				AddPress(s.handleRect.gameObject);
			}
			ColorBlock cb = s.colors;
			cb.normalColor = p.Primary;
			cb.highlightedColor = Color.Lerp(p.Primary, p.OnPrimary, 0.08f);
			cb.selectedColor = p.Primary;
			cb.pressedColor = Color.Lerp(p.Primary, p.OnPrimary, 0.18f);
			cb.disabledColor = p.OutlineVariant;
			cb.colorMultiplier = 1f;
			s.colors = cb;
		}
	}

	// UIWidgets Spinner (Plus/Minus numeric controls): rounded field + muted placeholder.
	private static void StyleSpinners(M3Palette p)
	{
		foreach (Spinner sp in All<Spinner>())
		{
			ShapeOne(sp.targetGraphic as Image ?? sp.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			if (sp.textComponent != null)
			{
				sp.textComponent.color = p.OnSurface;
			}
			if (sp.placeholder != null)
			{
				Color ph = p.OnSurfaceVariant;
				ph.a = 0.62f;
				sp.placeholder.color = ph;
			}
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
				M3Shape.Apply(img, M3Shape.ShapeMode.Pill);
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
			Color32 color = p.OnSurfaceVariant;
			if (owner != null)
			{
				color = owner.name == "Age Button" ? p.OnPrimary : p.Primary;
			}
			M3Icon.Apply(img, color);
		}
	}

	// Modern phones are ~20:9; the original scaled to a 1920px-tall reference, which blew the UI up
	// relative to the screen width. Scale to width instead, slightly smaller than the 1080px design.
	private const float UiScaleReference = 1.05f;

	private static void ApplyUiScale(Transform canvas)
	{
		CanvasScaler scaler = canvas != null ? canvas.GetComponent<CanvasScaler>() : null;
		if (scaler == null || scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
		{
			return;
		}
		float k = UiScaleReference * PlayerPrefs.GetFloat("M3UiScale", 1f);
		scaler.referenceResolution = new Vector2(1080f * k, 1920f * k);
		scaler.matchWidthOrHeight = 0f;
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
		return img.sprite == null || RectSprites.Contains(img.sprite.name) || img.sprite == M3Shape.Circle;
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
