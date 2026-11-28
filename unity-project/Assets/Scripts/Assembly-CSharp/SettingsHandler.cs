using UnityEngine;
using UnityEngine.UI;

public class SettingsHandler : MonoBehaviour
{
	public Text eventsLogHeader;

	public Slider eventsLogSpeed;

	public Toggle ageInHeader;

	public Toggle notchBufferToggle;

	public GameObject notchBufferGFX;

	public Toggle autoSave;

	public Toggle enableWeirdWorldEvents;

	public Toggle seasonalEvents;

	public Toggle disasterNofitications;

	public Toggle familyNofitications;

	public Toggle warNofitications;

	public Toggle GDPRConsent;

	public static SettingsHandler instance;

	private void Awake()
	{
		instance = this;
		if (PlayerPrefs.HasKey("EventsLogSpeed"))
		{
			eventsLogSpeed.value = PlayerPrefs.GetFloat("EventsLogSpeed");
		}
		else
		{
			eventsLogSpeed.value = 255f;
		}
		ChangeSpeedInHeader();
		PreferencesStartup();
	}

	private void Start()
	{
		IPhoneXNotchCheck();
		// Offline build: the notch/status bar is now handled automatically (M3ScreenFit safe area),
		// so the old manual buffer is switched off and its toggle hidden.
		notchBufferGFX.SetActive(false);
		notchBufferToggle.gameObject.SetActive(false);
		OfflineSettings.Apply(this);
	}

	public void ChangeSpeedInHeader()
	{
		eventsLogHeader.text = "Events Log Scroll Speed: " + eventsLogSpeed.value;
		PlayerPrefs.SetFloat("EventsLogSpeed", eventsLogSpeed.value);
	}

	public void SignOutGPGS()
	{
		EventHandler.instance.GeneralAlert("Offline Build", "This offline build doesn't use Google Play Games, so there's nothing to sign out of.");
	}

	private void PreferencesStartup()
	{
		if (!PlayerPrefs.HasKey("AgeInHeader"))
		{
			PlayerPrefs.SetInt("AgeInHeader", 1);
		}
		else if (PlayerPrefs.GetInt("AgeInHeader") == 1)
		{
			ageInHeader.isOn = true;
		}
		else if (PlayerPrefs.GetInt("AgeInHeader") == 0)
		{
			ageInHeader.isOn = false;
		}
		if (!PlayerPrefs.HasKey("NotchBuffer"))
		{
			PlayerPrefs.SetInt("NotchBuffer", 0);
			notchBufferToggle.isOn = false;
		}
		else if (PlayerPrefs.GetInt("NotchBuffer") == 1)
		{
			notchBufferToggle.isOn = true;
			notchBufferGFX.gameObject.SetActive(true);
		}
		else if (PlayerPrefs.GetInt("NotchBuffer") == 0)
		{
			notchBufferToggle.isOn = false;
			notchBufferGFX.gameObject.SetActive(false);
		}
		if (!PlayerPrefs.HasKey("Autosave"))
		{
			PlayerPrefs.SetInt("Autosave", 0);
		}
		else if (PlayerPrefs.GetInt("Autosave") == 1)
		{
			autoSave.isOn = true;
		}
		else if (PlayerPrefs.GetInt("Autosave") == 0)
		{
			autoSave.isOn = false;
		}
		if (!PlayerPrefs.HasKey("WeirdWorldEvents"))
		{
			PlayerPrefs.SetInt("WeirdWorldEvents", 1);
		}
		else if (PlayerPrefs.GetInt("WeirdWorldEvents") == 1)
		{
			enableWeirdWorldEvents.isOn = true;
		}
		else if (PlayerPrefs.GetInt("WeirdWorldEvents") == 0)
		{
			enableWeirdWorldEvents.isOn = false;
		}
		if (!PlayerPrefs.HasKey("SeasonalEvents"))
		{
			PlayerPrefs.SetInt("SeasonalEvents", 1);
		}
		else if (PlayerPrefs.GetInt("SeasonalEvents") == 1)
		{
			seasonalEvents.isOn = true;
		}
		else if (PlayerPrefs.GetInt("SeasonalEvents") == 0)
		{
			seasonalEvents.isOn = false;
		}
		if (!PlayerPrefs.HasKey("GDPRConsent"))
		{
			PlayerPrefs.SetInt("GDPRConsent", 0);
		}
		else if (PlayerPrefs.GetInt("GDPRConsent") == 1)
		{
			GDPRConsent.isOn = true;
		}
		else if (PlayerPrefs.GetInt("GDPRConsent") == 0)
		{
			GDPRConsent.isOn = false;
		}
		if (!PlayerPrefs.HasKey("DisasterNotifications"))
		{
			PlayerPrefs.SetInt("DisasterNotifications", 1);
		}
		else if (PlayerPrefs.GetInt("DisasterNotifications") == 1)
		{
			disasterNofitications.isOn = true;
		}
		else if (PlayerPrefs.GetInt("DisasterNotifications") == 0)
		{
			disasterNofitications.isOn = false;
		}
		if (!PlayerPrefs.HasKey("FamilyNotifications"))
		{
			PlayerPrefs.SetInt("FamilyNotifications", 1);
		}
		else if (PlayerPrefs.GetInt("FamilyNotifications") == 1)
		{
			familyNofitications.isOn = true;
		}
		else if (PlayerPrefs.GetInt("FamilyNotifications") == 0)
		{
			familyNofitications.isOn = false;
		}
		if (!PlayerPrefs.HasKey("WarNotifications"))
		{
			PlayerPrefs.SetInt("WarNotifications", 1);
		}
		else if (PlayerPrefs.GetInt("WarNotifications") == 1)
		{
			warNofitications.isOn = true;
		}
		else if (PlayerPrefs.GetInt("WarNotifications") == 0)
		{
			warNofitications.isOn = false;
		}
	}

