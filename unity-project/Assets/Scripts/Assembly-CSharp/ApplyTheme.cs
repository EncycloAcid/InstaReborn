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
		ApplyThemeColours();
		// Offline rebuild: re-apply an M3 role colour (quiet/destructive) this just reset.
		M3Role role = GetComponent<M3Role>();
		if (role != null)
		{
			role.Apply();
		}
	}

	private void ApplyThemeColours()
	{
		if (UIType == _UIType.NavBar)
		{
			GetComponent<Image>().color = ColourSchemeManager.instance.selectedScheme.NavBar;
			return;
		}
		if (UIType == _UIType.NavBarButtons)
		{
			ColorBlock colors = GetComponent<Button>().colors;
			colors.normalColor = ColourSchemeManager.instance.selectedScheme.PageBackground;
			colors.highlightedColor = ColourSchemeManager.instance.selectedScheme.HighlightedButton;
			colors.pressedColor = ColourSchemeManager.instance.selectedScheme.PressedButton;
			colors.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Button>().colors = colors;
			return;
		}
		if (UIType == _UIType.Page)
		{
			GetComponent<Image>().color = ColourSchemeManager.instance.selectedScheme.PageBackground;
			return;
		}
		if (UIType == _UIType.Button)
		{
			ColorBlock colors2 = GetComponent<Button>().colors;
			colors2.normalColor = ColourSchemeManager.instance.selectedScheme.NormalButton;
			colors2.highlightedColor = ColourSchemeManager.instance.selectedScheme.HighlightedButton;
			colors2.pressedColor = ColourSchemeManager.instance.selectedScheme.PressedButton;
			colors2.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Button>().colors = colors2;
			return;
		}
		if (UIType == _UIType.Slider)
		{
			ColorBlock colors3 = GetComponent<Button>().colors;
			colors3.normalColor = ColourSchemeManager.instance.selectedScheme.NormalButton;
			colors3.highlightedColor = ColourSchemeManager.instance.selectedScheme.HighlightedButton;
			colors3.pressedColor = ColourSchemeManager.instance.selectedScheme.PressedButton;
			colors3.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Button>().colors = colors3;
			return;
		}
		if (UIType == _UIType.ListTab)
		{
			ColorBlock colors4 = GetComponent<Button>().colors;
			colors4.normalColor = ColourSchemeManager.instance.selectedScheme.TabBackground;
			colors4.highlightedColor = ColourSchemeManager.instance.selectedScheme.TabHighlighted;
			colors4.pressedColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors4.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Button>().colors = colors4;
			return;
		}
		if (UIType == _UIType.ActiveTab)
		{
			ColorBlock colors5 = GetComponent<Button>().colors;
			colors5.normalColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors5.highlightedColor = ColourSchemeManager.instance.selectedScheme.TabHighlighted;
			colors5.pressedColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors5.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Button>().colors = colors5;
			return;
		}
		if (UIType == _UIType.List)
		{
			GetComponent<ListView>().BackgroundColor = ColourSchemeManager.instance.selectedScheme.ListBackground;
			GetComponent<ListView>().HighlightedBackgroundColor = ColourSchemeManager.instance.selectedScheme.ListHighlighted;
			GetComponent<ListView>().SelectedBackgroundColor = ColourSchemeManager.instance.selectedScheme.ListSelected;
			GetComponent<ListView>().TextColor = ColourSchemeManager.instance.selectedScheme._text;
		}
		if (UIType == _UIType.Scrollbar)
		{
			ColorBlock colors6 = GetComponent<Scrollbar>().colors;
			colors6.normalColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			colors6.highlightedColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			colors6.pressedColor = ColourSchemeManager.instance.selectedScheme.PressedButton;
			colors6.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Scrollbar>().colors = colors6;
		}
		else if (UIType == _UIType.Panel)
		{
			GetComponent<Image>().color = ColourSchemeManager.instance.selectedScheme.PanelBackground;
		}
		else if (UIType == _UIType.Text)
		{
			GetComponent<Text>().color = ColourSchemeManager.instance.selectedScheme._text;
		}
		else if (UIType == _UIType.ProgressbarBackground)
		{
			GetComponent<Image>().color = ColourSchemeManager.instance.selectedScheme.BarBackground;
		}
		else if (UIType == _UIType.Progressbar)
		{
			GetComponent<Image>().color = ColourSchemeManager.instance.selectedScheme.BarMain;
		}
		else if (UIType == _UIType.Dropdown)
		{
			ColorBlock colors7 = GetComponent<Dropdown>().colors;
			colors7.normalColor = ColourSchemeManager.instance.selectedScheme.TabBackground;
			colors7.highlightedColor = ColourSchemeManager.instance.selectedScheme.TabHighlighted;
			colors7.pressedColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors7.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Dropdown>().captionText.color = ColourSchemeManager.instance.selectedScheme._text;
			GetComponent<Dropdown>().colors = colors7;
		}
		else if (UIType == _UIType.Checkbox)
		{
			ColorBlock colors8 = GetComponent<Toggle>().colors;
			colors8.normalColor = ColourSchemeManager.instance.selectedScheme.TabBackground;
			colors8.highlightedColor = ColourSchemeManager.instance.selectedScheme.TabHighlighted;
			colors8.pressedColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors8.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Toggle>().colors = colors8;
		}
		else if (UIType == _UIType.PlusMinus)
		{
			ColorBlock colors9 = GetComponent<Spinner>().colors;
			colors9.normalColor = ColourSchemeManager.instance.selectedScheme.TabBackground;
			colors9.highlightedColor = ColourSchemeManager.instance.selectedScheme.TabHighlighted;
			colors9.pressedColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors9.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<Spinner>().textComponent.color = ColourSchemeManager.instance.selectedScheme._text;
			GetComponent<Spinner>().colors = colors9;
		}
		else if (UIType == _UIType.Textfield)
		{
			ColorBlock colors10 = GetComponent<InputField>().colors;
			colors10.normalColor = ColourSchemeManager.instance.selectedScheme.TabBackground;
			colors10.highlightedColor = ColourSchemeManager.instance.selectedScheme.TabHighlighted;
			colors10.pressedColor = ColourSchemeManager.instance.selectedScheme.TabSelected;
			colors10.disabledColor = ColourSchemeManager.instance.selectedScheme.DisabledButton;
			GetComponent<InputField>().textComponent.color = ColourSchemeManager.instance.selectedScheme._text;
			GetComponent<InputField>().placeholder.color = ColourSchemeManager.instance.selectedScheme._text;
			GetComponent<InputField>().colors = colors10;
		}
		else if (UIType == _UIType.Textbox)
		{
			GetComponent<Image>().color = ColourSchemeManager.instance.selectedScheme.TextboxBackground;
		}
	}
}
