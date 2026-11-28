using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class You : Person
{
	public static You instance;

	[Header("Minor Details")]
	public Sprite maleIcon;

	public Sprite femaleIcon;

	public Sprite maleThiefIcon;

	public Sprite femaleThiefIcon;

	public Image personalIcon;

	public string previousJob;

	public Dialog nameChanger;

	public string qualificationText;

	public string savedGameVersion;

	public bool firstLove = true;

	public int generationNumber = 1;

	public bool newLifePotenialBool;

	public List<string> newLifePotentialString = new List<string>();

	public List<string> newLifeBonusesString = new List<string>();

	[Header("Birth Dates")]
	public int birthYear;

	public int birthMonth;

	public int birthDay;

	[Header("Music Career")]
	public List<BandHandler.Artist> bands = new List<BandHandler.Artist>();

	[Header("Artist Career")]
	public List<ArtistHandler.Painting> paintings = new List<ArtistHandler.Painting>();

	public int artistReputation;

	public int totalPaintingsPainted;

	public int totalPaintingsSold;

	public int totalPaintingsSoldValue;

	[Header("Achievements Variables")]
	public int amountOfFights;

	public int amountOfOwnedHouses;

	private Text events;

	[Header("Prisoner")]
	public int prisonerReputation;

	public bool fugitive;

	[Header("Military")]
	public bool enlistedMilitary;

	public int currentMilitaryRank;

	public int yearsOfMilitaryExperience;

	public int yearsInCurrentMilitaryRank;

	public long militaryEarnings;

	public bool veteran;

	public int militaryBehaviourStrikes;

	public bool onMilitaryTour;

	[Header("Player Owned Businesses")]
	public List<JobsHandler.Company> playerOwnedBusinesses = new List<JobsHandler.Company>();

	private void Awake()
	{
		instance = this;
	}

	private new void Start()
	{
		if (PlayerPrefs.GetString("Colour Scheme") == string.Empty)
		{
			PlayerPrefs.SetString("Colour Scheme", "InstCoffee");
		}
		SaveHandler component = GameObject.Find("Handlers").GetComponent<SaveHandler>();
		if (!(component != null) || component.SaveExists())
		{
		}
		age = 0;
		health = 100;
		alive = true;
		unemployed = true;
		if (GenerationModeMaster.instance.GenerationModeOn)
		{
			GenerateGenerationModeLife();
		}
		else if (CustomCharacterHandler.instance.CustomCharacter)
		{
			GenerateCustomCharacter();
		}
		else
		{
			GeneratePlayer();
		}
		if (!PlayerPrefs.HasKey("regularPlayer"))
		{
			EventHandler.instance.GeneralAlert("Tutorial", "Hey! Thanks for checking out InstLife.\n\nThe age button below is the most important button in the game. Tap this to progress through years of your character's life.\n\nEach tab at the top of the screen controls different parts of your life, take some time to have a look at what options are available.\n\nYou can save the game via the 'Settings Menu' -> 'Save Game'.");
			PlayerPrefs.SetInt("regularPlayer", 1);
		}
	}

	private void GeneratePlayer()
	{
		CustomCharacterHandler.instance.DisableBools();
		CountryHandler.instance.loadRelations();
		countryOfBirth = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		CountryLivingIn = countryOfBirth;
		nationality = countryOfBirth.nationality;
		birthYear = UnityEngine.Random.Range(1970, 2050);
		birthMonth = UnityEngine.Random.Range(1, 13);
		int max = DateTime.DaysInMonth(birthYear, birthMonth);
		birthDay = UnityEngine.Random.Range(1, max);
		YearHandler.instance.currentYear = birthYear;
		CustomCharacterHandler.instance.generationNumber = 1;
		AssignGender();
		if (!countryOfBirth.reversedName)
		{
			firstName = GetName(gender);
			surname = GetSurname();
			fullName = firstName + " " + surname;
		}
		else
		{
			firstName = GetSurname();
			surname = GetName(gender);
			fullName = firstName + " " + surname;
		}
		happiness = 100;
		GenerateFather();
		GenerateMother();
		if (UnityEngine.Random.Range(0, 5) > 1)
		{
			int num = 0;
			int num2 = UnityEngine.Random.Range(0, 10);
			if (num2 > 0 && num2 <= 2)
			{
				num = UnityEngine.Random.Range(2, 5);
			}
			else if (num2 > 2 && num2 <= 5)
			{
				num = UnityEngine.Random.Range(1, 3);
			}
			else if (num2 > 5 && num2 <= 9)
			{
				num = UnityEngine.Random.Range(0, 2);
			}
			for (int i = 0; i < num; i++)
			{
				GenerateSibling();
			}
		}
		instance.parentsAlive = true;
		PlayerStats();
		if (UnityEngine.Random.Range(0, 0) == 100)
		{
			instance.GetAborted();
			return;
		}
		GameObject.Find("Handlers").GetComponent<AgeHandler>().AgeHeader();
		EventHandler.instance.GenericEvent("You were born a " + gender.ToLower() + ", in " + countryOfBirth.countryName + ".", true);
		EventHandler.instance.GenericEvent("\nYour name is " + fullName + ".", true);
		BirthEvents();
		EventHandler.instance.GeneralAlert("A New Life", "You were born a " + gender + ", in " + countryOfBirth.countryName + ". \n\nYou have been named " + fullName + ". \n\nYou are " + nationality + ".");
		EducationHandler.instance.TitleCV();
		parentalInformation();
		if (instance.siblings.Count > 0)
		{
			SiblingInformation();
		}
		if (!newLifePotenialBool)
		{
			NewLifePotential();
		}
		DisplayNewLifePotential();
		GameObject.Find("Handlers").GetComponent<JobsHandler>().ConstructCompanyNames();
		AdTracker.instance.currentLivesCounter++;
		if (AdTracker.instance.currentLivesCounter >= AdTracker.instance.adInterval)
		{
			AdManager.instance.ShowIntervalAd();
		}
		YearHandler.instance.InitialUnlockCheck();
		WarHandler.instance.wars.Clear();
	}

	private void GenerateCustomCharacter()
	{
		CustomCharacterHandler.instance.CustomCharacter = false;
		CountryHandler.instance.loadRelations();
		countryOfBirth = CustomCharacterHandler.instance.countryOfBirth;
		CountryLivingIn = CustomCharacterHandler.instance.countryOfBirth;
		nationality = CustomCharacterHandler.instance.nationality;
		birthYear = CustomCharacterHandler.instance.birthYear;
		birthMonth = CustomCharacterHandler.instance.birthMonth;
		birthDay = CustomCharacterHandler.instance.birthDay;
		YearHandler.instance.currentYear = birthYear;
		CustomCharacterHandler.instance.generationNumber = 1;
		gender = CustomCharacterHandler.instance.gender;
		instance.SetIcon();
		firstName = CustomCharacterHandler.instance.firstname;
		surname = CustomCharacterHandler.instance.surname;
		fullName = firstName + " " + surname;
		happiness = 100;
		GenerateFather();
		GenerateMother();
		PlayerStats();
		GameObject.Find("Handlers").GetComponent<AgeHandler>().AgeHeader();
		EventHandler.instance.GenericEvent("You were born a " + gender.ToLower() + ", in " + countryOfBirth.countryName + ".", true);
		EventHandler.instance.GenericEvent("\nYour name is " + fullName + ".", true);
		EventHandler.instance.GeneralAlert("A New Life", "You were born a " + gender + ", in " + countryOfBirth.countryName + ". \n\nYou have been named " + fullName + ". \n\nYou are " + nationality + ".");
		EducationHandler.instance.TitleCV();
		parentalInformation();
		if (!newLifePotenialBool)
		{
			NewLifePotential();
		}
		DisplayNewLifePotential();
		if (CustomCharacterHandler.instance.startingBankBalance > 0)
		{
			bankBalance = CustomCharacterHandler.instance.startingBankBalance;
		}
		if (CustomCharacterHandler.instance.startWithGenderDysphoria)
		{
			IllnessHandler.Illness item = IllnessHandler.instance.special.Find((IllnessHandler.Illness x) => x.name.Contains("gender dysphoria"));
			illnesses.Add(item);
		}
		GameObject.Find("Handlers").GetComponent<JobsHandler>().ConstructCompanyNames();
		AdTracker.instance.currentLivesCounter++;
		if (AdTracker.instance.currentLivesCounter >= AdTracker.instance.adInterval)
		{
			AdManager.instance.ShowIntervalAd();
		}
		YearHandler.instance.InitialUnlockCheck();
		WarHandler.instance.wars.Clear();
	}

	private new void AssignGender()
	{
		switch (UnityEngine.Random.Range(0, 2))
		{
		case 0:
			gender = "Male";
			break;
		case 1:
			gender = "Female";
			break;
		}
		SetIcon();
	}

	public void SetIcon()
	{
		if (instance.gender == "Male")
		{
			personalIcon.sprite = maleIcon;
		}
		else if (instance.gender == "Female")
		{
			personalIcon.sprite = femaleIcon;
		}
	}

	public void GenerateFather()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		father = gameObject.GetComponent<Person>();
		father.CompleteGeneration();
		father.gender = "Male";
		if (!countryOfBirth.reversedName)
		{
			father.firstName = father.GetName(father.gender);
			father.surname = surname;
			father.fullName = father.firstName + " " + father.surname;
		}
		else
		{
			father.firstName = firstName;
			father.surname = father.GetName(father.gender);
			father.fullName = father.firstName + " " + father.surname;
		}
		gameObject.name = father.fullName;
		father.age = UnityEngine.Random.Range(15, 52);
		father.nationality = GameObject.FindGameObjectWithTag("Player").GetComponent<You>().nationality;
		father.happiness = UnityEngine.Random.Range(15, 100);
		father.CountryLivingIn = GameObject.FindGameObjectWithTag("Player").GetComponent<You>().countryOfBirth;
		father.children.Add(GameObject.FindGameObjectWithTag("Player").GetComponent<You>());
		StatsGeneration(father);
		father.GetComponent<Person>().EducationUpToSpeed(father.GetComponent<Person>());
		father.unemployed = false;
	}

	public void GenerateSibling()
	{
		Person person = new Person();
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		person = gameObject.GetComponent<Person>();
		person.CompleteGeneration();
		person.AssignGender();
		if (!countryOfBirth.reversedName)
		{
			person.firstName = person.GetName(person.gender);
			person.surname = surname;
			person.fullName = person.firstName + " " + person.surname;
		}
		else
		{
			person.firstName = firstName;
			person.surname = person.GetName(person.gender);
			person.fullName = person.firstName + " " + person.surname;
		}
		gameObject.name = person.fullName;
		person.age = UnityEngine.Random.Range(1, father.age / 4);
		person.nationality = instance.nationality;
		person.happiness = UnityEngine.Random.Range(15, 100);
		person.CountryLivingIn = instance.countryOfBirth;
		StatsGeneration(person);
		person.GetComponent<Person>().EducationUpToSpeed(person.GetComponent<Person>());
		person.unemployed = true;
		instance.siblings.Add(person);
	}

	public void GenerateMother()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		mother = gameObject.GetComponent<Person>();
		mother.CompleteGeneration();
		mother.gender = "Female";
		if (!countryOfBirth.reversedName)
		{
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				mother.firstName = mother.GetName(mother.gender);
				mother.surname = GetSurname();
				mother.fullName = mother.firstName + " " + mother.surname;
				mother.relationshipStatus = RelationshipStatus.Taken;
				father.relationshipStatus = RelationshipStatus.Taken;
			}
			else
			{
				mother.firstName = mother.GetName(mother.gender);
				mother.surname = father.surname;
				mother.fullName = mother.firstName + " " + mother.surname;
				mother.relationshipStatus = RelationshipStatus.Married;
				father.relationshipStatus = RelationshipStatus.Married;
			}
		}
		else if (UnityEngine.Random.Range(0, 3) == 0)
		{
			mother.firstName = GetSurname();
			mother.surname = mother.GetName(mother.gender);
			mother.fullName = mother.firstName + " " + mother.surname;
			mother.relationshipStatus = RelationshipStatus.Taken;
			father.relationshipStatus = RelationshipStatus.Taken;
		}
		else
		{
			mother.firstName = father.firstName;
			mother.surname = mother.GetName(mother.gender);
			mother.fullName = mother.firstName + " " + mother.surname;
			mother.relationshipStatus = RelationshipStatus.Married;
			father.relationshipStatus = RelationshipStatus.Married;
		}
		gameObject.name = mother.fullName;
		int num = UnityEngine.Random.Range(0, 100);
		int num2 = UnityEngine.Random.Range(0, 4);
		int num3 = UnityEngine.Random.Range(4, 15);
		if (father.age >= 50)
		{
			mother.age = father.age - num2;
		}
		else if (num >= 0 && num <= 70)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				mother.age = father.age + num2;
			}
			else
			{
				mother.age = father.age - num2;
			}
		}
		else if (num > 70 && num <= 90 && father.age >= 35)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				mother.age = father.age + num3;
			}
			else
			{
				mother.age = father.age - num2;
			}
		}
		else if (num > 90 && father.age >= 50)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				mother.age = father.age + num2;
			}
			else
			{
				mother.age = father.age - num2;
			}
		}
		else if (UnityEngine.Random.Range(0, 2) == 1)
		{
			mother.age = father.age + num2;
		}
		else
		{
			mother.age = father.age - num2;
		}
		mother.nationality = GameObject.FindGameObjectWithTag("Player").GetComponent<You>().nationality;
		mother.happiness = UnityEngine.Random.Range(15, 100);
		mother.CountryLivingIn = GameObject.FindGameObjectWithTag("Player").GetComponent<You>().countryOfBirth;
		mother.children.Add(GameObject.FindGameObjectWithTag("Player").GetComponent<You>());
		mother.partner = father;
		mother.relationshipStatus = RelationshipStatus.Married;
		father.partner = mother;
		father.relationshipStatus = RelationshipStatus.Married;
		StatsGeneration(mother);
		mother.GetComponent<Person>().EducationUpToSpeed(mother.GetComponent<Person>());
		mother.unemployed = false;
	}

	private void PlayerStats()
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num >= 0 && num < 25)
		{
			traitType = "AA";
		}
		else if (num >= 25 && num < 50)
		{
			traitType = "AS";
		}
		else if (num >= 50 && num < 75)
		{
			traitType = "AS";
		}
		else if (num >= 75 && num <= 100)
		{
			traitType = "SS";
		}
		if (traitType == "AS")
		{
			painting = (father.painting + mother.painting) / 2;
			appearance = (father.appearance + mother.appearance) / 2;
			fitness = (father.fitness + mother.fitness) / 2;
			intelligence = (father.intelligence + mother.intelligence) / 2;
			musical = (father.musical + mother.musical) / 2;
			social = (father.social + mother.social) / 2;
		}
		else if (traitType == "AA" || traitType == "SS")
		{
			painting = (father.painting + mother.painting) / 2;
			appearance = (father.appearance + mother.appearance) / 2;
			fitness = (father.fitness + mother.fitness) / 2;
			intelligence = (father.intelligence + mother.intelligence) / 2;
			musical = (father.musical + mother.musical) / 2;
			social = (father.social + mother.social) / 2;
		}
	}

	private void parentalInformation()
	{
		string text = string.Empty;
		if (gender.ToLower() == "male")
		{
			text = "son";
		}
		else if (gender.ToLower() == "female")
		{
			text = "daughter";
		}
		EventHandler.instance.GenericEvent("\nYou are the " + text + " of: \n" + father.fullName + " (Father), " + father.age + ". \n" + mother.fullName + " (Mother), " + mother.age + ".", true);
	}

	private void SiblingInformation()
	{
		string text = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		empty = ((instance.siblings.Count != 1) ? "siblings" : "sibling");
		if (gender.ToLower() == "male")
		{
			text = "brother";
		}
		else if (gender.ToLower() == "female")
		{
			text = "sister";
		}
		empty2 = "\nYou are a " + text + " to " + instance.siblings.Count.ToString("N0") + " " + empty + ":";
		foreach (Person sibling in instance.siblings)
		{
			string text2 = empty2;
			empty2 = text2 + " " + sibling.GetFirstName() + " (age " + sibling.age + ").";
		}
		EventHandler.instance.GenericEvent(empty2, true);
	}

	public void ChangeName(string type)
	{
		string text = string.Empty;
		if (type.Equals("leisure"))
		{
			text = "This costs 1,500.\n\n";
		}
		text += "Your new name:";
		Dialog nameChangerD = nameChanger.Clone();
		Dialog dialog = nameChangerD;
		string title = "Name Change";
		string message = text;
		DialogActions buttons = new DialogActions
		{
			{
				"Rename",
				() => ValidateRename(nameChangerD.GetComponent<NameChanger>(), nameChangerD.GetComponent<NameChanger>().newName, type)
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		string focusButton = "Rename";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool ValidateRename(NameChanger nameChanger, string name, string type)
	{
		if (!nameChanger.Validate())
		{
			return false;
		}
		Rename(name, type);
		return true;
	}

	private void Rename(string newName, string type)
	{
		instance.firstName = newName;
		if (!countryOfBirth.reversedName)
		{
			fullName = newName + " " + surname;
		}
		else
		{
			fullName = surname + " " + newName;
		}
		EventHandler.instance.GenericEvent("\nI am now named " + newName + ".", false);
		if (type.Equals("leisure"))
		{
			instance.bankBalance -= Economy.Price(1500L);
			MenuHandler.instance.OpenEventsPage();
		}
	}

	public YouData ToData(YouData data = null, List<Pair<BasePerson, PersonData>> processedPeople = null)
	{
		if (data == null)
		{
			data = new YouData();
		}
		if (processedPeople == null)
		{
			processedPeople = new List<Pair<BasePerson, PersonData>>();
		}
		return (YouData)ToData((PersonData)data, (List<Pair<BasePerson, PersonData>>)null);
	}

	public You FromData(YouData data = null, List<Pair<BasePerson, PersonData>> processedPeople = null)
	{
		if (data == null)
		{
			data = new YouData();
		}
		if (processedPeople == null)
		{
			processedPeople = new List<Pair<BasePerson, PersonData>>();
		}
		FromData((PersonData)data, processedPeople);
		base.gameObject.name = "Player";
		return this;
	}

	private void GenerateGenerationModeLife()
	{
		PersonData data = GenerationModeMaster.instance.data.ToData();
		instance.FromData(data);
		birthYear = GenerationModeMaster.instance.yearPlayerDied - instance.age;
		birthMonth = UnityEngine.Random.Range(1, 13);
		int max = DateTime.DaysInMonth(birthYear, birthMonth);
		birthDay = UnityEngine.Random.Range(1, max);
		YearHandler.instance.currentYear = GenerationModeMaster.instance.yearPlayerDied;
		CustomCharacterHandler.instance.generationNumber++;
		instance.holidays = new HolidayHandler.Holiday[0];
		instance.drugsTaken = new VicesHandler.Drug[0];
		instance.weddings = new RomanceHandler.Wedding[0];
		instance.gameObject.name = "Player";
		YearHandler.instance.InitialUnlockCheck();
		JobsHandler.instance.ConstructCompanyNames();
		instance.SetIcon();
		EducationHandler.instance.TitleCV();
		instance.degree = null;
		if (instance.age < 16 && instance.age >= 6)
		{
			instance.inEducation = true;
			instance.schoolLeavingAge = 16;
			instance.secondarySchool = true;
		}
		if (GenerationModeMaster.instance.transferInheritance)
		{
			instance.bankBalance = GenerationModeMaster.instance.playerMoneyToPassOn;
		}
		if (GenerationModeMaster.instance.transferRealEstate)
		{
			instance.houses = GenerationModeMaster.instance.realEstateToPassOn;
		}
		if (GenerationModeMaster.instance.transferPaintings)
		{
			instance.paintings = GenerationModeMaster.instance.paintingsToPassOn;
			for (int i = 0; i < instance.paintings.Count; i++)
			{
				if (!instance.paintings[i].finished)
				{
					instance.paintings.Remove(instance.paintings[i]);
				}
			}
		}
		if (GenerationModeMaster.instance.transferPets)
		{
			instance.ownedPets = GenerationModeMaster.instance.petsToPassOn;
		}
		if (GenerationModeMaster.instance.transferBusinesses)
		{
			instance.playerOwnedBusinesses = GenerationModeMaster.instance.businessesToPassOn;
		}
		RomanceHandler.instance.PPH.ButtonCheck();
		instance.relationshipStability = 50;
		instance.firstLove = instance.hadFirstLove;
		JobsHandler.instance.GenerateJobs();
		if (instance.currentJob.jobTitle != null)
		{
			instance.jobHistory.Add(instance.currentJob);
		}
		if (instance.currentJob.company.name != null)
		{
			JobsHandler.instance.companies.Add(instance.currentJob.company);
		}
		JobsHandler.instance.GameLoadCEOCheck(instance);
		CarHandler.instance.CarsAvailable();
		HouseHandler.instance.HousesAvailable();
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component = GenerationModeMaster.instance.father;
		instance.father = component;
		GameObject gameObject2 = new GameObject();
		gameObject2.AddComponent<Person>();
		Person component2 = gameObject2.GetComponent<Person>();
		component2 = GenerationModeMaster.instance.mother;
		instance.mother = component2;
		instance.children.Clear();
		instance.siblings.Clear();
		Person[] array = UnityEngine.Object.FindObjectsOfType<Person>();
		Person[] array2 = array;
		foreach (Person person in array2)
		{
			if (person.father == instance || person.mother == instance)
			{
				instance.children.Add(person);
			}
			if (person.siblings.Contains(instance))
			{
				instance.siblings.Add(person);
			}
		}
		Person[] array3 = UnityEngine.Object.FindObjectsOfType<Person>();
		Person[] array4 = array3;
		foreach (Person person2 in array4)
		{
			if (person2.gameObject.name.Equals("New Game Object"))
			{
				UnityEngine.Object.Destroy(person2.gameObject);
			}
		}
		AdTracker.instance.currentLivesCounter++;
		if (AdTracker.instance.currentLivesCounter >= AdTracker.instance.adInterval)
		{
			AdManager.instance.ShowIntervalAd();
		}
		GameObject.Find("Handlers").GetComponent<AgeHandler>().AgeHeader();
		EventHandler.instance.GenericEvent("\nYou feel strange, but you think nothing of it.", false);
		GenerationModeMaster.instance.GenerationModeOn = false;
	}

	private void BirthEvents()
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num <= 5)
		{
			UnintendedPregnancy();
		}
		int num2 = UnityEngine.Random.Range(0, 100);
		if (num2 <= 5)
		{
			BornIntoWealth();
		}
		int num3 = UnityEngine.Random.Range(0, 100);
		if (num3 <= 5 && !instance.wealthyFamily)
		{
			BornIntoPoverty();
		}
		if (instance.father.age <= 20 && instance.mother.age <= 20)
		{
			BornIntoYoungFamily();
		}
		if (instance.father.age >= 45 && instance.mother.age >= 45)
		{
			BornIntoOldFamily();
		}
		if (newLifeBonusesString.Count < 1)
		{
			return;
		}
		EventHandler.instance.GenericEvent(string.Empty, true);
		string text = string.Empty;
		for (int i = 0; i < newLifeBonusesString.Count; i++)
		{
			if (i >= 1 && i < newLifeBonusesString.Count - 1)
			{
				text += ",";
			}
			else if (i == newLifeBonusesString.Count - 1 && newLifeBonusesString.Count > 1)
			{
				text += ", and ";
			}
			text += newLifeBonusesString[i];
			if (i == newLifeBonusesString.Count - 1)
			{
				text += ".";
			}
		}
		EventHandler.instance.GenericEvent("You were " + text, true);
	}

	private void UnintendedPregnancy()
	{
		newLifeBonusesString.Add("an unintended pregnancy");
	}

	private void BornIntoWealth()
	{
		int num = Economy.Price(UnityEngine.Random.Range(25000, 5000000));
		newLifeBonusesString.Add("born into wealth");
		instance.wealthyFamily = true;
		instance.bankBalance += num;
	}

	private void BornIntoPoverty()
	{
		int num = Economy.Price(UnityEngine.Random.Range(-25000, 0));
		newLifeBonusesString.Add("born into poverty");
		instance.bankBalance += num;
	}

	private void BornIntoYoungFamily()
	{
		newLifeBonusesString.Add("born to young parents");
	}

	private void BornIntoOldFamily()
	{
		newLifeBonusesString.Add("born to old parents");
	}

	private void NewLifePotential()
	{
		newLifePotentialString.Add("\nYou have the potential to be:");
		if (instance.intelligence >= 75)
		{
			newLifePotentialString.Add("An academic");
		}
		if (instance.intelligence >= 75 && instance.social >= 75)
		{
			newLifePotentialString.Add("A CEO");
		}
		if (instance.fitness >= 75)
		{
			newLifePotentialString.Add("In the military");
		}
		if (instance.musical >= 75)
		{
			newLifePotentialString.Add("A best-selling musician");
		}
		if (instance.painting >= 75)
		{
			newLifePotentialString.Add("A best-selling painter");
		}
		if (instance.social >= 75)
		{
			newLifePotentialString.Add("A social media influencer");
		}
		if (instance.fullName.Equals("Daniel Cotton") || instance.fullName.Equals("Jonathan Knight"))
		{
			newLifePotentialString.Add("The creator of InstLife");
		}
		if (AreYouALoser())
		{
			newLifePotentialString.Add("You'll amount to nothing");
		}
		newLifePotenialBool = true;
	}

	private bool AreYouALoser()
	{
		bool result = false;
		if (instance.happiness == 25 && instance.intelligence == 25 && instance.appearance == 25 && instance.fitness == 25 && instance.musical == 25 && instance.painting == 25 && instance.social == 25)
		{
			result = true;
		}
		return result;
	}

	private void DisplayNewLifePotential()
	{
		if (newLifePotentialString.Count < 2)
		{
			return;
		}
		for (int i = 0; i < newLifePotentialString.Count; i++)
		{
			if (i >= 1)
			{
				EventHandler.instance.GenericEvent("-\t" + newLifePotentialString[i], true);
			}
			else
			{
				EventHandler.instance.GenericEvent(newLifePotentialString[i], true);
			}
		}
	}
}