	public void ToggleAgeInHeader()
	{
		if (ageInHeader.isOn)
		{
			PlayerPrefs.SetInt("AgeInHeader", 1);
		}
		else if (!ageInHeader.isOn)
		{
			PlayerPrefs.SetInt("AgeInHeader", 0);
		}
	}

	public void ToggleAutosave()
	{
		if (autoSave.isOn)
		{
			PlayerPrefs.SetInt("Autosave", 1);
		}
		else if (!autoSave.isOn)
		{
			PlayerPrefs.SetInt("Autosave", 0);
		}
	}

	public void ToggleWeirdWorldEvents()
	{
		if (enableWeirdWorldEvents.isOn)
		{
			PlayerPrefs.SetInt("WeirdWorldEvents", 1);
		}
		else if (!enableWeirdWorldEvents.isOn)
		{
			PlayerPrefs.SetInt("WeirdWorldEvents", 0);
		}
	}

	public void ToggleSeasonalEvents()
	{
		if (seasonalEvents.isOn)
		{
			PlayerPrefs.SetInt("SeasonalEvents", 1);
		}
		else if (!seasonalEvents.isOn)
		{
			PlayerPrefs.SetInt("SeasonalEvents", 0);
		}
	}

	public void ToggleWarNotifications()
	{
		if (warNofitications.isOn)
		{
			PlayerPrefs.SetInt("WarNotifications", 1);
		}
		else if (!warNofitications.isOn)
		{
			PlayerPrefs.SetInt("WarNotifications", 0);
		}
	}

	public void ToggleDisasterNotifications()
	{
		if (disasterNofitications.isOn)
		{
			PlayerPrefs.SetInt("DisasterNotifications", 1);
		}
		else if (!disasterNofitications.isOn)
		{
			PlayerPrefs.SetInt("DisasterNotifications", 0);
		}
	}

	public void ToggleFamilyNotifications()
	{
		if (familyNofitications.isOn)
		{
			PlayerPrefs.SetInt("FamilyNotifications", 1);
		}
		else if (!familyNofitications.isOn)
		{
			PlayerPrefs.SetInt("FamilyNotifications", 0);
		}
	}

	public void ToggleGDPRConsent()
	{
		if (GDPRConsent.isOn)
		{
			PlayerPrefs.SetInt("GDPRConsent", 1);
		}
		else if (!GDPRConsent.isOn)
		{
			PlayerPrefs.SetInt("GDPRConsent", 0);
		}
	}

	private void IPhoneXNotchCheck()
	{
	}

	public void TogglePhoneNotchBuffer()
	{
		if (notchBufferToggle.isOn)
		{
			PlayerPrefs.SetInt("NotchBuffer", 1);
			notchBufferGFX.gameObject.SetActive(true);
		}
		else if (!notchBufferToggle.isOn)
		{
			PlayerPrefs.SetInt("NotchBuffer", 0);
			notchBufferGFX.gameObject.SetActive(false);
		}
	}
}
