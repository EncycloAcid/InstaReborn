using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;

public class HouseHandler : MonoBehaviour
{
	[Serializable]
	public struct House
	{
		public string name;

		public List<Person> occupants;

		public string propertyType;

		public int bills;

		public Mortgage mortgage;

		public bool houseInsurance;

		public int numberOfBedrooms;

		public int numberOfBathrooms;

		public bool parking;

		public bool garden;

		public int value;

		public int boughtForPrice;

		public string taxBand;

		public int annualTax;

		public bool livingIn;

		public bool owned;

		public HouseData ToData(List<Pair<BasePerson, PersonData>> processedPeople)
		{
			HouseData data = new HouseData();
			data = DefaultDataConverter.ToData(data, this, "occupants");
			data.occupants = new List<PersonData>();
			if (occupants == null)
			{
				return data;
			}
			foreach (Person occupant in occupants)
			{
				data.occupants.Add(occupant.ToData(null, processedPeople));
			}
			return data;
		}

		public House FromData(HouseData data, List<Pair<BasePerson, PersonData>> processedPeople)
		{
			this = DefaultDataConverter.FromDataStruct(data, this, "occupants");
			if (data.occupants == null)
			{
				return this;
			}
			occupants = new List<Person>();
			for (int i = 0; i < data.occupants.Count; i++)
			{
				GameObject gameObject = new GameObject();
				occupants.Add(gameObject.AddComponent<Person>());
				occupants[i].FromData(data.occupants[i], processedPeople);
			}
			return this;
		}
	}

	[Serializable]
	public struct Mortgage
	{
		public int deposit;

		public int repaymentTerm;

		public int interestRate;

		public int monthlyAmount;

		public int totalPaid;

		public int mortgageLeft;

		public int bankWarnings;
	}

	public static HouseHandler instance;

	public List<House> houses = new List<House>();

	public ListView houseList;

	public ListView ownedHouseList;

	public string selectedHouseName;

	public HousePageHandler HPH;

	public Dialog dialogBox;

	public Dialog mortgageDialog;

	public MortgageDialog morD;

