using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class SocialHandler : MonoBehaviour
{
	[Serializable]
	public struct MoneyItem
	{
		public string name;

		public int minAmount;

		public int maxAmount;
	}

	public static SocialHandler instance;

	[Header("Core")]
	public You player;

	public DamageHandler damage;

	public RomanceHandler romance;

	public HouseEvents house;

	public IllnessHandler illnessHandler;

	public Dialog askingForDialog;

	public Dialog assaultDialog;

	public Dialog arguingDialog;

	public Dialog streetEncounterDialog;

	public Dialog burglaryDialog;

	public Dialog crimeSceneDialog;

	public Dialog clubbingDialog;

	public Dialog protestDialog;

	public Dialog festivalDialog;

	[Header("Child Events")]
	public Dialog airsoftEventDialog;

	[Header("Arcade")]
	public Dialog arcadeDialog;

	[Header("Assault")]
	public TextAsset meleeTypesData;

	public string[] meleeTypes;

	[Header("Child Events")]
	public Dialog toyCotDialog;

	public Dialog birthdayPartyDialog;

	public Dialog knockDoorRunDialog;

	public Dialog childAbductionDialog;

	[Header("Bullying Event")]
	public Dialog bullyDialog;

	[Header("Car Theft")]
	public Dialog carTheftDialog;

	[Header("Clubbing Event")]
	public TextAsset clubArgumentData;

	private List<string> clubArgumentReasons = new List<string>();

	public int attractivenessPercentageDiff;

	public int randomAttractiveness;

	[Header("Cruise")]
	public Dialog cruiseDialog;

	[Header("Exam Study Event")]
	public TextAsset schoolSubjectData;

	public string[] schoolSubjects;

	public Dialog examStudyDialog;

	[Header("Ex-Partner Event")]
	public Dialog exPartnerDialog;

	[Header("Famous In Street Event")]
	public Dialog famousStreetDialog;

	[Header("House Party")]
	public Dialog housepartyDialog;

	[Header("Military")]
	public Dialog militaryRecruiterDialog;

	[Header("Murder")]
	public TextAsset waysToKillData;

	public string[] waysToKill;

	[Header("Paparazzi Event")]
	public Dialog paparazziDialog;

	[Header("Partner Events")]
	public Dialog GoOnDateEventDialog;

	[Header("Pet Events")]
	public Dialog PetVetTripDialog;

	public Dialog PetBitePartnerDialog;

	[Header("Relocation Event")]
	public Dialog JobOfferAbroadDialog;

	[Header("Skydiving")]
	public Dialog skydiveDialog;

	public TextAsset objectsToHitData;

	private string[] objectsToHit;

	[Header("Social Media")]
	public Dialog socialMediaDialog;

	[Header("Walk Down the Street Event")]
	public TextAsset streetPerformersData;

	public string[] streetPerformers;

	[Header("Money Wad Event")]
	public Dialog moneyItemDialog;

	public TextAsset moneyItemsXML;

	public List<MoneyItem> moneyItems = new List<MoneyItem>();

	[Header("Other")]
	private string arrestReason;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		LoadMoneyItemXML();
		LoadClubArgumentData();
		LoadWaysToKill();
		LoadSchoolSubjects();
		LoadMeleeTypes();
		LoadObjectsToHitData();
	}

	private void LoadClubArgumentData()
	{
		string[] array = new string[0];
		if (clubArgumentData != null)
		{
			array = clubArgumentData.text.Split('\n');
			string[] array2 = array;
			foreach (string item in array2)
			{
				clubArgumentReasons.Add(item);
			}
		}
	}

	private void LoadWaysToKill()
	{
		if (waysToKillData != null)
		{
			waysToKill = waysToKillData.text.Split('\n');
		}
	}

	private void LoadSchoolSubjects()
	{
		if (schoolSubjectData != null)
		{
			schoolSubjects = schoolSubjectData.text.Split('\n');
		}
	}

	private void LoadMeleeTypes()
	{
		if (meleeTypesData != null)
		{
			meleeTypes = meleeTypesData.text.Split('\n');
		}
	}

	private void LoadObjectsToHitData()
	{
		if (objectsToHitData != null)
		{
			objectsToHit = objectsToHitData.text.Split('\n');
		}
	}

	public void SocialChance()
	{
		int num = UnityEngine.Random.Range(0, 89);
		if (player.prisoner)
		{
			return;
		}
		switch (num)
		{
		case 1:
			if (player.age >= 12)
			{
				Directions();
			}
			return;
		case 2:
			if (player.age >= 12)
			{
				Beggar();
			}
			return;
		case 3:
			if (player.houses.Count > 0 && You.instance.age >= 16 && (player.bankBalance > 0 || player.currentJob.annualSalary >= Economy.Price(player.CountryLivingIn.avgCountryIncome) || player.famous))
			{
				Burglary();
			}
			return;
		case 4:
			if (player.age >= 18 && player.age <= 35)
			{
				Clubbing();
			}
			return;
		case 5:
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				if (player.age >= 18 && player.age <= 40)
				{
					CrimeScene();
				}
				return;
			}
			break;
		}
		if (num == 6 && UnityEngine.Random.Range(0, 2) == 0)
		{
			if (You.instance.age <= 2)
			{
				ToyCotGet();
			}
			return;
		}
		switch (num)
		{
		case 7:
			if (player.CountryLivingIn.governmentType == CountryHandler.Country.GovernmentType.Dictatorship && player.age >= 16)
			{
				GovernmentProtest();
			}
			return;
		case 8:
			if (player.age >= 16 && player.age <= 40)
			{
				MusicFestival();
			}
			return;
		case 9:
			if (player.age >= 13 && player.age <= 29)
			{
				GoToHouseParty();
			}
			return;
		case 10:
			if (!player.unemployed && !player.retired && !You.instance.currentJob.jobTitle.Equals("Beggar") && !You.instance.enlistedMilitary)
			{
				CompanyOuting();
			}
			return;
		case 11:
			if (You.instance.age >= 5 && You.instance.age <= 21)
			{
				BirthdayParty();
			}
			return;
		case 12:
			if (player.age >= 6)
			{
				FindMoneyItem();
			}
			return;
		case 13:
			if (!player.retired && !player.unemployed && player.fitToWork && !player.currentJob.jobTitle.Contains("CEO") && !You.instance.currentJob.jobTitle.Equals("Beggar") && !You.instance.enlistedMilitary)
			{
				CompanyReview();
			}
			return;
		case 14:
			if (player.age >= 11 && player.age <= 65 && !player.onSocialMedia && player.CountryLivingIn.allowSocialMedia && YearHandler.instance.socialMediaAvailable)
			{
				JoinSocialMedia();
			}
			return;
		case 15:
			if (player.age >= 60 && player.bankBalance > 0)
			{
				GoOnCruise();
			}
			return;
		case 16:
			if (player.inEducation && player.age >= 8 && player.age <= 21 && UnityEngine.Random.Range(0, 2) == 0)
			{
				GetBullied("in my place of education");
			}
			return;
		case 17:
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				if (player.age >= 18)
				{
					SeeProstitute();
				}
				return;
			}
			break;
		}
		if (num == 18 && UnityEngine.Random.Range(0, 2) == 0)
		{
			if (player.cars.Count > 0)
			{
				StolenCar();
			}
			return;
		}
		switch (num)
		{
		case 19:
			if (You.instance.age >= 8 && You.instance.age <= 15)
			{
				KnockDoorRun();
			}
			return;
		case 20:
			if (You.instance.age >= 1 && You.instance.age <= 7)
			{
				RollOffBedAsChild();
			}
			return;
		case 21:
			if (UnityEngine.Random.Range(0, 4) == 0 && !You.instance.CountryLivingIn.countryName.Equals("North Korea"))
			{
				if (You.instance.age >= 1 && You.instance.age <= 12)
				{
					ChildAbduction();
				}
				return;
			}
			break;
		}
		if (num == 22 && SettingsHandler.instance.seasonalEvents.isOn)
		{
			SeasonalEvents.instance.SelectSeasonalEvent();
			return;
		}
		if (num == 23 && You.instance.age >= 16 && You.instance.partner != null)
		{
			Partner_GoOnDateEvent();
			return;
		}
		if (num == 24 && You.instance.age >= 8 && UnityEngine.Random.Range(0, 4) == 0)
		{
			FallOffToilet();
			return;
		}
		if (num == 25 && !You.instance.unemployed && You.instance.currentJob.normalJob && UnityEngine.Random.Range(0, 3) == 0)
		{
			NormalJobTip();
			return;
		}
		if (num == 26 && You.instance.age >= 18 && You.instance.age <= 25 && You.instance.fitness >= 75 && !You.instance.enlistedMilitary)
		{
			ApproachedByMilitaryRecruiter();
			return;
		}
		switch (num)
		{
		case 27:
			if (You.instance.inEducation && You.instance.age >= 10)
			{
				ExamStudyEvent();
			}
			return;
		case 28:
			if (You.instance.age >= 10 && You.instance.age <= 21 && YearHandler.instance.currentYear >= 1980 && YearHandler.instance.currentYear <= 2005)
			{
				GoToArcade();
			}
			return;
		case 29:
			if (UnityEngine.Random.Range(0, 4) == 0 && !You.instance.CountryLivingIn.countryName.Equals("North Korea"))
			{
				if (You.instance.age >= 18 && You.instance.intelligence >= 75)
				{
					JobOfferAbroad();
				}
				return;
			}
			break;
		}
		if (num == 30 && You.instance.ownedPets.Count > 0 && UnityEngine.Random.Range(0, 6) == 0)
		{
			PetRunaway();
		}
		else if (num == 31 && You.instance.ownedPets.Count > 0 && UnityEngine.Random.Range(0, 4) == 0)
		{
			PetVetTrip();
		}
		else if (num == 31 && You.instance.ownedPets.Count > 0 && You.instance.partner != null && UnityEngine.Random.Range(0, 4) == 0)
		{
			PetBitePartner();
		}
		else if (num == 32 && You.instance.ownedPets.Count > 0 && UnityEngine.Random.Range(0, 3) == 0)
		{
			PetDamageHouse();
		}
		else if (num == 33 && player.cars.Count > 0)
		{
			KeyedCar();
		}
	}

	private void LoadMoneyItemXML()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(moneyItemsXML.text));
		string xpath = "//moneyitems/moneyitem";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			MoneyItem item = new MoneyItem
			{
				name = firstChild.InnerText,
				minAmount = int.Parse(nextSibling.InnerText),
				maxAmount = int.Parse(nextSibling2.InnerText)
			};
			moneyItems.Add(item);
		}
	}

	private void FindMoneyItem()
	{
		int index = UnityEngine.Random.Range(0, moneyItems.Count);
		MoneyItem tempMoneyItem = moneyItems[index];
		Dialog dialog = moneyItemDialog.Clone();
		string title = "Free Money";
		string message = "You have found a " + tempMoneyItem.name + ", what will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Take",
				() => PocketTheMoney(tempMoneyItem)
			},
			{
				"Hand In",
				() => HandInTheMoney(tempMoneyItem)
			},
			{
				"Leave It",
				Dialog.Close
			}
		};
		string focusButton = "Hand In";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool PocketTheMoney(MoneyItem tempMoneyItem)
	{
		int num = Economy.Price(UnityEngine.Random.Range(tempMoneyItem.minAmount, tempMoneyItem.maxAmount));
		EventHandler.instance.GenericEvent("\nI kept a " + tempMoneyItem.name + " that I found, it contained " + num.ToString("N0") + ".", false);
		player.bankBalance += num;
		int num2 = UnityEngine.Random.Range(1, 10);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(13, 65);
		component.CompleteGeneration();
		if (num2 >= 7 && num2 < 10)
		{
			Argument(component, "took their " + tempMoneyItem.name);
		}
		return true;
	}

	private bool HandInTheMoney(MoneyItem tempMoneyItem)
	{
		EventHandler.instance.GenericEvent("\nI handed in the " + tempMoneyItem.name + " I found to the police.", false);
		int num = UnityEngine.Random.Range(1, 10);
		int num2 = Economy.Price(UnityEngine.Random.Range(tempMoneyItem.minAmount, tempMoneyItem.maxAmount));
		if (num >= 7 && num < 10)
		{
			EventHandler.instance.GenericEvent("\nThe owner of the " + tempMoneyItem.name + " contacted me to say thank you, they gave me " + num2.ToString("N0") + ".", false);
			player.bankBalance += num2;
		}
		return true;
	}

	private void MusicFestival()
	{
		string festivalName = GameObject.Find("Handlers").GetComponent<BandHandler>().GetFestivalName();
		int festivalCost = Economy.Price(UnityEngine.Random.Range(50, 750));
		Dialog dialog = festivalDialog.Clone();
		string title = "Festival Season";
		string message = "Your friends are going to " + festivalName + ", the ticket price is " + festivalCost.ToString("N0") + ".\n\nWill you go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => GoToMusicFestival(festivalName, festivalCost)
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

	private bool GoToMusicFestival(string festivalName, int festivalCost)
	{
		if (You.instance.bankBalance >= festivalCost)
		{
			EventHandler.instance.GenericEvent("\nI went to a music festival called " + festivalName + ".", false);
			player.happiness += 10;
			You.instance.bankBalance -= festivalCost;
		}
		else
		{
			MoneyHandler.instance.CantAfford(festivalCost);
		}
		return true;
	}

	public void Directions()
	{
		Dialog dialog = askingForDialog.Clone();
		string title = "Be Helpful?";
		string message = "Someone has asked you for directions, what will your response be?";
		DialogActions buttons = new DialogActions
		{
			{
				"Good",
				() => GiveDirections("good")
			},
			{
				"Bad",
				() => GiveDirections("bad")
			},
			{
				"Ignore Them",
				Dialog.Close
			}
		};
		string focusButton = "Good";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GiveDirections(string intent)
	{
		int num = UnityEngine.Random.Range(1, 10);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(16, 50);
		component.CompleteGeneration();
		if (intent == "bad")
		{
			EventHandler.instance.GenericEvent("\nI provided wrong directions.", false);
			player.happiness--;
			if (num >= 6 && num < 10)
			{
				Argument(component, "provided the wrong directions");
			}
		}
		if (intent == "good")
		{
			EventHandler.instance.GenericEvent("\nI provided the right directions.", false);
			player.happiness += 5;
		}
		return true;
	}

	public void CompanyReview()
	{
		Dialog dialog = askingForDialog.Clone();
		string title = "Review?";
		string message = "You have found a website where you can review the company you work for. \n\n Will you review " + player.currentJob.company.name + "?";
		DialogActions buttons = new DialogActions
		{
			{
				"Good Review",
				() => GiveCompanyReview("good", player.currentJob.company.name)
			},
			{
				"Bad Review",
				() => GiveCompanyReview("bad", player.currentJob.company.name)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Good Review";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GiveCompanyReview(string intent, string companyName)
	{
		int num = UnityEngine.Random.Range(1, 10);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(16, 50);
		component.CompleteGeneration();
		if (intent == "bad")
		{
			EventHandler.instance.GenericEvent("\nI provided a bad online review for " + companyName + ".", false);
			player.happiness--;
			if (num >= 5 && num < 7)
			{
				EventHandler.instance.GenericEvent("\nMy manager found my online review.", false);
				JobsHandler.instance.GetFired(player, false);
			}
		}
		if (intent == "good")
		{
			EventHandler.instance.GenericEvent("\nI provided a good online review for " + companyName + ".", false);
			if (num >= 5 && num < 7 && !You.instance.currentJob.normalJob && !You.instance.enlistedMilitary)
			{
				EventHandler.instance.GenericEvent("\nMy manager found my online review.", false);
				JobsHandler.instance.jobPromotionPlayer();
			}
			player.happiness += 5;
		}
		return true;
	}

	public void RestaurantReview()
	{
		Dialog dialog = askingForDialog.Clone();
		string title = "Review?";
		string message = "You have found a website where you can review the restaurant you just went to. \n\n Will you review it?";
		DialogActions buttons = new DialogActions
		{
			{
				"Good Review",
				() => GiveRestaurantReview("good")
			},
			{
				"Bad Review",
				() => GiveRestaurantReview("bad")
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Good Review";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GiveRestaurantReview(string intent)
	{
		int num = UnityEngine.Random.Range(1, 10);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(16, 50);
		component.CompleteGeneration();
		if (intent == "bad")
		{
			EventHandler.instance.GenericEvent("\nI provided a bad online review for the restaurant.", false);
			player.happiness--;
			if (num >= 5 && num < 7)
			{
				EventHandler.instance.GenericEvent("\nThe manager of the restaurant replied, they are angry with my review.", false);
			}
		}
		if (intent == "good")
		{
			EventHandler.instance.GenericEvent("\nI provided a good online review for the restaurant.", false);
			if (num >= 5 && num < 7)
			{
				EventHandler.instance.GenericEvent("\nThe manager of the restaurant replied, and thanked me for my review.", false);
			}
			player.happiness += 5;
		}
		return true;
	}

	public void CompanyOuting()
	{
		int num = UnityEngine.Random.Range(0, 13);
		string outingType = "with my work colleagues";
		string outingLocation = string.Empty;
		switch (num)
		{
		case 0:
			outingLocation = "is organising a company trip to a restaurant";
			break;
		case 1:
			outingLocation = "is organising a company trip to a club";
			break;
		case 2:
			outingLocation = "is organising a company trip to go bowling";
			break;
		case 3:
			outingLocation = "is organising a company trip to play darts";
			break;
		case 4:
			outingLocation = "is organising a company trip to play golf";
			break;
		case 5:
			outingLocation = "is organising a company trip to swim with sharks";
			break;
		case 6:
			outingLocation = "is organising a company trip to go paintballing";
			break;
		case 7:
			outingLocation = "is organising a company trip to go skydiving";
			break;
		case 8:
			outingLocation = "is hosting a sleeping competition";
			break;
		case 9:
			outingLocation = "is organising a company trip to go airsoft";
			break;
		case 10:
			outingLocation = "is organising a company trip to go skiing";
			break;
		case 11:
			outingLocation = "is organising a company trip to go paddleboarding";
			break;
		case 12:
			outingLocation = "is organising a company trip to go hiking";
			break;
		}
		Dialog dialog = festivalDialog.Clone();
		string title = "Work Outing";
		string message = "The company you work for, " + player.currentJob.company.name + ", " + outingLocation + ". \n\n Will you go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => CompanyOutingYes(outingType, outingLocation)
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

	public bool CompanyOutingYes(string outingType, string outingLocation)
	{
		bool isDate = false;
		if (outingType.Contains("Partner"))
		{
			isDate = true;
		}
		if (outingLocation.Contains("airsoft"))
		{
			PlayAirsoft(isDate, outingType);
		}
		else if (outingLocation.Contains("bowling"))
		{
			GoBowling(outingType);
		}
		else if (outingLocation.Contains("clubbing"))
		{
			GoClubbing();
		}
		else if (outingLocation.Contains("darts"))
		{
			PlayDarts(outingType);
		}
		else if (outingLocation.Contains("golf"))
		{
			PlayGolf(outingType);
		}
		else if (outingLocation.Contains("hiking"))
		{
			GoHiking(isDate, outingType);
		}
		else if (outingLocation.Contains("paddleboarding"))
		{
			GoPaddleboarding(isDate, outingType);
		}
		else if (outingLocation.Contains("paintballing"))
		{
			PlayPaintball(outingType);
		}
		else if (outingLocation.Contains("restaurant"))
		{
			GoRestaurant(outingType);
		}
		else if (outingLocation.Contains("skydiving"))
		{
			GoSkyDiving(isDate, outingType);
		}
		else if (outingLocation.Contains("sleeping competition"))
		{
			SleepingCompetition(outingType);
		}
		else if (outingLocation.Contains("skiing"))
		{
			GoSkiing(isDate, outingType);
		}
		else if (outingLocation.Contains("swim with sharks"))
		{
			SwimWithSharks(isDate, outingType);
		}
		else
		{
			MiscDate(outingLocation, outingType);
		}
		return true;
	}

	private void MiscDate(string outingLocation, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went " + outingLocation + " " + outingType + ".", false);
	}

	private void GoRestaurant(string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went to a restaurant " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			RestaurantReview();
		}
		else if (num >= 5 && num < 7)
		{
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 0:
			{
				EventHandler.instance.GenericEvent("\nI slipped on some food.", false);
				int limbAmount = UnityEngine.Random.Range(1, 3);
				damage.getDamage(player, limbAmount, "BeAssaulted", "slipping", false, null);
				break;
			}
			case 1:
			{
				EventHandler.instance.GenericEvent("\nI've been diagnosed with food poisoning.", false);
				IllnessHandler.Illness item = new IllnessHandler.Illness
				{
					ageContracted = You.instance.age,
					illnessType = IllnessHandler.Illness.IllnessType.Virus,
					name = "food poisoning",
					fatal = true,
					curable = true,
					minDuration = 1,
					maxDuration = 1,
					minHealthRisk = 3,
					maxHealthRisk = 5,
					endAge = You.instance.age + 1
				};
				You.instance.illnesses.Add(item);
				You.instance.happiness -= 10;
				break;
			}
			}
		}
	}

	private void GoBowling(string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went bowling " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI bowled a turkey.", false);
		}
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI bowled awkwardly.", false);
			int limbAmount = UnityEngine.Random.Range(1, 3);
			damage.getDamage(player, limbAmount, "BeAssaulted", "game of bowling", false, null);
		}
	}

	private void GoSkyDiving(bool isDate, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went skydiving " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI landed striking a pose.", false);
		}
		if (num < 5 || num >= 7)
		{
			return;
		}
		if (!isDate)
		{
			PlayerSkydivingChoices();
		}
		else if (isDate)
		{
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				PlayerSkydivingChoices();
			}
			else
			{
				player.partner.death(player.partner, "a skydiving accident");
			}
		}
	}

	private void PlayAirsoft(bool isDate, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went airsoft " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI got MVP.", false);
		}
		if (num < 5 || num >= 7)
		{
			return;
		}
		if (!isDate)
		{
			PlayerAirsoftChoices();
		}
		else if (isDate)
		{
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				PlayerAirsoftChoices();
			}
			else
			{
				player.partner.death(player.partner, "an airsoft accident");
			}
		}
	}

	private void PlayerAirsoftChoices()
	{
		EventHandler.instance.GenericEvent("\nMy eye protection steamed up.", false);
		Dialog dialog = airsoftEventDialog.Clone();
		string title = "Steamy Goggles";
		string message = "Your eye protection has steamed up!\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Clean", AirsoftCleanProtection },
			{ "Leave It", AirsoftCleanLeave },
			{ "Run to Safe Zone", AirsoftSafeZone }
		};
		string focusButton = "Clean";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool AirsoftCleanProtection()
	{
		int num = UnityEngine.Random.Range(1, 10);
		EventHandler.instance.GenericEvent("\nI tried to clean my eye protection.", false);
		if (num >= 1 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI cleaned my eye protection.", false);
		}
		if (num >= 7 && num < 10)
		{
			EventHandler.instance.GenericEvent("\nI was hit by stray pellets.", false);
			int limbAmount = UnityEngine.Random.Range(1, 3);
			damage.getDamage(player, limbAmount, "BeAssaulted", "game of airsoft", false, null);
		}
		return true;
	}

	private bool AirsoftCleanLeave()
	{
		int num = UnityEngine.Random.Range(1, 10);
		EventHandler.instance.GenericEvent("\nI didn't clean my eye protection.", false);
		if (num >= 7 && num < 10)
		{
			EventHandler.instance.GenericEvent("\nI ran into a tree.", false);
			int limbAmount = UnityEngine.Random.Range(1, 3);
			damage.getDamage(player, limbAmount, "BeAssaulted", "game of airsoft", false, null);
		}
		return true;
	}

	private bool AirsoftSafeZone()
	{
		EventHandler.instance.GenericEvent("\nI ran to the safe zone.", false);
		return true;
	}

	private void PlayerSkydivingChoices()
	{
		EventHandler.instance.GenericEvent("\nMy parachute failed to open.", false);
		Dialog dialog = skydiveDialog.Clone();
		string title = "Parachute";
		string message = "Your parachute failed to open, what will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Cut Free", SkydiveCutFree },
			{ "Secondary Chute", SkydiveHit }
		};
		string focusButton = "Hand In";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool SkydiveCutFree()
	{
		EventHandler.instance.GeneralAlert("Phew!", "You cut the failed parachute, and deployed your secondary chute.\n\nYou made it.");
		return true;
	}

	private bool SkydiveHit()
	{
		EventHandler.instance.GeneralAlert("Tangled!", "You deployed your secondary chute before cutting free.\n\nYou are falling to the ground.");
		EventHandler.instance.GenericEvent("\nI hit " + objectsToHit[UnityEngine.Random.Range(0, objectsToHit.Length)] + ".", false);
		int limbAmount = UnityEngine.Random.Range(5, 10);
		damage.getDamage(player, limbAmount, "BeAssaulted", "skydiving accident", false, null);
		return true;
	}

	private void GoSkiing(bool isDate, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went skiing " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI landed a 360!", false);
		}
		if (num >= 5 && num < 7)
		{
			int limbAmount = UnityEngine.Random.Range(1, 4);
			EventHandler.instance.GenericEvent("\nI went off-piste and fell!", false);
			damage.getDamage(You.instance, limbAmount, "BeAssaulted", "fall when skiing", false, null);
		}
	}

	private void PlayDarts(string outingType)
	{
		EventHandler.instance.GenericEvent("\nI played darts " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\n180!", false);
		}
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nOne of the darts bounced off of the dartboard and hit me.", false);
			damage.getDamage(player, 1, "BeAssaulted", "game of darts", false, null);
		}
	}

	private void SleepingCompetition(string outingType)
	{
		EventHandler.instance.GenericEvent("\nI joined the sleeping competition " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI slept all night!", false);
		}
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI woke up screaming.", false);
			You.instance.happiness -= 10;
		}
	}

	private void GoPaddleboarding(bool isDate, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went paddleboarding " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI stood up with perfect balance.", false);
		}
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI fell off the paddleboard!", false);
			int limbAmount = UnityEngine.Random.Range(1, 3);
			damage.getDamage(player, limbAmount, "BeAssaulted", "fall when paddleboarding", false, null);
		}
	}

	public void AssaultDialog(Person person, string reason, bool selfDefense)
	{
		Dialog dialog = assaultDialog.Clone();
		string title = "Fight or Flight";
		string message = "You are angry because " + reason + ", what will do you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Assault",
				() => AssaultThem(person, selfDefense)
			},
			{
				"Murder",
				() => MurderThem(person)
			},
			{
				"Run",
				Dialog.Close
			}
		};
		string focusButton = "Assault Them";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void BeAssaulted(Person person, bool beingKidnapped, bool byPartner)
	{
		int num = UnityEngine.Random.Range(0, 20);
		int num2 = 0;
		int limbAmount = UnityEngine.Random.Range(4, 10);
		int num3 = UnityEngine.Random.Range(1, 5);
		string meleeType = meleeTypes[UnityEngine.Random.Range(0, meleeTypes.Length)];
		if (num < 5)
		{
			EventHandler.instance.GenericEvent("\nI have been assaulted, but have no serious injuries.", false);
			player.health -= num3;
		}
		else if ((num >= 5) & (num < 10))
		{
			num2 = UnityEngine.Random.Range(1, 3);
			EventHandler.instance.GenericEvent("\nI have been assaulted.", false);
			damage.getDamage(player, num2, "BeAssaulted", "fight", false, meleeType);
		}
		else if ((num >= 10) & (num < 15))
		{
			string randomWeapon = damage.GetRandomWeapon("melee");
			EventHandler.instance.GenericEvent("\nI have been attacked with " + GrammarHandler.instance.AorAn(randomWeapon) + randomWeapon + ".", false);
			num2 = UnityEngine.Random.Range(3, 7);
			damage.getDamage(player, num2, "BeAssaulted", randomWeapon + " attack", false, meleeType);
		}
		else if (((num >= 15) & (num < 20)) && !byPartner)
		{
			EventHandler.instance.GenericEvent("\nI have been assaulted by a gang of people.", false);
			damage.getDamage(player, limbAmount, "BeAssaulted", "fight", false, meleeType);
		}
		if (player.alive && !beingKidnapped)
		{
			AssaultDialog(person, "you have been assaulted", true);
		}
		player.amountOfFights++;
		if (player.amountOfFights >= 5 && !CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQFw", 100.0, (bool success) =>
			{
			});
		}
	}

	public bool AssaultThem(Person person, bool selfDefense)
	{
		int num = UnityEngine.Random.Range(0, 10);
		int num2 = UnityEngine.Random.Range(0, 5);
		int num3 = UnityEngine.Random.Range(0, You.instance.fitness / 10);
		int num4 = UnityEngine.Random.Range(1, 5);
		string text = meleeTypes[UnityEngine.Random.Range(0, meleeTypes.Length)];
		if (selfDefense)
		{
			EventHandler.instance.GenericEvent("\nI defended myself.", false);
		}
		if (num <= 2)
		{
			EventHandler.instance.GenericEvent("\nI " + text + " them, but they have no serious injuries.", false);
			person.health -= num4;
		}
		else if ((num >= 3) & (num < 10))
		{
			if (num3 == 0)
			{
				EventHandler.instance.GenericEvent("\nI " + text + " them but missed.", false);
			}
			else
			{
				string text2 = string.Empty;
				if (num3 == 1)
				{
					text2 = "time";
				}
				else if (num3 > 1)
				{
					text2 = "times";
				}
				EventHandler.instance.GenericEvent("\nI " + text + " them " + num3 + " " + text2 + ".", false);
				damage.getDamage(person, num3, "AssaultThem", "fight", selfDefense, text);
			}
		}
		if (num2 <= 1 && person.alive && !selfDefense)
		{
			arrestReason = "assault";
			PrisonHandler.instance.Arrested(player, arrestReason, null);
		}
		MenuHandler.instance.OpenEventsPage();
		player.amountOfFights++;
		if (player.amountOfFights >= 5 && !CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQFw", 100.0, (bool success) =>
			{
			});
		}
		return true;
	}

	public void Argument(Person person, string reason)
	{
		EventHandler.instance.GenericEvent("\nI got into an argument because I " + reason + ".", false);
		ArgueDialog("Shout Back", person, "Someone is arguing with you because you " + reason);
	}

	public void ArgueDialog(string title, Person person, string reason)
	{
		Dialog dialog = arguingDialog.Clone();
		string message = reason + ". \n\nWhat will do you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Argue",
				() => ArgueWithThem(person)
			},
			{
				"Assault",
				() => AssaultThem(person, false)
			},
			{
				"Murder",
				() => MurderThem(person)
			},
			{
				"Leave It",
				Dialog.Close
			}
		};
		string focusButton = "Hit Them Back";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool ArgueWithThem(Person person)
	{
		int num = UnityEngine.Random.Range(0, 10);
		if (num < 5)
		{
			EventHandler.instance.GenericEvent("\nI shouted at them and they walked off.", false);
		}
		else if ((num >= 5) & (num < 10))
		{
			EventHandler.instance.GenericEvent("\nI shouted at them and they got aggressive.", false);
			BeAssaulted(person, false, false);
		}
		return true;
	}

	public string GetPerformer()
	{
		if (streetPerformersData != null)
		{
			streetPerformers = streetPerformersData.text.Split('\n');
		}
		return streetPerformers[UnityEngine.Random.Range(0, streetPerformers.Length)];
	}

	public void Beggar()
	{
		int num = UnityEngine.Random.Range(0, 7);
		if (num <= 3)
		{
			int beggarMoney = UnityEngine.Random.Range(1, 5);
			string beggingType = string.Empty;
			beggingType = GetPerformer();
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person _streetPerson = gameObject.GetComponent<Person>();
			_streetPerson.age = UnityEngine.Random.Range(18, 60);
			_streetPerson.CompleteGeneration();
			EventHandler.instance.GenericEvent("\nI saw a " + beggingType + " in the street.", false);
			Dialog dialog = streetEncounterDialog.Clone();
			string title = "Spare Some Change?";
			string message = "You see a " + beggingType + ", what will you do?";
			DialogActions buttons = new DialogActions
			{
				{
					"Donate",
					() => GiveAwayMoney(beggingType, beggarMoney)
				},
				{
					"Argue",
					() => ArgueWithThem(_streetPerson)
				},
				{
					"Assault",
					() => AssaultThem(_streetPerson, false)
				},
				{
					"Ignore",
					Dialog.Close
				}
			};
			string focusButton = "Donate";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			return;
		}
		switch (num)
		{
		case 4:
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				if (player.previousPartners.Count > 0)
				{
					Person exPartner = player.previousPartners[UnityEngine.Random.Range(0, player.previousPartners.Count)];
					if (exPartner.alive && exPartner.CountryLivingIn.countryName == player.CountryLivingIn.countryName)
					{
						romance.cheatingPartner = exPartner;
						EventHandler.instance.GenericEvent("\nI saw my ex-partner, " + exPartner.GetFirstName() + ", in the street.", false);
						Dialog dialog2 = exPartnerDialog.Clone();
						string focusButton = "Old Flame";
						string message = "You saw your ex-partner, " + exPartner.GetFirstName() + ", in the street.\n\n What do you do? ";
						DialogActions buttons = new DialogActions
						{
							{
								"Date",
								() => romance.getCheatingPartner()
							},
							{
								"Argue",
								() => ArgueWithThem(exPartner)
							},
							{
								"Assault",
								() => AssaultThem(exPartner, false)
							},
							{
								"Ignore",
								Dialog.Close
							}
						};
						string title = "Ignore";
						Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
						dialog2.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
					}
				}
				else
				{
					Beggar();
				}
			}
			else
			{
				SeeFamousPersonInStreet();
			}
			break;
		case 5:
			if (player.age >= 18)
			{
				SeeProstitute();
			}
			else
			{
				EventHandler.instance.GeneralAlert("Protection", "You see a prostitute but are pulled away as you are too young and shouldn't see this.");
			}
			break;
		case 6:
			VicesHandler.instance.AlwaysVice();
			break;
		}
	}

	private bool GiveAwayMoney(string beggingType, int amount)
	{
		EventHandler.instance.GenericEvent("\nI gave a " + beggingType + " some money.", false);
		player.bankBalance -= amount;
		player.happiness += 5;
		return true;
	}

	public void Burglary()
	{
		int stolenMoney = UnityEngine.Random.Range(0, 7500);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _burglar = gameObject.GetComponent<Person>();
		_burglar.age = UnityEngine.Random.Range(18, 50);
		_burglar.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nBurglars broke into the house.", false);
		Dialog dialog = burglaryDialog.Clone();
		string title = "Intruders!";
		string message = "Your house has been broken into!\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Confront",
				() => ConfrontBurglar(_burglar, stolenMoney)
			},
			{
				"Nothing",
				() => DontConfrontBurglar(_burglar, stolenMoney)
			},
			{
				"Murder",
				() => MurderThem(_burglar)
			},
			{
				"Call Police",
				() => CallPoliceBurglar(_burglar, stolenMoney)
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void BurglarySuccess(Person person, long stolenMoney)
	{
		player.bankBalance -= stolenMoney;
		player.happiness -= 50;
		EventHandler.instance.GenericEvent("\nThe burglars stole " + stolenMoney.ToString("N0") + " worth of items from me.", false);
		person.bankBalance += stolenMoney;
	}

	public bool ConfrontBurglar(Person person, long stolenMoney)
	{
		int num = UnityEngine.Random.Range(1, 4);
		EventHandler.instance.GenericEvent("\nI confronted some burglars.", false);
		if (num == 1)
		{
			AssaultDialog(person, "you have been burgled", true);
			BurglarySuccess(person, stolenMoney);
		}
		else if (player.fitness > 75)
		{
			EventHandler.instance.GenericEvent("\nI overpowered and detained the burglar.", false);
			arrestReason = "burglary";
			PrisonHandler.instance.Arrested(person, arrestReason, "burglary");
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQFQ", 100.0, (bool success) =>
				{
				});
			}
		}
		else if (num >= 2)
		{
			EventHandler.instance.GenericEvent("\nI scared the burglars off.", false);
		}
		return true;
	}

	public bool CallPoliceBurglar(Person person, long stolenMoney)
	{
		int num = UnityEngine.Random.Range(1, 10);
		if (num <= 6)
		{
			EventHandler.instance.GenericEvent("\nThe police arrived and arrested the burglar.", false);
			arrestReason = "burglary";
			PrisonHandler.instance.Arrested(person, arrestReason, "burglary");
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe police didn't arrive in time.", false);
			BurglarySuccess(person, stolenMoney);
		}
		return true;
	}

	public bool DontConfrontBurglar(Person person, long stolenMoney)
	{
		int num = UnityEngine.Random.Range(1, 2);
		EventHandler.instance.GenericEvent("\nI did not confront the burglars.", false);
		switch (num)
		{
		case 1:
			BurglarySuccess(person, stolenMoney);
			break;
		case 2:
			EventHandler.instance.GenericEvent("\nThe burglars left without taking anything.", false);
			break;
		}
		return true;
	}

	public void Clubbing()
	{
		Dialog dialog = clubbingDialog.Clone();
		string title = "Club Night";
		string message = "Some of your friends are going clubbing, will you join them?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", GoClubbing },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void ClubbingButton()
	{
		if (player.age >= 55)
		{
			int num = UnityEngine.Random.Range(1, 3);
			if (num == 1)
			{
				if (!player.famous)
				{
					EventHandler.instance.GenericEvent("\nThe bouncers didn't let me in the club because I am too old.", false);
					EventHandler.instance.GeneralAlert("Clubber", "The bouncers didn't let you in the club because you are too old.");
				}
				else if (player.famous)
				{
					EventHandler.instance.GenericEvent("\nEven though I'm too old, the bouncers let me in the club because I am famous.", false);
					GoClubbing();
				}
			}
			else
			{
				GoClubbing();
			}
		}
		else
		{
			GoClubbing();
		}
	}

	private bool GoClubbing()
	{
		int num = UnityEngine.Random.Range(20, 100);
		int num2 = UnityEngine.Random.Range(1, 6);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(18, 35);
		component.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nI went clubbing.", false);
		player.bankBalance -= num;
		VicesHandler.instance.ViceChance();
		player.happiness += 5;
		switch (num2)
		{
		case 1:
			if (player.relationshipStatus == BasePerson.RelationshipStatus.Single || player.relationshipStatus == BasePerson.RelationshipStatus.Widowed || player.relationshipStatus == BasePerson.RelationshipStatus.Separated)
			{
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					romance.getPartner();
					break;
				}
				romance.generateCheatingPartner();
				randomAttractiveness = UnityEngine.Random.Range(0, 100);
				if (romance.cheatingPartner != null)
				{
					Dialog dialog2 = clubbingDialog.Clone();
					string title = "Drunken Fling";
					string message = "You have met a " + romance.cheatingPartner.gender.ToLower() + " called " + romance.cheatingPartner.name + " in the club..\n\nAge: " + romance.cheatingPartner.age + ".\nNationality: " + romance.cheatingPartner.nationality + ".\n\nAppearance: " + randomAttractiveness;
					DialogActions buttons = new DialogActions
					{
						{
							"Date",
							() => romance.getCheatingPartner()
						},
						{
							"One Night Stand",
							() => romance.OneNightStand()
						},
						{
							"Ignore",
							Dialog.Close
						}
					};
					string focusButton = "Date";
					Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
					dialog2.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
				}
			}
			else
			{
				romance.generateCheatingPartner();
				randomAttractiveness = UnityEngine.Random.Range(0, 100);
				attractivenessPercentageDiff = Mathf.Abs(player.partner.appearance - randomAttractiveness);
				string empty = string.Empty;
				empty = ((player.partner.appearance - randomAttractiveness >= 0) ? "less" : "more");
				Dialog dialog3 = clubbingDialog.Clone();
				string focusButton = "Drunken Fling";
				string message = "You have met a " + romance.cheatingPartner.gender.ToLower() + " called " + romance.cheatingPartner.GetFirstName() + " in the club.\n They are " + attractivenessPercentageDiff + "% " + empty + " attractive than your partner.\n\n What do you do? ";
				DialogActions buttons = new DialogActions
				{
					{
						"Date",
						() => romance.getCheatingPartner()
					},
					{
						"One Night Stand",
						() => romance.OneNightStand()
					},
					{
						"Ignore",
						Dialog.Close
					}
				};
				string title = "Date";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog3.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
			}
			break;
		case 2:
			FindMoneyItem();
			break;
		case 3:
			Argument(component, clubArgumentReasons[UnityEngine.Random.Range(0, clubArgumentReasons.Count)]);
			break;
		case 4:
		{
			if (player.previousPartners.Count <= 0)
			{
				break;
			}
			Person exPartner = player.previousPartners[UnityEngine.Random.Range(0, player.previousPartners.Count)];
			if (exPartner.alive && exPartner.CountryLivingIn.countryName == player.CountryLivingIn.countryName)
			{
				romance.cheatingPartner = exPartner;
				EventHandler.instance.GenericEvent("\nI saw my ex-partner, " + exPartner.GetFirstName() + ", in the club.", false);
				Dialog dialog = exPartnerDialog.Clone();
				string title = "Old Flame";
				string message = "You saw your ex-partner, " + exPartner.GetFirstName() + ", in the club.\n\n What do you do? ";
				DialogActions buttons = new DialogActions
				{
					{
						"Date",
						() => romance.getCheatingPartner()
					},
					{
						"One Night Stand",
						() => romance.OneNightStand()
					},
					{
						"Argue",
						() => ArgueWithThem(exPartner)
					},
					{
						"Ignore",
						Dialog.Close
					}
				};
				string focusButton = "Ignore";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			}
			break;
		}
		case 5:
			VicesHandler.instance.DrinkOp();
			break;
		}
		MenuHandler.instance.OpenEventsPage();
		return true;
	}

	public void CrimeScene()
	{
		EventHandler.instance.GenericEvent("\nI came across a crime scene.", false);
		Dialog dialog = crimeSceneDialog.Clone();
		string title = "Detective";
		string message = "You have come across a crime scene, will you take a look?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", InvestigateCrimeScene },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool InvestigateCrimeScene()
	{
		int num = UnityEngine.Random.Range(1, 4);
		string crimeName = PrisonHandler.instance.crimes[UnityEngine.Random.Range(0, PrisonHandler.instance.crimes.Length)];
		EventHandler.instance.GenericEvent("\nI tried to investigate a crime scene.", false);
		switch (num)
		{
		case 1:
			EventHandler.instance.GenericEvent("\nI was escorted away.", false);
			break;
		case 2:
			PrisonHandler.instance.PoliceWarning(player.GetComponent<Person>(), "obstruction of justice", null);
			break;
		case 3:
		{
			EventHandler.instance.GenericEvent("\nThey are investigating " + crimeName + ".", false);
			Dialog dialog = crimeSceneDialog.Clone();
			string title = "Detective";
			string message = "They are investigating " + crimeName + ", will you tamper with the crime scene?";
			DialogActions buttons = new DialogActions
			{
				{
					"Tamper",
					() => TamperCrimeScene(crimeName)
				},
				{
					"Leave",
					Dialog.Close
				}
			};
			string focusButton = "Tamper";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			break;
		}
		}
		return true;
	}

	private bool TamperCrimeScene(string crime)
	{
		int num = UnityEngine.Random.Range(1, 5);
		EventHandler.instance.GenericEvent("\nI tampered with the crime scene.", false);
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQDA", 100.0, (bool success) =>
			{
			});
		}
		switch (num)
		{
		case 1:
			EventHandler.instance.GenericEvent("\nI was escorted away.", false);
			break;
		case 2:
			PrisonHandler.instance.PoliceWarning(player.GetComponent<Person>(), "obstruction of justice", null);
			break;
		case 3:
			PrisonHandler.instance.Arrested(player.GetComponent<Person>(), "obstruction of justice", null);
			break;
		case 4:
		{
			int num2 = UnityEngine.Random.Range(1, 4);
			EventHandler.instance.GenericEvent("\nMy fingerprints were found at the crime scene.", false);
			switch (num2)
			{
			case 1:
				PrisonHandler.instance.PoliceWarning(player.GetComponent<Person>(), "obstruction of justice", null);
				break;
			case 2:
				EventHandler.instance.GenericEvent("\nI was detained, but released due to no further evidence found.", false);
				break;
			case 3:
				EventHandler.instance.GenericEvent("\nI have been accused of committing " + crime + ".", false);
				switch (UnityEngine.Random.Range(1, 3))
				{
				case 1:
					EventHandler.instance.GenericEvent("\nI have been cleared of committing " + crime + " due to lack of evidence provided in court.", false);
					break;
				case 2:
					PrisonHandler.instance.Arrested(player.GetComponent<Person>(), crime, null);
					break;
				}
				break;
			}
			break;
		}
		}
		return true;
	}

	public void GovernmentProtest()
	{
		EventHandler.instance.GenericEvent("\nThere is a protest against the country's dictatorship.", false);
		Dialog dialog = protestDialog.Clone();
		string title = "Anti-Government";
		string message = "There is a protest against the country's dictatorship, will you join the cause?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", Protest },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool Protest()
	{
		int num = UnityEngine.Random.Range(1, 4);
		EventHandler.instance.GenericEvent("\nI joined the protest.", false);
		switch (num)
		{
		case 1:
			EventHandler.instance.GenericEvent("\nI was escorted away.", false);
			break;
		case 2:
			PrisonHandler.instance.PoliceWarning(player.GetComponent<Person>(), "protesting", null);
			break;
		case 3:
			arrestReason = "protesting";
			PrisonHandler.instance.Arrested(player, arrestReason, null);
			break;
		}
		return true;
	}

	public void JoinSocialMedia()
	{
		Dialog dialog = socialMediaDialog.Clone();
		string title = "Social Media";
		string message = "Everyone is starting to join social media, will you join it too?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", joinSocialMediaYes },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool joinSocialMediaYes()
	{
		EventHandler.instance.GenericEvent("\nI joined social media.", false);
		player.onSocialMedia = true;
		return true;
	}

	public void GoToHouseParty()
	{
		Dialog dialog = housepartyDialog.Clone();
		string title = "House Party";
		string message = "You have been invited to a house party, will you go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => GoToHousePartyYes("house party")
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

	public bool GoToHousePartyYes(string partyType)
	{
		EventHandler.instance.GenericEvent("\nI went to a " + partyType + ".", false);
		int num = UnityEngine.Random.Range(1, 6);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(13, 26);
		component.CompleteGeneration();
		VicesHandler.instance.ViceChance();
		player.happiness += 5;
		switch (num)
		{
		case 1:
			if (player.relationshipStatus == BasePerson.RelationshipStatus.Single || player.relationshipStatus == BasePerson.RelationshipStatus.Widowed || player.relationshipStatus == BasePerson.RelationshipStatus.Separated)
			{
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					romance.getPartner();
					break;
				}
				romance.generateCheatingPartner();
				if (romance.cheatingPartner != null)
				{
					randomAttractiveness = UnityEngine.Random.Range(0, 100);
					Dialog dialog2 = clubbingDialog.Clone();
					string title = "Drunken Fling";
					string message = "You have met a " + romance.cheatingPartner.gender.ToLower() + " called " + romance.cheatingPartner.name + " at the " + partyType + ".\n\nAge: " + romance.cheatingPartner.age + ".\nNationality: " + romance.cheatingPartner.nationality + ".\n\nAppearance: " + randomAttractiveness;
					DialogActions buttons = new DialogActions
					{
						{
							"Date",
							() => romance.getCheatingPartner()
						},
						{
							"One Night Stand",
							() => romance.OneNightStand()
						},
						{
							"Ignore",
							Dialog.Close
						}
					};
					string focusButton = "Date";
					Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
					dialog2.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
				}
			}
			else
			{
				romance.generateCheatingPartner();
				randomAttractiveness = UnityEngine.Random.Range(0, 100);
				attractivenessPercentageDiff = Mathf.Abs(player.partner.appearance - randomAttractiveness);
				string empty = string.Empty;
				empty = ((player.partner.appearance - randomAttractiveness >= 0) ? "less" : "more");
				Dialog dialog3 = clubbingDialog.Clone();
				string focusButton = "Drunken Fling";
				string message = "You have met a " + romance.cheatingPartner.gender.ToLower() + " at the " + partyType + ".\n They are " + attractivenessPercentageDiff + "% " + empty + " attractive than your partner.\n\n What do you do? ";
				DialogActions buttons = new DialogActions
				{
					{
						"Date",
						() => romance.getCheatingPartner()
					},
					{
						"One Night Stand",
						() => romance.OneNightStand()
					},
					{
						"Ignore",
						Dialog.Close
					}
				};
				string title = "Date";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog3.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
			}
			break;
		case 2:
			FindMoneyItem();
			break;
		case 3:
			switch (UnityEngine.Random.Range(0, 10))
			{
			case 1:
				Argument(component, "poured your beer in the fish tank");
				break;
			case 2:
				Argument(component, "bumped into their partner");
				break;
			case 3:
				Argument(component, "got served first at the bar");
				break;
			case 4:
				Argument(component, "threw up near them");
				break;
			case 5:
				Argument(component, "took too long getting drinks");
				break;
			case 6:
				Argument(component, "danced near their partner");
				break;
			case 7:
				Argument(component, "stole someone's drink");
				break;
			case 8:
				Argument(component, "stood on their cat");
				break;
			case 9:
				Argument(component, "stood on their dog");
				break;
			}
			break;
		case 4:
			EventHandler.instance.GenericEvent("\nThe police showed up and shut down the " + partyType + ".", false);
			break;
		case 5:
		{
			if (player.previousPartners.Count <= 0)
			{
				break;
			}
			Person exPartner = player.previousPartners[UnityEngine.Random.Range(0, player.previousPartners.Count)];
			if (exPartner.alive && exPartner.CountryLivingIn.countryName == player.CountryLivingIn.countryName)
			{
				romance.cheatingPartner = exPartner;
				EventHandler.instance.GenericEvent("\nI saw my ex-partner, " + exPartner.GetFirstName() + ", at the " + partyType + ".", false);
				Dialog dialog = exPartnerDialog.Clone();
				string title = "Old Flame";
				string message = "You saw your ex-partner, " + exPartner.GetFirstName() + ", at the " + partyType + "\n\n What do you do? ";
				DialogActions buttons = new DialogActions
				{
					{
						"Date",
						() => romance.getCheatingPartner()
					},
					{
						"One Night Stand",
						() => romance.OneNightStand()
					},
					{
						"Argue",
						() => ArgueWithThem(exPartner)
					},
					{
						"Ignore",
						Dialog.Close
					}
				};
				string focusButton = "Ignore";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			}
			break;
		}
		}
		int num2 = UnityEngine.Random.Range(0, 10);
		if (num2 >= 5 && num2 < 7 && player.onSocialMedia)
		{
			EventHandler.instance.GeneralAlert("Uh Oh", "Pictures of you at the " + partyType + " have been posted on social media... And you've been tagged!");
			EventHandler.instance.GenericEvent("\nPictures of me at the " + partyType + " have been posted on social media.", false);
			player.timesPicturesOfYouDrunk++;
			player.happiness -= 10;
		}
		return true;
	}

	public void GoOnCruise()
	{
		string[] array = new string[3] { "online", "in a magazine", "on a bus" };
		string text = array[UnityEngine.Random.Range(0, array.Length)];
		int amountOfNights = UnityEngine.Random.Range(5, 14);
		int cost = Economy.Price(amountOfNights * 188);
		Dialog dialog = cruiseDialog.Clone();
		string title = "Cruise";
		string message = "You have seen an advert for a cruise " + text + ", for " + amountOfNights + " nights. \n\nIt costs " + cost.ToString("N0") + ", will you go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => GoOnCruiseYes(amountOfNights, cost)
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

	private bool GoOnCruiseYes(int amountOfDays, int cost)
	{
		int num = UnityEngine.Random.Range(0, 100);
		EventHandler.instance.GenericEvent("\nI went on a cruise for " + amountOfDays.ToString("N0") + " nights.", false);
		player.bankBalance -= cost;
		player.happiness += 15;
		if (num < 0 || num > 98)
		{
			string[] array = new string[4] { "the cruise ship hit an underwater rock", "the cruise ship hit an iceberg", "the cruise ship was lost during a storm", "the cruise ship was overloaded and capsized" };
			string text = array[UnityEngine.Random.Range(0, array.Length)];
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQGg", 100.0, (bool success) =>
				{
				});
			}
			int num2 = UnityEngine.Random.Range(0, 100);
			if (num2 <= 75)
			{
				player.death(player, "drowning because " + text);
			}
			else
			{
				SwimAshoreAfterSinking(text);
			}
		}
		return true;
	}

	public void SwimAshoreAfterSinking(string sinkReason)
	{
		CountryHandler.Country countryLivingIn = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		EventHandler.instance.GeneralAlert("Miracle", "You started drowning because " + sinkReason + ".\n\nYou managed to swim ashore, and you discover you are now in " + countryLivingIn.countryName + ".");
		EventHandler.instance.GenericEvent("\nI managed to swim ashore, I am now in " + countryLivingIn.countryName + ".", false);
		You.instance.CountryLivingIn = countryLivingIn;
		JobsHandler.instance.QuitJobWashedAshore();
	}

	public void haveParty(HouseHandler.House tempHouse)
	{
		EventHandler.instance.GeneralAlert(tempHouse.propertyType + " Party", "You had a party in your " + tempHouse.propertyType.ToLower() + ".");
		EventHandler.instance.GenericEvent("\nI had a party in my " + tempHouse.propertyType.ToLower() + ".", false);
		int num = UnityEngine.Random.Range(1, 5);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(13, 26);
		component.CompleteGeneration();
		VicesHandler.instance.ViceChance();
		player.happiness += 5;
		switch (num)
		{
		case 1:
			if (player.relationshipStatus == BasePerson.RelationshipStatus.Single || player.relationshipStatus == BasePerson.RelationshipStatus.Widowed || player.relationshipStatus == BasePerson.RelationshipStatus.Separated)
			{
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					romance.getPartner();
					break;
				}
				romance.generateCheatingPartner();
				randomAttractiveness = UnityEngine.Random.Range(0, 100);
				Dialog dialog = clubbingDialog.Clone();
				string title = "Drunken Fling";
				string message = "You have met a " + romance.cheatingPartner.gender.ToLower() + " called " + romance.cheatingPartner.name + " at the house party.\n\nAge: " + romance.cheatingPartner.age + ".\nNationality: " + romance.cheatingPartner.nationality + ".\n\nAppearance: " + randomAttractiveness;
				DialogActions buttons = new DialogActions
				{
					{
						"Date",
						() => romance.getCheatingPartner()
					},
					{
						"One Night Stand",
						() => romance.OneNightStand()
					},
					{
						"Ignore",
						Dialog.Close
					}
				};
				string focusButton = "Date";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			}
			else
			{
				romance.generateCheatingPartner();
				randomAttractiveness = UnityEngine.Random.Range(0, 100);
				attractivenessPercentageDiff = Mathf.Abs(player.partner.appearance - randomAttractiveness);
				string empty = string.Empty;
				empty = ((player.partner.appearance - randomAttractiveness >= 0) ? "less" : "more");
				Dialog dialog2 = clubbingDialog.Clone();
				string focusButton = "Drunken Fling";
				string message = "You have met a " + romance.cheatingPartner.gender.ToLower() + " at the house party.\n They are " + attractivenessPercentageDiff + "% " + empty + " attractive than your partner.\n\n What do you do? ";
				DialogActions buttons = new DialogActions
				{
					{
						"Date",
						() => romance.getCheatingPartner()
					},
					{
						"One Night Stand",
						() => romance.OneNightStand()
					},
					{
						"Ignore",
						Dialog.Close
					}
				};
				string title = "Date";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog2.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
			}
			break;
		case 2:
		{
			string[] array = new string[10] { "stealing drinks", "being sick", "shouting at furniture", "punching holes in the walls", "twerking", "jumping on the sofa", "throwing drink up the walls", "putting socks in the toilet", "jumping out the windows", "urinating on the floor" };
			string text = "caught them " + array[UnityEngine.Random.Range(0, array.Length)];
			EventHandler.instance.GenericEvent("\nI got into an argument because I " + text + ".", false);
			ArgueDialog("Shout Back", component, "Someone is arguing with you because you " + text);
			break;
		}
		case 3:
			EventHandler.instance.GenericEvent("\nThe party got out of hand.", false);
			house.HouseDamage("party");
			player.happiness -= 15;
			break;
		case 4:
		{
			EventHandler.instance.GenericEvent("\nThe police showed up and shut down the party.", false);
			int num2 = UnityEngine.Random.Range(0, 10);
			if (num2 >= 5 && num2 < 7)
			{
				PrisonHandler.instance.PoliceWarning(player, "noise complaint", "house party");
			}
			break;
		}
		}
		int num3 = UnityEngine.Random.Range(0, 10);
		if (num3 >= 5 && num3 < 7 && player.onSocialMedia)
		{
			EventHandler.instance.GeneralAlert("Uh Oh", "Pictures of you at the house party have been posted on social media... And you've been tagged!");
			EventHandler.instance.GenericEvent("\nPictures of me at the house party have been posted on social media.", false);
			player.timesPicturesOfYouDrunk++;
			player.happiness -= 10;
		}
		MenuHandler.instance.OpenEventsPage();
	}

	private void GetBullied(string bullyReason)
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _bully = gameObject.GetComponent<Person>();
		_bully.age = UnityEngine.Random.Range(8, 18);
		_bully.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nI am being bullied by someone " + bullyReason + ".", false);
		List<Person> list = new List<Person>();
		foreach (Person sibling in You.instance.siblings)
		{
			if (sibling.age > You.instance.age)
			{
				list.Add(sibling);
			}
		}
		if (list.Count > 0)
		{
			Person olderSibling = list[UnityEngine.Random.Range(0, list.Count)];
			Dialog dialog = bullyDialog.Clone();
			string title = "Bullied";
			string message = "You are being bullied by someone " + bullyReason + ". \n\nWhat will you do?";
			DialogActions buttons = new DialogActions
			{
				{
					"Tell Sibling",
					() => OlderSiblingInterveneBully(_bully, olderSibling)
				},
				{
					"Report Them",
					() => reportBully(_bully)
				},
				{
					"Assault",
					() => AssaultThem(_bully, true)
				},
				{
					"Nothing",
					Dialog.Close
				}
			};
			string focusButton = "Tell Sibling";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			Dialog dialog2 = bullyDialog.Clone();
			string focusButton = "Bullied";
			string message = "You are being bullied by someone " + bullyReason + ". \n\nWhat will you do?";
			DialogActions buttons = new DialogActions
			{
				{
					"Report Them",
					() => reportBully(_bully)
				},
				{
					"Assault",
					() => AssaultThem(_bully, true)
				},
				{
					"Nothing",
					Dialog.Close
				}
			};
			string title = "Report Them";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog2.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
		}
	}

	private bool OlderSiblingInterveneBully(Person bully, Person selectedSibling)
	{
		EventHandler.instance.GenericEvent("\nMy older sibling, " + selectedSibling.GetFirstName() + " (age " + selectedSibling.age.ToString("N0") + "), defended me and " + DamageHandler.instance.damageTypes[UnityEngine.Random.Range(0, DamageHandler.instance.damageTypes.Length)] + " the bully's " + DamageHandler.instance.GetBodyPart(bully) + "!", false);
		You.instance.happiness += 5;
		return true;
	}

	private bool reportBully(Person bully)
	{
		int num = UnityEngine.Random.Range(0, 10);
		EventHandler.instance.GenericEvent("\nI reported the bully.", false);
		if (num >= 0 && num < 8)
		{
			EventHandler.instance.GenericEvent("\nThe bully has been kicked out.", false);
			player.happiness += 5;
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe bully is arguing with me because they know I reported them.", false);
			ArgueDialog("Snitch!", bully, "The bully is arguing with you because they found out you reported them");
		}
		return true;
	}

	private void SeeProstitute()
	{
		string[] array = new string[4] { "in the street", "on a street corner", "in a brothel", "in a dark alleyway" };
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _prostitute = gameObject.GetComponent<Person>();
		if (player.sexuality == BasePerson._sexuality.heterosexual)
		{
			if (player.gender == "Male")
			{
				_prostitute.gender = "Female";
			}
			else if (player.gender == "Female")
			{
				_prostitute.gender = "Male";
			}
		}
		else if (player.sexuality == BasePerson._sexuality.bisexual)
		{
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 0:
				_prostitute.gender = "Male";
				break;
			case 1:
				_prostitute.gender = "Female";
				break;
			}
		}
		else if (player.sexuality == BasePerson._sexuality.homosexual)
		{
			if (player.gender == "Male")
			{
				_prostitute.gender = "Male";
			}
			else if (player.gender == "Female")
			{
				_prostitute.gender = "Female";
			}
		}
		else
		{
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 0:
				_prostitute.gender = "Male";
				break;
			case 1:
				_prostitute.gender = "Female";
				break;
			}
		}
		_prostitute.age = UnityEngine.Random.Range(18, 65);
		_prostitute.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nI saw a prostitute " + array[UnityEngine.Random.Range(0, array.Length)] + ".", false);
		Dialog dialog = streetEncounterDialog.Clone();
		string title = "( \u0361° \u035cʖ \u0361°)";
		string message = "You see a " + _prostitute.age + " year old " + _prostitute.gender.ToLower() + " prostitute " + array[UnityEngine.Random.Range(0, array.Length)] + ", what will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Solicit",
				() => SolicitProstitute(_prostitute)
			},
			{
				"Argue",
				() => ArgueWithThem(_prostitute)
			},
			{
				"Assault",
				() => AssaultThem(_prostitute, false)
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Solicit";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool SolicitProstitute(Person prostitute)
	{
		int num = UnityEngine.Random.Range(0, 2);
		player.bankBalance -= Economy.Price(UnityEngine.Random.Range(150, 500));
		switch (num)
		{
		case 0:
			SolicitAProstitute();
			break;
		case 1:
			if (!player.CountryLivingIn.allowProstitution)
			{
				if (UnityEngine.Random.Range(0, 3) == 0)
				{
					PrisonHandler.instance.Arrested(player, "soliciting a prostitute", null);
				}
				else
				{
					SolicitAProstitute();
				}
			}
			else
			{
				SolicitAProstitute();
			}
			break;
		}
		if (UnityEngine.Random.Range(0, 4) == 0 && player.partner != null)
		{
			romance.argument(" I was caught soliciting a prostitute");
			player.relationshipStability = 0;
		}
		return true;
	}

	private void SolicitAProstitute()
	{
		EventHandler.instance.GenericEvent("\nI solicited a prostitute.", false);
		if (UnityEngine.Random.Range(0, 4) == 0)
		{
			illnessHandler.GiveSTD(player);
		}
		player.happiness += 15;
	}

	private void PlayGolf(string outingType)
	{
		EventHandler.instance.GenericEvent("\nI played golf " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nHole in one!", false);
		}
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI swung the golf club too hard.", false);
			damage.getDamage(player, 1, "BeAssaulted", "game of golf", false, null);
		}
	}

	private void PlayPaintball(string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went paintballing " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 4)
		{
			EventHandler.instance.GenericEvent("\nI shot someone in the head.", false);
		}
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI tripped and fell over.", false);
			damage.getDamage(player, 1, "BeAssaulted", "game of paintball", false, null);
		}
	}

	private void SwimWithSharks(bool isDate, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went swimming with sharks " + outingType + ".", false);
		int num = UnityEngine.Random.Range(0, 100);
		if (num > 5)
		{
			return;
		}
		if (!isDate)
		{
			player.death(player, "a shark attack");
		}
		else if (isDate)
		{
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				player.death(player, "a shark attack");
			}
			else
			{
				player.partner.death(player.partner, "a shark attack");
			}
		}
	}

	private void SeeFamousPersonInStreet()
	{
		List<string> list = new List<string>();
		list.Add("businessman");
		list.Add("businesswoman");
		list.Add("famous artist");
		list.Add("famous musician");
		list.Add("realtor");
		List<string> list2 = list;
		if (You.instance.famous)
		{
			list2.Add("the paparazzi");
		}
		string text = list2[UnityEngine.Random.Range(0, list2.Count)];
		string selfieType = string.Empty;
		if (YearHandler.instance.currentYear >= 1840 && YearHandler.instance.currentYear < 1900)
		{
			selfieType = "Daguerreotype";
		}
		else if (YearHandler.instance.currentYear >= 1900 && YearHandler.instance.currentYear < 2002)
		{
			selfieType = "Photo";
		}
		else if (YearHandler.instance.currentYear >= YearHandler.instance.socialMediaYear)
		{
			selfieType = "Selfie";
		}
		EventHandler.instance.GenericEvent("\nI saw a " + text + " in the street.", false);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _famousPerson = gameObject.GetComponent<Person>();
		_famousPerson.age = UnityEngine.Random.Range(18, 60);
		_famousPerson.CompleteGeneration();
		Dialog dialog = famousStreetDialog.Clone();
		string title = "Fancy a Picture?";
		string message = "You saw a " + text + " in the street.\n\n What do you do? ";
		DialogActions buttons = new DialogActions
		{
			{
				selfieType,
				() => TakeFamousSelfie(_famousPerson, selfieType)
			},
			{
				"Argue",
				() => ArgueWithThem(_famousPerson)
			},
			{
				"Assault",
				() => AssaultThem(_famousPerson, false)
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Ignore";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool TakeFamousSelfie(Person person, string selfieType)
	{
		EventHandler.instance.GenericEvent("\nI took a " + selfieType.ToLower() + " with them.", false);
		if (player.onSocialMedia)
		{
			int num = UnityEngine.Random.Range(250, 1500);
			player.timesCelebritySelfies++;
			EventHandler.instance.GenericEvent("\nThe selfie I took gained " + num.ToString("N0") + " followers on social media.", false);
			player.socialMediaFollowers += num;
		}
		return true;
	}

	public void StolenCar()
	{
		CarHandler.Car tempCar = player.cars[UnityEngine.Random.Range(0, player.cars.Count)];
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _burglar = gameObject.GetComponent<Person>();
		_burglar.age = UnityEngine.Random.Range(18, 50);
		_burglar.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nSomeone is trying to steal my " + tempCar.vehicleType.ToLower() + ".", false);
		Dialog dialog = carTheftDialog.Clone();
		string title = "Theft";
		string message = "Someone is trying to steal your " + tempCar.vehicleType.ToLower() + ".\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Confront",
				() => ConfrontCarThief(_burglar, tempCar)
			},
			{
				"Nothing",
				() => DontConfrontCarThief(_burglar, tempCar)
			},
			{
				"Murder",
				() => MurderThem(_burglar)
			},
			{
				"Call Police",
				() => CallPoliceCarThief(_burglar, tempCar)
			}
		};
		string focusButton = "Confront";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void CarTheftSuccess(Person person, CarHandler.Car tempCar)
	{
		player.happiness -= 50;
		EventHandler.instance.GenericEvent("\nMy " + tempCar.vehicleType.ToLower() + " was stolen.", false);
		player.cars.Remove(tempCar);
	}

	private bool ConfrontCarThief(Person person, CarHandler.Car tempCar)
	{
		int num = UnityEngine.Random.Range(1, 4);
		EventHandler.instance.GenericEvent("\nI confronted the car thief.", false);
		if (num == 1)
		{
			AssaultDialog(person, "your " + tempCar.vehicleType.ToLower() + " has been stolen", true);
			CarTheftSuccess(person, tempCar);
		}
		else if (player.fitness > 75)
		{
			EventHandler.instance.GenericEvent("\nI overpowered and detained the car thief.", false);
			arrestReason = "burglary";
			PrisonHandler.instance.Arrested(person, arrestReason, "burglary");
		}
		else if (num >= 2)
		{
			EventHandler.instance.GenericEvent("\nI scared the car thief off.", false);
		}
		return true;
	}

	private bool CallPoliceCarThief(Person person, CarHandler.Car tempCar)
	{
		int num = UnityEngine.Random.Range(1, 10);
		if (num <= 6)
		{
			EventHandler.instance.GenericEvent("\nThe police arrived and arrested the car thief.", false);
			arrestReason = "burglary";
			PrisonHandler.instance.Arrested(person, arrestReason, "burglary");
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe police didn't arrive in time.", false);
			CarTheftSuccess(person, tempCar);
		}
		return true;
	}

	private bool DontConfrontCarThief(Person person, CarHandler.Car tempCar)
	{
		int num = UnityEngine.Random.Range(1, 2);
		EventHandler.instance.GenericEvent("\nI did not confront the car thief.", false);
		switch (num)
		{
		case 1:
			CarTheftSuccess(person, tempCar);
			break;
		case 2:
			EventHandler.instance.GenericEvent("\nThe car thief left without the " + tempCar.vehicleType.ToLower() + ".", false);
			break;
		}
		return true;
	}

	public void ToyCotGet()
	{
		EventHandler.instance.GenericEvent("\nI saw my favourite toy on the other side of the cot.", false);
		Dialog dialog = toyCotDialog.Clone();
		string title = "Playtime";
		string message = "You see your favourite toy on the other side of the cot, will you get it?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", GetToyInCrib },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GetToyInCrib()
	{
		int num = UnityEngine.Random.Range(0, 4);
		if (num > 2)
		{
			EventHandler.instance.GenericEvent("\nI reached my toy.", true);
			You.instance.happiness += 5;
			You.instance.intelligence += UnityEngine.Random.Range(1, 3);
		}
		else if (num <= 2)
		{
			int limbAmount = UnityEngine.Random.Range(1, 3);
			EventHandler.instance.GenericEvent("\nI fell trying to reach my toy.", true);
			damage.getDamage(player, limbAmount, "BeAssaulted", "fall when trying to get their toy", false, null);
		}
		return true;
	}

	[ContextMenu("BirthdayParty")]
	public void BirthdayParty()
	{
		Dialog dialog = birthdayPartyDialog.Clone();
		string title = "Birthday Party";
		string message = "Your parents want to throw you a birthday party, do you want one?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", BirthdayPartyOutcome },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool BirthdayPartyOutcome()
	{
		EventHandler.instance.GenericEvent("\nI had a birthday party.", true);
		int num = UnityEngine.Random.Range(0, 4);
		if (num > 1)
		{
			EventHandler.instance.GenericEvent("\nI had a great time.", true);
			You.instance.happiness += 15;
			if (UnityEngine.Random.Range(0, 4) == 0)
			{
				PetsManager.Pet pet = default(PetsManager.Pet);
				pet = PetsManager.instance.petsAvailable[UnityEngine.Random.Range(0, PetsManager.instance.petsAvailable.Count)];
				You.instance.ownedPets.Add(pet);
				EventHandler.instance.GenericEvent("\nMy family bought me a " + PetsManager.instance.GetPetName(pet) + " for my birthday.", true);
			}
			if (You.instance.wealthyFamily)
			{
				CarHandler.Car car = new CarHandler.Car();
				car = CarHandler.instance.cars[UnityEngine.Random.Range(0, CarHandler.instance.cars.Count)];
				You.instance.cars.Add(car);
				EventHandler.instance.GenericEvent("\nMy family bought me a " + car.name + " for my birthday.", true);
			}
		}
		else if (num == 1)
		{
			GetBullied("at my birthday party");
		}
		return true;
	}

	private void KnockDoorRun()
	{
		EventHandler.instance.GenericEvent("\nI've been dared to knock on someone's door and run away.", true);
		Dialog dialog = knockDoorRunDialog.Clone();
		string title = "Dare!";
		string message = "Your friends have dared you to knock on someone's door, and run away!\n\nWill you do it?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", KnockDoorRunYes },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool KnockDoorRunYes()
	{
		switch (UnityEngine.Random.Range(0, 4))
		{
		case 0:
			EventHandler.instance.GenericEvent("\nI knocked on their door and ran away!", true);
			You.instance.happiness += 5;
			break;
		case 1:
		{
			EventHandler.instance.GenericEvent("\nI was caught knocking on their door.", true);
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.age = UnityEngine.Random.Range(8, 18);
			component.CompleteGeneration();
			Argument(component, "knocked on their door and ran away");
			break;
		}
		case 2:
			EventHandler.instance.GenericEvent("\nI was caught knocking on their door.", true);
			BeAssaulted(You.instance, false, false);
			break;
		case 3:
			EventHandler.instance.GenericEvent("\nI was caught knocking on their door.", true);
			PrisonHandler.instance.PoliceWarning(You.instance, "anti-social behaviour", null);
			break;
		}
		return true;
	}

	private void RollOffBedAsChild()
	{
		EventHandler.instance.GeneralAlert("Ouch", "You rolled out of bed during your sleep!");
		EventHandler.instance.GenericEvent("\nI rolled out of bed during my sleep.", true);
		int num = UnityEngine.Random.Range(0, 4);
		if (num > 2)
		{
			EventHandler.instance.GenericEvent("\nI was not hurt from falling out of bed.", true);
			You.instance.happiness += 5;
			You.instance.fitness += UnityEngine.Random.Range(1, 3);
		}
		else if (num <= 2)
		{
			int limbAmount = UnityEngine.Random.Range(1, 3);
			damage.getDamage(player, limbAmount, "BeAssaulted", "fall out of bed", false, null);
		}
	}

	private void ChildAbduction()
	{
		EventHandler.instance.GenericEvent("\nSomeone is trying to abduct me!", true);
		You.instance.happiness -= 15;
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _abductor = gameObject.GetComponent<Person>();
		_abductor.age = UnityEngine.Random.Range(14, 68);
		_abductor.CompleteGeneration();
		if (You.instance.age >= 8)
		{
			Dialog dialog = childAbductionDialog.Clone();
			string title = "Abduction!";
			string message = "Someone is trying to abduct you!\n\nWhat will you do?";
			DialogActions buttons = new DialogActions
			{
				{
					"Shout",
					() => AbductionShoutForHelp(_abductor)
				},
				{
					"Try to Run",
					() => AbductionTryToRun(_abductor)
				},
				{
					"Assault",
					() => AssaultThem(_abductor, true)
				}
			};
			string focusButton = "Shout";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			Dialog dialog2 = childAbductionDialog.Clone();
			string focusButton = "Abduction!";
			string message = "Someone is trying to abduct you!\n\nWhat will you do?";
			DialogActions buttons = new DialogActions
			{
				{
					"Shout",
					() => AbductionShoutForHelp(_abductor)
				},
				{
					"Try to Run",
					() => AbductionTryToRun(_abductor)
				}
			};
			string title = "Shout";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog2.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
		}
	}

	private bool AbductionShoutForHelp(Person _abductor)
	{
		int num = UnityEngine.Random.Range(0, 3);
		EventHandler.instance.GenericEvent("\nI shouted for help.", true);
		switch (num)
		{
		case 0:
		{
			EventHandler.instance.GenericEvent("\nSomeone has heard me shout for help.", true);
			int num2 = UnityEngine.Random.Range(0, 99);
			if (num2 <= 25)
			{
				AbductorAssaultsPlayer(_abductor);
				break;
			}
			EventHandler.instance.GenericEvent("\nThe abductor has run away.", true);
			You.instance.happiness += 5;
			break;
		}
		case 1:
			AbductorAssaultsPlayer(_abductor);
			break;
		case 2:
			AbductorTakesPlayerToAnotherCountry();
			break;
		}
		return true;
	}

	private void AbductorAssaultsPlayer(Person _abductor)
	{
		BeAssaulted(_abductor, true, false);
		int num = UnityEngine.Random.Range(0, 99);
		if (num <= 25)
		{
			EventHandler.instance.GenericEvent("\nThe abductor has run away.", true);
		}
		else if (You.instance.alive)
		{
			AbductorTakesPlayerToAnotherCountry();
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe abductor has run away.", true);
		}
	}

	private void AbductorTakesPlayerToAnotherCountry()
	{
		EventHandler.instance.GenericEvent("\nI've been abducted.", true);
		CountryHandler.Country countryLivingIn = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		int num = UnityEngine.Random.Range(4000, 50000);
		EventHandler.instance.GenericEvent("\nI've been taken to " + countryLivingIn.countryName + ", and I was sold for " + num.ToString("N0") + ".", true);
		EducationHandler.instance.QuitSchool(true);
		You.instance.CountryLivingIn = countryLivingIn;
		You.instance.happiness = 0;
		ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
		obituaryEvent.EventDescription = You.instance.GetFirstName() + " was abducted and taken to " + countryLivingIn.countryName;
		obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
		ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
	}

	private bool AbductionTryToRun(Person _abductor)
	{
		switch (UnityEngine.Random.Range(0, 4))
		{
		case 0:
			if (You.instance.fitness >= 75)
			{
				EventHandler.instance.GenericEvent("\nI managed to outrun the abductor.", true);
				You.instance.happiness += 5;
				You.instance.fitness += UnityEngine.Random.Range(0, 4);
			}
			else
			{
				EventHandler.instance.GenericEvent("\nI couldn't outrun the abductor.", true);
				AbductorAssaultsPlayer(_abductor);
			}
			break;
		case 1:
			AbductorAssaultsPlayer(_abductor);
			break;
		case 2:
		{
			string[] array = new string[15]
			{
				"jewellery", "a televison", " a purse", "a wallet", "a stack of money", "a games console", "a camera", "a computer", "a mobile phone", "a briefcase",
				"sports equipment", "garden furniture", "a dustbin", "a bicycle", "InstCoffee merchandise"
			};
			string text = array[UnityEngine.Random.Range(0, array.Length)];
			EventHandler.instance.GenericEvent("\nI tripped over " + text + ".", true);
			You.instance.happiness -= 3;
			int limbAmount = UnityEngine.Random.Range(1, 3);
			DamageHandler.instance.getDamage(You.instance, limbAmount, "BeAssaulted", "tripped over " + text, false, null);
			int num = UnityEngine.Random.Range(0, 99);
			if (num <= 25)
			{
				EventHandler.instance.GenericEvent("\nThe abductor has caught up with me.", true);
				AbductorAssaultsPlayer(_abductor);
			}
			break;
		}
		case 3:
			AbductorTakesPlayerToAnotherCountry();
			break;
		}
		return true;
	}

	private void Partner_GoOnDateEvent()
	{
		string dateChoice = RomanceHandler.instance.dateLocations[UnityEngine.Random.Range(0, RomanceHandler.instance.dateLocations.Count)].ToLower();
		Dialog dialog = GoOnDateEventDialog.Clone();
		string title = "Date Night";
		string message = "Your partner wants to go on a date!\n\nWill you go " + dateChoice + "?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => CompanyOutingYes("with my partner", dateChoice)
			},
			{ "No", NoToPartnerDate }
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool NoToPartnerDate()
	{
		EventHandler.instance.GenericEvent("\nI didn't go on a date with my partner.", false);
		You.instance.relationshipStability -= UnityEngine.Random.Range(5, 10);
		if (You.instance.partner != null)
		{
			if (You.instance.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Crazy)
			{
				if (UnityEngine.Random.Range(0, 100) <= 25)
				{
					RomanceHandler.instance.argument("I said no to a date");
				}
			}
			else if (UnityEngine.Random.Range(0, 100) <= 5)
			{
				RomanceHandler.instance.argument("I said no to a date");
			}
		}
		return true;
	}

	private void GoHiking(bool isDate, string outingType)
	{
		EventHandler.instance.GenericEvent("\nI went hiking " + outingType + ".", false);
		int num = UnityEngine.Random.Range(1, 10);
		if (num >= 1 && num < 5)
		{
			EventHandler.instance.GenericEvent("\nI had a great hike.", false);
			if (UnityEngine.Random.Range(0, 100) <= 5)
			{
				DiscoveringBigfoot();
			}
		}
		else
		{
			if (num < 6 || num >= 7)
			{
				return;
			}
			EventHandler.instance.GenericEvent("\nI slipped whilst on a slope!", false);
			string[] array = new string[5]
			{
				"on some rocks",
				"in a river",
				"in a tree",
				"in a bird's nest",
				"after falling " + UnityEngine.Random.Range(50, 150) + " feet"
			};
			string text = array[UnityEngine.Random.Range(0, array.Length)];
			EventHandler.instance.GenericEvent("\nI landed " + text + ".", false);
			if (text.Contains("falling") && You.instance.alive)
			{
				You.instance.death(You.instance, "from " + text);
				return;
			}
			int limbAmount = UnityEngine.Random.Range(2, 6);
			damage.getDamage(player, limbAmount, "BeAssaulted", "fall whilst hiking", false, null);
			if (text.Contains("bird") && You.instance.alive)
			{
				int limbAmount2 = UnityEngine.Random.Range(1, 4);
				EventHandler.instance.GenericEvent("\nI survived, but a bird pecked me " + limbAmount2.ToString("N0") + " times.", false);
				damage.getDamage(player, limbAmount2, "BeAssaulted", "bird peck", false, null);
			}
		}
	}

	private void DiscoveringBigfoot()
	{
		EventHandler.instance.GenericEvent("\nI discovered Bigfoot on my hike!", false);
		if (You.instance.onSocialMedia)
		{
			int num = UnityEngine.Random.Range(1000000, 5000000);
			EventHandler.instance.GenericEvent("\nI gained " + num.ToString("N0") + " social media followers because of my discovery.", false);
		}
		EventHandler.instance.GenericEvent("\nI've become famous for discovering Bigfoot.", false);
		You.instance.famous = true;
		You.instance.famousReasons.Add("Discovering Bigfoot");
	}

	public bool MurderThem(Person person)
	{
		int num = UnityEngine.Random.Range(0, 3);
		string text = waysToKill[UnityEngine.Random.Range(0, waysToKill.Length)];
		if (text.Contains("<randomWeapon>"))
		{
			text = text.Replace("<randomWeapon>", DamageHandler.instance.GetRandomWeapon("melee"));
		}
		EventHandler.instance.GenericEvent("\nI attempted to kill them.", false);
		if (UnityEngine.Random.Range(0, 99) <= You.instance.fitness)
		{
			EventHandler.instance.GenericEvent("\nI killed them by " + text + ".", false);
			person.death(person, "being murdered");
			if (num <= 1)
			{
				arrestReason = "murder";
				PrisonHandler.instance.Arrested(You.instance, arrestReason, null);
			}
		}
		else
		{
			EventHandler.instance.GenericEvent("\nMy victim managed to escape.", false);
			You.instance.happiness -= 10;
			if (num <= 2)
			{
				arrestReason = "attempted murder";
				PrisonHandler.instance.Arrested(You.instance, arrestReason, null);
			}
		}
		MenuHandler.instance.OpenEventsPage();
		return true;
	}

	private void FallOffToilet()
	{
		EventHandler.instance.GeneralAlert("Skid City", "You've fallen off the toilet!");
		EventHandler.instance.GenericEvent("\nI fell off the toilet...", false);
		int limbAmount = UnityEngine.Random.Range(1, 3);
		damage.getDamage(You.instance, limbAmount, "BeAssaulted", "toilet accident", false, null);
	}

	public void HitByFrisbee()
	{
		EventHandler.instance.GenericEvent("\nI was hit by a frisbee as I walked through a park.", false);
		EventHandler.instance.GeneralAlert("Good Catch", "You were hit by a frisbee as you walked through a park.");
		damage.getDamage(You.instance, 1, "BeAssaulted", "frisbee accident", false, null);
	}

	private void ApproachedByMilitaryRecruiter()
	{
		EventHandler.instance.GenericEvent("\nI was approached by a recruiter for the army.", false);
		Dialog dialog = militaryRecruiterDialog.Clone();
		string title = "Military Recruiter";
		string message = "You have been approached by a military recruiter to join the army!\n\nWill you join?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", AcceptMilitaryRecruiter },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool AcceptMilitaryRecruiter()
	{
		MilitaryHandler.instance.EnlistInMilitary(true);
		return true;
	}

	public void ExamStudyEvent()
	{
		string subject = string.Empty;
		if (You.instance.university)
		{
			subject = You.instance.degree;
		}
		else
		{
			subject = schoolSubjects[UnityEngine.Random.Range(0, schoolSubjects.Length)];
		}
		subject = subject.ToLower();
		Dialog dialog = examStudyDialog.Clone();
		string title = "Study Time";
		string message = "You have your " + subject + " exam coming up!\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Study",
				() => AcceptedExamStudy(subject)
			},
			{
				"Play Games",
				() => DeclinedExamStudy(subject)
			}
		};
		string focusButton = "Study";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool AcceptedExamStudy(string subject)
	{
		EventHandler.instance.GenericEvent("\nI studied for my " + subject + " exam.", false);
		You.instance.intelligence += UnityEngine.Random.Range(1, 3);
		return true;
	}

	private bool DeclinedExamStudy(string subject)
	{
		EventHandler.instance.GenericEvent("\nI didn't study for my " + subject + " exam, and played InstLife instead.", false);
		You.instance.happiness += UnityEngine.Random.Range(2, 5);
		return true;
	}

	private void GoToArcade()
	{
		Dialog dialog = arcadeDialog.Clone();
		string title = "Outrun";
		string message = "You have been invited to go to the arcade.\n\nWill you go?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", GoToArcadeYes },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GoToArcadeYes()
	{
		EventHandler.instance.GenericEvent("\nI went to the arcade.", false);
		You.instance.happiness += UnityEngine.Random.Range(2, 5);
		return true;
	}

	public void JobOfferAbroad()
	{
		CountryHandler.Country countryOfWork = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		JobsHandler.Job offeredJob = JobsHandler.instance.jobs[UnityEngine.Random.Range(0, JobsHandler.instance.jobs.Count)];
		int incentiveBonus = Economy.Price(UnityEngine.Random.Range(10000, 35000));
		int num = 0;
		if (!You.instance.unemployed)
		{
			num = You.instance.currentJob.annualSalary;
		}
		Dialog dialog = JobOfferAbroadDialog.Clone();
		string title = "Relocation";
		string message = "You have been offered the role of <b>" + offeredJob.jobTitle + "</b> working at " + offeredJob.company.name + ", the job is based in " + countryOfWork.countryName + ".\n\nCurrent Salary: " + num.ToString("N0") + "\n\nOffered Salary: " + offeredJob.annualSalary.ToString("N0") + "\nRelocation bonus: " + incentiveBonus.ToString("N0") + "\n\nWill you accept?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => AcceptJobAbroad(countryOfWork, offeredJob, incentiveBonus)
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

	private bool AcceptJobAbroad(CountryHandler.Country countryOfWork, JobsHandler.Job offeredJob, int incentiveBonus)
	{
		EmigrationHandler.instance.Emigrate(countryOfWork, false);
		JobsHandler.instance.jobSuccess(offeredJob);
		You.instance.bankBalance += incentiveBonus;
		return true;
	}

	private void PetRunaway()
	{
		PetsManager.Pet pet = You.instance.ownedPets[UnityEngine.Random.Range(0, You.instance.ownedPets.Count)];
		EventHandler.instance.GenericEvent("\nMy " + PetsManager.instance.GetPetName(pet) + " ran away from home.", false);
		EventHandler.instance.GeneralAlert("Runaway", "Your " + PetsManager.instance.GetPetName(pet) + " ran away from home.");
		You.instance.ownedPets.Remove(pet);
	}

	private void PetVetTrip()
	{
		PetsManager.Pet selectedPet = You.instance.ownedPets[UnityEngine.Random.Range(0, You.instance.ownedPets.Count)];
		int vetCosts = Economy.Price(UnityEngine.Random.Range(250, 6000));
		EventHandler.instance.GenericEvent("\nMy " + PetsManager.instance.GetPetName(selectedPet) + " was diagnosed with a mysterious illness.", false);
		Dialog dialog = PetVetTripDialog.Clone();
		string title = "Vet Time";
		string message = "Your " + PetsManager.instance.GetPetName(selectedPet) + " has been diagnosed with a mysterious illness.\n\nThe vet is charging " + vetCosts.ToString("N0") + ".\n\nWill you go to the vet?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => GoToVet(vetCosts, selectedPet)
			},
			{
				"No",
				() => DontGoToVet(selectedPet)
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GoToVet(int cost, PetsManager.Pet selectedPet)
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num >= 95)
		{
			EventHandler.instance.GeneralAlert("Oh...", "Your " + PetsManager.instance.GetPetName(selectedPet) + " died from the mysterious illness.");
			PetsManager.instance.PetDies(selectedPet);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nMy " + PetsManager.instance.GetPetName(selectedPet) + " was cured.", false);
			EventHandler.instance.GeneralAlert("Cured", "Your " + PetsManager.instance.GetPetName(selectedPet) + " was cured.");
		}
		You.instance.bankBalance -= cost;
		return true;
	}

	private bool DontGoToVet(PetsManager.Pet selectedPet)
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num >= 25)
		{
			EventHandler.instance.GeneralAlert("Oh...", "Your " + PetsManager.instance.GetPetName(selectedPet) + " died from the mysterious illness.");
			PetsManager.instance.PetDies(selectedPet);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nMy " + PetsManager.instance.GetPetName(selectedPet) + " was cured.", false);
			EventHandler.instance.GeneralAlert("Cured", "Your " + PetsManager.instance.GetPetName(selectedPet) + " was cured.");
		}
		return true;
	}

	private void PetBitePartner()
	{
		PetsManager.Pet selectedPet = You.instance.ownedPets[UnityEngine.Random.Range(0, You.instance.ownedPets.Count)];
		string bittenBodyParty = DamageHandler.instance.GetBodyPart(You.instance.partner);
		EventHandler.instance.GenericEvent("\nMy " + PetsManager.instance.GetPetName(selectedPet) + " bit my partner's " + bittenBodyParty + ".", false);
		Dialog dialog = PetBitePartnerDialog.Clone();
		string title = "Bad B O Y E";
		string message = "Your " + PetsManager.instance.GetPetName(selectedPet) + " bit my partner's " + bittenBodyParty + ".\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Discipline",
				() => PetDiscipline(selectedPet, "biting my partner's " + bittenBodyParty)
			},
			{
				"Put Down",
				() => PetPutDown(selectedPet, "biting my partner's " + bittenBodyParty)
			},
			{
				"Abandon",
				() => PetAbandon(selectedPet, "biting my partner's " + bittenBodyParty)
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Discipline";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool PetDiscipline(PetsManager.Pet selectedPet, string reason)
	{
		EventHandler.instance.GenericEvent("\nI disciplined my " + PetsManager.instance.GetPetName(selectedPet) + " for " + reason + ".", false);
		return true;
	}

	private bool PetPutDown(PetsManager.Pet selectedPet, string reason)
	{
		EventHandler.instance.GenericEvent("\nI put down my " + PetsManager.instance.GetPetName(selectedPet) + " for " + reason + ".", false);
		PetsManager.instance.PetDies(selectedPet);
		return true;
	}

	private bool PetAbandon(PetsManager.Pet selectedPet, string reason)
	{
		EventHandler.instance.GenericEvent("\nI abandoned my " + PetsManager.instance.GetPetName(selectedPet) + " for " + reason + ".", false);
		You.instance.ownedPets.Remove(selectedPet);
		return true;
	}

	private void NormalJobTip()
	{
		int num = UnityEngine.Random.Range(250, 1000);
		EventHandler.instance.GenericEvent("\nI was tipped " + num.ToString("N0") + " for my hard work as a " + You.instance.currentJob.jobTitle + ".", false);
		EventHandler.instance.GeneralAlert("Here's Your Tip", "I was tipped " + num.ToString("N0") + " for my hard work as a " + You.instance.currentJob.jobTitle + ".");
		You.instance.bankBalance += num;
	}

	[ContextMenu("PetDamageHouse")]
	private void PetDamageHouse()
	{
		PetsManager.Pet selectedPet = You.instance.ownedPets[UnityEngine.Random.Range(0, You.instance.ownedPets.Count)];
		EventHandler.instance.GenericEvent("\nMy " + PetsManager.instance.GetPetName(selectedPet) + " has damaged my property.", false);
		HouseHandler.House property = You.instance.houses[UnityEngine.Random.Range(0, You.instance.houses.Count)];
		HouseEvents.instance.GetHouseDamage(property, UnityEngine.Random.Range(1, 3), null);
		HouseEvents.instance.HouseDamage("pet");
		Dialog dialog = PetBitePartnerDialog.Clone();
		string title = "We Need a Chew Toy";
		string message = "Your " + PetsManager.instance.GetPetName(selectedPet) + " has damaged your property!\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Discipline",
				() => PetDiscipline(selectedPet, "damaging my property")
			},
			{
				"Put Down",
				() => PetPutDown(selectedPet, "damaging my property")
			},
			{
				"Abandon",
				() => PetAbandon(selectedPet, "damaging my property")
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Discipline";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void KeyedCar()
	{
		CarHandler.Car car = player.cars[UnityEngine.Random.Range(0, player.cars.Count)];
		EventHandler.instance.GenericEvent("\nSomeone is keying my " + car.vehicleType.ToLower() + ".", false);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(18, 50);
		component.CompleteGeneration();
		ArgueDialog("Cheers", component, "Someone is keying your " + car.vehicleType.ToLower());
	}
}
