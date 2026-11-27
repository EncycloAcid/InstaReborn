using System;
using System.Collections.Generic;

[Serializable]
public class PersonData
{
	public string firstName;

	public string surname;

	public string fullName;

	public string gender;

	public int age;

	public int health;

	public string nationality;

	public int happiness;

	public List<IllnessHandler.Illness> illnesses;

	public bool depressed;

	public PersonData father;

	public PersonData mother;

	public List<PersonData> siblings;

	public List<PersonData> children;

	public List<PersonData> grandchildren;

	public bool adopted;

	public bool wealthyFamily;

	public bool parentsAlive;

	public CountryHandler.Country countryOfBirth;

	public CountryHandler.Country CountryLivingIn;

	public CountryHandler.Country previousCountry;

	public int painting;

	public int appearance;

	public int fitness;

	public int intelligence;

	public int musical;

	public int social;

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

	public bool inEducation;

	public bool dropout;

	public bool eligbleForUni;

	public bool educationDevelopment;

	public JobData currentJob;

	public int yearsOfExperience;

	public bool retired;

	public bool unemployed;

	public List<JobData> jobHistory;

	public bool fitToWork;

	public long bankBalance;

	public int taxRate;

	public int monthlyOutgoings;

	public long netWorth;

	public List<HouseData> houses;

	public bool movedOutOfParents;

	public long totalMoneySpentOnProperty;

	public long totalMoneyMadeOnProperty;

	public List<CarHandler.Car> cars;

	public int relationshipStability;

	public PersonData partner;

	public BasePerson.PartnerPersonalityType partnerPersonality;

	public BasePerson.RelationshipStatus relationshipStatus;

	public int timesArgued;

	public int yearsTogether;

	public bool married;

	public WeddingData[] weddings;

	public bool pregnant;

	public List<PregnancyData> pregnancies;

	public bool livingWithPartner;

	public List<PersonData> flings;

	public List<PersonData> previousPartners;

	public BasePerson._sexuality sexuality;

	public List<PersonData> mothersOfChildren;

	public bool hadFirstLove;

	public HolidayHandler.Holiday[] holidays;

	public bool prisoner;

	public VicesHandler.Drug[] drugsTaken;

	public int timesDrugged;

	public int timesSmoked;

	public int timesDrunk;

	public int policeWarnings;

	public List<PrisonHandler.PrisonSentence> crimes;

	public int yearsInPrison;

	public bool immigrant;

	public List<PetsManager.Pet> ownedPets = new List<PetsManager.Pet>();

	public bool alive;

	public bool drivingLicense;

	public bool famous;

	public List<string> famousReasons;

	public string causeOfDeath;

	public bool paralysed;

	public List<IllnessHandler.Injuries> injuries;

	public bool transgender;

	public int baseMusicFans;

	public string traitType;

	public bool infertile;
}
