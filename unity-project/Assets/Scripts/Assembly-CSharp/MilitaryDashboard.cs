using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MilitaryDashboard : MonoBehaviour
{
	public static MilitaryDashboard instance;

	private List<WarHandler.War> ongoingWars = new List<WarHandler.War>();

	public Text militaryHeader;

	public Text warWarning;

	public Text nameRankText;

	public Button enlistMilitaryButton;

	public Button dischargeButton;

	public Button AWOLButton;

	private void OnEnable()
	{
		checkOngoingWars();
		DisplayOngoingWars();
		DisplayNameRank();
		ButtonCheck();
	}

	private void Awake()
	{
		instance = this;
	}

	public void ButtonCheck()
	{
		if (!You.instance.enlistedMilitary)
		{
			if (MilitaryHandler.instance.canAttemptEnlist)
			{
				enlistMilitaryButton.interactable = true;
			}
			else
			{
				enlistMilitaryButton.interactable = false;
			}
			dischargeButton.interactable = false;
			AWOLButton.interactable = false;
		}
		else
		{
			enlistMilitaryButton.interactable = false;
			dischargeButton.interactable = true;
			AWOLButton.interactable = true;
		}
	}

	private void checkOngoingWars()
	{
		ongoingWars.Clear();
		foreach (WarHandler.War war in WarHandler.instance.wars)
		{
			if (war.status == WarHandler.War.warStatus.Ongoing)
			{
				ongoingWars.Add(war);
			}
		}
	}

	private void DisplayOngoingWars()
	{
		if (ongoingWars.Count > 0)
		{
			warWarning.gameObject.SetActive(true);
			warWarning.text = "<b>Attention!</b>\n\nCurrent conflicts:";
			{
				foreach (WarHandler.War war in WarHandler.instance.wars)
				{
					warWarning.text += "\n";
					warWarning.text += war.warName;
				}
				return;
			}
		}
		warWarning.gameObject.SetActive(false);
	}

	public void DisplayNameRank()
	{
		if (You.instance.enlistedMilitary)
		{
			militaryHeader.gameObject.SetActive(true);
			nameRankText.gameObject.SetActive(true);
			nameRankText.text = MilitaryHandler.instance.ranks[You.instance.currentMilitaryRank].abbreviation + " " + You.instance.fullName;
			Text text = nameRankText;
			text.text = text.text + "\n<b>Years Of Experience:</b> " + You.instance.yearsOfMilitaryExperience.ToString("N0");
		}
		else
		{
			militaryHeader.gameObject.SetActive(false);
			nameRankText.gameObject.SetActive(false);
		}
	}
}
