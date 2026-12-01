using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class ApplyTheme : MonoBehaviour
{
	public enum _UIType
	{
		NavBar = 0,
		NavBarButtons = 1,
		Page = 2,
		Button = 3,
		Slider = 4,
		Scrollbar = 5,
		List = 6,
		ListTab = 7,
		ActiveTab = 8,
		Panel = 9,
		Text = 10,
		Dropdown = 11,
		ProgressbarBackground = 12,
		Progressbar = 13,
		Checkbox = 14,
		PlusMinus = 15,
		Textfield = 16,
		Textbox = 17
	}

	public _UIType UIType;

	private void Start()
	{
		Refresh();
	}

	public void Refresh()
	{
		if (ColourSchemeManager.instance == null || ColourSchemeManager.instance.selectedScheme == null)
		{
			return;
		}
		ColourSchemeManager.ColourScheme cs = ColourSchemeManager.instance.selectedScheme;
		bool isM3 = M3Palette.IsM3(cs.schemeName);
		if (UIType == _UIType.NavBar)
		{
			Image img = GetComponent<Image>();
			if (img != null) img.color = cs.NavBar;
			return;
		}
		if (UIType == _UIType.NavBarButtons)
		{
			if (isM3) return;
			Button b = GetComponent<Button>();
			if (b == null) return;
			ColorBlock colors = b.colors;
			colors.normalColor = cs.PageBackground;
			colors.highlightedColor = cs.HighlightedButton;
			colors.pressedColor = cs.PressedButton;
			colors.disabledColor = cs.DisabledButton;
			b.colors = colors;
			return;
		}
		if (UIType == _UIType.Page)
		{
			Image img = GetComponent<Image>();
			if (img != null) img.color = cs.PageBackground;
			return;
		}
		if (UIType == _UIType.Button)
		{
			if (isM3) return;
			Button b = GetComponent<Button>();
			if (b == null) return;
			ColorBlock colors2 = b.colors;
			colors2.normalColor = cs.NormalButton;
			colors2.highlightedColor = cs.HighlightedButton;
			colors2.pressedColor = cs.PressedButton;
			colors2.disabledColor = cs.DisabledButton;
			b.colors = colors2;
			return;
		}
		if (UIType == _UIType.Slider)
		{
			if (isM3) return;
			Slider slider = GetComponent<Slider>();
			if (slider == null) return;
			ColorBlock colors3 = slider.colors;
			colors3.normalColor = cs.NormalButton;
			colors3.highlightedColor = cs.HighlightedButton;
			colors3.pressedColor = cs.PressedButton;
			colors3.disabledColor = cs.DisabledButton;
			slider.colors = colors3;
			return;
		}
		if (UIType == _UIType.ListTab)
		{
			if (isM3) return;
			Button b = GetComponent<Button>();
			if (b == null) return;
			ColorBlock colors4 = b.colors;
			colors4.normalColor = cs.TabBackground;
			colors4.highlightedColor = cs.TabHighlighted;
			colors4.pressedColor = cs.TabSelected;
			colors4.disabledColor = cs.DisabledButton;
			b.colors = colors4;
			return;
		}
		if (UIType == _UIType.ActiveTab)
		{
			if (isM3) return;
			Button b = GetComponent<Button>();
			if (b == null) return;
			ColorBlock colors5 = b.colors;
			colors5.normalColor = cs.TabSelected;
			colors5.highlightedColor = cs.TabHighlighted;
			colors5.pressedColor = cs.TabSelected;
			colors5.disabledColor = cs.DisabledButton;
			b.colors = colors5;
			return;
		}
		if (UIType == _UIType.List)
		{
			ListView lv = GetComponent<ListView>();
			if (lv != null)
			{
				lv.BackgroundColor = cs.ListBackground;
				lv.HighlightedBackgroundColor = cs.ListHighlighted;
				lv.SelectedBackgroundColor = cs.ListSelected;
				lv.TextColor = cs._text;
			}
		}
		if (UIType == _UIType.Scrollbar)
		{
			Scrollbar sb = GetComponent<Scrollbar>();
			if (sb == null) return;
			ColorBlock colors6 = sb.colors;
			colors6.normalColor = cs.DisabledButton;
			colors6.highlightedColor = cs.DisabledButton;
			colors6.pressedColor = cs.PressedButton;
			colors6.disabledColor = cs.DisabledButton;
			sb.colors = colors6;
		}
		else if (UIType == _UIType.Panel)
		{
			Image img = GetComponent<Image>();
			if (img != null) img.color = cs.PanelBackground;
		}
		else if (UIType == _UIType.Text)
		{
			if (isM3 && GetComponentInParent<Dialog>() != null) return;
			Text txt = GetComponent<Text>();
			if (txt != null) txt.color = cs._text;
		}
		else if (UIType == _UIType.ProgressbarBackground)
		{
			Image img = GetComponent<Image>();
			if (img != null) img.color = cs.BarBackground;
		}
		else if (UIType == _UIType.Progressbar)
		{
			Image img = GetComponent<Image>();
			if (img != null) img.color = cs.BarMain;
		}
		else if (UIType == _UIType.Dropdown)
		{
			Dropdown dd = GetComponent<Dropdown>();
			if (dd == null) return;
			ColorBlock colors7 = dd.colors;
			colors7.normalColor = cs.TabBackground;
			colors7.highlightedColor = cs.TabHighlighted;
			colors7.pressedColor = cs.TabSelected;
			colors7.disabledColor = cs.DisabledButton;
			if (dd.captionText != null) dd.captionText.color = cs._text;
			dd.colors = colors7;
		}
		else if (UIType == _UIType.Checkbox)
		{
			if (isM3) return;
			Toggle tg = GetComponent<Toggle>();
			if (tg == null) return;
			ColorBlock colors8 = tg.colors;
			colors8.normalColor = cs.TabBackground;
			colors8.highlightedColor = cs.TabHighlighted;
			colors8.pressedColor = cs.TabSelected;
			colors8.disabledColor = cs.DisabledButton;
			tg.colors = colors8;
		}
		else if (UIType == _UIType.PlusMinus)
		{
			Spinner sp = GetComponent<Spinner>();
			if (sp == null) return;
			ColorBlock colors9 = sp.colors;
			colors9.normalColor = cs.TabBackground;
			colors9.highlightedColor = cs.TabHighlighted;
			colors9.pressedColor = cs.TabSelected;
			colors9.disabledColor = cs.DisabledButton;
			if (sp.textComponent != null) sp.textComponent.color = cs._text;
			sp.colors = colors9;
		}
		else if (UIType == _UIType.Textfield)
		{
			InputField field = GetComponent<InputField>();
			if (field == null) return;
			ColorBlock colors10 = field.colors;
			colors10.normalColor = cs.TabBackground;
			colors10.highlightedColor = cs.TabHighlighted;
			colors10.pressedColor = cs.TabSelected;
			colors10.disabledColor = cs.DisabledButton;
			if (field.textComponent != null) field.textComponent.color = cs._text;
			if (field.placeholder != null)
			{
				Color ph = cs._text;
				if (isM3) ph.a = 0.6f;
				field.placeholder.color = ph;
			}
			field.colors = colors10;
		}
		else if (UIType == _UIType.Textbox)
		{
			Image img = GetComponent<Image>();
			if (img != null) img.color = cs.TextboxBackground;
		}
	}
}
