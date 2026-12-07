using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

// Clean-slate Material 3 Expressive 2.0 orchestrator.
// Installs the modern M3 shell (M3ScreenFit, M3TopHeader, M3NavBar, M3EventsFeed) and cleanly
// themes every button, tab, card, list, dialog, toggle, slider, dropdown, progress bar, and icon.
public static class M3Skin
{
	private const float CardRadius = 64f;   // ~24dp cards & dialogs
	private const float FieldRadius = 36f;  // ~14dp fields & list rows
	private const float ItemGap = 4f;
	private const int DialogPad = 24;

	private static readonly HashSet<string> RectSprites = new HashSet<string> { "UISprite", "Background", "InputFieldBackground" };

	public static bool Active { get; private set; }
	public static M3Palette Current { get; private set; }

	public static void OnSchemeApplied(ColourSchemeManager mgr, ColourSchemeManager.ColourScheme cs)
	{
		StripAdLabels();
		Transform canvas = FindCanvas(mgr);
		Active = cs != null && M3Palette.IsM3(cs.schemeName);

		M3ScreenFit fit = M3ScreenFit.Install(canvas);
		if (!Active || mgr == null)
		{
			Current = null;
			M3ScreenFit.SetBackdropColor(canvas, cs != null ? (Color32?)cs.PageBackground : null);
			M3EventsFeed.Uninstall();
			if (canvas != null)
			{
				Transform header = canvas.Find("M3TopHeader");
				if (header != null) header.gameObject.SetActive(false);
			}
			return;
		}

		M3Palette p = M3Palette.For(cs.schemeName);
		Current = p;
		M3ScreenFit.SetBackdropColor(canvas, p.Surface);
		if (fit != null) fit.Refresh(force: true);

		// Install the 2026 M3 Expressive Shell.
		M3TopHeader.Install(canvas, p);
		Transform nav = canvas != null ? canvas.Find("NavBar") : null;
		HashSet<Button> handled = new HashSet<Button>();
		if (nav != null)
		{
			foreach (Button b in nav.GetComponentsInChildren<Button>(true)) handled.Add(b);
			M3NavBar navBar = nav.GetComponent<M3NavBar>() ?? nav.gameObject.AddComponent<M3NavBar>();
			navBar.Setup(canvas, p);
		}

		// Install the Year-Card Life Timeline + Hero Extended FAB.
		M3EventsFeed.Install(canvas, p);
		Transform lifePage = ChildNamed(canvas, "Agent / Events Page");
		Transform ageBtn = lifePage != null ? lifePage.Find("Age Button") : null;
		if (ageBtn != null && ageBtn.GetComponent<Button>() != null) handled.Add(ageBtn.GetComponent<Button>());

		// Cleanly theme every component family.
		StyleTabs(p);
		StyleDialogs(p, handled);
		StyleButtons(mgr, cs, p, handled);
		StyleContainersAndPanels(mgr, p);
		StyleInputsAndControls(p);
		StyleProgressBars(p);
		StyleLists(p);
		StyleIcons(canvas, p);
		M3ExpressiveExtras.Apply(canvas, p); // connected groups, icon badges, emphasized headings
		ContainerRows(canvas);
		CleanBackgrounds();
		AddPageMotion(canvas);
	}

