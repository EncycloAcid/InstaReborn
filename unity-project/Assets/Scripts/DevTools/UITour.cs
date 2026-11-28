#if !UNITY_ANDROID
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// Dev-only (excluded from Android builds). Launch the Windows build with:
//   InstLife.exe -uitour <folder>
// It taps through the nav bar and sub-tabs and saves a screenshot of each screen, then quits.
public class UITour : MonoBehaviour
{
	private string outDir;
	private int shot;

	// Optional: -scheme "M3 Expressive Light" picks the colour scheme before the scene loads.
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void PickScheme()
	{
		string[] args = System.Environment.GetCommandLineArgs();
		int i = System.Array.IndexOf(args, "-scheme");
		if (i >= 0 && i + 1 < args.Length)
		{
			string scheme = args[i + 1];
			if (scheme == "light") scheme = M3Palette.LightName;   // short forms for scripts
			else if (scheme == "dark") scheme = M3Palette.DarkName;
			PlayerPrefs.SetString("Colour Scheme", scheme);
			PlayerPrefs.SetInt("M3SchemeMigrated", 1);
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		string[] args = System.Environment.GetCommandLineArgs();
		int i = System.Array.IndexOf(args, "-uitour");
		if (i < 0 || i + 1 >= args.Length)
		{
			return;
		}
		GameObject go = new GameObject("UITour");
		DontDestroyOnLoad(go);
		go.AddComponent<UITour>().outDir = args[i + 1];
	}

	private IEnumerator Start()
	{
		Directory.CreateDirectory(outDir);
		yield return new WaitForSecondsRealtime(4f);
		yield return Shot("start");
		CloseDialogs();
		yield return new WaitForSecondsRealtime(1f);
		// Live a few years so the events log has content.
		for (int i = 0; i < 6; i++)
		{
			TapAge();
			yield return new WaitForSecondsRealtime(0.6f);
			CloseDialogs();
		}
		yield return new WaitForSecondsRealtime(1f);
		yield return Shot("events_after_aging");

		string[] nav = { "Events Button", "Education Button", "Job Button", "Romance Button", "Home Button", "Personal Button", "Settings Button" };
		foreach (string name in nav)
		{
			if (Tap("Canvas/NavBar/" + name))
			{
				yield return new WaitForSecondsRealtime(1.2f);
				yield return Shot(name.Replace(" Button", "").ToLowerInvariant());
				yield return SubTabs(name);
			}
		}
		// A dialog: "Get 25k" pops the game's standard alert.
		foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
		{
			Text t = b.GetComponentInChildren<Text>();
			if (t != null && t.text.Trim() == "Get 25k")
			{
				b.onClick.Invoke();
				yield return new WaitForSecondsRealtime(1.5f);
				yield return Shot("dialog");
				CloseDialogs();
				break;
			}
		}
		// The rebuild's own full-screen pages.
		AchievementsPage.Show();
		yield return new WaitForSecondsRealtime(1f);
		yield return Shot("achievements");
		ClosePage("AchievementsPage");
		SaveSlotsPage.Show(true);
		yield return new WaitForSecondsRealtime(1f);
		yield return Shot("save_slots");
		ClosePage("SaveSlotsPage");
		TimelinePage.Show();
		yield return new WaitForSecondsRealtime(1f);
		yield return Shot("timeline");
		ClosePage("TimelinePage");
		if (You.instance != null)
		{
			You.instance.age = Mathf.Max(You.instance.age, StockMarket.MinAge); // investing is 18+
			You.instance.bankBalance = Mathf.Max(1, (int)You.instance.bankBalance) + 50000;
		}
		InvestmentsPage.Show();
		yield return new WaitForSecondsRealtime(1f);
		yield return Shot("investments");
		ClosePage("InvestmentsPage");
		Debug.Log("[UITour] done, " + shot + " screenshots in " + outDir);
		Application.Quit();
	}

	// Tap through the tab/selector children of the page this nav button opened.
	private IEnumerator SubTabs(string navName)
	{
		string container = navName switch
		{
			"Romance Button" => "Canvas/Family Page/RelationSelector",
			"Home Button" => "Canvas/Luxury Page/LuxurySelector",
			"Personal Button" => "Canvas/Personal Page/Tabs",
			"Settings Button" => "Canvas/Settings Page/Tabs",
			_ => null,
		};
		GameObject root = container == null ? null : GameObject.Find(container);
		if (root == null)
		{
			yield break;
		}
		Button[] buttons = root.GetComponentsInChildren<Button>(false);
		for (int i = 0; i < buttons.Length && i < 8; i++)
		{
			if (buttons[i] == null || !buttons[i].isActiveAndEnabled || !buttons[i].interactable)
			{
				continue;
			}
			Text label = buttons[i].GetComponentInChildren<Text>();
			string txt = label != null ? label.text : "";
			bool risky = false;
			foreach (string r in Risky)
			{
				risky |= txt.Contains(r);
			}
			if (risky)
			{
				continue;
			}
			try
			{
				buttons[i].onClick.Invoke();
			}
			catch (System.Exception e)
			{
				Debug.LogWarning("[UITour] tap failed: " + e.Message);
			}
			CloseDialogs();
			yield return new WaitForSecondsRealtime(1f);
			yield return Shot(navName.Replace(" Button", "").ToLowerInvariant() + "_tab" + i);
			foreach (string page in new[] { "AchievementsPage", "SaveSlotsPage", "TimelinePage", "InvestmentsPage" })
			{
				ClosePage(page);
			}
		}
	}

	// Press the first button of any open dialog (e.g. the "A New Life" popup) so pages are visible.
	private static readonly string[] SafeAnswers = { "Okay", "OK", "Ok", "Close", "No", "Cancel" };
	private static readonly string[] Risky = { "New Life", "Share", "Exit", "Load", "Save", "Reset", "Delete", "Quit", "Roadmap", "Help", "Rate", "Twitter", "Discord", "Reddit" };

	private static void CloseDialogs()
	{
		foreach (UIWidgets.Dialog d in Object.FindObjectsByType<UIWidgets.Dialog>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
		{
			foreach (Button b in d.GetComponentsInChildren<Button>(false))
			{
				Text t = b.GetComponentInChildren<Text>();
				string label = t != null ? t.text.Trim() : "";
				if (System.Array.IndexOf(SafeAnswers, label) >= 0)
				{
					b.onClick.Invoke();
					break;
				}
			}
		}
	}

	private static void TapAge()
	{
		foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
		{
			if (b.name == "Age Button" && b.interactable)
			{
				b.onClick.Invoke();
				return;
			}
		}
	}

	private static void ClosePage(string name)
	{
		GameObject page = GameObject.Find("Canvas/" + name);
		if (page != null)
		{
			Destroy(page);
		}
	}

	private bool Tap(string path)
	{
		GameObject go = GameObject.Find(path);
		Button b = go != null ? go.GetComponent<Button>() : null;
		if (b == null)
		{
			Debug.LogWarning("[UITour] not found: " + path);
			return false;
		}
		b.onClick.Invoke();
		return true;
	}

	private IEnumerator Shot(string label)
	{
		yield return new WaitForEndOfFrame();
		string file = Path.Combine(outDir, (shot++).ToString("00") + "_" + label + ".png");
		ScreenCapture.CaptureScreenshot(file);
		yield return null;
		yield return null;
	}
}
#endif
