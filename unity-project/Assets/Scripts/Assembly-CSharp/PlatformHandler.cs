using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class PlatformHandler : MonoBehaviour
{
	public static PlatformHandler instance;

	public Button SignOutOfGameServices;

	public string eventLogTemp;

	private string AndroidStoreLink = "market://details?id=com.instcoffee.instlife";

	private string HuaweiStoreLink = string.Empty;

	private string iOSStoreLink = string.Empty;

	public string installerName;

	private void Awake()
	{
		instance = this;
		installerName = Application.installerName;
		SignOutOfGameServicesCheck();
	}

	public void LoadStoreURL()
	{
		if (installerName.Contains("android"))
		{
			Application.OpenURL(AndroidStoreLink);
		}
		else if (installerName.Contains("huawei"))
		{
			Application.OpenURL(HuaweiStoreLink);
		}
	}

	public void ShareEventsLog()
	{
		eventLogTemp = string.Empty;
		for (int i = 0; i < EventHandler.instance.eventLog.Count; i++)
		{
			eventLogTemp = eventLogTemp + EventHandler.instance.eventLog[i] + "\n";
		}
		string body = Regex.Replace(eventLogTemp, "<.*?>", string.Empty);
		Share("Event Log: " + You.instance.fullName, body);
	}

	// Android share sheet (any app: messages, notes, email...). Android caps how much text can be
	// handed to another app, so very long lives keep only their most recent events.
	public static void Share(string subject, string body)
	{
		const int MaxChars = 100000;
		if (body.Length > MaxChars)
		{
			body = "(earlier events trimmed)\n" + body.Substring(body.Length - MaxChars);
		}
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent"))
			using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent"))
			using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				intent.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
				intent.Call<AndroidJavaObject>("setType", "text/plain");
				intent.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_SUBJECT"), subject);
				intent.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), body);
				using (AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Share"))
				{
					activity.Call("startActivity", chooser);
				}
			}
		}
		catch (System.Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Couldn't open the share menu: " + ex.Message);
		}
#else
		GUIUtility.systemCopyBuffer = subject + "\n\n" + body;
		EventHandler.instance.GeneralAlert("Copied", "Sharing is only on Android, so the text was copied to the clipboard.");
#endif
	}

	public void ShowLeaderboards()
	{
		// Offline build: the old leaderboards are personal records on the local trophy page.
		AchievementsPage.Show();
	}

	public void ShowAchievements()
	{
		AchievementsPage.Show();
	}

	private void SignOutOfGameServicesCheck()
	{
		SignOutOfGameServices.GetComponentInChildren<Text>().text = "Sign Out of Google Play";
	}
}
