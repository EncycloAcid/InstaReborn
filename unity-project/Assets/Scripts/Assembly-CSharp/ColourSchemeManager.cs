using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class ColourSchemeManager : MonoBehaviour
{
	[Serializable]
	public class ColourScheme
	{
		public string schemeName;

		[Header("Starters")]
		public Color32 NavBar;

		public Color32 PageBackground;

		public Color32 eventLogHeader;

		public Color32 _text;

		[Header("Buttons / Scrollbar / Sliders")]
		public Color32 NormalButton;

		public Color32 HighlightedButton;

		public Color32 PressedButton;

		public Color32 DisabledButton;

		[Header("Tabs")]
		public Color32 TabBackground;

		public Color32 TabHighlighted;

		public Color32 TabSelected;

		[Header("Lists")]
		public Color32 ListBackground;

		public Color32 ListHighlighted;

		public Color32 ListSelected;

		[Header("Progress Bars")]
		public Color32 BarBackground;

		public Color32 BarMain;

		[Header("Background Panels")]
		public Color32 PanelBackground;

		[Header("Textboxes")]
		public Color32 TextboxBackground;
	}

	public static ColourSchemeManager instance;

	public string selectedColourScheme;

	public TextAsset colourSchemeXML;

	public List<ColourScheme> colourSchemes = new List<ColourScheme>();

	public ColourScheme selectedScheme;

	public ListView schemeList;

	public EventHandler EH;

	public Button[] NavBarButtons;

	public Image[] Pages;

	public Button[] Buttons;

	public Slider[] Sliders;

	public Scrollbar[] Scrollbars;

	public ListView[] Lists;

	public Button[] listTabs;

	public Button[] activeTabs;

	public Image[] Panels;

	public Text[] Texts;

	public Dropdown[] Dropdowns;

	public Image[] ProgressbarBackgrounds;

	public Image[] Progressbars;

	public Toggle[] Checkboxes;

	public Spinner[] PlusMinus;

	public InputField[] textFields;

	public Image[] textboxes;

	private void Awake()
	{
		instance = this;
		// M3 Expressive rebuild: switch to the new default look once; players can still pick any scheme.
		if (!PlayerPrefs.HasKey("M3SchemeMigrated"))
		{
			PlayerPrefs.SetString("Colour Scheme", M3Palette.AutoName);
			PlayerPrefs.SetInt("M3SchemeMigrated", 1);
			PlayerPrefs.SetInt("M3AutoMigrated", 1);
		}
		// Earlier M3 builds forced Dark as the default; move that default to Auto (follows the phone) once.
		if (!PlayerPrefs.HasKey("M3AutoMigrated"))
		{
			if (PlayerPrefs.GetString("Colour Scheme") == M3Palette.DarkName)
			{
				PlayerPrefs.SetString("Colour Scheme", M3Palette.AutoName);
			}
			PlayerPrefs.SetInt("M3AutoMigrated", 1);
		}
		loadSchemeXML();
		schemeList.Start();
		if (PlayerPrefs.HasKey("Colour Scheme"))
		{
			selectedScheme = colourSchemes.Find((ColourScheme x) => x.schemeName.Contains(PlayerPrefs.GetString("Colour Scheme")));
		}
		else
		{
			selectedScheme = colourSchemes.Find((ColourScheme x) => x.schemeName.Contains("Night Mode"));
		}
		LoadSchemes();
		if (selectedScheme != null && selectedScheme.schemeName == M3Palette.AutoName)
		{
			string resolved = M3Palette.ResolveAuto(selectedScheme.schemeName);
			selectedScheme = colourSchemes.Find((ColourScheme x) => x.schemeName == resolved) ?? selectedScheme;
		}
		UpdateColourScheme(selectedScheme);
	}

	private void loadSchemeXML()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(colourSchemeXML.text));
		string xpath = "//colourSchemes/colourScheme";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode firstChild = item.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			XmlNode nextSibling3 = nextSibling2.NextSibling;
			XmlNode nextSibling4 = nextSibling3.NextSibling;
			XmlNode nextSibling5 = nextSibling4.NextSibling;
			XmlNode nextSibling6 = nextSibling5.NextSibling;
			XmlNode nextSibling7 = nextSibling6.NextSibling;
			XmlNode nextSibling8 = nextSibling7.NextSibling;
			XmlNode nextSibling9 = nextSibling8.NextSibling;
			XmlNode nextSibling10 = nextSibling9.NextSibling;
			XmlNode nextSibling11 = nextSibling10.NextSibling;
			XmlNode nextSibling12 = nextSibling11.NextSibling;
			XmlNode nextSibling13 = nextSibling12.NextSibling;
			XmlNode nextSibling14 = nextSibling13.NextSibling;
			XmlNode nextSibling15 = nextSibling14.NextSibling;
			XmlNode nextSibling16 = nextSibling15.NextSibling;
			XmlNode nextSibling17 = nextSibling16.NextSibling;
			XmlNode nextSibling18 = nextSibling17.NextSibling;
			ColourScheme colourScheme = new ColourScheme();
			colourScheme.schemeName = firstChild.InnerText;
			colourScheme.NavBar = HexToColor(nextSibling.InnerText);
			colourScheme.PageBackground = HexToColor(nextSibling2.InnerText);
			colourScheme.eventLogHeader = HexToColor(nextSibling3.InnerText);
			colourScheme._text = HexToColor(nextSibling4.InnerText);
			colourScheme.NormalButton = HexToColor(nextSibling5.InnerText);
			colourScheme.HighlightedButton = HexToColor(nextSibling6.InnerText);
			colourScheme.PressedButton = HexToColor(nextSibling7.InnerText);
			colourScheme.DisabledButton = HexToColor(nextSibling8.InnerText);
			colourScheme.TabBackground = HexToColor(nextSibling9.InnerText);
			colourScheme.TabHighlighted = HexToColor(nextSibling10.InnerText);
			colourScheme.TabSelected = HexToColor(nextSibling11.InnerText);
			colourScheme.ListBackground = HexToColor(nextSibling12.InnerText);
			colourScheme.ListHighlighted = HexToColor(nextSibling13.InnerText);
			colourScheme.ListSelected = HexToColor(nextSibling14.InnerText);
			colourScheme.BarBackground = HexToColor(nextSibling15.InnerText);
			colourScheme.BarMain = HexToColor(nextSibling16.InnerText);
			colourScheme.PanelBackground = HexToColor(nextSibling17.InnerText);
			colourScheme.TextboxBackground = HexToColor(nextSibling18.InnerText);
			colourSchemes.Add(colourScheme);
		}
	}

	public void UpdateColourScheme(ColourScheme cs)
	{
		Image[] pages = Pages;
		foreach (Image image in pages)
		{
			image.color = cs.PageBackground;
		}
		Button[] buttons = Buttons;
		foreach (Button button in buttons)
		{
			ColorBlock colors = button.colors;
			colors.normalColor = cs.NormalButton;
			colors.highlightedColor = cs.HighlightedButton;
			colors.pressedColor = cs.PressedButton;
			colors.disabledColor = cs.DisabledButton;
			button.colors = colors;
		}
		Button[] navBarButtons = NavBarButtons;
		foreach (Button button2 in navBarButtons)
		{
			ColorBlock colors2 = button2.GetComponent<Button>().colors;
			colors2.normalColor = cs.PageBackground;
			colors2.highlightedColor = cs.HighlightedButton;
			colors2.pressedColor = cs.PressedButton;
			colors2.disabledColor = cs.DisabledButton;
			button2.GetComponent<Button>().colors = colors2;
		}
		Slider[] sliders = Sliders;
		foreach (Slider slider in sliders)
		{
			ColorBlock colors3 = slider.colors;
			colors3.normalColor = cs.NormalButton;
			colors3.highlightedColor = cs.HighlightedButton;
			colors3.pressedColor = cs.PressedButton;
			colors3.disabledColor = cs.DisabledButton;
			slider.colors = colors3;
		}
		Button[] array = listTabs;
		foreach (Button button3 in array)
		{
			ColorBlock colors4 = button3.colors;
			colors4.normalColor = cs.TabBackground;
			colors4.highlightedColor = cs.TabHighlighted;
			colors4.pressedColor = cs.TabSelected;
			colors4.disabledColor = cs.DisabledButton;
			button3.colors = colors4;
		}
		Button[] array2 = activeTabs;
		foreach (Button button4 in array2)
		{
			ColorBlock colors5 = button4.colors;
			colors5.normalColor = cs.TabSelected;
			colors5.highlightedColor = cs.TabHighlighted;
			colors5.pressedColor = cs.TabSelected;
			colors5.disabledColor = cs.DisabledButton;
			button4.colors = colors5;
		}
		ListView[] lists = Lists;
		foreach (ListView listView in lists)
		{
			listView.BackgroundColor = cs.ListBackground;
			listView.HighlightedBackgroundColor = cs.ListHighlighted;
			listView.SelectedBackgroundColor = cs.ListSelected;
			listView.TextColor = cs._text;
		}
		Scrollbar[] scrollbars = Scrollbars;
		foreach (Scrollbar scrollbar in scrollbars)
		{
			ColorBlock colors6 = scrollbar.colors;
			colors6.normalColor = cs.DisabledButton;
			colors6.highlightedColor = cs.DisabledButton;
			colors6.pressedColor = cs.PressedButton;
			colors6.disabledColor = cs.DisabledButton;
			scrollbar.colors = colors6;
		}
		Image[] panels = Panels;
		foreach (Image image2 in panels)
		{
			image2.color = cs.PanelBackground;
		}
		Text[] texts = Texts;
		foreach (Text text in texts)
		{
			if (text != null)
			{
				text.color = cs._text;
			}
		}
		Image[] progressbarBackgrounds = ProgressbarBackgrounds;
		foreach (Image image3 in progressbarBackgrounds)
		{
			image3.color = cs.BarBackground;
		}
		Image[] progressbars = Progressbars;
		foreach (Image image4 in progressbars)
		{
			image4.color = cs.BarMain;
		}
		Dropdown[] dropdowns = Dropdowns;
		foreach (Dropdown dropdown in dropdowns)
		{
			ColorBlock colors7 = dropdown.colors;
			colors7.normalColor = cs.TabBackground;
			colors7.highlightedColor = cs.TabHighlighted;
			colors7.pressedColor = cs.TabSelected;
			colors7.disabledColor = cs.DisabledButton;
			dropdown.captionText.color = cs._text;
			dropdown.colors = colors7;
		}
		Toggle[] checkboxes = Checkboxes;
		foreach (Toggle toggle in checkboxes)
		{
			ColorBlock colors8 = toggle.colors;
			colors8.normalColor = cs.TabBackground;
			colors8.highlightedColor = cs.TabHighlighted;
			colors8.pressedColor = cs.TabSelected;
			colors8.disabledColor = cs.DisabledButton;
			toggle.colors = colors8;
		}
		Spinner[] plusMinus = PlusMinus;
		foreach (Spinner spinner in plusMinus)
		{
			ColorBlock colors9 = spinner.colors;
			colors9.normalColor = cs.TabBackground;
			colors9.highlightedColor = cs.TabHighlighted;
			colors9.pressedColor = cs.TabSelected;
			colors9.disabledColor = cs.DisabledButton;
			spinner.textComponent.color = cs._text;
			spinner.colors = colors9;
		}
		InputField[] array3 = textFields;
		foreach (InputField inputField in array3)
		{
			ColorBlock colors10 = inputField.colors;
			colors10.normalColor = cs.TabBackground;
			colors10.highlightedColor = cs.TabHighlighted;
			colors10.pressedColor = cs.TabSelected;
			colors10.disabledColor = cs.DisabledButton;
			inputField.textComponent.color = cs._text;
			inputField.placeholder.color = cs._text;
			inputField.colors = colors10;
		}
		Image[] array4 = textboxes;
		foreach (Image image5 in array4)
		{
			image5.color = cs.TextboxBackground;
		}
		foreach (ApplyTheme at in FindObjectsByType<ApplyTheme>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			at.Refresh();
		}
		M3Skin.OnSchemeApplied(this, cs);
	}

	public void LoadSchemes()
	{
		for (int i = 0; i < colourSchemes.Count; i++)
		{
			schemeList.DataSource.Add(colourSchemes[i].schemeName);
		}
	}

	public void SelectColourScheme()
	{
		selectedColourScheme = schemeList.DataSource[schemeList.SelectedIndex];
		int num = selectedColourScheme.IndexOf("(");
		if (num > 0)
		{
			selectedColourScheme = selectedColourScheme.Substring(0, num).Trim();
		}
	}

	public void ApplyColourScheme()
	{
		if (string.IsNullOrEmpty(selectedColourScheme))
		{
			return;
		}
		PlayerPrefs.SetString("Colour Scheme", selectedColourScheme);
		string resolved = M3Palette.ResolveAuto(selectedColourScheme);
		ColourScheme previous = selectedScheme;
		ColourScheme next = colourSchemes.Find((ColourScheme x) => x.schemeName == resolved)
			?? colourSchemes.Find((ColourScheme x) => x.schemeName.Contains(resolved));
		if (next == null)
		{
			return;
		}
		selectedScheme = next;
		UpdateColourScheme(selectedScheme);

		string newTextHex = colorToHex(selectedScheme._text);
		string newHeaderHex = colorToHex(selectedScheme.eventLogHeader);
		string oldTextHex = previous != null ? colorToHex(previous._text) : null;
		string oldHeaderHex = previous != null ? colorToHex(previous.eventLogHeader) : null;

		if (EventHandler.instance != null)
		{
			EventHandler.instance.eventsTextColour = newTextHex;
			if (!string.IsNullOrEmpty(oldTextHex))
			{
				if (EventHandler.instance.events != null && !string.IsNullOrEmpty(EventHandler.instance.events.text))
				{
					string updated = EventHandler.instance.events.text;
					if (oldHeaderHex != null) updated = updated.Replace("<color=#" + oldHeaderHex + ">", "<color=#" + newHeaderHex + ">");
					updated = updated.Replace("<color=#" + oldTextHex + ">", "<color=#" + newTextHex + ">");
					EventHandler.instance.events.text = updated;
				}
				if (EventHandler.instance.EventLogTextObjects != null)
				{
					foreach (GameObject go in EventHandler.instance.EventLogTextObjects)
					{
						if (go == null) continue;
						Text t = go.GetComponent<Text>();
						if (t == null || string.IsNullOrEmpty(t.text)) continue;
						string updated = t.text;
						if (oldHeaderHex != null) updated = updated.Replace("<color=#" + oldHeaderHex + ">", "<color=#" + newHeaderHex + ">");
						updated = updated.Replace("<color=#" + oldTextHex + ">", "<color=#" + newTextHex + ">");
						t.text = updated;
					}
				}
			}
		}
		AgeHandler ageHandler = FindFirstObjectByType<AgeHandler>();
		if (ageHandler != null)
		{
			ageHandler.eventsHeaderTextColour = newHeaderHex;
		}
		EH.GeneralAlert("Colour Scheme", "Applied '" + selectedColourScheme + "'.");
	}

	public static string colorToHex(Color32 color)
	{
		return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
	}

	private Color HexToColor(string hex)
	{
		hex = hex.Substring(0, hex.Length - 2);
		byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
		byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
		byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
		return new Color32(r, g, b, byte.MaxValue);
	}
}
