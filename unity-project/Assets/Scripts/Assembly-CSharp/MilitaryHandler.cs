using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class MilitaryHandler : MonoBehaviour
{
	[Serializable]
	public class MilitaryRank
	{
		public string rankName;

		public string abbreviation;

		public string rankClass;

		public int minimumSalary;

		public int maximumSalary;

		public int nextPromotionTime;

		public Sprite insignia;
	}

	public static MilitaryHandler instance;

	[Header("Data")]
	public TextAsset militaryRankXML;

	public TextAsset militaryDisasterReliefItemsText;

	public TextAsset shrapnelData;

	public TextAsset helicopterCrashReasonsData;

	public TextAsset deploymentToCountryData;

	public TextAsset supriseStrikeData;

	public List<MilitaryRank> ranks = new List<MilitaryRank>();

	public string[] militaryDisasterReliefItems;

	public string[] shrapnelObjects;

	public string[] helicopterCrashReasons;

	public string[] deploymentReasons;

	public string[] strikeTypes;

	public bool canAttemptEnlist;

	[Header("Dialogs")]
	public Dialog DischargeDialog;

	public Dialog AWOLConfirmationDialog;

	public Dialog DisasterReliefDialog;

	public Dialog AirStrikeDialog;

	public Dialog GrenadeFeetDialog;

	public Dialog CivilianThrowItemDialog;

	public Dialog AmbushDialog;

	[Header("On Tour")]
	public int onTourEndAge;

	public CountryHandler.Country touringCountry;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		LoadMilitaryRankXML();
		LoadDisasterReliefSupportActions();
		LoadShrapnelData();
		LoadHelicopterCrashData();
		LoadDeploymentData();
		LoadSurpriseStrikeData();
	}

	private void LoadMilitaryRankXML()
	{
		ranks.Clear();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(militaryRankXML.text));
		string xpath = "//ranks/rank";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode firstChild = item.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			XmlNode nextSibling3 = nextSibling2.NextSibling;
			XmlNode nextSibling4 = nextSibling3.NextSibling;
			XmlNode nextSibling5 = nextSibling4.NextSibling;
			MilitaryRank militaryRank = new MilitaryRank();
			militaryRank.rankName = firstChild.InnerText;
			militaryRank.abbreviation = nextSibling.InnerText;
			militaryRank.rankClass = nextSibling2.InnerText;
			militaryRank.minimumSalary = int.Parse(nextSibling3.InnerText);
			militaryRank.maximumSalary = int.Parse(nextSibling4.InnerText);
			militaryRank.nextPromotionTime = int.Parse(nextSibling5.InnerText);
			ranks.Add(militaryRank);
		}
	}

	private void LoadDisasterReliefSupportActions()
	{
		if (militaryDisasterReliefItemsText != null)
		{
			militaryDisasterReliefItems = militaryDisasterReliefItemsText.text.Split('\n');
		}
	}

	private void LoadShrapnelData()
	{
		if (shrapnelData != null)
		{
			shrapnelObjects = shrapnelData.text.Split('\n');
		}
	}

	private void LoadHelicopterCrashData()
	{
		if (helicopterCrashReasonsData != null)
		{
			helicopterCrashReasons = helicopterCrashReasonsData.text.Split('\n');
		}
	}

	private void LoadDeploymentData()
	{
		if (deploymentToCountryData != null)
		{
			deploymentReasons = deploymentToCountryData.text.Split('\n');
		}
	}

	private void LoadSurpriseStrikeData()
	{
		if (supriseStrikeData != null)
		{
			strikeTypes = supriseStrikeData.text.Split('\n');
		}
	}

	public void EnlistQualifier()
	{
		canAttemptEnlist = false;
		MilitaryDashboard.instance.ButtonCheck();
		if (You.instance.age < 31)
		{
			if (ReturnSevereCrimes() == 0)
			{
				if (EnlistFitnessCheck())
				{
					EnlistInMilitary(false);
					return;
				}
				EventHandler.instance.GeneralAlert("Boot Camp", "You failed the fitness test to join the military.\n\nContinue training and return!");
				EventHandler.instance.GenericEvent("\nI failed to join the " + You.instance.CountryLivingIn.nationality + " Army due to my fitness.", false);
			}
			else
			{
				EventHandler.instance.GeneralAlert("Application Rejected", "Your application to join the military failed as you have a history of severe crime.\n\nMaybe you can try again in another life...");
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Application Rejected", "Your application to join the military failed as you are too old.\n\nMaybe you can try again in another life...");
		}
	}

	private bool EnlistFitnessCheck()
	{
		bool result = false;
		if (You.instance.fitness >= 0 && You.instance.fitness < 20)
		{
			result = false;
		}
		else if (You.instance.fitness >= 20 && You.instance.fitness < 50)
		{
			result = ((UnityEngine.Random.Range(0, 2) != 0) ? true : false);
		}
		else if (You.instance.fitness >= 50 && You.instance.fitness <= 100)
		{
			result = true;
		}
		return result;
	}

	private int ReturnSevereCrimes()
	{
		int num = 0;
		foreach (PrisonHandler.PrisonSentence crime in You.instance.crimes)
		{
			if (!crime.canAppeal)
			{
				num++;
			}
		}
		return num;
	}

	public void EnlistInMilitary(bool fromRecruiter)
	{
		EventHandler.instance.GenericEvent("\nI enlisted in the " + You.instance.CountryLivingIn.nationality + " army.", false);
		if (You.instance.inEducation)
		{
			EducationHandler.instance.QuitSchool(true);
		}
		if (!You.instance.unemployed && !You.instance.retired)
		{
			JobsHandler.instance.QuitJob("I joined the military");
		}
		You.instance.enlistedMilitary = true;
		You.instance.currentMilitaryRank = 0;
		ConvertRankToJob(You.instance.currentMilitaryRank);
		if (!fromRecruiter)
		{
			MilitaryDashboard.instance.ButtonCheck();
			MilitaryDashboard.instance.DisplayNameRank();
		}
		EventHandler.instance.GeneralAlert("Congratulations", "You successfully joined the military!\n\nMake sure you work hard.");
	}

	private void ConvertRankToJob(int militaryRank)
	{
		JobsHandler.Job job = new JobsHandler.Job
		{
			jobTitle = ranks[militaryRank].rankName,
			annualSalary = Economy.Price(UnityEngine.Random.Range(ranks[militaryRank].minimumSalary, ranks[militaryRank].maximumSalary)),
			role = JobsHandler.Job.Role.Military,
			company = 
			{
				name = You.instance.CountryLivingIn.nationality + " Army",
				industry = JobsHandler.Company.Industry.Military
			}
		};
		You.instance.yearsInCurrentMilitaryRank = 0;
		You.instance.jobHistory.Add(job);
		You.instance.unemployed = false;
		You.instance.currentJob = job;
	}

	public void MilitaryYearlyTasks()
	{
		instance.canAttemptEnlist = true;
		if (You.instance.enlistedMilitary)
		{
			You.instance.yearsOfMilitaryExperience++;
			You.instance.yearsInCurrentMilitaryRank++;
			You.instance.militaryEarnings += You.instance.currentJob.annualSalary;
			instance.MilitaryPromotionCheck();
			instance.MilitaryDemotionCheck();
			if (You.instance.onMilitaryTour)
			{
				instance.OnTourEvents();
			}
		}
		if (You.instance.age == 70 && You.instance.enlistedMilitary)
		{
			MilitaryDischarge("being at the retirement age", false);
		}
	}

	public void MilitaryDischargeDialog()
	{
		Dialog dialog = DischargeDialog.Clone();
		string title = "Discharge";
		string message = "How do you want to request your discharge?";
		DialogActions buttons = new DialogActions
		{
			{
				"Service Length",
				() => MilitaryDischargeAttempt("Service Length")
			},
			{
				"Age",
				() => MilitaryDischargeAttempt("Age")
			},
			{
				"Resignation",
				() => MilitaryDischargeAttempt("Resignation")
			}
		};
		string focusButton = "Service Length";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool MilitaryDischargeAttempt(string dischargeReason)
	{
		if (dischargeReason.Equals("Service Length") && You.instance.yearsOfMilitaryExperience >= 20)
		{
			MilitaryDischarge("my contract being expired", false);
		}
		else if (dischargeReason.Equals("Service Length") && You.instance.yearsOfMilitaryExperience < 20)
		{
			EventHandler.instance.GeneralAlert("Denied", "Your request for discharge was denied as you are still in contract.");
		}
		if (dischargeReason.Equals("Age") && You.instance.age >= 55)
		{
			MilitaryDischarge("being at the retirement age", false);
		}
		else if (dischargeReason.Equals("Age") && You.instance.age < 55)
		{
			EventHandler.instance.GeneralAlert("Denied", "Your request for discharge was denied as you are not at retirement age.");
		}
		if (dischargeReason.Equals("Resignation") && You.instance.currentMilitaryRank >= 3)
		{
			MilitaryDischarge("handing in my resignation", false);
		}
		else if (dischargeReason.Equals("Resignation") && You.instance.currentMilitaryRank < 3)
		{
			EventHandler.instance.GeneralAlert("Denied", "Your request for discharge was denied as you are not in an Officer role.");
		}
		return true;
	}

	public void MilitaryDischarge(string dischargeReason, bool dishonourable)
	{
		if (!dishonourable)
		{
			EventHandler.instance.GenericEvent("\nI was honourably discharged from the " + You.instance.CountryLivingIn.nationality + " army due to " + dischargeReason + ".", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI was dishonourably discharged from the " + You.instance.CountryLivingIn.nationality + " army due to " + dischargeReason + ".", false);
		}
		You.instance.enlistedMilitary = false;
		You.instance.SetUnemployed(You.instance);
		MenuHandler.instance.OpenEventsPage();
		if (!dishonourable && You.instance.yearsOfMilitaryExperience >= 15)
		{
			MakeVeteran();
		}
	}

	private void MakeVeteran()
	{
		You.instance.veteran = true;
		ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
		obituaryEvent.EventDescription = You.instance.GetFirstName() + " was made a veteran of the " + You.instance.CountryLivingIn.nationality + " Army";
		obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
		ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
		EventHandler.instance.GenericEvent("\nI was made a veteran of the " + You.instance.CountryLivingIn.nationality + " Army.", false);
	}

	public void MilitaryAWOLDialog()
	{
		Dialog dialog = AWOLConfirmationDialog.Clone();
		string title = "AWOL";
		string message = "Are you sure you want to try and go AWOL?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", AWOL_AttemptDesertion },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool AWOL_AttemptDesertion()
	{
		EventHandler.instance.GenericEvent("\nI attempted to go AWOL from the " + You.instance.CountryLivingIn.nationality + " army.", false);
		if (UnityEngine.Random.Range(0, 100) <= 25)
		{
			AWOL_Successful();
		}
		else if (UnityEngine.Random.Range(0, 100) <= 15)
		{
			You.instance.death(You.instance, "being shot because they went AWOL");
		}
		else
		{
			PrisonHandler.instance.Arrested(You.instance, "desertion", null);
		}
		return true;
	}

	private void AWOL_Successful()
	{
		EventHandler.instance.GenericEvent("\nI deserted the " + You.instance.CountryLivingIn.nationality + " army.", false);
		MenuHandler.instance.OpenEventsPage();
		You.instance.enlistedMilitary = false;
		You.instance.currentMilitaryRank = 0;
		You.instance.SetUnemployed(You.instance);
	}

	public void MilitaryPromotionCheck()
	{
		if (You.instance.yearsInCurrentMilitaryRank == ranks[You.instance.currentMilitaryRank].nextPromotionTime && You.instance.fitToWork && You.instance.alive)
		{
			You.instance.currentMilitaryRank++;
			ConvertRankToJob(You.instance.currentMilitaryRank);
			EventHandler.instance.GenericEvent("\nI was promoted to " + ranks[You.instance.currentMilitaryRank].rankName + ".", false);
			EventHandler.instance.GeneralAlert("Promotion", "You were promoted to " + ranks[You.instance.currentMilitaryRank].rankName + ".");
		}
	}

	public void MilitaryDemotionCheck()
	{
		if (You.instance.militaryBehaviourStrikes >= 3 && You.instance.fitToWork && You.instance.currentMilitaryRank > 0 && You.instance.alive)
		{
			You.instance.currentMilitaryRank--;
			ConvertRankToJob(You.instance.currentMilitaryRank);
			EventHandler.instance.GenericEvent("\nI was demoted to " + ranks[You.instance.currentMilitaryRank].rankName + " because of bad behaviour.", false);
			EventHandler.instance.GeneralAlert("Demotion", "You were demoted to " + ranks[You.instance.currentMilitaryRank].rankName + " because of bad behaviour.");
		}
		else if (You.instance.militaryBehaviourStrikes >= 3 && You.instance.fitToWork && You.instance.currentMilitaryRank <= 0)
		{
			MilitaryDischarge("bad behaviour", true);
		}
	}

	public void DisasterAssistance(string disasterName, string countryName, int affectedLives)
	{
		if (!You.instance.onMilitaryTour && affectedLives > 0 && !You.instance.prisoner && You.instance.alive)
		{
			Dialog dialog = DisasterReliefDialog.Clone();
			string title = "Disaster Relief";
			string message = "There has been a " + disasterName + " in " + countryName + ".\n\nYou have been instructed to provide disaster relief.";
			DialogActions buttons = new DialogActions
			{
				{
					"Accept",
					() => ProvideDisasterRelief(disasterName, countryName, affectedLives)
				},
				{
					"Refuse",
					() => RefuseDisasterRelief(disasterName, countryName)
				}
			};
			string focusButton = "Accept";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
	}

	private bool ProvideDisasterRelief(string disasterName, string countryName, int affectedLives)
	{
		int num = (int)UnityEngine.Random.Range((float)affectedLives * 0.1f, (float)affectedLives * 0.2f);
		string text = militaryDisasterReliefItems[UnityEngine.Random.Range(0, militaryDisasterReliefItems.Length)];
		EventHandler.instance.GenericEvent("\nI provided military assistance during the " + disasterName + " in " + countryName + " by " + text + " which helped save " + num.ToString("N0") + " lives.", false);
		You.instance.happiness += 5;
		if (You.instance.onSocialMedia)
		{
			You.instance.socialMediaFollowers += num;
		}
		return true;
	}

	private bool RefuseDisasterRelief(string disasterName, string countryName)
	{
		EventHandler.instance.GenericEvent("\nI refused to provide military assistance during the " + disasterName + " in " + countryName + ".", false);
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			You.instance.militaryBehaviourStrikes++;
			EventHandler.instance.GenericEvent("\nI was given a warning for refusing to help during the " + disasterName + " in " + countryName + ".", false);
		}
		return true;
	}

	public void OnTourEvents()
	{
		if (You.instance.age == onTourEndAge)
		{
			ReturnHome();
			return;
		}
		int num = UnityEngine.Random.Range(0, 7);
		if (num == 0 && UnityEngine.Random.Range(0, 3) == 0)
		{
			OnTourPregnancy();
			return;
		}
		if (num == 1 && UnityEngine.Random.Range(0, 2) == 0)
		{
			OnTourIED();
			return;
		}
		if (num == 2 && UnityEngine.Random.Range(0, 4) == 0)
		{
			OnTourHelicopterCrash();
			return;
		}
		if (num == 3 && UnityEngine.Random.Range(0, 3) == 0)
		{
			OnTourAirstrike();
			return;
		}
		switch (num)
		{
		case 4:
			OnTourCivilianThrownItem();
			return;
		case 5:
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				OnTourGrenadeAtFeet();
				return;
			}
			break;
		}
		if (num == 6 && UnityEngine.Random.Range(0, 3) == 0)
		{
			OnTourAmbush();
		}
	}

	public void Deployment(CountryHandler.Country deployedTo, WarHandler.War war, bool abroad)
	{
		if (abroad)
		{
			EventHandler.instance.GenericEvent("\nI have been deployed to fight in " + war.warName + ". Location: " + deployedTo.countryName + ".", false);
			EventHandler.instance.GeneralAlert("WAR", "You have been deployed to fight in " + war.warName + ".\n\nLocation: " + deployedTo.countryName + ".");
			You.instance.onMilitaryTour = true;
			int num = UnityEngine.Random.Range(2, 5);
			onTourEndAge = You.instance.age + num;
			touringCountry = war.location;
			EventHandler.instance.GenericEvent("\nI am touring " + deployedTo.countryName + " for " + num.ToString("N0") + " years.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI have been deployed to protect my country, " + deployedTo.countryName + ".", false);
			EventHandler.instance.GeneralAlert("WAR", "You have been deployed to protect your country, " + deployedTo.countryName + ".");
		}
	}

	public void ReturnHome()
	{
		EventHandler.instance.GenericEvent("\nI returned home from " + touringCountry.countryName + ".", false);
		You.instance.onMilitaryTour = false;
	}

	private void OnTourPregnancy()
	{
		if (!(You.instance.partner != null))
		{
			return;
		}
		if (UnityEngine.Random.Range(0, 2) == 0 && You.instance.relationshipStability <= 25)
		{
			if (You.instance.partner.gender == "Female")
			{
				PregnancyHandler.instance.GetPregnant(You.instance.partner);
				EventHandler.instance.GenericEvent("\n... But I am on tour in " + touringCountry.countryName + ", how strange!", false);
			}
		}
		else
		{
			RomanceHandler.instance.partnerLeaves();
		}
	}

	private void OnTourIED()
	{
		bool flag = UnityEngine.Random.Range(0, 2) != 0;
		string text = shrapnelObjects[UnityEngine.Random.Range(0, shrapnelObjects.Length)];
		string empty = string.Empty;
		empty = "Whilst patrolling in " + touringCountry.countryName + " you were caught in the blast of an IED.";
		EventHandler.instance.GenericEvent("\nI was caught in an IED blast whilst patrolling in " + touringCountry.countryName + ".", false);
		if (flag)
		{
			empty = empty + " It contained shrapnel made of " + text + ".";
		}
		EventHandler.instance.GeneralAlert("IED", empty);
		if (flag)
		{
			int limbAmount = UnityEngine.Random.Range(3, 7);
			EventHandler.instance.GenericEvent("\nThe " + text + " from the IED hit me", false);
			DamageHandler.instance.getDamage(You.instance, limbAmount, "BeAssaulted", "IED blast", false, null);
		}
		else if (UnityEngine.Random.Range(0, 3) == 0)
		{
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				You.instance.death(You.instance, "IED blast");
			}
			else
			{
				EventHandler.instance.GenericEvent("\nI was injured by the IED blast.", false);
				You.instance.health -= UnityEngine.Random.Range(4, 15);
			}
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI suffered no serious injuries.", false);
		}
		You.instance.happiness -= 10;
	}

	private void OnTourHelicopterCrash()
	{
		string text = helicopterCrashReasons[UnityEngine.Random.Range(0, helicopterCrashReasons.Length)];
		EventHandler.instance.GenericEvent("\nMy helicopter crashed " + text + " whilst patrolling in " + touringCountry.countryName + ".", false);
		EventHandler.instance.GeneralAlert("We're Going Down!", "Your helicopter crashed " + text + " whilst you patrolled in " + touringCountry.countryName + ".");
		int num = UnityEngine.Random.Range(0, 100);
		if (num >= 0 && num < 25)
		{
			PrisonHandler.instance.ArrestedFull(You.instance, "prisoner of war", "being in a helicopter crash", true);
		}
		else if (num >= 25 && num < 50)
		{
			int num2 = UnityEngine.Random.Range(1, 4);
			EventHandler.instance.GenericEvent("\nI survived the helicopter crash.", false);
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GenericEvent(num2.ToString("N0") + " others died in the crash.", false);
			}
		}
		else if (num >= 50 && num <= 100)
		{
			You.instance.death(You.instance, "a helicopter crash");
		}
	}

	public void RandomOnTourCountry()
	{
		touringCountry = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		string text = deploymentReasons[UnityEngine.Random.Range(0, deploymentReasons.Length)];
		if (text.Contains("<declaringParty>"))
		{
			text = text.Replace("<declaringParty>", You.instance.CountryLivingIn.countryName);
		}
		if (text.Contains("<opponent>"))
		{
			text = text.Replace("<opponent>", touringCountry.countryName);
		}
		EventHandler.instance.GenericEvent("\nI have been deployed in " + touringCountry.countryName + " " + text + ".", false);
		EventHandler.instance.GeneralAlert("Deployment", "You have been deployed in " + touringCountry.countryName + " " + text + ".");
		You.instance.onMilitaryTour = true;
		int num = UnityEngine.Random.Range(2, 5);
		onTourEndAge = You.instance.age + num;
		EventHandler.instance.GenericEvent("\nI am touring " + touringCountry.countryName + " for " + num.ToString("N0") + " years.", false);
	}

	private void OnTourAirstrike()
	{
		string strikeType = strikeTypes[UnityEngine.Random.Range(0, strikeTypes.Length)];
		EventHandler.instance.GenericEvent("\nI was caught in " + GrammarHandler.instance.AorAn(strikeType) + strikeType + ".", false);
		Dialog dialog = AirStrikeDialog.Clone();
		string title = "SURPRISE!";
		string message = "Your squad has been hit by a surprise " + strikeType + ".\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Take Cover",
				() => OnTourAirstrikeTakeCover(strikeType)
			},
			{
				"Run",
				() => OnTourAirstrikeRun(strikeType)
			}
		};
		string focusButton = "Take Cover";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool OnTourAirstrikeTakeCover(string strikeType)
	{
		int num = UnityEngine.Random.Range(1, 10);
		EventHandler.instance.GenericEvent("\nI attempted to take cover from the " + strikeType + ".", false);
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nThere is nowhere to take cover!", false);
			You.instance.death(You.instance, "an enemy " + strikeType);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI managed to take cover from the " + strikeType + ".", false);
		}
		return true;
	}

	private bool OnTourAirstrikeRun(string strikeType)
	{
		int num = UnityEngine.Random.Range(1, 10);
		int limbAmount = UnityEngine.Random.Range(1, 3);
		EventHandler.instance.GenericEvent("\nI tried to run from the blast zone of the " + strikeType + ".", false);
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nI tripped over my laces whilst running from the " + strikeType + ".", false);
			DamageHandler.instance.getDamage(You.instance, limbAmount, "BeAssaulted", "tripping over", false, null);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI managed to run from the " + strikeType + ".", false);
		}
		return true;
	}

	private void OnTourCivilianThrownItem()
	{
		string itemName = CarEvents.instance.throwables[UnityEngine.Random.Range(0, CarEvents.instance.throwables.Count)].itemName;
		EventHandler.instance.GenericEvent("\nA " + touringCountry.nationality + " civilian threw a " + itemName + " at me whilst I was patrolling.", false);
		EventHandler.instance.GeneralAlert("Ouch!", "A " + touringCountry.nationality + " civilian threw a " + itemName + " at you whilst you were patrolling.");
		DamageHandler.instance.getDamage(You.instance, 1, "BeAssaulted", itemName + " hitting them", false, null);
	}

	private void OnTourGrenadeAtFeet()
	{
		EventHandler.instance.GenericEvent("\nA grenade landed at my feet.", false);
		Dialog dialog = GrenadeFeetDialog.Clone();
		string title = "Popping Candy";
		string message = "A grenade has landed at your feet.\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Jump on It", OnTourGrenadeJump },
			{ "Throw It", OnTourGrenadeThrow },
			{ "Run", OnTourGrenadeRun }
		};
		string focusButton = "Jump on It";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool OnTourGrenadeJump()
	{
		int num = UnityEngine.Random.Range(1, 6);
		int num2 = UnityEngine.Random.Range(1, 10);
		EventHandler.instance.GenericEvent("\nI jumped on the grenade.", false);
		if (num2 >= 5 && num2 < 7)
		{
			EventHandler.instance.GenericEvent("\nThe grenade was a dud.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe grenade exploded.", false);
			You.instance.death(You.instance, "jumping on a grenade");
			EventHandler.instance.GenericEvent("\nI saved " + num.ToString("N0") + " people because of my actions.", false);
		}
		return true;
	}

	private bool OnTourGrenadeThrow()
	{
		int num = UnityEngine.Random.Range(1, 10);
		int num2 = UnityEngine.Random.Range(1, 3);
		int num3 = UnityEngine.Random.Range(1, 6);
		EventHandler.instance.GenericEvent("\nI tried to throw the grenade back.", false);
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nThe grenade exploded in my hand.", false);
			You.instance.death(You.instance, "a grenade explosion");
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe grenade hit the enemy, and exploded, killing " + num3.ToString("N0") + " of their squad.", false);
		}
		return true;
	}

	private bool OnTourGrenadeRun()
	{
		int num = UnityEngine.Random.Range(1, 10);
		int num2 = UnityEngine.Random.Range(1, 3);
		EventHandler.instance.GenericEvent("\nI tried to run from the grenade.", false);
		if (num >= 5 && num < 7)
		{
			EventHandler.instance.GenericEvent("\nThe grenade exploded.", false);
			You.instance.death(You.instance, "a grenade explosion");
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI managed to run from the grenade.", false);
		}
		return true;
	}

	private void OnTourAmbush()
	{
		EventHandler.instance.GenericEvent("\nMy squad was ambushed by a squad of " + touringCountry.nationality + " soldiers.", false);
		Dialog dialog = AmbushDialog.Clone();
		string title = "Ambush!";
		string message = "Your squad was ambushed by a squad of " + touringCountry.nationality + " soldiers.\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Attack", OnTourAmbushAttack },
			{ "Hold Fire", OnTourAmbushHoldFire }
		};
		string focusButton = "Attack";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool OnTourAmbushAttack()
	{
		int num = UnityEngine.Random.Range(1, 100);
		int num2 = UnityEngine.Random.Range(1, 6);
		EventHandler.instance.GenericEvent("\nMy squad returned fire.", false);
		if (num >= 0 && num < 25)
		{
			PrisonHandler.instance.ArrestedFull(You.instance, "prisoner of war", "getting caught in an ambush", true);
		}
		else if (num >= 25 && num < 50)
		{
			EventHandler.instance.GenericEvent("\nMy squad killed " + num2.ToString("N0") + " enemy soldiers.", false);
		}
		else if (num >= 50 && num <= 100)
		{
			You.instance.death(You.instance, "an ambush");
		}
		return true;
	}

	private bool OnTourAmbushHoldFire()
	{
		int num = UnityEngine.Random.Range(1, 100);
		EventHandler.instance.GenericEvent("\nMy squad did not return fire.", false);
		if (num >= 0 && num < 25)
		{
			PrisonHandler.instance.ArrestedFull(You.instance, "prisoner of war", "getting caught in an ambush", true);
		}
		else if (num >= 25 && num < 50)
		{
			EventHandler.instance.GenericEvent("\nMy squad managed to escape.", false);
		}
		else if (num >= 50 && num <= 100)
		{
			You.instance.death(You.instance, "an ambush");
		}
		return true;
	}
}
