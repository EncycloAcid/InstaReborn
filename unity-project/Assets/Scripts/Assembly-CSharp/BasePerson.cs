using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[Serializable]
public class BasePerson : MonoBehaviour
{
	public enum PartnerPersonalityType
	{
		Crazy = 0,
		Normal = 1
	}

	public enum RelationshipStatus
	{
		Single = 0,
		Taken = 1,
		Engaged = 2,
		Married = 3,
		Separated = 4,
		Widowed = 5,
		Divorced = 6
	}

	public enum _sexuality
	{
		heterosexual = 0,
		bisexual = 1,
		homosexual = 2
	}

	[Header("Personal")]
	public string firstName;

	public string surname;

	public string fullName;

	public string gender;

	public int age;

	public int health;

	public string nationality;

	[Range(0f, 100f)]
	public int happiness;

	public List<IllnessHandler.Illness> illnesses = new List<IllnessHandler.Illness>();

	public bool depressed;

	[Header("Family")]
	public Person father;

	public Person mother;

	public List<Person> siblings = new List<Person>();

	public List<Person> children = new List<Person>();

	public List<Person> grandchildren = new List<Person>();

	public bool adopted;

	public bool wealthyFamily;

	public bool parentsAlive;

	[Header("Country")]
	public CountryHandler.Country countryOfBirth;

	public CountryHandler.Country CountryLivingIn;

	public CountryHandler.Country previousCountry;

	[Header("Traits")]
	[Range(0f, 100f)]
	public int painting;

	[Range(0f, 100f)]
	public int appearance;

	[Range(0f, 100f)]
	public int fitness;

	[Range(0f, 100f)]
	public int intelligence;

	[Range(0f, 100f)]
	public int musical;

	[Range(0f, 100f)]
	public int social;

	[Header("Education")]
	public bool secondarySchool;

	public int GCSEAmount;

	public string GCSEGrade;

	public bool college;

	public int ALevelAmount;

	public string ALevelGrade;

	public bool university;

	public string degree;

	public string degreeClassification;

	public string _CVRank;

	public List<EducationHandler.degree> degreeList = new List<EducationHandler.degree>();

	public int schoolLeavingAge;

	public int collegeLeavingAge;

	public int uniLeavingAge;

	public bool eligbleForUni;

	public bool educationDevelopment;

	public bool inEducation;

	public bool dropout;

	[Header("Job")]
	public JobsHandler.Job currentJob;

	public int yearsOfExperience;

	public bool retired;

	public bool unemployed;

	public List<JobsHandler.Job> jobHistory = new List<JobsHandler.Job>();

	public bool fitToWork;

	[Header("Finance")]
	public long bankBalance;

	public int taxRate;

	public int monthlyOutgoings;

	public long netWorth;

	public List<string> outgoingsDetail = new List<string>();

	[Header("Home")]
	public List<HouseHandler.House> houses = new List<HouseHandler.House>();

	public bool movedOutOfParents;

	public long totalMoneySpentOnProperty;

	public long totalMoneyMadeOnProperty;

	[Header("Cars")]
	public List<CarHandler.Car> cars = new List<CarHandler.Car>();

	[Header("Romance")]
	public int relationshipStability;

	public Person partner;

	public PartnerPersonalityType partnerPersonality;

	public RelationshipStatus relationshipStatus;

	public int timesArgued;

	public int yearsTogether;

	public bool married;

	public RomanceHandler.Wedding[] weddings;

	public bool pregnant;

	public List<PregnancyHandler.Pregnancy> pregnancies = new List<PregnancyHandler.Pregnancy>();

	public bool livingWithPartner;

	public List<Person> flings = new List<Person>();

	public List<Person> previousPartners = new List<Person>();

	public _sexuality sexuality;

	public List<Person> mothersOfChildren = new List<Person>();

	public bool hadFirstLove;

	[Header("Luxuries")]
	public HolidayHandler.Holiday[] holidays;

	[Header("Crimes")]
	public bool prisoner;