	// Called by ApplyTheme.Refresh() when a lazy-loaded page initializes.
	public static void AfterApplyTheme(ApplyTheme at)
	{
		if (!Active || Current == null || at == null) return;
		M3Palette p = Current;
		switch (at.UIType)
		{
			case ApplyTheme._UIType.Panel:
				ShapeOne(at.GetComponent<Image>(), M3Shape.ShapeMode.Radius, CardRadius);
				break;
			case ApplyTheme._UIType.Textbox:
				ShapeOne(at.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
				break;
			case ApplyTheme._UIType.ProgressbarBackground:
			case ApplyTheme._UIType.Progressbar:
				ShapeOne(at.GetComponent<Image>(), M3Shape.ShapeMode.Pill, 0f);
				break;
			case ApplyTheme._UIType.Dropdown:
			case ApplyTheme._UIType.Textfield:
				TintField(at.GetComponent<Selectable>(), p); // ApplyTheme painted it the scheme's (black) field colour
				break;
			case ApplyTheme._UIType.Checkbox:
				Toggle tg = at.GetComponent<Toggle>();
				if (tg != null) M3Switch.Install(tg, p);
				break;
			case ApplyTheme._UIType.ListTab:
			case ApplyTheme._UIType.ActiveTab:
				Tabs parentTabs = at.GetComponentInParent<Tabs>(true);
				if (parentTabs != null) StyleTabGroup(parentTabs, p);
				break;
		}
	}

	private static void StyleButtons(ColourSchemeManager mgr, ColourSchemeManager.ColourScheme cs, M3Palette p, HashSet<Button> handled)
	{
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
				if (b == null) continue;
				themed.Add(b);
				if (at.UIType == ApplyTheme._UIType.ListTab) tabs.Add(b);
				if (at.UIType == ApplyTheme._UIType.ActiveTab) activeTabs.Add(b);
			}
		}

