using System;
using System.Collections.Generic;
using UnityEngine;

public class WarHandler : MonoBehaviour
{
	[Serializable]
	public class War
	{
		public enum warStatus
		{
			Ongoing = 0,
			Ended = 1
		}

		[Header("War Basics")]
		public string warName;

		public CountryHandler.Country location;

		public int duration;

		public List<CountryHandler.Country> belligerents = new List<CountryHandler.Country>();

		[Header("War Type")]
		public bool civilWar;

		public bool escalatedWar;

		public bool worldWar;

		public warStatus status;

		public int losses;

		public int casualties;
	}

	public static WarHandler instance;

	public List<War> wars = new List<War>();

	public int activeWars;

	private int worldWar = 3;

	public void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void warChance()
	{
		int num = UnityEngine.Random.Range(0, 100);
		CountryHandler.Country country = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		activeWars = 0;
		List<War> list = new List<War>();
		for (int i = 0; i < wars.Count; i++)
		{
			if (wars[i].status == War.warStatus.Ongoing)
			{
				activeWars++;
				list.Add(wars[i]);
			}
		}
		if (num >= 0 && num <= 5)
		{
			warCheck(country);
		}
		else if (num >= 6 && num <= 20 && wars.Count > 0)
		{
			selectWarForPeace();
		}
		else if (num >= 21 && num <= 30 && wars.Count > 0)
		{
			if (list.Count > 0)
			{
				Intervention(country, list[UnityEngine.Random.Range(0, list.Count)]);
			}
		}
		else if (num >= 31 && num <= 34)
		{
			Denounce(country);
		}
		else if (num >= 35 && num <= 37 && !country.rogueState)
		{
			MilitarySkirmish(country, CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)]);
		}
		else if (num >= 38 && num <= 39 && You.instance.enlistedMilitary && !You.instance.onMilitaryTour)
		{
			MilitaryHandler.instance.RandomOnTourCountry();
		}
		for (int j = 0; j < wars.Count; j++)
		{
			if (wars[j].status == War.warStatus.Ongoing)
			{
				War war = wars[j];
				war.duration++;
				wars[j] = war;
			}
		}
	}

	public void updateRelations()
	{
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			CountryHandler.Country value = CountryHandler.instance.country[i];
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				value.internationalRelationIndex -= UnityEngine.Random.Range(1, 5);
			}
			else
			{
				value.internationalRelationIndex += UnityEngine.Random.Range(0, 5);
			}
			CountryHandler.instance.country[i] = value;
		}
	}

	private void warCheck(CountryHandler.Country country)
	{
		CountryHandler.Country opponent = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		foreach (War war in wars)
		{
			for (int i = 0; i < war.belligerents.Count; i++)
			{
				if (country.countryName != war.belligerents[i].countryName && opponent.internationalRelationIndex < 0 && war.status == War.warStatus.Ongoing)
				{
					Intervention(country, war);
					return;
				}
			}
		}
		if (opponent.internationalRelationIndex < 0 && activeWars < 3)
		{
			CreateWar(country, opponent);
		}
	}

	private void CreateWar(CountryHandler.Country declaringParty, CountryHandler.Country opponent)
	{
		War war = new War();
		if (declaringParty.countryName == opponent.countryName)
		{
			if (SettingsHandler.instance.warNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\n" + declaringParty.countryName + " has descended into civil war.", false);
			}
			CountryHandler.Country country = declaringParty;
			string countryName = declaringParty.countryName;
			war.civilWar = true;
			war.warName = opponent.countryName + " Civil War";
			CountryHandler.Country country2 = default(CountryHandler.Country);
			int num = UnityEngine.Random.Range(0, 100);
			if (num <= 50)
			{
				country.countryName = "North " + opponent.countryName;
				country.population /= 2;
				country2 = opponent;
				country2.countryName = "South " + opponent.countryName;
				country2.population /= 2;
				country2.populationDensityInSqKm = country2.population / country2.areaInSqKm;
				CountryHandler.instance.country.Add(country2);
				if (SettingsHandler.instance.warNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\n" + declaringParty.countryName + " has split into North, and South.", false);
				}
			}
			else
			{
				country.countryName = "East " + opponent.countryName;
				country.population /= 2;
				country2 = opponent;
				country2.countryName = "West " + opponent.countryName;
				country2.population /= 2;
				country2.populationDensityInSqKm = country2.population / country2.areaInSqKm;
				CountryHandler.instance.country.Add(country2);
				if (SettingsHandler.instance.warNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\n" + declaringParty.countryName + " has split into East, and West.", false);
				}
			}
			declaringParty = country;
			war.belligerents.Add(declaringParty);
			war.belligerents.Add(country2);
			for (int i = 0; i < CountryHandler.instance.country.Count; i++)
			{
				if (CountryHandler.instance.country[i].countryName == countryName)
				{
					CountryHandler.Country country3 = CountryHandler.instance.country[i];
					country3 = declaringParty;
					CountryHandler.instance.country[i] = country3;
					break;
				}
			}
		}
		else
		{
			if (SettingsHandler.instance.warNofitications.isOn)
			{
				string text = MilitaryHandler.instance.deploymentReasons[UnityEngine.Random.Range(0, MilitaryHandler.instance.deploymentReasons.Length)];
				if (text.Contains("<declaringParty>"))
				{
					text = text.Replace("<declaringParty>", declaringParty.countryName);
				}
				if (text.Contains("<opponent>"))
				{
					text = text.Replace("<opponent>", opponent.countryName);
				}
				EventHandler.instance.GenericEvent("\n" + declaringParty.countryName + " has declared war on " + opponent.countryName + " " + text + ".", false);
			}
			war.warName = opponent.countryName + "-" + declaringParty.countryName + " War";
			war.belligerents.Add(declaringParty);
			war.belligerents.Add(opponent);
		}
		war.location = opponent;
		war.status = War.warStatus.Ongoing;
		wars.Add(war);
		if (You.instance.enlistedMilitary && !You.instance.onMilitaryTour)
		{
			MilitaryHandler.instance.Deployment(war.location, war, true);
		}
	}

	private void selectWarForPeace()
	{
		foreach (War war in wars)
		{
			if (war.status == War.warStatus.Ongoing)
			{
				EndOfWar(war);
				break;
			}
		}
	}

	private void EndOfWar(War war)
	{
		war.status = War.warStatus.Ended;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < war.belligerents.Count; i++)
		{
			int num3 = UnityEngine.Random.Range(0, war.belligerents[i].armySize / 100);
			num += num3;
			CountryHandler.Country value = war.belligerents[i];
			value.population -= num3;
			war.belligerents[i] = value;
			num2 += UnityEngine.Random.Range(0, war.belligerents[i].armySize / 50);
		}
		war.losses = num * war.duration;
		war.casualties = num2 * war.duration;
		if (SettingsHandler.instance.warNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\nA peace treaty has been issued which marks the end of the " + war.duration.ToString("N0") + " year " + war.warName + ".", false);
		}
		if (war.civilWar)
		{
			int num4 = UnityEngine.Random.Range(0, 3);
		}
		if (SettingsHandler.instance.warNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + war.losses.ToString("N0") + " lives were lost, and " + war.casualties.ToString("N0") + " were injured.", false);
		}
		for (int j = 0; j < CountryHandler.instance.country.Count; j++)
		{
			for (int k = 0; k < war.belligerents.Count; k++)
			{
				if (CountryHandler.instance.country[j].countryName == war.belligerents[k].countryName)
				{
					CountryHandler.Country value2 = CountryHandler.instance.country[j];
					value2.internationalRelationIndex = UnityEngine.Random.Range(10, 30);
					CountryHandler.instance.country[j] = value2;
				}
			}
		}
	}

	private void Denounce(CountryHandler.Country denouncee)
	{
		CountryHandler.Country country = default(CountryHandler.Country);
		country = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		if (SettingsHandler.instance.warNofitications.isOn)
		{
			if (country.rogueState && !denouncee.rogueState)
			{
				EventHandler.instance.GenericEvent("\n" + denouncee.countryName + " has denounced " + country.countryName + " for their instability.", false);
			}
			else if (!country.allowRefugees && denouncee.allowRefugees)
			{
				EventHandler.instance.GenericEvent("\n" + denouncee.countryName + " has denounced " + country.countryName + " for not taking in refugees.", false);
			}
			else if (!country.freeHealthcare && denouncee.freeHealthcare)
			{
				EventHandler.instance.GenericEvent("\n" + denouncee.countryName + " has denounced " + country.countryName + " for not providing free healthcare.", false);
			}
			else if (!country.allowSocialMedia && denouncee.allowSocialMedia && YearHandler.instance.socialMediaAvailable)
			{
				EventHandler.instance.GenericEvent("\n" + denouncee.countryName + " has denounced " + country.countryName + " for restricting social media.", false);
			}
		}
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (CountryHandler.instance.country[i].countryName == country.countryName)
			{
				CountryHandler.Country value = CountryHandler.instance.country[i];
				value.internationalRelationIndex -= UnityEngine.Random.Range(5, 15);
				CountryHandler.instance.country[i] = value;
			}
		}
	}

	private void Intervention(CountryHandler.Country newCountry, War war)
	{
		for (int i = 0; i < instance.wars.Count; i++)
		{
			for (int j = 0; j < instance.wars[i].belligerents.Count; j++)
			{
				if (instance.wars[i].belligerents[j].countryName == newCountry.countryName)
				{
					return;
				}
				if (!(instance.wars[i].belligerents[j].countryName != newCountry.countryName))
				{
					continue;
				}
				if (SettingsHandler.instance.warNofitications.isOn)
				{
					string text = string.Empty;
					if (!war.escalatedWar && !war.worldWar)
					{
						text = "the ";
					}
					EventHandler.instance.GenericEvent("\n" + newCountry.countryName + " has intervened in " + text + war.warName + ".", false);
				}
				war.belligerents.Add(newCountry);
				if (war.belligerents.Count == 3 && !war.escalatedWar && !war.worldWar)
				{
					string text2 = "The " + war.belligerents[1].nationality + " War";
					if (SettingsHandler.instance.warNofitications.isOn)
					{
						string warName = war.warName;
						warName = warName.Replace("The", string.Empty);
						EventHandler.instance.GenericEvent("\nThe " + warName + " has escalated into " + text2 + ".", false);
					}
					war.warName = text2;
					war.escalatedWar = true;
				}
				else if (war.belligerents.Count == 7 && war.escalatedWar && !war.worldWar)
				{
					if (SettingsHandler.instance.warNofitications.isOn)
					{
						string warName2 = war.warName;
						warName2 = warName2.Replace("The", string.Empty);
						EventHandler.instance.GenericEvent("\nThe " + warName2 + " has escalated into World War " + worldWar + ".", false);
					}
					war.warName = "World War " + worldWar;
					war.escalatedWar = false;
					war.worldWar = true;
					worldWar++;
				}
				return;
			}
		}
	}

	public void MilitarySkirmish(CountryHandler.Country declaringParty, CountryHandler.Country opponent)
	{
		int num = UnityEngine.Random.Range(0, 1000);
		EventHandler.instance.GenericEvent("\n" + declaringParty.countryName + " was involved in a small scale military intervention in " + opponent.countryName + ". " + num.ToString("N0") + " soldiers have been killed.", false);
		declaringParty.internationalRelationIndex -= UnityEngine.Random.Range(5, 15);
		opponent.internationalRelationIndex -= UnityEngine.Random.Range(5, 15);
	}
}
