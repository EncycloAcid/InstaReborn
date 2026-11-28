using UnityEngine;
using UnityEngine.UI;

public class CosmeticSurgeryDashboard : MonoBehaviour
{
	public class procedures
	{
		private string name;

		private int cost;

		private int minAppearanceIncrease;

		private int maxAppearanceIncrease;
	}

	public You player;

	public StatsPageHandler stattyP;

	public Button faceLiftToggle;

	public Button neckLiftToggle;

	public Button browLiftToggle;

	public Button tummyTuckToggle;

	public Button scarTreatmentToggle;

	public Button hairTransplantToggle;

	public Button breastEnlargementButton;

	public Button lipFillersButton;

	public Text breastEnlargementTitle;

	public Text breastEnlargementPrice;

	public Text lipFillersTitle;

	public Text lipFillersPrice;

	private void OnEnable()
	{
		if (player.age >= 18)
		{
			faceLiftToggle.interactable = true;
			neckLiftToggle.interactable = true;
			browLiftToggle.interactable = true;
			tummyTuckToggle.interactable = true;
			scarTreatmentToggle.interactable = true;
			hairTransplantToggle.interactable = true;
			if (You.instance.gender.Equals("Female"))
			{
				breastEnlargementButton.gameObject.SetActive(true);
				lipFillersButton.gameObject.SetActive(true);
				breastEnlargementTitle.gameObject.SetActive(true);
				breastEnlargementPrice.gameObject.SetActive(true);
				lipFillersTitle.gameObject.SetActive(true);
				lipFillersPrice.gameObject.SetActive(true);
				breastEnlargementButton.interactable = true;
				lipFillersButton.interactable = true;
			}
		}
	}

	public void CosmeticProcedure(string procedure)
	{
		int procedurePrice = Economy.Price(GetProcedurePrice(procedure));
		if (player.bankBalance < procedurePrice)
		{
			MoneyHandler.instance.CantAfford(procedurePrice);
			return;
		}
		EventHandler.instance.GenericEvent("\nI had a " + procedure.ToLower() + ".", false);
		EventHandler.instance.GeneralAlert("Under The Knife", "You had a " + procedure.ToLower() + ".");
		if (Random.Range(0, 100) < 5)
		{
			FailedSurgery();
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe procedure went well.", false);
			GetBonuses(procedure);
			player.bankBalance -= procedurePrice;
		}
		if (Random.Range(0, 100) < 5 && player.famous)
		{
			PaparazziCaught(procedure);
		}
		stattyP.UpdateStats();
	}

	private int GetProcedurePrice(string procedure)
	{
		int result = 0;
		switch (procedure)
		{
		case "Face Lift":
			result = 2150;
			break;
		case "Neck Lift":
			result = 1365;
			break;
		case "Brow Lift":
			result = 1890;
			break;
		case "Tummy Tuck":
			result = 2590;
			break;
		case "Scar Treatment":
			result = 765;
			break;
		case "Hair Transplant":
			result = 2420;
			break;
		case "Breast Enlargement":
			result = 5250;
			break;
		case "Lip Fillers":
			result = 1500;
			break;
		}
		return result;
	}

	private void GetBonuses(string procedure)
	{
		switch (procedure)
		{
		case "Face Lift":
			player.appearance += Random.Range(7, 15);
			break;
		case "Neck Lift":
			player.appearance += Random.Range(3, 7);
			break;
		case "Brow Lift":
			player.appearance += Random.Range(3, 6);
			break;
		case "Tummy Tuck":
			player.appearance += Random.Range(2, 5);
			player.fitness += Random.Range(2, 4);
			break;
		case "Scar Treatment":
			player.appearance += Random.Range(2, 5);
			break;
		case "Hair Transplant":
			player.appearance += Random.Range(3, 6);
			break;
		case "Breast Enlargement":
			player.appearance += Random.Range(10, 15);
			break;
		case "Lip Fillers":
			player.appearance += Random.Range(5, 8);
			break;
		}
	}

	private void FailedSurgery()
	{
		EventHandler.instance.GenericEvent("\nThe procedure went badly.", false);
		player.appearance -= Random.Range(3, 6);
	}

	private void PaparazziCaught(string procedure)
	{
		int num = Random.Range(0, 100);
		if (num <= 75)
		{
			EventHandler.instance.GenericEvent("\nI was caught by the Paparazzi having a " + procedure + ".", false);
			player.happiness -= 15;
		}
		else if (num > 75)
		{
			EventHandler.instance.GenericEvent("\nI was caught by the Paparazzi having a " + procedure + ", the photos were not published.", false);
			player.happiness -= 5;
		}
	}
}
