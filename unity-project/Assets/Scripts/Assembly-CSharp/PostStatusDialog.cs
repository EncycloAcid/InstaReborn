using UnityEngine;
using UnityEngine.UI;

public class PostStatusDialog : MonoBehaviour
{
	public Text charactersRemaining;

	public Text companyHeader;

	public Dropdown intentDropdown;

	public Dropdown companyDropdown;

	public InputField writtenStatus;

	private int characterLimit = 280;

	private int remainingCharacters;

	public string intent;

	public string status;

	public string company;

	private Dropdown.OptionData advertisingData = new Dropdown.OptionData();

	private void OnEnable()
	{
		companyDropdown.options.Clear();
		advertisingData.text = "Advertising";
		for (int i = 0; i < JobsHandler.instance.companies.Count; i++)
		{
			companyDropdown.options.Add(new Dropdown.OptionData
			{
				text = JobsHandler.instance.companies[i].name
			});
		}
		writtenStatus.text = string.Empty;
		CheckAdvertising();
		intentDropdown.RefreshShownValue();
		companyDropdown.RefreshShownValue();
	}

	private void Update()
	{
		AdvertisingCheck();
		intent = intentDropdown.captionText.text;
		company = companyDropdown.captionText.text;
		status = writtenStatus.text;
		remainingCharacters = characterLimit - status.Length;
		charactersRemaining.text = "Remaining characters: " + remainingCharacters.ToString("N0");
	}

	private void AdvertisingCheck()
	{
		if (intent.Equals("Advertising"))
		{
			companyHeader.gameObject.SetActive(true);
			companyDropdown.gameObject.SetActive(true);
		}
		else
		{
			companyHeader.gameObject.SetActive(false);
			companyDropdown.gameObject.SetActive(false);
		}
	}

	public bool Validate()
	{
		bool flag = status.Length <= characterLimit;
		if (!flag)
		{
			writtenStatus.Select();
		}
		return flag;
	}

	private void CheckAdvertising()
	{
		if (SocialMediaHandler.instance.advertisedThisYear)
		{
			intentDropdown.options.Remove(advertisingData);
			SocialMediaHandler.instance.advertisingAdded = false;
		}
		else if (!SocialMediaHandler.instance.advertisingAdded)
		{
			intentDropdown.options.Add(advertisingData);
			SocialMediaHandler.instance.advertisingAdded = true;
		}
	}
}
