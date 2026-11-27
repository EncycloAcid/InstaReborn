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
		ShareAndroid(You.instance.fullName, body);
	}

	private void ShareAndroid(string subject, string body)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.content.Intent");
		AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent");
		androidJavaObject.Call<AndroidJavaObject>("setAction", new object[1] { androidJavaClass.GetStatic<string>("ACTION_SEND") });
		androidJavaObject.Call<AndroidJavaObject>("setType", new object[1] { "text/plain" });
		androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[2]
		{
			androidJavaClass.GetStatic<string>("EXTRA_SUBJECT"),
			"Event Log: " + subject
		});
		androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[2]
		{
			androidJavaClass.GetStatic<string>("EXTRA_TEXT"),
			body
		});
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject androidJavaObject2 = androidJavaClass2.GetStatic<AndroidJavaObject>("currentActivity");
		androidJavaObject2.Call("startActivity", androidJavaObject);
	}

	public void ShowLeaderboards()
	{
		EventHandler.instance.GeneralAlert("Offline Build", "Leaderboards need Google Play Games, which this offline build doesn't use.");
	}

	public void ShowAchievements()
	{
		EventHandler.instance.GeneralAlert("Offline Build", "Achievements need Google Play Games, which this offline build doesn't use.");
	}

	private void SignOutOfGameServicesCheck()
	{
		SignOutOfGameServices.GetComponentInChildren<Text>().text = "Sign Out of Google Play";
	}
}
