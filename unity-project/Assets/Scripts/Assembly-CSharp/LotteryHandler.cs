using UnityEngine;
using UnityEngine.UI;

public class LotteryHandler : MonoBehaviour
{
	public static LotteryHandler instance;

	private int lotteryWinningChance;

	private int participants;

	private int prizeMoney;

	public int timesWon;

	public int totalWinnings;

	public bool playedThisYear;

	public Button lotteryButton;

	private void Awake()
	{
		instance = this;
		timesWon = 0;
		totalWinnings = 0;
	}

	public void BuyLotteryTicket()
	{
		if (You.instance.bankBalance >= 1)
		{
			You.instance.bankBalance--;
			TheDraw();
			lotteryButton.interactable = false;
		}
		else
		{
			MoneyHandler.instance.CantAfford(1);
		}
	}

	private void TheDraw()
	{
		lotteryWinningChance = Random.Range(0, 150);
		participants = Random.Range(250000, You.instance.CountryLivingIn.population);
		prizeMoney = Economy.Price(participants);
		playedThisYear = true;
		if (lotteryWinningChance < 2)
		{
			EventHandler.instance.GeneralAlert("Jackpot!", "You won " + prizeMoney.ToString("N0") + " in the lottery!");
			EventHandler.instance.GenericEvent("\nI won " + prizeMoney.ToString("N0") + " in the lottery!", false);
			You.instance.bankBalance += prizeMoney;
			You.instance.happiness = 100;
			ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
			obituaryEvent.EventDescription = You.instance.GetFirstName() + " won " + prizeMoney.ToString("N0") + " in the lottery";
			obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
			ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
			LocalAchievements.ReportScore(prizeMoney, "CgkI_7LkieQEEAIQAg", (bool success) =>
			{
			});
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQFA", 100.0, (bool success) =>
				{
				});
			}
			timesWon++;
			totalWinnings += prizeMoney;
			if (You.instance.onSocialMedia)
			{
				You.instance.socialMediaFollowers += Random.Range(100, 2500);
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Bad Luck", "You did not win the prize of " + prizeMoney.ToString("N0") + " in the lottery!");
		}
	}
}
