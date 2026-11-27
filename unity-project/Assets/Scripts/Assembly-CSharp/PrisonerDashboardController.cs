using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PrisonerDashboardController : MonoBehaviour
{
	public Text crime;

	public Text yearsSentenced;

	public Text ageWhenReleased;

	public Text prisonRank;

	public Text yearsRemaining;

	public Button AppealButton;

	private void OnEnable()
	{
		int num = You.instance.crimes.Last().releaseAge - You.instance.age;
		crime.text = "<b>Crime</b> \n" + You.instance.crimes.Last().crime;
		yearsSentenced.text = "<b>Years Sentenced</b> \n" + You.instance.crimes.Last().prisonTime;
		yearsRemaining.text = "<b>Years Remaining</b> \n" + You.instance.crimes.Last().yearsRemaining;
		ageWhenReleased.text = "<b>Age When Released</b> \n" + You.instance.crimes.Last().releaseAge;
		prisonRank.text = "<b>Notoriety</b> \n" + getPrisonRank();
		if (You.instance.crimes.Last().yearsRemaining >= 5)
		{
			AppealButton.interactable = true;
		}
		else
		{
			AppealButton.interactable = false;
		}
	}

	private string getPrisonRank()
	{
		string result = string.Empty;
		if (You.instance.prisonerReputation < 0)
		{
			result = "Shower Boy";
		}
		else if (You.instance.prisonerReputation >= 0 && You.instance.prisonerReputation < 40)
		{
			result = "Newcomer";
		}
		else if (You.instance.prisonerReputation >= 40 && You.instance.prisonerReputation < 80)
		{
			result = "Fearless";
		}
		else if (You.instance.prisonerReputation >= 80 && You.instance.prisonerReputation < 140)
		{
			result = "Big Boss";
		}
		else if (You.instance.prisonerReputation >= 140 && You.instance.prisonerReputation < 200)
		{
			result = "Criminal Mastermind";
		}
		else if (You.instance.prisonerReputation >= 200)
		{
			result = "Criminal Mastermind";
		}
		return result;
	}
}