	public Dialog houseDetails;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		houseList.Start();
	}

	public void ParentHousesAvailable()
	{
		for (int i = 0; i < 8; i++)
		{
			House item = new House
			{
				numberOfBedrooms = UnityEngine.Random.Range(1, 6),
				numberOfBathrooms = UnityEngine.Random.Range(1, 3)
			};
			int num = UnityEngine.Random.Range(25000, 90000);
			int num2 = num * (11 * item.numberOfBedrooms) / 10;
			int num3 = num * (5 * item.numberOfBathrooms) / 10;
			int num4 = 0;
			int num5 = 0;
			item.name = item.numberOfBedrooms + " bedroom home, " + item.numberOfBathrooms + " bathroom(s)";
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				item.garden = true;
			}
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				item.parking = true;
			}
			if (item.garden)
			{
				item.name += ", garden";
				num4 = num * UnityEngine.Random.Range(1, 20) / 10;
			}
			if (item.parking)
			{
				item.name += ", off street parking";
				num5 = num * UnityEngine.Random.Range(1, 5) / 10;
			}
			item.value = num + num2 + num3 + num4 + num5;
			item.bills = item.value / 1000;
			item.taxBand = GetTaxBand(item.value);
			item.annualTax = GetAnnualTax(item.taxBand);
			item.value = Economy.Price(item.value); // inflation (band chosen from base-year value)
			item.bills = item.value / 1000;
			item.annualTax = Economy.Price(item.annualTax);
			houses.Add(item);
		}
		You.instance.father.houses.Add(houses[UnityEngine.Random.Range(0, houses.Count)]);
	}

	public void HousesAvailable()
	{
		houses.Clear();
		if (houseList.DataSource.Count > 0)
		{
			houseList.Clear();
		}
		for (int i = 0; i < 8; i++)
		{
			if (UnityEngine.Random.Range(0, 1) == 0)
			{
				generateHouse();
			}
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				generateApartment();
			}
			if (UnityEngine.Random.Range(0, 10) == 0)
			{
				generateMansion();
			}
		}
	}

	private void generateHouse()
	{
		House item = new House
		{
			numberOfBedrooms = UnityEngine.Random.Range(1, 5),
			numberOfBathrooms = UnityEngine.Random.Range(1, 3)
		};
		int num = 0;
		num = ((!HouseEvents.instance.housingCrisis) ? UnityEngine.Random.Range(50000, 90000) : UnityEngine.Random.Range(35000, 75000));
		int num2 = num * (11 * item.numberOfBedrooms) / 10;
		int num3 = num * (5 * item.numberOfBathrooms) / 10;
		int num4 = 0;
		int num5 = 0;
		item.name = item.numberOfBedrooms + " bedroom home, " + item.numberOfBathrooms + " bathroom(s)";
		item.propertyType = "House";
		if (UnityEngine.Random.Range(0, 2) == 1)
		{
			item.garden = true;
		}
		if (UnityEngine.Random.Range(0, 2) == 1)
		{
			item.parking = true;
		}
		if (item.garden)
		{
			item.name += ", garden";
			num4 = num * UnityEngine.Random.Range(1, 20) / 10;
		}
		if (item.parking)
		{
			item.name += ", off street parking";
			num5 = num * UnityEngine.Random.Range(1, 5) / 10;
		}
		item.value = num + num2 + num3 + num4 + num5;
		item.bills = item.value / 1000;
		item.taxBand = GetTaxBand(item.value);
		item.annualTax = GetAnnualTax(item.taxBand);
		item.value = Economy.Price(item.value); // inflation (band chosen from base-year value)
		item.bills = item.value / 1000;
		item.annualTax = Economy.Price(item.annualTax);
		houses.Add(item);
		int num6 = item.value / 1000;
		houseList.DataSource.Add(item.name + " (" + num6 + "k)");
	}

	private void generateApartment()
	{
		House item = new House
		{
			numberOfBedrooms = UnityEngine.Random.Range(1, 3),
			numberOfBathrooms = 1
		};
		int num = 0;
		num = ((!HouseEvents.instance.housingCrisis) ? UnityEngine.Random.Range(15000, 50000) : UnityEngine.Random.Range(12500, 35000));
		item.name = item.numberOfBedrooms + " bedroom apartment, " + item.numberOfBathrooms + " bathroom(s)";
		item.propertyType = "Apartment";
		if (UnityEngine.Random.Range(0, 10) == 0)
		{
			item.numberOfBedrooms = UnityEngine.Random.Range(2, 5);
			item.numberOfBathrooms = UnityEngine.Random.Range(1, 3);
			num = UnityEngine.Random.Range(150000, 500000);
			item.name = item.numberOfBedrooms + " bedroom penthouse apartment, " + item.numberOfBathrooms + " bathroom(s)";
		}
		int num2 = num * (11 * item.numberOfBedrooms) / 10;
		int num3 = num * (5 * item.numberOfBathrooms) / 10;
		int num4 = 0;
		int num5 = 0;
		item.garden = false;
		if (UnityEngine.Random.Range(0, 2) == 1)
		{
			item.parking = true;
		}
		if (item.garden)
		{
			item.name += ", garden";
			num4 = num * UnityEngine.Random.Range(1, 20) / 10;
		}
		if (item.parking)
		{
			item.name += ", off street parking";
			num5 = num * UnityEngine.Random.Range(1, 5) / 10;
		}
		item.value = num + num2 + num3 + num4 + num5;
		item.bills = item.value / 1000;
		item.taxBand = GetTaxBand(item.value);
		item.annualTax = GetAnnualTax(item.taxBand);
		item.value = Economy.Price(item.value); // inflation (band chosen from base-year value)
		item.bills = item.value / 1000;
		item.annualTax = Economy.Price(item.annualTax);
		houses.Add(item);
		int value = item.value;
		string empty = string.Empty;
		empty = ((value < 1000000 || value >= 1000000000) ? (" (" + (item.value / 1000).ToString("N0") + "k)") : (" (" + (value / 1000000).ToString("0.#M") + ")"));
		houseList.DataSource.Add(item.name + empty);
	}

	private void generateMansion()
	{
		House item = new House
		{
			numberOfBedrooms = UnityEngine.Random.Range(6, 10),
			numberOfBathrooms = UnityEngine.Random.Range(2, 5)
		};
		int num = 0;
		num = ((!HouseEvents.instance.housingCrisis) ? UnityEngine.Random.Range(100000, 250000) : UnityEngine.Random.Range(95000, 150000));
		int num2 = num * (11 * item.numberOfBedrooms) / 10;
		int num3 = num * (5 * item.numberOfBathrooms) / 10;
		int num4 = 0;
		int num5 = 0;
		item.name = item.numberOfBedrooms + " bedroom mansion, " + item.numberOfBathrooms + " bathroom(s)";
		item.propertyType = "Mansion";
		item.garden = true;
		item.parking = true;
		if (item.garden)
		{
			item.name += ", garden";
			num4 = num * UnityEngine.Random.Range(1, 20) / 10;
		}
		if (item.parking)
		{
			item.name += ", off street parking";
			num5 = num * UnityEngine.Random.Range(1, 5) / 10;
		}
		item.value = num + num2 + num3 + num4 + num5;
		item.bills = item.value / 1000;
		item.taxBand = GetTaxBand(item.value);
		item.annualTax = GetAnnualTax(item.taxBand);
		item.value = Economy.Price(item.value); // inflation (band chosen from base-year value)
		item.bills = item.value / 1000;
		item.annualTax = Economy.Price(item.annualTax);
		houses.Add(item);
		int value = item.value;
		string empty = string.Empty;
		empty = ((value < 1000000 || value >= 1000000000) ? (" (" + (value / 1000).ToString("#,##0,,K") + ")") : (" (" + (value / 1000000).ToString("0.#M") + ")"));
		houseList.DataSource.Add(item.name + empty);
	}

	private string GetTaxBand(int houseValue)
	{
		string result = string.Empty;
		if (houseValue < 72000)
		{
			result = "A";
		}
		else if (houseValue > 72000 && houseValue <= 93000)
		{
			result = "B";
		}
		else if (houseValue > 93000 && houseValue <= 122000)
		{
			result = "C";
		}
		else if (houseValue > 122000 && houseValue <= 156000)
		{
			result = "D";
		}
		else if (houseValue > 156000 && houseValue <= 216000)
		{
			result = "E";
		}
		else if (houseValue > 216000 && houseValue <= 288000)
		{
			result = "F";
		}
		else if (houseValue > 288000 && houseValue <= 577000)
		{
			result = "G";
		}
		else if (houseValue > 577000)
		{
			result = "H";
		}
		return result;
	}

	private int GetAnnualTax(string taxBand)
	{
		int result = 0;
		if (taxBand == "A")
		{
			result = UnityEngine.Random.Range(1000, 1200);
		}
		if (taxBand == "B")
		{
			result = UnityEngine.Random.Range(1200, 1400);
		}
		if (taxBand == "C")
		{
			result = UnityEngine.Random.Range(1400, 1600);
		}
		if (taxBand == "D")
		{
			result = UnityEngine.Random.Range(1600, 1800);
		}
		if (taxBand == "E")
		{
			result = UnityEngine.Random.Range(1900, 2300);
		}
		if (taxBand == "F")
		{
			result = UnityEngine.Random.Range(2300, 2600);
		}
		if (taxBand == "G")
		{
			result = UnityEngine.Random.Range(2600, 3200);
		}
		if (taxBand == "H")
		{
			result = UnityEngine.Random.Range(3200, 3400);
		}
		return result;
	}

	public void SelectHouse()
	{
		selectedHouseName = houseList.DataSource[houseList.SelectedIndex];
		int num = selectedHouseName.IndexOf("(");
		if (num > 0)
		{
			selectedHouseName = selectedHouseName.Substring(0, num).Trim();
		}
	}

	public void SelectOwnedHouse()
	{
		selectedHouseName = ownedHouseList.DataSource[ownedHouseList.SelectedIndex];
		int num = selectedHouseName.IndexOf("(");
		if (num > 0)
		{
			selectedHouseName = selectedHouseName.Substring(0, num).Trim();
		}
	}

	public void buyHouse()
	{
		if (houseList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a property...");
			return;
		}
		House tempHouse = houses[houseList.SelectedIndex];
		if (You.instance.bankBalance >= tempHouse.value)
		{
			GetHouse(tempHouse);
		}
		else if (You.instance.bankBalance >= tempHouse.value / 10)
		{
			if (You.instance.age < 60)
			{
				int interest = UnityEngine.Random.Range(1, 10);
				Dialog dialog = dialogBox.Clone();
				string title = "Bad News";
				string message = "You can't afford the " + tempHouse.propertyType.ToLower() + ".\n\nDo you want to get a mortgage with a " + interest + "% interest rate?";
				DialogActions buttons = new DialogActions
				{
					{
						"Yes",
						() => mortgageCustomiser(tempHouse, interest)
					},
					{
						"No",
						Dialog.Close
					}
				};
				string focusButton = "Yes";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You are too old to get a mortgage.");
			}
		}
		else if (You.instance.bankBalance < tempHouse.value / 10)
		{
			EventHandler.instance.GeneralAlert(":(", "You can't afford the minimum deposit for this " + tempHouse.propertyType.ToLower() + ".");
		}
	}

	public bool mortgageCustomiser(House tempHouse, int interest)
	{
		Dialog mortDialogC = mortgageDialog.Clone();
		Dialog dialog = mortDialogC;
		DialogActions buttons = new DialogActions
		{
			{
				"Buy Property",
				() => mortgagePlan(tempHouse, mortDialogC.GetComponent<MortgageDialog>()._deposit, mortDialogC.GetComponent<MortgageDialog>().repayments, interest, mortDialogC.GetComponent<MortgageDialog>().monthlyAmount)
			},
			{
				"Back Out",
				Dialog.Close
			}
		};
		dialog.Show(null, null, buttons, "Buy Property", null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
		mortDialogC.GetComponent<MortgageDialog>().houseValue = tempHouse.value;
		return true;
	}

	public void GetHouse(House tempHouse)
	{
		House house = tempHouse;
		if (tempHouse.mortgage.monthlyAmount != 0)
		{
			EventHandler.instance.GenericEvent("\nI bought " + GrammarHandler.instance.AorAn(tempHouse.propertyType.ToLower()) + tempHouse.propertyType.ToLower() + " for " + tempHouse.value.ToString("N0") + ", but now have mortgage repayments of " + tempHouse.mortgage.monthlyAmount + "/month over " + tempHouse.mortgage.repaymentTerm.ToString() + " years.", false);
			You.instance.bankBalance -= tempHouse.mortgage.deposit;
			house.owned = false;
		}
		else
		{
			EventHandler.instance.GeneralAlert("Congratulations!", "You bought the " + tempHouse.propertyType.ToLower() + " for " + tempHouse.value.ToString("N0"));
			EventHandler.instance.GenericEvent("\nI bought " + GrammarHandler.instance.AorAn(tempHouse.propertyType.ToLower()) + tempHouse.propertyType.ToLower() + " for " + tempHouse.value.ToString("N0") + ".", false);
			You.instance.bankBalance -= tempHouse.value;
			house.owned = true;
			You.instance.amountOfOwnedHouses++;
			if (You.instance.amountOfOwnedHouses >= 5 && !CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQGA", 100.0, (bool success) =>
				{
				});
			}
		}
		house.boughtForPrice = tempHouse.value;
		tempHouse = house;
		You.instance.totalMoneySpentOnProperty += tempHouse.value;
		You.instance.houses.Add(tempHouse);
		ownedHouseList.Add(tempHouse.name);
		houses.RemoveAt(houseList.SelectedIndex);
		houseList.DataSource.RemoveAt(houseList.SelectedIndex);
		You.instance.movedOutOfParents = true;
		HPH.SetBankAccText();
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQCQ", 100.0, (bool success) =>
			{
			});
		}
		foreach (House house2 in You.instance.houses)
		{
			if (house2.name == "Cardboard Box")
			{
				You.instance.houses.Remove(house2);
				break;
			}
		}
		if (You.instance.houses.Count == 0)
		{
			tempHouse.livingIn = true;
			You.instance.MoveIntoHouse(tempHouse, You.instance);
		}
	}

	public void UpdateHome()
	{
	}

	private bool getInsurance()
	{
		return true;
	}

	private bool mortgagePlan(House house, int deposit, int repaymentTerm, int interest, int monthlyAm)
	{
		mortgageDialog.Hide();
		house.mortgage.deposit = deposit;
		house.mortgage.repaymentTerm = repaymentTerm;
		house.mortgage.monthlyAmount = monthlyAm;
		house.mortgage.interestRate = interest;
		house.mortgage.totalPaid = deposit;
		house.mortgage.mortgageLeft = house.value - house.mortgage.totalPaid;
		GetHouse(house);
		return true;
	}

	public void viewHouseDetails()
	{
		if (ownedHouseList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a property...");
			return;
		}
		House house = You.instance.houses[ownedHouseList.SelectedIndex];
		Dialog dialog = houseDetails.Clone();
		string title = house.name;
		DialogActions buttons = new DialogActions { 
		{
			"Close",
			Dialog.Close
		} };
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Close", null, null, true, null, modalColor);
		dialog.GetComponent<HouseDetails>().boughtForPrice = house.boughtForPrice;
		dialog.GetComponent<HouseDetails>().value = house.value;
		dialog.GetComponent<HouseDetails>().taxBand = house.taxBand;
		dialog.GetComponent<HouseDetails>().annualTax = house.annualTax;
		dialog.GetComponent<HouseDetails>().bedrooms = house.numberOfBedrooms;
		dialog.GetComponent<HouseDetails>().bathrooms = house.numberOfBathrooms;
		dialog.GetComponent<HouseDetails>().garden = house.garden;
		dialog.GetComponent<HouseDetails>().parking = house.parking;
	}

	public void sellHouse()
	{
		if (ownedHouseList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a property...");
			return;
		}
		House tempHouse = You.instance.houses[ownedHouseList.SelectedIndex];
		HouseSold(tempHouse);
	}

	public void HouseSold(House tempHouse)
	{
		if (tempHouse.mortgage.repaymentTerm != 0)
		{
			if (tempHouse.value - tempHouse.mortgage.mortgageLeft > 0)
			{
				int num = tempHouse.value - tempHouse.mortgage.mortgageLeft;
				You.instance.bankBalance += num;
				You.instance.totalMoneyMadeOnProperty += num;
				EventHandler.instance.GenericEvent("\nI sold " + GrammarHandler.instance.AorAn(tempHouse.propertyType.ToLower()) + tempHouse.propertyType.ToLower() + " and made " + num.ToString("N0") + ".", false);
				EventHandler.instance.GenericEvent("\n" + tempHouse.mortgage.mortgageLeft.ToString("N0") + " was used to pay off my remaining mortgage.", false);
				EventHandler.instance.GeneralAlert("Congratulations!", "You sold " + GrammarHandler.instance.AorAn(tempHouse.propertyType.ToLower()) + tempHouse.propertyType.ToLower() + " and made " + num.ToString("N0") + ".\n" + tempHouse.mortgage.mortgageLeft.ToString("N0") + " was used to pay off my remaining mortgage.");
				You.instance.houses.Remove(tempHouse);
				ownedHouseList.DataSource.Remove(tempHouse.name);
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Congratulations!", "You sold the " + tempHouse.propertyType.ToLower() + " for " + tempHouse.value.ToString("N0"));
			EventHandler.instance.GenericEvent("\nI sold " + GrammarHandler.instance.AorAn(tempHouse.propertyType.ToLower()) + tempHouse.propertyType.ToLower() + " for " + tempHouse.value.ToString("N0") + ".", false);
			You.instance.bankBalance += tempHouse.value;
			You.instance.totalMoneyMadeOnProperty += tempHouse.value;
			You.instance.houses.Remove(tempHouse);
			ownedHouseList.DataSource.Remove(tempHouse.name);
		}
	}

	public void throwParty()
	{
		if (ownedHouseList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a property to have a party in.");
			return;
		}
		House tempHouse = You.instance.houses[ownedHouseList.SelectedIndex];
		SocialHandler.instance.haveParty(tempHouse);
	}
}
