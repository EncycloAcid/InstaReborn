using System.Collections.Generic;
using UIWidgets;
using UnityEngine;

public class HouseEvents : MonoBehaviour
{
	public static HouseEvents instance;

	[Header("Core")]
	public You player;

	public DamageHandler damageH;

	[Header("Data")]
	public TextAsset houseDamageTypeData;

	public TextAsset housePartsData;

	public TextAsset burstPipeReasonData;

	public string[] houseDamageTypes;

	public string[] houseParts;

	public string[] burstPipeReasons;

	[Header("Dialog Windows")]
	public Dialog fireDialog;

	public Dialog pipesDialog;

	public Dialog noPowerDialog;

	[Header("House Prices")]
	public float baseRate;

	private bool baseRateIncrease;

	public List<float> additionalRates = new List<float>();

	[Header("House Crisis")]
	public bool housingCrisis;

	public int housingCrisisEnd;

	public TextAsset crisisReasonsData;

	private string[] crisisReasons;

	public string crisisReason;

	public HouseHandler.House selectedProperty;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		LoadCrisisReasons();
		LoadHouseDamageTypes();
		LoadHouseParts();
		LoadBurstPipeReasons();
	}

	private void LoadCrisisReasons()
	{
		if (crisisReasonsData != null)
		{
			crisisReasons = crisisReasonsData.text.Split('\n');
		}
	}

	private void LoadHouseDamageTypes()
	{
		if (houseDamageTypeData != null)
		{
			houseDamageTypes = houseDamageTypeData.text.Split('\n');
		}
	}

	private void LoadHouseParts()
	{
		if (housePartsData != null)
		{
			houseParts = housePartsData.text.Split('\n');
		}
	}

	private void LoadBurstPipeReasons()
	{
		if (burstPipeReasonData != null)
		{
			burstPipeReasons = burstPipeReasonData.text.Split('\n');
		}
	}

	public void HouseEventPicker()
	{
		FluctuateHousePrices();
		int num = Random.Range(0, 80);
		if (player.houses.Count > 0 && !player.prisoner && You.instance.age >= 16 && !You.instance.onMilitaryTour)
		{
			switch (num)
			{
			case 0:
				houseFire();
				break;
			case 1:
				if (!You.instance.unemployed && You.instance.currentJob.jobTitle.Contains("Plumber"))
				{
					selectedProperty = player.houses[Random.Range(0, player.houses.Count)];
					EventHandler.instance.GenericEvent("\nI had a pipe burst in my " + selectedProperty.propertyType.ToLower() + " but I managed to fix it due to my job.", false);
				}
				else
				{
					string reason = burstPipeReasons[Random.Range(0, burstPipeReasons.Length)];
					pipesBurst(reason);
				}
				break;
			case 2:
				selectedProperty = player.houses[Random.Range(0, player.houses.Count)];
				if (!You.instance.unemployed && You.instance.currentJob.jobTitle.Contains("Electrician"))
				{
					EventHandler.instance.GenericEvent("\nI had a power cut in my " + selectedProperty.propertyType.ToLower() + " but I managed to fix it due to my job.", false);
				}
				else
				{
					noPower();
				}
				break;
			}
		}
		int num2 = Random.Range(0, 135);
		if (num2 <= 2 && !housingCrisis)
		{
			housingCrisis = true;
			int num3 = Random.Range(1, 9);
			housingCrisisEnd = YearHandler.instance.currentYear + num3;
			crisisReason = crisisReasons[Random.Range(0, crisisReasons.Length)];
			EventHandler.instance.GenericEvent("\nProperty prices have greatly reduced due to " + crisisReason + ".", false);
			FluctuateHousePrices();
		}
		if (YearHandler.instance.currentYear == housingCrisisEnd)
		{
			housingCrisis = false;
			EventHandler.instance.GenericEvent("\nProperty prices have restored.", false);
			FluctuateHousePrices();
		}
	}

	private void FluctuateHousePrices()
	{
		if (housingCrisis)
		{
			baseRate = Random.Range(0.17f, 0.45f);
		}
		else
		{
			baseRate = Random.Range(0.12f, 0.39f);
		}
		for (int i = 0; i < You.instance.houses.Count; i++)
		{
			float num = 0f;
			HouseHandler.House value = You.instance.houses[i];
			value.value = value.boughtForPrice;
			num = (housingCrisis ? (num - baseRate) : ((Random.Range(0, 4) < 2) ? (num + baseRate) : (num - baseRate)));
			foreach (float additionalRate in additionalRates)
			{
				float num2 = additionalRate;
				num += num2;
			}
			value.value += (int)((float)value.boughtForPrice * num);
			You.instance.houses[i] = value;
		}
	}

	public void HouseDamage(string damageType)
	{
		int num = 0;
		switch (damageType)
		{
		case "cold wave":
			num = Random.Range(800, 5000);
			break;
		case "earthquake":
			num = Random.Range(950, 7500);
			break;
		case "electric":
			num = Random.Range(35, 500);
			break;
		case "explosion":
			num = Random.Range(1000, 15000);
			break;
		case "fire":
			num = Random.Range(800, 10000);
			break;
		case "heatwave":
			num = Random.Range(800, 5000);
			break;
		case "meteorite":
			num = Random.Range(800, 12000);
			break;
		case "mudslide":
			num = Random.Range(800, 12000);
			break;
		case "party":
			num = Random.Range(25, 1500);
			break;
		case "pet":
			num = Random.Range(25, 1500);
			break;
		case "storm":
			num = Random.Range(800, 11500);
			break;
		case "tornado":
			num = Random.Range(800, 12000);
			break;
		case "ufo":
			num = Random.Range(800, 12000);
			break;
		case "water":
			num = Random.Range(700, 5500);
			break;
		}
		num = Economy.Price(num);
		EventHandler.instance.GenericEvent("\nI had to pay " + num.ToString("N0") + " to repair the property from " + damageType + " damage.", false);
		player.bankBalance -= num;
	}

	public void houseFire()
	{
		selectedProperty = player.houses[Random.Range(0, player.houses.Count)];
		EventHandler.instance.GenericEvent("\nThere was a fire in my " + selectedProperty.propertyType + ".", false);
		Dialog dialog = fireDialog.Clone();
		string title = "Fire!";
		string message = "There is a fire in your " + selectedProperty.propertyType + "!\n\nWill you try to put it out?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", PutOutFire },
			{ "No", LeaveFire }
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool PutOutFire()
	{
		switch (Random.Range(1, 5))
		{
		case 1:
			EventHandler.instance.GenericEvent("\nI managed to put out the fire.", false);
			player.happiness += 5;
			break;
		case 2:
		{
			EventHandler.instance.GenericEvent("\nI managed to put out the fire.", false);
			EventHandler.instance.GenericEvent("\nI got caught in the fire, but have no serious injuries.", false);
			int num = Random.Range(1, 5);
			player.health -= num;
			break;
		}
		case 3:
			EventHandler.instance.GenericEvent("\nI failed to put out the fire, but made it out of the " + selectedProperty.propertyType.ToLower() + ".", false);
			HouseDamage("fire");
			break;
		case 4:
			EventHandler.instance.GenericEvent("\nI failed to put out the fire, and didn't make it out of the " + selectedProperty.propertyType.ToLower() + ".", false);
			switch (Random.Range(1, 3))
			{
			case 1:
				player.death(player, "third-degree burns from " + GrammarHandler.instance.AorAn(selectedProperty.propertyType) + selectedProperty.propertyType.ToLower() + " fire");
				break;
			case 2:
				player.death(player, "smoke inhalation from " + GrammarHandler.instance.AorAn(selectedProperty.propertyType) + selectedProperty.propertyType.ToLower() + " fire");
				break;
			}
			break;
		}
		return true;
	}

	private bool LeaveFire()
	{
		EventHandler.instance.GenericEvent("\nI decided not to try and put the fire out.", false);
		HouseDamage("fire");
		return true;
	}

	public void pipesBurst(string reason)
	{
		selectedProperty = player.houses[Random.Range(0, player.houses.Count)];
		EventHandler.instance.GenericEvent("\nA pipe has burst in my " + selectedProperty.propertyType.ToLower() + " because " + reason + ".", false);
		Dialog dialog = pipesDialog.Clone();
		string title = "Leak!";
		string message = "A pipe has burst in your " + selectedProperty.propertyType.ToLower() + " because " + reason + ".\n\nWill you try and fix it?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", FixPipe },
			{ "Call Plumber", plumberFix }
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool FixPipe()
	{
		string[] array = new string[3] { "slipped", "stumbled", "fell asleep" };
		EventHandler.instance.GenericEvent("\nI tried to repair the burst pipe.", false);
		switch (Random.Range(1, 4))
		{
		case 1:
			EventHandler.instance.GenericEvent("\nI managed to fix the pipe.", false);
			player.happiness += 5;
			break;
		case 2:
		{
			string text = array[Random.Range(0, array.Length)];
			EventHandler.instance.GenericEvent("\nI " + text + " trying to fix the pipe.", false);
			damageH.getDamage(player, 1, "BeAssaulted", "repairing a pipe", false, null);
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GenericEvent("\nI managed to fix the pipe.", false);
				break;
			}
			EventHandler.instance.GenericEvent("\nI failed to fix the pipe.", false);
			HouseDamage("water");
			break;
		}
		case 3:
			EventHandler.instance.GenericEvent("\nI failed to fix the pipe.", false);
			HouseDamage("water");
			break;
		}
		return true;
	}

	private bool plumberFix()
	{
		int num = Random.Range(0, 2);
		int num2 = Random.Range(1, 5);
		EventHandler.instance.GenericEvent("\nI called a plumber to repair the pipe.", false);
		player.bankBalance -= Economy.Price(80L);
		switch (num)
		{
		case 0:
			EventHandler.instance.GenericEvent("\nThe plumber fixed the leak.", false);
			HouseDamage("water");
			break;
		case 1:
			EventHandler.instance.GenericEvent("\nThe plumber fixed the leak after " + num2 + " attempts.", false);
			HouseDamage("water");
			break;
		}
		return true;
	}

	public void noPower()
	{
		EventHandler.instance.GenericEvent("\nMy " + selectedProperty.propertyType.ToLower() + " has no power.", false);
		Dialog dialog = noPowerDialog.Clone();
		string title = "No Power!";
		string message = "Your " + selectedProperty.propertyType.ToLower() + " has no power!\n\nWill you try and fix it?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", FixPower },
			{ "Call Electrician", ElectricianFix }
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool FixPower()
	{
		string[] array = new string[3] { "slipped", "stumbled", "fell asleep" };
		EventHandler.instance.GenericEvent("\nI tried to turn the power back on.", false);
		switch (Random.Range(1, 4))
		{
		case 1:
			EventHandler.instance.GenericEvent("\nI managed to turn the power back on.", false);
			player.happiness += 5;
			break;
		case 2:
		{
			string text = array[Random.Range(0, array.Length)];
			EventHandler.instance.GenericEvent("\nI " + text + " trying to turn the power on.", false);
			damageH.getDamage(player, 1, "BeAssaulted", "electric shock", false, null);
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GenericEvent("\nI managed to turn the power back on.", false);
				break;
			}
			EventHandler.instance.GenericEvent("\nI failed to turn the power back on.", false);
			HouseDamage("electric");
			break;
		}
		case 3:
			EventHandler.instance.GenericEvent("\nI failed to turn the power back on.", false);
			ElectricianFix();
			break;
		}
		return true;
	}

	private bool ElectricianFix()
	{
		int num = Random.Range(0, 2);
		int num2 = Random.Range(1, 5);
		EventHandler.instance.GenericEvent("\nI called an electrician to turn the power back on.", false);
		player.bankBalance -= Economy.Price(80L);
		switch (num)
		{
		case 0:
			EventHandler.instance.GenericEvent("\nThe electrician turned the power back on.", false);
			HouseDamage("electric");
			break;
		case 1:
			EventHandler.instance.GenericEvent("\nThe electrician turned the power back on after " + num2 + " attempts.", false);
			HouseDamage("electric");
			break;
		}
		return true;
	}

	public void GetHouseDamage(HouseHandler.House property, int housePartsAmount, string situation)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (situation != null)
		{
			EventHandler.instance.GenericEvent("\nThe " + situation + " damaged my " + property.propertyType.ToLower() + ".", true);
		}
		for (int i = 0; i < housePartsAmount; i++)
		{
			empty = houseParts[Random.Range(0, houseParts.Length)];
			empty2 = houseDamageTypes[Random.Range(0, houseDamageTypes.Length)];
			EventHandler.instance.GenericEvent("My " + property.propertyType.ToLower() + "'s " + empty + " " + GrammarHandler.instance.WasorWere(empty) + empty2 + ".", true);
		}
	}
}
