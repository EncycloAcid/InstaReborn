using UnityEngine;
using UnityEngine.UI;

public class MiscActionsTab : MonoBehaviour
{
	public Button lotteryButton;

	public Button drivingTest;

	public Button clubbingButton;

	public Button walkDownStreetButton;

	public Button suicideButton;

	public Button sexualityButton;

	public Button emigrateButton;

	public Button socialMediaButton;

	public Button holidayButton;

	private void OnEnable()
	{
		ButtonCheck();
	}

	private void ButtonCheck()
	{
		if (You.instance.age >= 12)
		{
			if (YearHandler.instance.socialMediaAvailable)
			{
				socialMediaButton.interactable = true;
			}
			suicideButton.interactable = true;
			if (!CustomCharacterHandler.instance.automaticallyAssignSexuality)
			{
				sexualityButton.interactable = true;
			}
		}
		if (You.instance.age >= 12 && !You.instance.prisoner)
		{
			walkDownStreetButton.interactable = true;
		}
		if (You.instance.age >= You.instance.CountryLivingIn.drivingAge && !You.instance.drivingLicense && !You.instance.paralysed)
		{
			drivingTest.interactable = true;
		}
		else
		{
			drivingTest.interactable = false;
		}
		if (You.instance.age >= 18)
		{
			if (!LotteryHandler.instance.playedThisYear)
			{
				lotteryButton.interactable = true;
			}
			clubbingButton.interactable = true;
			emigrateButton.interactable = true;
			if (!You.instance.CountryLivingIn.rogueState)
			{
				holidayButton.interactable = true;
			}
			else
			{
				holidayButton.interactable = false;
			}
		}
		else
		{
			lotteryButton.interactable = false;
		}
	}
}