	public VicesHandler.Drug[] drugsTaken;

	public int timesDrugged;

	public int timesSmoked;

	public int timesDrunk;

	public int policeWarnings;

	public List<PrisonHandler.PrisonSentence> crimes = new List<PrisonHandler.PrisonSentence>();

	public int yearsInPrison;

	public bool immigrant;

	[Header("Social Media")]
	public bool onSocialMedia;

	public long socialMediaFollowers;

	public int timesPicturesOfYouDrunk;

	public int timesCelebritySelfies;

	[Header("Pets")]
	public List<PetsManager.Pet> ownedPets = new List<PetsManager.Pet>();

	[Header("Other")]
	public bool alive;

	public bool drivingLicense;

	public bool famous;

	public List<string> famousReasons = new List<string>();

	public string causeOfDeath;

	public bool paralysed;

	public List<IllnessHandler.Injuries> injuries = new List<IllnessHandler.Injuries>();

	public bool transgender;

	public int baseMusicFans;

	[Header("Genetics")]
	public string traitType;

	public bool infertile;

	public void Start()
	{
		alive = true;
		fitToWork = true;
		StatsGeneration(GetComponent<Person>());
		GetComponent<Person>().EducationUpToSpeed(GetComponent<Person>());
	}

	public void GeneratePerson()
	{
		AssignGender();
		if (UnityEngine.Random.value > 0.95f && countryOfBirth.doubleBarrel)
		{
			firstName = GetName(gender) + " " + GetName(gender);
		}
		else
		{
			firstName = GetName(gender);
		}
	}

