using UnityEngine;
using UnityEngine.UI;

public class MusicDashboardController : MonoBehaviour
{
	public static MusicDashboardController instance;

	public Dropdown yourSelectedArtist;

	public string selectedArtist;

	public Button CreateRecord;

	public Button GoOnTour;

	public Button ViewArtistStats;

	public Button Disband;

	public Button Revive;

	public Button studioTimeAdButton;

	private void Awake()
	{
		instance = this;
	}

	private void OnEnable()
	{
		RefreshBands();
	}

	public void RefreshBands()
	{
		yourSelectedArtist.options.Clear();
		for (int i = 0; i < You.instance.bands.Count; i++)
		{
			yourSelectedArtist.options.Add(new Dropdown.OptionData
			{
				text = You.instance.bands[i].artistName
			});
		}
		if (yourSelectedArtist.options.Count > 0)
		{
			yourSelectedArtist.captionText.text = yourSelectedArtist.options[yourSelectedArtist.value].text;
			yourSelectedArtist.value = 0;
			ReselectBand();
			return;
		}
		CreateRecord.interactable = false;
		GoOnTour.interactable = false;
		ViewArtistStats.interactable = false;
		Disband.interactable = false;
		Revive.interactable = false;
		if (BandHandler.instance.maxRecordsPerYear >= 4)
		{
			StudioTimeAdDisable();
		}
		else
		{
			StudioTimeAdEnable();
		}
	}

	public void ReselectBand()
	{
		if (!You.instance.bands[yourSelectedArtist.value].active)
		{
			CreateRecord.interactable = false;
			GoOnTour.interactable = false;
			ViewArtistStats.interactable = true;
			Disband.interactable = false;
			Revive.interactable = true;
			return;
		}
		CreateRecord.interactable = true;
		if (You.instance.bands[yourSelectedArtist.value].records.Count > 0)
		{
			if (You.instance.bands[yourSelectedArtist.value].canTour)
			{
				GoOnTour.interactable = true;
			}
			else
			{
				GoOnTour.interactable = false;
			}
		}
		else
		{
			GoOnTour.interactable = false;
		}
		ViewArtistStats.interactable = true;
		Disband.interactable = true;
		Revive.interactable = false;
		if (BandHandler.instance.maxRecordsPerYear >= 4)
		{
			StudioTimeAdDisable();
		}
		else
		{
			StudioTimeAdEnable();
		}
	}

	public void StudioTimeAdDisable()
	{
		studioTimeAdButton.interactable = false;
		studioTimeAdButton.GetComponentInChildren<Text>().text = "Studio Time Full";
	}

	public void StudioTimeAdEnable()
	{
		studioTimeAdButton.interactable = true;
		studioTimeAdButton.GetComponentInChildren<Text>().text = "        Get More Studio Time (Ad)";
	}
}
