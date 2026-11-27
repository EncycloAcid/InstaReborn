using UIWidgets;
using UnityEngine;

public class DebtHandler : MonoBehaviour
{
	public You player;

	public EventHandler events;

	public HouseHandler house;

	public Dialog debtDialog;

	public void CheckDebt()
	{
		if (Random.Range(0, 2) == 0 && player.bankBalance < 0 && !player.inEducation && player.age >= 18 && player.movedOutOfParents && !player.prisoner)
		{
			Dialog dialog = debtDialog.Clone();
			string title = "Debt!";
			string message = "You are in debt!";
			DialogActions buttons = new DialogActions
			{
				{
					"OK",
					Dialog.Close
				},
				{
					"Get 25k (Watch Ad)",
					() => watchAd()
				}
			};
			string focusButton = "Get 25k (Watch Ad)";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			if (player.houses.Count == 1)
			{
				if (player.movedOutOfParents && player.bankBalance < 0 && !player.houses[0].owned)
				{
					events.GeneralAlert("Debt!", "You are in debt!\n\nFind a better job or get a less expensive property.");
					EventHandler.instance.GenericEvent("\nMy mortgage lender has given me a warning as I have failed to make a payment on my mortgage.", false);
					HouseHandler.House value = player.houses[0];
					value.mortgage.bankWarnings++;
					player.houses[0] = value;
				}
			}
			else if (player.houses.Count > 1)
			{
				for (int num = 0; num < player.houses.Count; num++)
				{
					if (player.movedOutOfParents && player.bankBalance < 0 && !player.houses[num].owned)
					{
						events.GeneralAlert("Debt!", "You are in debt!\n\nFind a better job or sell some properties.");
						EventHandler.instance.GenericEvent("\nMy mortgage lender has given me a warning as I have failed to make a payment on my mortgage.", false);
						HouseHandler.House value2 = player.houses[num];
						value2.mortgage.bankWarnings++;
						player.houses[num] = value2;
					}
				}
			}
		}
		for (int num2 = 0; num2 < player.houses.Count; num2++)
		{
			if (player.houses[num2].mortgage.bankWarnings == 3)
			{
				RepossessHouse(player.houses[num2]);
				break;
			}
		}
		int num3 = Random.Range(0, 2);
		if (num3 != 1)
		{
			return;
		}
		for (int num4 = 0; num4 < player.houses.Count; num4++)
		{
			if (player.houses[num4].mortgage.bankWarnings >= 4)
			{
				LoseHouse(player.houses[num4]);
				break;
			}
		}
	}

	private bool watchAd()
	{
		AdManager.instance.ShowInDebtAd();
		return true;
	}

	private void RepossessHouse(HouseHandler.House house)
	{
		int num = Random.Range(1, 5);
		EventHandler.instance.GenericEvent("\nI have gone to court for not making payments on my mortgage.", false);
		switch (num)
		{
		case 1:
			LoseHouse(house);
			break;
		case 2:
			EventHandler.instance.GenericEvent("\nMy mortgage lender has given me another chance to make repayments.", false);
			break;
		case 3:
		{
			int num4 = Random.Range(5, 25);
			int num5 = num4 / player.currentJob.annualSalary;
			house.mortgage.mortgageLeft -= num5;
			house.mortgage.totalPaid += num5;
			house.mortgage.monthlyAmount = house.mortgage.mortgageLeft / house.mortgage.repaymentTerm / 12;
			player.bankBalance -= num5;
			EventHandler.instance.GenericEvent("\nMy mortgage lender has taken " + num4 + "% from my annual salary to help repayments.", false);
			break;
		}
		case 4:
			switch (Random.Range(1, 3))
			{
			case 1:
			{
				int num3 = Random.Range(1, 10);
				house.mortgage.repaymentTerm += num3;
				house.mortgage.monthlyAmount = house.mortgage.mortgageLeft / house.mortgage.repaymentTerm / 12;
				EventHandler.instance.GenericEvent("\nMy mortgage lender extended my repayment term by " + num3 + " years.", false);
				break;
			}
			case 2:
			{
				int num2 = Random.Range(1, house.mortgage.interestRate - 1);
				house.mortgage.interestRate = num2;
				EventHandler.instance.GenericEvent("\nMy mortgage lender lowered my interest rate by " + num2 + "%.", false);
				break;
			}
			}
			break;
		}
	}

	private void LoseHouse(HouseHandler.House house)
	{
		string text = house.numberOfBedrooms + " bedroom " + house.propertyType.ToLower();
		if (house.mortgage.bankWarnings <= 4)
		{
			EventHandler.instance.GenericEvent("\nThe court evicted me from my " + text + " because I did not follow previous instructions.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe court granted my mortgage lender permission to evict me from my " + text + ".", false);
		}
		player.houses.Remove(house);
		HouseHandler component = GameObject.FindGameObjectWithTag("Handlers").GetComponent<HouseHandler>();
		component.ownedHouseList.DataSource.Remove(house.name);
		player.MakeHomeless(player);
	}
}
