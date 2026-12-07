using UnityEngine;
using UnityEngine.UI;

// Settings clean-up for the offline build: hides buttons whose services or pages no longer exist
// (Play Store "Rate", the developer's changelog, Play Games sign-out, ad/analytics privacy options)
// or that only lead to accounts inactive since 2019 (Facebook, X/Twitter, YouTube, Trello roadmap).
// The Wiki and Reddit links stay. "View Latest Changes" now shows what's new in this build.
public static class OfflineSettings
{
	private static readonly string[] MenuHidden = { "View Roadmap", "Facebook Link", "Twitter Link", "YouTube Link", "Rate Link" };
	private static readonly string[] SettingsHidden = { "Spacer (3)", "PrivacyHeader", "ToggleGDPRConsent", "DataPrivacyButton", "Sign Out Google Play" };

	public static void Apply(SettingsHandler settings)
	{
		GameObject canvas = GameObject.Find("Canvas");
		Transform menu = canvas != null ? canvas.transform.Find("Settings Page/Tabs/Tab1") : null;
		if (menu != null)
		{
			Transform rate = menu.Find("Rate Link");
			if (rate != null && rate.GetSiblingIndex() + 1 < menu.childCount)
			{
				Transform spacer = menu.GetChild(rate.GetSiblingIndex() + 1);
				if (spacer.name.StartsWith("Spacer"))
				{
					spacer.gameObject.SetActive(false); // the social row's divider
				}
			}
			foreach (string name in MenuHidden)
			{
				Hide(menu, name);
			}
			SetLabel(menu, "View Latest Update", "What's New in This Build");
		}
		InvestmentsPage.InstallEntry();
		TimelinePage.InstallEntry();
		EducationPlusPage.InstallEntry();
		Transform list = settings != null && settings.notchBufferToggle != null ? settings.notchBufferToggle.transform.parent : null;
		if (list != null)
		{
			foreach (string name in SettingsHidden)
			{
				Hide(list, name);
			}
		}
	}

	public static void ShowWhatsNew()
	{
		EventHandler.instance.GeneralAlert("What's New",
			"Offline rebuild of InstLife " + Application.version + ":\n\n" +
			"• Runs on modern 64-bit phones, no ads or sign-in\n" +
			"• Material 3 look with Auto/Dark/Light themes\n" +
			"• UI fits your screen and notch; adjustable size\n" +
			"• Achievements and personal records on your phone\n" +
			"• Real companies, modern jobs and world events\n" +
			"• Crash-safe saves with automatic backups");
	}

	private static void Hide(Transform parent, string name)
	{
		Transform t = parent.Find(name);
		if (t != null)
		{
			t.gameObject.SetActive(false);
		}
	}

	private static void SetLabel(Transform parent, string name, string text)
	{
		Transform t = parent.Find(name);
		Text label = t != null ? t.GetComponentInChildren<Text>(true) : null;
		if (label != null)
		{
			label.text = text;
		}
	}
}