		foreach (Button b in All<Button>())
		{
			if (handled.Contains(b)) continue;
			Image img = b.targetGraphic as Image ?? b.GetComponent<Image>();
			if (!IsRect(img)) continue;

			bool tinted = b.targetGraphic == img;
			M3Surface.Apply(img, M3Shape.ShapeMode.Pill, 0f, ItemGap);
			EmphasiseLabels(b);
			if (themed.Contains(b))
			{
				if (tinted)
				{
					img.color = Color.white;
				}
				else
				{
					img.color = activeTabs.Contains(b) ? cs.TabSelected : tabs.Contains(b) ? cs.TabBackground : cs.NormalButton;
				}
			}
			AddPress(b.gameObject);
		}
	}

	private static void StyleTabs(M3Palette p)
	{
		foreach (Tabs tabs in All<Tabs>())
		{
			StyleTabGroup(tabs, p);
		}
	}

	private static void StyleTabGroup(Tabs tabs, M3Palette p)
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
		foreach (Button b in idle)
		{
			ColorBlock cb = b.colors;
			cb.normalColor = clear;
			cb.highlightedColor = p.SurfaceContainerHigh;
			cb.selectedColor = clear;
			cb.pressedColor = p.SurfaceContainerHighest;
			cb.disabledColor = clear;
			cb.colorMultiplier = 1f;
			b.colors = cb;
			if (b.targetGraphic is Image tg && IsRect(tg)) tg.color = Color.white;
			foreach (Text t in b.GetComponentsInChildren<Text>(true))
			{
				if (t.font != M3Icon.IconFont) t.color = p.OnSurfaceVariant;
			}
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
			if (b.targetGraphic is Image tg && IsRect(tg)) tg.color = Color.white;
			foreach (Text t in b.GetComponentsInChildren<Text>(true))
			{
				if (t.font != M3Icon.IconFont)
				{
					t.color = p.OnSecondaryContainer;
					t.font = M3Palette.SemiboldFont;
				}
			}
		}
	}

	private static void StyleDialogs(M3Palette p, HashSet<Button> handled)
	{
		foreach (Dialog dialog in All<Dialog>())
		{
			Transform content = dialog.transform.Find("Content");
			HorizontalOrVerticalLayoutGroup col = content != null ? content.GetComponent<HorizontalOrVerticalLayoutGroup>() : null;
			if (col != null && col.childControlWidth && col.padding.left < DialogPad)
			{
				col.padding = new RectOffset(DialogPad, DialogPad, col.padding.top, col.padding.bottom);
			}
			Image window = dialog.GetComponent<Image>();
			if (IsRect(window))
			{
				M3Surface.Apply(window, M3Shape.ShapeMode.Radius, CardRadius);
				window.color = p.SurfaceContainerHigh;
			}
			foreach (Text t in dialog.GetComponentsInChildren<Text>(true))
			{
				if (t.font == M3Icon.IconFont) continue;
				bool inButton = t.GetComponentInParent<Button>(true) != null;
				bool title = !inButton && t.transform.parent != null && t.transform.parent.name == "Header";
				if (inButton)
				{
					t.color = p.OnSecondaryContainer;
					t.font = M3Palette.SemiboldFont;
				}
				else if (title)
				{
					t.color = p.OnSurface;
					t.font = M3Palette.BoldFont;
				}
				else
				{
					t.color = p.OnSurfaceVariant;
				}
			}
			foreach (Button b in dialog.GetComponentsInChildren<Button>(true))
			{
				handled.Add(b);
				Image img = b.targetGraphic as Image ?? b.GetComponent<Image>();
				if (IsRect(img))
				{
					M3Surface.Apply(img, M3Shape.ShapeMode.Pill);
					img.color = p.SecondaryContainer;
				}
				AddPress(b.gameObject);
			}
			M3EnterMotion enter = dialog.GetComponent<M3EnterMotion>() ?? dialog.gameObject.AddComponent<M3EnterMotion>();
			enter.FromScale = 0.88f;
			enter.Bouncy = true;
			M3DialogStyler styler = dialog.GetComponent<M3DialogStyler>() ?? dialog.gameObject.AddComponent<M3DialogStyler>();
			if (dialog.gameObject.activeInHierarchy) styler.RefreshNow();
		}
	}

	private static void StyleContainersAndPanels(ColourSchemeManager mgr, M3Palette p)
	{
		ShapeAll(mgr.Panels, M3Shape.ShapeMode.Radius, CardRadius);
		ShapeAll(mgr.textboxes, M3Shape.ShapeMode.Radius, FieldRadius);
		ShapeAll(mgr.ProgressbarBackgrounds, M3Shape.ShapeMode.Pill, 0f);
		ShapeAll(mgr.Progressbars, M3Shape.ShapeMode.Pill, 0f);
		foreach (ApplyTheme at in All<ApplyTheme>())
		{
			Image img = at.GetComponent<Image>();
			switch (at.UIType)
			{
				case ApplyTheme._UIType.Panel: ShapeOne(img, M3Shape.ShapeMode.Radius, CardRadius); break;
				case ApplyTheme._UIType.Textbox: ShapeOne(img, M3Shape.ShapeMode.Radius, FieldRadius); break;
				case ApplyTheme._UIType.ProgressbarBackground:
				case ApplyTheme._UIType.Progressbar: ShapeOne(img, M3Shape.ShapeMode.Pill, 0f); break;
			}
		}
		foreach (Image img in All<Image>())
		{
			if (img.sprite != null && img.sprite.name == "ui-separator") img.color = p.OutlineVariant;
		}
	}

	private static void StyleInputsAndControls(M3Palette p)
	{
		foreach (InputField f in All<InputField>())
		{
			ShapeOne(f.targetGraphic as Image ?? f.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			if (f.textComponent != null) f.textComponent.color = p.OnSurface;
			if (f.placeholder != null)
			{
				Color ph = p.OnSurfaceVariant;
				ph.a = 0.62f;
				f.placeholder.color = ph;
			}
		}
		foreach (InputField f in All<InputField>()) TintField(f, p);
		foreach (Dropdown d in All<Dropdown>())
		{
			TintField(d, p);
			ShapeOne(d.targetGraphic as Image ?? d.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			if (d.captionText != null) d.captionText.color = p.OnSurface;
			if (d.itemText != null) d.itemText.color = p.OnSurface;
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
		foreach (Toggle t in All<Toggle>())
		{
			if (t.GetComponentInParent<Dropdown>(true) != null) continue;
			M3Switch.Install(t, p);
		}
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
		foreach (Spinner sp in All<Spinner>())
		{
			ShapeOne(sp.targetGraphic as Image ?? sp.GetComponent<Image>(), M3Shape.ShapeMode.Radius, FieldRadius);
			if (sp.textComponent != null) sp.textComponent.color = p.OnSurface;
		}
		foreach (Scrollbar sb in All<Scrollbar>())
		{
			ShapeOne(sb.targetGraphic as Image, M3Shape.ShapeMode.Pill, 0f);
			ShapeOne(sb.GetComponent<Image>(), M3Shape.ShapeMode.Pill, 0f);
		}
	}

	private static void StyleProgressBars(M3Palette p)
	{
		foreach (Progressbar bar in All<Progressbar>())
		{
			foreach (Mask m in bar.GetComponentsInChildren<Mask>(true))
			{
				ShapeOne(m.GetComponent<Image>(), M3Shape.ShapeMode.Pill, 0f);
			}
			M3ProgressBar comp = bar.GetComponent<M3ProgressBar>() ?? bar.gameObject.AddComponent<M3ProgressBar>();
			comp.Refresh();
		}
	}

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
		foreach (ListViewItem row in All<ListViewItem>())
		{
			Image bg = row.GetComponent<Image>();
			if (IsRect(bg))
			{
				M3Surface.Apply(bg, M3Shape.ShapeMode.Radius, FieldRadius, ItemGap * 0.75f);
			}
		}
	}

	private static void StyleIcons(Transform canvas, M3Palette p)
	{
		Transform nav = canvas != null ? canvas.Find("NavBar") : null;
		foreach (Image img in All<Image>())
		{
			if (!M3Icon.Maps(img) || (nav != null && img.transform.IsChildOf(nav))) continue;
			Button owner = img.GetComponentInParent<Button>(true);
			Color32 color = owner != null ? (owner.name == "Age Button" ? p.OnPrimary : p.Primary) : p.OnSurfaceVariant;
			M3Icon.Apply(img, color);
		}
	}

	private static void CleanBackgrounds()
	{
		foreach (Image img in All<Image>())
		{
			if (img.sprite == null || img.sprite.name != "Background" || img.GetComponent<M3Surface>() != null) continue;
			Transform parent = img.transform.parent;
			if ((parent != null && parent.GetComponent<LayoutGroup>() != null) || img.GetComponent<ContentSizeFitter>() != null) continue;
			if (img.GetComponent<Mask>() != null) continue;
			img.sprite = null;
		}
	}

	private static void AddPageMotion(Transform canvas)
	{
		if (canvas == null) return;
		foreach (Transform child in canvas)
		{
			if (child.name == "NavBar" || child.name == "M3TopHeader" || child.name == "M3SurfaceBackdrop" || child.GetComponent<Dialog>() != null) continue;
			if (child.name.Contains("Page") || child.name.Contains("Dashboard"))
			{
				M3EnterMotion m = child.GetComponent<M3EnterMotion>() ?? child.gameObject.AddComponent<M3EnterMotion>();
				m.FromScale = 0.98f;
			}
		}
	}

	private static void EmphasiseLabels(Button b)
	{
		foreach (Text t in b.GetComponentsInChildren<Text>(true))
		{
			if (t.font == M3Icon.IconFont) continue;
			if (t.text != null && t.text != t.text.Trim()) t.text = t.text.Trim(); // "Invite Partner\n" sat at the top
			t.font = M3Palette.SemiboldFont;
			if (!t.resizeTextForBestFit)
			{
				t.resizeTextMaxSize = t.fontSize;
				t.resizeTextMinSize = Mathf.Max(8, Mathf.RoundToInt(t.fontSize * 0.7f));
				t.resizeTextForBestFit = true;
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

	private static M3PressMotion AddPress(GameObject go) => go.GetComponent<M3PressMotion>() ?? go.AddComponent<M3PressMotion>();

	private static void ShapeAll(Image[] images, M3Shape.ShapeMode mode, float radius)
	{
		if (images == null) return;
		for (int i = 0; i < images.Length; i++) ShapeOne(images[i], mode, radius);
	}

	private static void ShapeOne(Image img, M3Shape.ShapeMode mode, float radius)
	{
		if (IsRect(img)) M3Surface.Apply(img, mode, radius);
	}

	private static bool IsRect(Image img)
	{
		if (img == null || img.type == Image.Type.Filled) return false;
		return img.sprite == null || RectSprites.Contains(img.sprite.name) || M3Shape.IsShapeSprite(img.sprite);
	}

	private static void AddAll<T>(HashSet<T> set, T[] items) where T : Object
	{
		if (items == null) return;
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i] != null) set.Add(items[i]);
		}
	}

	// List rows taller than most of the screen are containers (the whole Settings > Settings tab is
	// one such row), not list items: keep them in the page colour, whatever the list does.
	private static void ContainerRows(Transform canvas)
	{
		if (canvas == null) return;
		float rootScale = canvas.lossyScale.x;
		foreach (ListViewItem item in canvas.GetComponentsInChildren<ListViewItem>(true))
		{
			float k = rootScale > 1e-6f ? Mathf.Abs(item.transform.lossyScale.y) / rootScale : 1f;
			if (((RectTransform)item.transform).rect.height * k < 900f) continue;
			Image img = item.GetComponent<Image>();
			if (img != null && img.GetComponent<M3PageColour>() == null) img.gameObject.AddComponent<M3PageColour>();
			foreach (Text t in item.GetComponentsInChildren<Text>(true))
			{
				if (t.font != M3Icon.IconFont && t.GetComponentInParent<Button>(true) == null) t.color = Current.OnSurface;
			}
		}
	}

	// Text fields, spinners and dropdowns: M3 filled-field tonal container (some were solid black).
	private static void TintField(Selectable s, M3Palette p)
	{
		if (s == null || p == null) return;
		if (s.targetGraphic != null) s.targetGraphic.color = Color.white; // the colour comes from the tint
		ColorBlock cb = s.colors;
		cb.normalColor = p.SurfaceContainerHighest;
		cb.highlightedColor = Color.Lerp(p.SurfaceContainerHighest, p.OnSurface, 0.06f);
		cb.pressedColor = Color.Lerp(p.SurfaceContainerHighest, p.OnSurface, 0.12f);
		cb.selectedColor = Color.Lerp(p.SurfaceContainerHighest, p.Primary, 0.12f);
		cb.disabledColor = Color.Lerp(p.SurfaceContainerHighest, p.Surface, 0.5f);
		cb.colorMultiplier = 1f;
		s.colors = cb;
		InputField f = s as InputField;
		if (f != null)
		{
			if (f.textComponent != null) f.textComponent.color = p.OnSurface;
			f.caretColor = p.Primary;
			f.customCaretColor = true;
		}
		Dropdown d = s as Dropdown;
		if (d != null && d.captionText != null) d.captionText.color = p.OnSurface;
	}

	// Transform.Find splits names on "/", so pages like "Agent / Events Page" can't be found with it.
	public static Transform ChildNamed(Transform parent, string name)
	{
		if (parent == null) return null;
		foreach (Transform t in parent)
		{
			if (t.name == name) return t;
		}
		return null;
	}

	private static T[] All<T>() where T : Object => Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);

	private static Transform FindCanvas(ColourSchemeManager mgr)
	{
		foreach (Canvas c in All<Canvas>())
		{
			if (c.isRootCanvas && c.name == "Canvas") return c.transform;
		}
		return null;
	}
}

