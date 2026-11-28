using UIWidgets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsHandler : MonoBehaviour
{
	public static OptionsHandler instance;

	public Text eventsLog;

	public AdButtonHandler adH;

	public Dialog newLifeDialog;

	private const string TwitterAddress = "https://twitter.com/intent/tweet";

	public GameObject CustomCharacterDesigner;

	private void Awake()
	{
		instance = this;
	}

	public void NewLife()
	{
		Dialog dialog = newLifeDialog.Clone();
		string title = "A New Life";
		string message = "Are you sure you want to start a new life?";
		DialogActions buttons = new DialogActions
		{
			{ "Random", NewLifeYes },
			{ "Custom", CustomLifeYes },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Random";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void ObituaryNewLifeRandom()
	{
		SceneManager.LoadScene("InstLife");
	}

	public void ObituaryNewLifeCustom()
	{
		CustomCharacterDesigner.SetActive(true);
	}

	private bool NewLifeYes()
	{
		SceneManager.LoadScene("InstLife");
		return true;
	}

	private bool CustomLifeYes()
	{
		CustomCharacterDesigner.SetActive(true);
		return true;
	}

	// The original opened the developer's changelog page, which no longer exists.
	public void LoadChangelog()
	{
		OfflineSettings.ShowWhatsNew();
	}

	public void LoadURL(string url)
	{
		Application.OpenURL(url);
	}

	public void ExitGame()
	{
		GameObject.Find("Handlers").GetComponent<SaveHandler>().Save();
		Application.Quit();
	}

	public void SendTweet(string text, string url, string related, string lang = "en")
	{
		Application.OpenURL("https://twitter.com/intent/tweet?text=" + UnityEngine.Networking.UnityWebRequest.EscapeURL(text) + "&amp;url=" + UnityEngine.Networking.UnityWebRequest.EscapeURL(url) + "&amp;related=" + UnityEngine.Networking.UnityWebRequest.EscapeURL(related) + "&amp;lang=" + UnityEngine.Networking.UnityWebRequest.EscapeURL(lang));
	}

	public void TakeScreenshot()
	{
		You component = GameObject.Find("Player").GetComponent<You>();
		ScreenCapture.CaptureScreenshot(component.fullName + " - " + component.CountryLivingIn.countryName + ".png");
	}
}
