using System.Collections.Generic;
using UnityEngine;

public class DisasterHandler : MonoBehaviour
{
	public You player;

	public HouseEvents houseE;

	private bool stormNameMale;

	[Header("Data")]
	public TextAsset birdActionsData;

	private string[] birdActions;

	private void Start()
	{
		LoadBirdActionsData();
	}

	private void LoadBirdActionsData()
	{
		if (birdActionsData != null)
		{
			birdActions = birdActionsData.text.Split('\n');
		}
	}

	public void disasterChance()
	{
		int num = Random.Range(0, 250);
		stormNameMale = !stormNameMale;
		CountryHandler.Country country = CountryHandler.instance.country[Random.Range(0, CountryHandler.instance.country.Count)];
		if ((num >= 20 || num <= 5) && (num > 5 || num <= 2) && num <= 1)
		{
			int num2 = Random.Range(0, 4);
			if (num2 == 2 && Random.Range(0, 2) == 0 && SettingsHandler.instance.enableWeirdWorldEvents.isOn)
			{
				WeirdWorldEvents(country);
			}
			else if (num2 == 3 && !country.rogueState)
			{
				MassEmigration(country, false, null, 0);
			}
		}
	}

	private void floods(CountryHandler.Country country, bool storm)
	{
		List<string> list = new List<string>();
		list.Add("heavy rain");
		list.Add("strong winds");
		list.Add("a dam breaking");
		list.Add("snow melting");
		list.Add("ice melting");
		list.Add("a river bursting its banks");
		List<string> list2 = list;
		if (!country.landLocked)
		{
			list2.Add("a high sea level");
		}
		int num = Random.Range(0, 250);
		int affectedLives = Random.Range(0, 2500);
		string text = list2[Random.Range(0, list2.Count)];
		if (!storm)
		{
			if (SettingsHandler.instance.disasterNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + affectedLives.ToString("N0") + " have been affected after a flood hit " + country.countryName + " due to " + text + ".", false);
			}
		}
		else if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + affectedLives.ToString("N0") + " have been affected after a flood, caused by the recent storm, hit " + country.countryName + ".", false);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num2 = Random.Range(1, 10);
			if (num2 >= 1 && num2 < 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the flood.", false);
				}
			}
			else if (num2 >= 4 && num2 < 7 && num > 1)
			{
				player.death(player, "drowning in a flood");
			}
			else if (player.houses.Count > 0)
			{
				houseE.HouseDamage("water");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("flood", country.countryName, affectedLives);
		}
		country.population -= num;
	}

	private void earthquake(CountryHandler.Country country)
	{
		float num = Random.Range(1f, country.maximumRichterScale);
		int earthquakeDead = getEarthquakeDead((int)num);
		int affectedLives = Random.Range(0, earthquakeDead * 10);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\nA " + string.Format("{0:0.0}", num) + " earthquake has hit " + country.countryName + ", it has been classified as a " + earthquakeSeverity((int)num) + " earthquake.", false);
			EventHandler.instance.GenericEvent("\n" + earthquakeDead.ToString("N0") + " people have died, and " + affectedLives.ToString("N0") + " have been affected.", false);
			if (country.rogueState && num < 2f)
			{
				EventHandler.instance.GenericEvent("\nThere are doubts this earthquake was natural.", false);
			}
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num2 = Random.Range(1, 10);
			if (num2 >= 1 && num2 < 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the earthquake.", false);
				}
			}
			else if (num2 >= 5 && num2 < 7 && earthquakeDead > 1)
			{
				player.death(player, "during an earthquake");
			}
			else if (player.houses.Count > 0)
			{
				HouseHandler.House property = You.instance.houses[Random.Range(0, You.instance.houses.Count)];
				houseE.GetHouseDamage(property, Random.Range(0, (int)(num / 2f)), "earthquake");
				houseE.HouseDamage("earthquake");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("earthquake", country.countryName, affectedLives);
		}
		country.population -= earthquakeDead;
	}

	private string earthquakeSeverity(int richterScale)
	{
		string result = string.Empty;
		if (richterScale < 2)
		{
			result = "micro";
		}
		else if (richterScale < 4 && richterScale >= 2)
		{
			result = "minor";
		}
		else if (richterScale < 5 && richterScale >= 4)
		{
			result = "light";
		}
		else if (richterScale < 6 && richterScale >= 5)
		{
			result = "moderate";
		}
		else if (richterScale < 7 && richterScale >= 6)
		{
			result = "strong";
		}
		else if (richterScale < 8 && richterScale >= 7)
		{
			result = "major";
		}
		else if (richterScale < 9 && richterScale >= 8)
		{
			result = "great";
		}
		else if (richterScale >= 9)
		{
			result = "great";
		}
		return result;
	}

	private int getEarthquakeDead(int richterScale)
	{
		int result = 0;
		if (richterScale < 2)
		{
			result = 0;
		}
		else if (richterScale < 4 && richterScale >= 2)
		{
			result = 0;
		}
		else if (richterScale < 5 && richterScale >= 4)
		{
			result = Random.Range(0, 15);
		}
		else if (richterScale < 6 && richterScale >= 5)
		{
			result = Random.Range(0, 30);
		}
		else if (richterScale < 7 && richterScale >= 6)
		{
			result = Random.Range(0, 250);
		}
		else if (richterScale < 8 && richterScale >= 7)
		{
			result = Random.Range(700, 2500);
		}
		else if (richterScale < 9 && richterScale >= 8)
		{
			result = Random.Range(0, 25000);
		}
		else if (richterScale >= 9)
		{
			result = Random.Range(0, 250000);
		}
		return result;
	}

	private void mudslides(CountryHandler.Country country, bool storm)
	{
		int num = Random.Range(0, 5000);
		int affectedLives = Random.Range(0, num * 5);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			if (!storm)
			{
				EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + affectedLives.ToString("N0") + " have been affected after a mudslide in " + country.countryName + ".", false);
			}
			else
			{
				EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + affectedLives.ToString("N0") + " have been affected after a mudslide in " + country.countryName + " caused by the recent storm.", false);
			}
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num2 = Random.Range(1, 10);
			if (num2 >= 1 && num2 < 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the mudslide.", false);
				}
			}
			else if (num2 >= 5 && num2 < 7 && num > 1)
			{
				player.death(player, "being caught in a mudslide");
			}
			else if (player.houses.Count > 0)
			{
				HouseHandler.House property = You.instance.houses[Random.Range(0, You.instance.houses.Count)];
				houseE.GetHouseDamage(property, Random.Range(0, 2), "mudslide");
				houseE.HouseDamage("mudslide");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("mudslide", country.countryName, affectedLives);
		}
		country.population -= num;
	}

	private void storm(CountryHandler.Country country)
	{
		int num = Random.Range(0, 25);
		int num2 = Random.Range(0, num * 5);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been affected after a storm in " + country.countryName + ".", false);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num3 = Random.Range(1, 10);
			if (num3 >= 1 && num3 < 7)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the storm itself, although there could be other effects.", false);
				}
			}
			else if (player.houses.Count > 0)
			{
				HouseHandler.House property = You.instance.houses[Random.Range(0, You.instance.houses.Count)];
				houseE.GetHouseDamage(property, Random.Range(0, 2), "storm");
				houseE.HouseDamage("storm");
			}
		}
		int num4 = Random.Range(1, 10);
		if (num4 >= 1 && num4 < 4 && country.hasTornadoes)
		{
			tornado(country, true);
		}
		int num5 = Random.Range(1, 10);
		if (num5 >= 1 && num5 < 4 && country.hasFloods)
		{
			floods(country, true);
		}
		int num6 = Random.Range(1, 10);
		if (num6 >= 1 && num6 < 4 && country.hasMudslides)
		{
			mudslides(country, true);
		}
		country.population -= num;
	}

	private void tornado(CountryHandler.Country country, bool storm)
	{
		int tornadoRating = Random.Range(0, 6);
		int tornadoDead = getTornadoDead(tornadoRating);
		int affectedLives = Random.Range(0, tornadoDead * 7);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			if (storm)
			{
				EventHandler.instance.GenericEvent("\nA F" + tornadoRating + " tornado has hit " + country.countryName + " because of the storm, with reported wind speeds of " + getTornadoWinds(tornadoRating) + "mph.", false);
			}
			else
			{
				EventHandler.instance.GenericEvent("\nA F" + tornadoRating + " tornado has hit " + country.countryName + ", with reported wind speeds of " + getTornadoWinds(tornadoRating) + "mph.", false);
			}
			EventHandler.instance.GenericEvent("\n" + tornadoDead.ToString("N0") + " people have died, and " + affectedLives.ToString("N0") + " have been affected.", false);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num = Random.Range(1, 10);
			if (num >= 1 && num < 5)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the tornado.", false);
				}
			}
			else if (num >= 5 && num < 7 && tornadoDead > 1)
			{
				player.death(player, "a tornado");
			}
			else if (player.houses.Count > 0)
			{
				HouseHandler.House property = You.instance.houses[Random.Range(0, You.instance.houses.Count)];
				houseE.GetHouseDamage(property, Random.Range(2, 5), "tornado");
				houseE.HouseDamage("tornado");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("tornado", country.countryName, affectedLives);
		}
		country.population -= tornadoDead;
	}

	private int getTornadoDead(int tornadoRating)
	{
		int result = 0;
		switch (tornadoRating)
		{
		case 0:
			result = 0;
			break;
		case 1:
			result = 0;
			break;
		case 2:
			result = Random.Range(0, 15);
			break;
		case 3:
			result = Random.Range(0, 30);
			break;
		case 4:
			result = Random.Range(0, 250);
			break;
		case 5:
			result = Random.Range(0, 2500);
			break;
		}
		return result;
	}

	private int getTornadoWinds(int tornadoRating)
	{
		int result = 0;
		switch (tornadoRating)
		{
		case 0:
			result = Random.Range(40, 72);
			break;
		case 1:
			result = Random.Range(73, 112);
			break;
		case 2:
			result = Random.Range(113, 157);
			break;
		case 3:
			result = Random.Range(158, 206);
			break;
		case 4:
			result = Random.Range(207, 260);
			break;
		case 5:
			result = Random.Range(261, 318);
			break;
		}
		return result;
	}

	private void meteorite(CountryHandler.Country country)
	{
		int num = Random.Range(0, 2500);
		int num2 = Random.Range(500, 5000);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been affected after a meteorite struck " + country.countryName + ".", false);
		}
		int num3 = Random.Range(0, 100);
		if (num3 <= 50)
		{
			MassEmigration(country, true, "meteorite", num2);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num4 = Random.Range(1, 10);
			if (num4 >= 1 && num4 < 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the meteorite.", false);
				}
			}
			else if (num4 >= 5 && num4 < 7 && num > 1)
			{
				player.death(player, "being hit by a meteorite");
			}
			else if (player.houses.Count > 0)
			{
				HouseHandler.House property = You.instance.houses[Random.Range(0, You.instance.houses.Count)];
				houseE.GetHouseDamage(property, Random.Range(2, 5), "meteorite");
				houseE.HouseDamage("meteorite");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("meteorite strike", country.countryName, num2);
		}
		country.population -= num;
	}

	private void UFO(CountryHandler.Country country)
	{
		int num = Random.Range(country.population / 75, country.population / 50);
		int num2 = Random.Range(num, num * 2);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been affected after UFOs coordinated a directed-energy weapon attack on multiple cities in " + country.countryName + ".", false);
		}
		int num3 = Random.Range(0, 100);
		if (num3 <= 65)
		{
			MassEmigration(country, true, "UFO", num2);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num4 = Random.Range(1, 10);
			if (num4 >= 1 && num4 < 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the UFO attack.", false);
				}
			}
			else if (num4 >= 5 && num4 < 7 && num > 1)
			{
				player.death(player, "being vaporized in a UFO attack");
				if (!CustomCharacterHandler.instance.disableAchievements)
				{
					LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQIQ", 100.0, (bool success) =>
					{
					});
				}
			}
			else if (player.houses.Count > 0)
			{
				HouseHandler.House property = You.instance.houses[Random.Range(0, You.instance.houses.Count)];
				houseE.GetHouseDamage(property, Random.Range(2, 5), "ufo");
				houseE.HouseDamage("ufo");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("UFO attack", country.countryName, num2);
		}
		country.population -= num;
	}

	private void terrorAttack(CountryHandler.Country country)
	{
		List<string> list = new List<string>();
		list.Add("detonated a car bomb");
		list.Add("detonated a suicide vest");
		list.Add("detonated a roadside explosive");
		list.Add("launched a vehicle-based attack");
		list.Add("attacked an office building");
		list.Add("attacked a Landmark");
		list.Add("overtook a rural village");
		List<string> list2 = list;
		int num = Random.Range(0, 150);
		int num2 = (int)Random.Range(num, (float)num * 0.4f + (float)num);
		string text = list2[Random.Range(0, list2.Count)];
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been affected after a terrorist group " + text + " in " + country.countryName + ".", false);
		}
		int num3 = Random.Range(0, 100);
		if (num3 <= 50)
		{
			MassEmigration(country, true, "terror attack", num2);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num4 = Random.Range(1, 10);
			if (num4 >= 1 && num4 <= 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the terror attack.", false);
				}
			}
			else if (num4 >= 5 && num4 < 7 && num > 1 && You.instance.alive)
			{
				player.death(player, "a terror attack");
			}
		}
		int num5 = Random.Range(0, 100);
		if (num5 <= 10)
		{
			buildingExplosion(country, true);
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance("terror attack", country.countryName, num2);
		}
		country.population -= num;
	}

	private void heatwave(CountryHandler.Country country)
	{
		int num = Random.Range(0, 25);
		int num2 = Random.Range(0, num * 5);
		float num3 = Random.Range(25, 45);
		float num4 = num3 * 1.8f + 32f;
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been affected after a heatwave (" + num3.ToString("F2") + " Celsius | " + num4.ToString("F2") + " Fahrenheit) in " + country.countryName + ".", false);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num5 = Random.Range(1, 10);
			if (num5 >= 1 && num5 < 7)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the heatwave.", false);
				}
			}
			else if (player.houses.Count > 0)
			{
				houseE.HouseDamage("heatwave");
			}
		}
		country.population -= num;
	}

	private void coldwave(CountryHandler.Country country)
	{
		int num = Random.Range(0, 25);
		int num2 = Random.Range(0, num * 5);
		float num3 = Random.Range(-7, -30);
		float num4 = num3 * 1.8f + 32f;
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been affected after a cold wave (" + num3.ToString("F2") + " Celsius | " + num4.ToString("F2") + " Fahrenheit) in " + country.countryName + ".", false);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num5 = Random.Range(1, 10);
			if (num5 >= 1 && num5 < 7)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the cold wave.", false);
				}
			}
			else if (player.houses.Count > 0)
			{
				houseE.HouseDamage("cold wave");
			}
		}
		country.population -= num;
	}

	private void MassEmigration(CountryHandler.Country country, bool fromDisaster, string disasterType, int populationAffected)
	{
		int num = Random.Range(0, 3);
		country.internationalRelationIndex -= 5;
		CountryHandler.Country emigrationTargetCountry = CountryHandler.instance.country[Random.Range(0, CountryHandler.instance.country.Count)];
		if (fromDisaster && !emigrationTargetCountry.rogueState)
		{
			MassEmigrationDisaster(country, emigrationTargetCountry, disasterType, populationAffected);
			return;
		}
		switch (num)
		{
		case 0:
		{
			foreach (WarHandler.War war in WarHandler.instance.wars)
			{
				for (int i = 0; i < war.belligerents.Count; i++)
				{
					if (country.countryName == war.belligerents[i].countryName && war.status == WarHandler.War.warStatus.Ongoing)
					{
						MassEmigrationWar(country, emigrationTargetCountry, war);
						return;
					}
				}
			}
			break;
		}
		case 1:
			MassEmigrationGeneric(country, emigrationTargetCountry);
			break;
		case 2:
			if (country.governmentType == CountryHandler.Country.GovernmentType.Dictatorship)
			{
				MassEmigrationDictatorship(country, emigrationTargetCountry);
			}
			break;
		}
	}

	private void MassEmigrationDisaster(CountryHandler.Country country, CountryHandler.Country emigrationTargetCountry, string disasterType, int populationAffected)
	{
		int num = Random.Range(populationAffected / 2, populationAffected * 2);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have left " + country.countryName + ", and have emigrated to " + emigrationTargetCountry.countryName + " because of the " + disasterType + ".", false);
		}
		country.population -= num;
		emigrationTargetCountry.population += num;
	}

	private void MassEmigrationWar(CountryHandler.Country country, CountryHandler.Country emigrationTargetCountry, WarHandler.War war)
	{
		int num = Random.Range(war.casualties / 2, war.casualties * 2);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have left " + country.countryName + ", and have emigrated to " + emigrationTargetCountry.countryName + " because of the " + war.warName + ".", false);
		}
		country.population -= num;
		emigrationTargetCountry.population += num;
	}

	private void MassEmigrationGeneric(CountryHandler.Country country, CountryHandler.Country emigrationTargetCountry)
	{
		List<string> list = new List<string>();
		list.Add("lack of employment opportunities");
		list.Add("lack of entrepreneurial opportunities");
		list.Add("lack of educational opportunities");
		list.Add("the inability to find a spouse for marriage");
		List<string> list2 = list;
		string text = list2[Random.Range(0, list2.Count)];
		int num = (int)Random.Range((float)country.population * 0.0001f, (float)country.population * 0.001f);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have left " + country.countryName + ", and have emigrated to " + emigrationTargetCountry.countryName + " due to " + text + ".", false);
		}
		country.population -= num;
		emigrationTargetCountry.population += num;
	}

	private void MassEmigrationDictatorship(CountryHandler.Country country, CountryHandler.Country emigrationTargetCountry)
	{
		int num = (int)Random.Range((float)country.population * 0.005f, (float)country.population * 0.01f);
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have left " + country.countryName + ", and have emigrated to " + emigrationTargetCountry.countryName + " because the country is a dictatorship.", false);
		}
		country.population -= num;
		emigrationTargetCountry.population += num;
	}

	private void buildingExplosion(CountryHandler.Country country, bool terror)
	{
		int num = Random.Range(0, 200);
		int num2 = Random.Range(5, 800);
		List<string> list = new List<string>();
		list.Add("container storage station");
		list.Add("factory");
		list.Add("ammo depot");
		list.Add("firework factory");
		list.Add("bonfire");
		list.Add("school");
		list.Add("laundrette");
		list.Add("refinery");
		list.Add("train station");
		list.Add("gas station");
		list.Add("power station");
		List<string> list2 = list;
		string text = list2[Random.Range(0, list2.Count)];
		if (SettingsHandler.instance.disasterNofitications.isOn)
		{
			if (!terror)
			{
				EventHandler.instance.GenericEvent("\n" + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been injured in an explosion at a " + text + " in " + country.countryName + ".", false);
			}
			else
			{
				EventHandler.instance.GenericEvent("\nThe terrorist group rigged an explosion at a " + text + " in " + country.countryName + ". An additional " + num.ToString("N0") + " people have died, and " + num2.ToString("N0") + " have been injured.", false);
			}
		}
		int num3 = Random.Range(0, 100);
		if (num3 <= 5)
		{
			MassEmigration(country, true, "deadly explosion", num2);
		}
		if (player.CountryLivingIn.countryName == country.countryName)
		{
			int num4 = Random.Range(1, 10);
			if (num4 >= 1 && num4 < 4)
			{
				if (SettingsHandler.instance.disasterNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nI was unaffected by the explosion.", false);
				}
			}
			else if (num4 >= 5 && num4 < 7 && num > 1)
			{
				player.death(player, "being caught in a " + text + " explosion");
			}
			else if (player.houses.Count > 0)
			{
				houseE.HouseDamage("explosion");
			}
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.DisasterAssistance(text + " explosion", country.countryName, num2);
		}
		country.population -= num;
	}

	private void WeirdWorldEvents(CountryHandler.Country country)
	{
		int num = Random.Range(0, 15);
		switch (num)
		{
		case 0:
		{
			string text = birdActions[Random.Range(0, birdActions.Length)];
			int num3 = Random.Range(50, 500);
			EventHandler.instance.GenericEvent("\n" + num3.ToString("N0") + " birds have been spotted in a small town in " + country.countryName + " getting intoxicated from fermented berries, this is causing them to " + text + ".", false);
			return;
		}
		case 1:
		{
			int num5 = Random.Range(2, 7);
			int num6 = Random.Range(260, 400) * num5;
			EventHandler.instance.GenericEvent("\n" + num6.ToString("N0") + " children were told to stay home from school in " + country.countryName + " as " + num5.ToString("N0") + " schools were closed due to being invaded by venomous spiders.", false);
			return;
		}
		case 2:
		{
			int num4 = Random.Range(2, 7);
			EventHandler.instance.GenericEvent("\n" + num4.ToString("N0") + " people have died after being hit by a frozen lump of excrement from a plane passing overhead in " + country.countryName + ".", false);
			country.population -= num4;
			return;
		}
		case 3:
			EventHandler.instance.GenericEvent("\nA restaurant in " + country.countryName + " is under investigation after serving 'mystery meat' to customers.", false);
			return;
		case 4:
			if (!country.landLocked)
			{
				int num2 = Random.Range(2, 25);
				EventHandler.instance.GenericEvent("\n" + num2.ToString("N0") + " nudists have rescued a family stuck at sea during a sailing competition in " + country.countryName + ".", false);
				return;
			}
			break;
		}
		switch (num)
		{
		case 5:
			EventHandler.instance.GenericEvent("\n" + GrammarHandler.instance.FirstLetterToUpper(GrammarHandler.instance.AorAn(country.nationality)) + country.nationality + " company has been forcing staff to drink urine as punishment.", false);
			return;
		case 6:
			if (!country.countryName.Equals("United States") && YearHandler.instance.currentYear >= 1998)
			{
				EventHandler.instance.GenericEvent("\n" + country.countryName + " claims the American toilet on the International Space Station blew up.", false);
				country.internationalRelationIndex -= Random.Range(5, 10);
				return;
			}
			break;
		}
		switch (num)
		{
		case 7:
			EventHandler.instance.GenericEvent("\n" + country.countryName + " has built a WALL along their border.", false);
			break;
		case 8:
			EventHandler.instance.GenericEvent("\nThe leader of " + country.countryName + " has admitted to scraping mold off jam and eating what's left.", false);
			if (Random.Range(0, 3) == 0 && YearHandler.instance.socialMediaAvailable && country.allowSocialMedia)
			{
				EventHandler.instance.GenericEvent("\n#Moldy" + country.nationality + " is now trending on social media.", false);
			}
			if (Random.Range(0, 3) == 0)
			{
				EventHandler.instance.GenericEvent("\nIn light of MoldGate, people are claiming they eat mouldy bread too.", false);
			}
			break;
		case 9:
		{
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.countryOfBirth = country;
			string text2 = component.GetName("Female") + " " + component.GetSurname();
			EventHandler.instance.GenericEvent("\n" + text2 + " is trying to move back to " + country.countryName + " after leaving to be a terrorist bride.", false);
			break;
		}
		case 10:
			EventHandler.instance.GenericEvent("\nRussia are suspected to have conducted a poison attack in " + country.countryName + ".", false);
			break;
		case 11:
			EventHandler.instance.GenericEvent("\n" + GrammarHandler.instance.FirstLetterToUpper(GrammarHandler.instance.AorAn(country.nationality)) + country.nationality + " satelite detected a huge fireball exploding in the Earth's atmosphere.", false);
			break;
		case 12:
		{
			int num8 = Random.Range(2, 9);
			EventHandler.instance.GenericEvent("\n" + GrammarHandler.instance.FirstLetterToUpper(GrammarHandler.instance.AorAn(country.nationality)) + country.nationality + " yachtsman inflated their trousers to survive " + num8.ToString("N0") + " hours in sea.", false);
			break;
		}
		case 13:
		{
			int num7 = Random.Range(75, 5000);
			EventHandler.instance.GenericEvent("\n" + num7.ToString("N0") + " people descended on a town in " + country.countryName + " to play a traditional football game where the goals are three miles apart.", false);
			break;
		}
		case 14:
			EventHandler.instance.GenericEvent("\nA dating app for cows has launched in " + country.countryName + ".", false);
			break;
		}
	}
}