	public void AssignGender()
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
	}

	public string GetName(string g)
	{
		if (g == "Male")
		{
			return countryOfBirth.maleNames[UnityEngine.Random.Range(0, countryOfBirth.maleNames.Count)];
		}
		if (g == "Female")
		{
			return countryOfBirth.femaleNames[UnityEngine.Random.Range(0, countryOfBirth.femaleNames.Count)];
		}
		return null;
	}

	public string GetSurname()
	{
		return countryOfBirth.surnames[UnityEngine.Random.Range(0, countryOfBirth.surnames.Count)].Trim();
	}

	public CountryHandler.Country GetCountryOfBirth()
	{
		int num = UnityEngine.Random.Range(0, 100);
		CountryHandler.Country country = default(CountryHandler.Country);
		if (num < 90)
		{
			return CountryLivingIn;
		}
		int index = UnityEngine.Random.Range(0, CountryHandler.instance.country.Count);
		return CountryHandler.instance.country[index];
	}

	public void StatsGeneration(Person person)
	{
		person.painting = UnityEngine.Random.Range(0, 100);
		person.appearance = UnityEngine.Random.Range(0, 100);
		person.fitness = UnityEngine.Random.Range(0, 100);
		person.intelligence = UnityEngine.Random.Range(0, 100);
		person.musical = UnityEngine.Random.Range(0, 100);
		person.social = UnityEngine.Random.Range(0, 100);
		if (person.age == 0)
		{
			person.health = UnityEngine.Random.Range(90, 100);
		}
		else if (person.age < 40 && person.age >= 20)
		{
			person.health = UnityEngine.Random.Range(50, 70);
		}
		else if (person.age < 60 && person.age >= 40)
		{
			person.health = UnityEngine.Random.Range(35, 50);
		}
		else if (person.age < 60 && person.age >= 80)
		{
			person.health = UnityEngine.Random.Range(20, 35);
		}
		else if (person.age < 60 && person.age >= 90)
		{
			person.health = UnityEngine.Random.Range(5, 10);
		}
		else if (person.age >= 90)
		{
			person.health = UnityEngine.Random.Range(1, 3);
		}
		else
		{
			person.health = UnityEngine.Random.Range(70, 90);
		}
	}

	public void CompleteGeneration()
	{
		CountryLivingIn = GameObject.FindGameObjectWithTag("Player").GetComponent<You>().CountryLivingIn;
		countryOfBirth = GetCountryOfBirth();
		nationality = countryOfBirth.nationality;
		AssignGender();
		firstName = GetName(gender);
		if (UnityEngine.Random.value > 0.95f && countryOfBirth.doubleBarrel)
		{
			surname = GetSurname() + "-" + GetSurname();
		}
		else
		{
			surname = GetSurname();
		}
		if (!countryOfBirth.reversedName)
		{
			fullName = firstName + " " + surname;
		}
		else
		{
			fullName = surname + " " + firstName;
		}
		base.name = fullName;
		happiness = UnityEngine.Random.Range(15, 100);
		health = UnityEngine.Random.Range(1, 100);
		unemployed = true;
		parentsAlive = true;
	}

	public void BecomeParalysed(Person person)
	{
		person.paralysed = true;
		if (person.drivingLicense)
		{
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI have had my driving license revoked.", false);
			}
			person.drivingLicense = false;
		}
	}

	public void SetUnemployed(Person person)
	{
		person.currentJob = default(JobsHandler.Job);
		person.currentJob.company = default(JobsHandler.Company);
		person.currentJob.timeInRole = 0;
		person.currentJob.internalRank = 0;
		person.unemployed = true;
		person.taxRate = 0;
	}

	public void MakeSingle(Person person, bool partnerDied)
	{
		person.timesArgued = 0;
		person.partner.timesArgued = 0;
		person.yearsTogether = 0;
		person.partner.yearsTogether = 0;
		if (person.relationshipStatus == RelationshipStatus.Married && partnerDied)
		{
			person.relationshipStatus = RelationshipStatus.Widowed;
		}
		else if (person.relationshipStatus == RelationshipStatus.Married)
		{
			person.partner.relationshipStatus = RelationshipStatus.Divorced;
			person.relationshipStatus = RelationshipStatus.Divorced;
		}
		else
		{
			person.partner.relationshipStatus = RelationshipStatus.Single;
			person.relationshipStatus = RelationshipStatus.Single;
		}
		person.partner.partner = null;
		person.partner = null;
		if (person.livingWithPartner)
		{
			person.livingWithPartner = false;
		}
	}

	public void MoveIntoHouse(HouseHandler.House house, Person person)
	{
		house.occupants.Add(person);
		house.livingIn = true;
	}

	public void MoveOutHouse(HouseHandler.House house, Person person)
	{
		house.occupants.Remove(person);
	}

	public void MakeHomeless(Person person)
	{
		person.happiness -= 50;
		if (!(person.name == "Player"))
		{
			return;
		}
		EventHandler.instance.GenericEvent("\nI am now homeless.", false);
		if (person.children.Count <= 0)
		{
			return;
		}
		foreach (Person child in person.children)
		{
			child.movedOutOfParents = true;
		}
	}

	public void death(Person person, string deathCause)
	{
		Person component = GameObject.Find("Player").GetComponent<You>();
		if (deathCause == "natural causes")
		{
			for (int i = 0; i < person.injuries.Count; i++)
			{
				if ((person.injuries[i].name == "car accident" && person.age == person.injuries[i].ageInjured) || (person.injuries[i].name == "car accident" && person.age == person.injuries[i].ageInjured + 1))
				{
					deathCause = "complications from their injuries after a car accident";
				}
			}
		}
		else if (person.illnesses.Count > 0 && deathCause == "natural causes")
		{
			int index = UnityEngine.Random.Range(0, person.illnesses.Count);
			deathCause = "prolonged suffering of " + person.illnesses[index].name;
		}
		person.causeOfDeath = deathCause;
		if (person.currentJob.internalRank == 7)
		{
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<JobsHandler>().CEODeath(person);
		}
		if (person == component.mother)
		{
			if (SettingsHandler.instance.familyNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\nMy Mother died at the age of " + person.age + " from " + deathCause + ".", false);
			}
			FamilyManager.instance.FamilyMemberFuneral(person, "Mother");
			component.happiness -= person.age / 2;
		}
		else if (person == component.father)
		{
			if (SettingsHandler.instance.familyNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\nMy Father died at the age of " + person.age + " from " + deathCause + ".", false);
			}
			FamilyManager.instance.FamilyMemberFuneral(person, "Father");
			component.happiness -= person.age / 2;
		}
		else if (person == component.partner)
		{
			if (SettingsHandler.instance.familyNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\nMy partner died at the age of " + person.age + " from " + deathCause + ".", false);
			}
			FamilyManager.instance.FamilyMemberFuneral(person, "partner");
			component.happiness -= person.age / 2;
			MakeSingle(component, true);
			PartnerPageHandler pPH = GameObject.Find("Handlers").GetComponent<RomanceHandler>().PPH;
			pPH.LosePartner();
		}
		else
		{
			for (int j = 0; j < component.children.Count; j++)
			{
				if (person == component.children[j])
				{
					string text = ((!(component.children[j].gender == "Male")) ? "daughter" : "son");
					if (SettingsHandler.instance.familyNofitications.isOn)
					{
						EventHandler.instance.GenericEvent("\nMy " + text + ", " + component.children[j].firstName + ", died at the age of " + person.age + " from " + deathCause + ".", false);
					}
					FamilyManager.instance.FamilyMemberFuneral(person, text);
					component.happiness -= person.age / 2;
				}
			}
			for (int k = 0; k < component.siblings.Count; k++)
			{
				if (person == component.siblings[k])
				{
					string text2 = ((!(component.siblings[k].gender == "Male")) ? "sister" : "brother");
					if (SettingsHandler.instance.familyNofitications.isOn)
					{
						EventHandler.instance.GenericEvent("\nMy " + text2 + ", " + component.siblings[k].firstName + ", died at the age of " + person.age + " from " + deathCause + ".", false);
					}
					FamilyManager.instance.FamilyMemberFuneral(person, text2);
					component.happiness -= person.age / 2;
				}
			}
		}
		if (person.name == "Player")
		{
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<AgeHandler>().DeadButtonDisable();
			MenuHandler.instance.OpenEventsPage();
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<SaveHandler>().DeleteSave();
			if (person.alive)
			{
				EventHandler.instance.GenericEvent("\nI died.", false);
			}
			deathStats(person);
		}
		person.alive = false;
	}

	private void deathStats(Person player)
	{
		if (player == You.instance)
		{
			StockMarket.Liquidate(); // investments are cashed in for the estate
		}
		LocalAchievements.ReportScore(player.age, "CgkI_7LkieQEEAIQAw", (bool success) =>
		{
		});
		LocalAchievements.ReportScore(player.netWorth, "CgkI_7LkieQEEAIQBA", (bool success) =>
		{
		});
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQCA", 100.0, (bool success) =>
			{
			});
		}
	}

	public void GetAborted()
	{
		death(You.instance, "abortion");
	}

	public string GetFirstName()
	{
		string empty = string.Empty;
		if (countryOfBirth.reversedName)
		{
			return fullName;
		}
		return firstName;
	}

	public string GetObituarySurname()
	{
		string empty = string.Empty;
		if (countryOfBirth.reversedName)
		{
			return string.Empty;
		}
		return " " + surname;
	}

	public PersonData ToData(PersonData data = null, List<Pair<BasePerson, PersonData>> processedPeople = null)
	{
		if (data == null)
		{
			data = new PersonData();
		}
		if (processedPeople == null)
		{
			processedPeople = new List<Pair<BasePerson, PersonData>>();
		}
		else
		{
			foreach (Pair<BasePerson, PersonData> processedPerson in processedPeople)
			{
				if (PersonMatch(processedPerson, (Person)this))
				{
					return processedPerson.Second;
				}
			}
		}
		List<FieldInfo> list = new List<FieldInfo>();
		List<FieldInfo> list2 = new List<FieldInfo>();
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			object value = GetType().GetField(fieldInfo.Name).GetValue(this);
			if (value is Person)
			{
				list.Add(fieldInfo);
			}
			else if (value is List<Person>)
			{
				list2.Add(fieldInfo);
			}
			else if (!(value is JobsHandler.Job) && !(value is List<JobsHandler.Job>) && !(value is List<HouseHandler.House>) && !(value is List<PregnancyHandler.Pregnancy>) && !(value is RomanceHandler.Wedding[]))
			{
				data.GetType().GetField(fieldInfo.Name).SetValue(data, value);
			}
		}
		processedPeople.Add(new Pair<BasePerson, PersonData>
		{
			First = this,
			Second = data
		});
		foreach (FieldInfo item in list)
		{
			Person person = (Person)GetType().GetField(item.Name).GetValue(this);
			bool flag = false;
			foreach (Pair<BasePerson, PersonData> processedPerson2 in processedPeople)
			{
				if (PersonMatch(processedPerson2, person))
				{
					data.GetType().GetField(item.Name).SetValue(data, processedPerson2.Second);
					flag = true;
				}
			}
			if (!flag)
			{
				data.GetType().GetField(item.Name).SetValue(data, person.ToData(null, processedPeople));
			}
		}
		foreach (FieldInfo item2 in list2)
		{
			List<Person> list3 = (List<Person>)GetType().GetField(item2.Name).GetValue(this);
			List<PersonData> list4 = (List<PersonData>)data.GetType().GetField(item2.Name).GetValue(data);
			if (list3 == null)
			{
				continue;
			}
			if (list4 == null)
			{
				list4 = new List<PersonData>();
			}
			foreach (Person item3 in list3)
			{
				bool flag2 = false;
				foreach (Pair<BasePerson, PersonData> processedPerson3 in processedPeople)
				{
					if (PersonMatch(processedPerson3, item3))
					{
						list4.Add(processedPerson3.Second);
						flag2 = true;
					}
				}
				if (!flag2)
				{
					list4.Add(item3.ToData(null, processedPeople));
				}
			}
			data.GetType().GetField(item2.Name).SetValue(data, list4);
		}
		data.currentJob = currentJob.ToData(processedPeople);
		data.jobHistory = new List<JobData>();
		data.houses = new List<HouseData>();
		data.pregnancies = new List<PregnancyData>();
		foreach (JobsHandler.Job item4 in jobHistory)
		{
			data.jobHistory.Add(item4.ToData(processedPeople));
		}
		foreach (HouseHandler.House house in houses)
		{
			data.houses.Add(house.ToData(processedPeople));
		}
		foreach (PregnancyHandler.Pregnancy pregnancy in pregnancies)
		{
			data.pregnancies.Add(pregnancy.ToData(processedPeople));
		}
		if (weddings != null)
		{
			data.weddings = new WeddingData[weddings.Length];
			for (int j = 0; j < weddings.Length; j++)
			{
				data.weddings[j] = weddings[j].ToData(processedPeople);
			}
		}
		return data;
	}

	public BasePerson FromData(PersonData data = null, List<Pair<BasePerson, PersonData>> processedPeople = null)
	{
		if (data == null)
		{
			data = new PersonData();
		}
		if (processedPeople == null)
		{
			processedPeople = new List<Pair<BasePerson, PersonData>>();
		}
		else
		{
			foreach (Pair<BasePerson, PersonData> processedPerson in processedPeople)
			{
				if (PersonDataMatch(processedPerson, data))
				{
					return processedPerson.First;
				}
			}
		}
		List<FieldInfo> list = new List<FieldInfo>();
		List<FieldInfo> list2 = new List<FieldInfo>();
		FieldInfo[] fields = data.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			object value = data.GetType().GetField(fieldInfo.Name).GetValue(data);
			if (value is PersonData)
			{
				list.Add(fieldInfo);
			}
			else if (value is List<PersonData>)
			{
				list2.Add(fieldInfo);
			}
			else if (!(value is JobData) && !(value is List<JobData>) && !(value is List<HouseData>) && !(value is List<PregnancyData>) && !(value is WeddingData[]))
			{
				GetType().GetField(fieldInfo.Name).SetValue(this, value);
			}
		}
		processedPeople.Add(new Pair<BasePerson, PersonData>
		{
			First = this,
			Second = data
		});
		foreach (FieldInfo item in list)
		{
			Person person = (Person)GetType().GetField(item.Name).GetValue(this);
			PersonData personData = (PersonData)data.GetType().GetField(item.Name).GetValue(data);
			if (person == null)
			{
				GameObject gameObject = new GameObject();
				person = gameObject.AddComponent<Person>();
			}
			bool flag = false;
			foreach (Pair<BasePerson, PersonData> processedPerson2 in processedPeople)
			{
				if (PersonDataMatch(processedPerson2, personData))
				{
					GetType().GetField(item.Name).SetValue(this, processedPerson2.First);
					flag = true;
				}
			}
			if (!flag)
			{
				GetType().GetField(item.Name).SetValue(this, person.FromData(personData, processedPeople));
			}
		}
		foreach (FieldInfo item2 in list2)
		{
			List<Person> list3 = (List<Person>)GetType().GetField(item2.Name).GetValue(this);
			List<PersonData> list4 = (List<PersonData>)data.GetType().GetField(item2.Name).GetValue(data);
			if (list4 == null)
			{
				continue;
			}
			if (list3 == null)
			{
				list3 = new List<Person>();
			}
			list3.Clear();
			for (int j = 0; j < list4.Count; j++)
			{
				GameObject gameObject2 = new GameObject();
				list3.Add(gameObject2.AddComponent<Person>());
				bool flag2 = false;
				if (PersonDataMatch(processedPeople[j], list4[j]))
				{
					list3[j] = (Person)processedPeople[j].First;
					flag2 = true;
				}
				if (!flag2)
				{
					list3[j].FromData(list4[j], processedPeople);
				}
			}
			GetType().GetField(item2.Name).SetValue(this, list3);
		}
		if (data.currentJob != null)
		{
			currentJob = currentJob.FromData(data.currentJob, processedPeople);
		}
		jobHistory.Clear();
		houses.Clear();
		pregnancies.Clear();
		if (data.jobHistory != null)
		{
			for (int k = 0; k < data.jobHistory.Count; k++)
			{
				jobHistory.Add(default(JobsHandler.Job));
				jobHistory[k] = jobHistory[k].FromData(data.jobHistory[k], processedPeople);
			}
		}
		if (data.houses != null)
		{
			for (int l = 0; l < data.houses.Count; l++)
			{
				houses.Add(default(HouseHandler.House));
				houses[l] = houses[l].FromData(data.houses[l], processedPeople);
			}
		}
		if (data.pregnancies != null)
		{
			for (int m = 0; m < data.pregnancies.Count; m++)
			{
				pregnancies.Add(new PregnancyHandler.Pregnancy());
				pregnancies[m].FromData(data.pregnancies[m], processedPeople);
			}
		}
		if (data.weddings != null)
		{
			weddings = new RomanceHandler.Wedding[data.weddings.Length];
			for (int n = 0; n < data.weddings.Length; n++)
			{
				weddings[n] = weddings[n].FromData(data.weddings[n], processedPeople);
			}
		}
		base.gameObject.name = firstName + " " + surname;
		return this;
	}

	protected bool PersonMatch(Pair<BasePerson, PersonData> processedPerson, Person personToCheck)
	{
		if (processedPerson == null)
		{
			return false;
		}
		if (processedPerson.First == personToCheck)
		{
			return true;
		}
		return false;
	}

	protected bool PersonDataMatch(Pair<BasePerson, PersonData> processedPerson, PersonData personToCheck)
	{
		if (processedPerson == null)
		{
			return false;
		}
		if (processedPerson.Second == personToCheck)
		{
			return true;
		}
		return false;
	}
}
