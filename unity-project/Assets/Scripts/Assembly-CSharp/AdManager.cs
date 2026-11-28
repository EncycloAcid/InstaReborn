using UnityEngine;

// Offline rebuild: the original Tapjoy ad service is gone and its SDK is 32-bit only.
// The rewarded-ad buttons (in debt, cinema, music studio) now grant their reward directly,
// and the between-lives interstitial is skipped. Public method names are unchanged because
// scene buttons call ShowInDebtAd / ShowCinemaAd / ShowMusicStudioAd by name.
public class AdManager : MonoBehaviour
{
	public static AdManager instance;

	// Kept so existing serialized scene data still maps onto this component.
	[SerializeField]
	public string androidSDK = "";

	[SerializeField]
	public string iosSDK = "";

	[SerializeField]
	private string unityAndroidGameId = "";

	[SerializeField]
	private string unityiosGameId = "";

	public void Awake()
	{
		instance = this;
	}

	public void ShowIntervalAd()
	{
		if (AdTracker.instance != null)
		{
			AdTracker.instance.ResetAdCounter();
		}
	}

	public void ShowInDebtAd()
	{
		InDebtReward();
	}

	public void ShowCinemaAd()
	{
		CinemaReward();
	}

	public void ShowMusicStudioAd()
	{
		MusicStudioReward();
	}

	private void CinemaReward()
	{
		int num = 25;
		if (You.instance.alive)
		{
			You.instance.happiness += num;
			EventHandler.instance.GeneralAlert("Great Film!", "Your happiness has increased by " + num.ToString("N0") + ".");
			EventHandler.instance.GenericEvent("\nI saw a film at the cinema.", false);
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQHQ", 100.0, (bool success) =>
				{
				});
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Great Film!", "Your character is dead, so we can't make them any happier :(");
		}
	}

	private void InDebtReward()
	{
		int num = 25000;
		if (You.instance.alive)
		{
			You.instance.bankBalance += num;
			EventHandler.instance.GeneralAlert("Easy Money", num.ToString("N0") + " has been wired to your bank account.");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Easy Money", "Your character is dead, so we can't wire the funds :(");
		}
	}

	private void MusicStudioReward()
	{
		BandHandler.instance.maxRecordsPerYear++;
		EventHandler.instance.GeneralAlert("Someone's Listening", "Your sponsor has unlocked an extra recording slot in the studio.");
		if (BandHandler.instance.maxRecordsPerYear >= 4)
		{
			MusicDashboardController.instance.StudioTimeAdDisable();
		}
	}
}