// Holds an image (and its M3 surface) in the page colour every frame, for containers that a list
// keeps recolouring (Settings > Settings is one giant list row).
public class M3PageColour : MonoBehaviour
{
	private Image img;
	private Text[] texts;

	private void LateUpdate()
	{
		if (!M3Skin.Active || M3Skin.Current == null) return;
		if (img == null) img = GetComponent<Image>();
		if (img == null) { enabled = false; return; }
		Color page = M3Skin.Current.Surface;
		M3Surface ms = img.GetComponent<M3Surface>();
		Graphic target = ms != null && ms.Surface != null ? (Graphic)ms.Surface : img;
		if (target.color != page) target.color = page;
		if (target.canvasRenderer.GetColor() != Color.white) target.canvasRenderer.SetColor(Color.white);
		if (img.canvasRenderer.GetColor() != Color.white) img.canvasRenderer.SetColor(Color.white); // M3Surface mirrors this tint
		if (texts == null)
		{
			List<Text> list = new List<Text>();
			foreach (Text t in GetComponentsInChildren<Text>(true))
			{
				if (t.font != M3Icon.IconFont && t.GetComponentInParent<Button>(true) == null) list.Add(t);
			}
			texts = list.ToArray();
		}
		Color ink = M3Skin.Current.OnSurface;
		foreach (Text t in texts)
		{
			if (t != null && t.color != ink) t.color = ink; // the list recolours its row's text
		}
		if (ms != null && ms.Surface != null && img.color.a > 0f)
		{
			Color h = img.color;
			h.a = 0f;
			img.color = h;
		}
	}
}
