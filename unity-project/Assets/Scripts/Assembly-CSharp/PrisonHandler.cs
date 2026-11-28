using System;
using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class PrisonHandler : MonoBehaviour
{
	[Serializable]
	public struct PrisonSentence
	{
		public string crime;

		public int prisonTime;

		public int releaseAge;

		public bool goodBehaviour;

		public bool canAppeal;

		public bool escaped;

		public int yearsRemaining;
	}

	public static PrisonHandler instance;

	public DamageHandler damage;

	public JobsHandler job;

	public TextAsset _crimes;

	public string[] crimes;

	public Text CVRank;

	public Button criminalHistory;

	private You player;

	public EmigrationHandler emigrationH;

	private int goodBehaviourYears = 2;

	private int currentGoodBehaviourYears;

	public string prisonLocation;

	[Header("Dialogs")]
	public Dialog convictionsD;

	public Dialog joinRiotD;

	public Dialog arrestedDialog;

	[Header("Career Buttons")]
	public Button escapeJailButton;

	public Button appealSentenceButton;

	[Header("Bribe Variables")]
	private string bribeChance = string.Empty;

	private int bribePrice;

	[Header("POW Variables")]
	private bool isPOW;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		LoadCrimes();
		player = You.instance;
	}

	public void LoadCrimes()
	{
		if (_crimes != null)
		{
			crimes = _crimes.text.Split('\n');
		}
		Array.Resize(ref crimes, crimes.Length);
	}

	public void InJail(Person person)
	{
		if (person.crimes.Last().releaseAge == person.age)
		{
			ReleasedFromJail(person);
			return;
		}
		person.happiness -= 5;
		int num = UnityEngine.Random.Range(0, 35);
		escapeJailButton.interactable = true;
		appealSentenceButton.interactable = true;
		person.yearsInPrison++;
		PrisonSentence value = You.instance.crimes.Last();
		if (!value.goodBehaviour)
		{
			currentGoodBehaviourYears++;
			if (currentGoodBehaviourYears >= goodBehaviourYears)
			{
				value.goodBehaviour = true;
			}
		}
		value.yearsRemaining--;
		You.instance.crimes[You.instance.crimes.Count - 1] = value;
		switch (num)
		{
		case 2:
			PrisonFight(person);
			break;
		case 4:
			PrisonRiot(person);
			break;
		case 6:
			if (!(person.partner != null))
			{
				break;
			}
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				if (You.instance.partner.gender == "Female" && You.instance.relationshipStability <= 50)
				{
					PregnancyHandler.instance.GetPregnant(You.instance.partner);
					EventHandler.instance.GenericEvent("\n... But I am in prison, how strange!", false);
				}
			}
			else
			{
				RomanceHandler.instance.partnerLeaves();
			}
			break;
		}
		if (player.age == 18 && player.prisoner)
		{
			EventHandler.instance.GenericEvent("\nI was transferred to a prison.", false);
			You.instance.prisonerReputation += 5;
			prisonLocation = "prison";
		}
	}

	public void PoliceWarning(Person person, string arrestReason, string situation)
	{
		if (person.policeWarnings == 0)
		{
			EventHandler.instance.GenericEvent("\nI was detained by police, and released with a warning.", false);
			person.policeWarnings++;
		}
		else if (person.crimes.Count > 0)
		{
			EventHandler.instance.GenericEvent("\nI was detained by police.", false);
			EventHandler.instance.GenericEvent("\nMy previous crimes have gone against me.", false);
			Arrested(person, arrestReason, null);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI was detained by police.", false);
			EventHandler.instance.GenericEvent("\nMy previous warnings have gone against me.", false);
			Arrested(person, arrestReason, null);
		}
	}

	public void Arrested(Person person, string arrestReason, string situation)
	{
		if (person.name == "Player")
		{
			GetBribeDetails(arrestReason);
			EventHandler.instance.GenericEvent("\nI was arrested for " + arrestReason + ".", false);
			Dialog dialog = arrestedDialog.Clone();
			string title = "Arrested!";
			string message = "You have been arrested for " + arrestReason + "!\n\nBribe Details: " + bribeChance + "\nBribe Price: " + bribePrice.ToString("N0");
			DialogActions buttons = new DialogActions
			{
				{
					"Go peacefully",
					() => ArrestedFull(person, arrestReason, situation, false)
				},
				{
					"Bribe",
					() => PayBribe(bribeChance, bribePrice, person, arrestReason, situation)
				}
			};
			string focusButton = "Go peacefully";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			ArrestedFull(person, arrestReason, situation, false);
		}
	}

	private void GetBribeDetails(string arrestReason)
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num < 95)
		{
			bribeChance = "Low";
		}
		else if (num >= 95)
		{
			bribeChance = "High";
		}
		if (You.instance.crimes.Count == 0)
		{
			bribePrice = UnityEngine.Random.Range(50, 10000);
		}
		else if (arrestReason.Equals("defecting"))
		{
			bribePrice = Economy.Price(UnityEngine.Random.Range(1000000, 5000000));
			bribeChance = "Low";
		}
		else
		{
			bribePrice = You.instance.crimes.Count * UnityEngine.Random.Range(50, 25000);
		}
		if (You.instance.social >= 75)
		{
			bribeChance = "High";
		}
	}

	private bool PayBribe(string bribeChance, int bribePrice, Person person, string arrestReason, string situation)
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (You.instance.bankBalance >= bribePrice)
		{
			if (bribeChance.Equals("High"))
			{
				if (You.instance.social >= num)
				{
					SuccessfulBribe();
				}
				else
				{
					UnsucessfulBribe(bribePrice, person, arrestReason, situation);
				}
			}
			else if (num <= 5)
			{
				SuccessfulBribe();
			}
			else
			{
				UnsucessfulBribe(bribePrice, person, arrestReason, situation);
			}
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI tried to bribe " + bribePrice.ToString("N0") + " but I couldn't afford it.", false);
			ArrestedFull(person, arrestReason, situation, false);
		}
		return true;
	}

	private void SuccessfulBribe()
	{
		EventHandler.instance.GenericEvent("\nMy bribe of " + bribePrice.ToString("N0") + " was accepted, and I was released.", false);
	}

	private void UnsucessfulBribe(int bribePrice, Person person, string arrestReason, string situation)
	{
		EventHandler.instance.GenericEvent("\nMy bribe of " + bribePrice.ToString("N0") + " was reported.", false);
		ArrestedFull(person, arrestReason, situation, false);
	}

	public bool ArrestedFull(Person person, string arrestReason, string situation, bool POW)
	{
		isPOW = POW;
		person.prisoner = true;
		GetJailTime(person, arrestReason, situation);
		if (person.name == "Player")
		{
			AgeHandler.instance.PrisonButtonDisable();
			CriminalCareer.instance.CloseHouseRobberyPanel();
			CareerHandler.instance.CloseCriminalDashboard();
			MenuHandler.instance.OpenEventsPage();
		}
		if (!person.unemployed && !person.retired && !isPOW)
		{
			if (You.instance.enlistedMilitary)
			{
				MilitaryHandler.instance.MilitaryDischarge("committing a crime", true);
			}
			else
			{
				job.GetFired(person, false);
			}
		}
		if (person.inEducation && person.age < 16 && !isPOW)
		{
			person.inEducation = false;
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI was kicked out of school.", false);
				CVRank.text = "You went to prison before finishing school.";
				GameObject.Find("Handlers").GetComponent<EducationHandler>().quitSchool.interactable = false;
				player.secondarySchool = false;
			}
		}
		else if (person.inEducation && person.age >= 16 && person.age <= 18 && !isPOW)
		{
			person.inEducation = false;
			player.college = false;
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI was kicked out of college.", false);
				GameObject.Find("Handlers").GetComponent<EducationHandler>().quitSchool.interactable = false;
			}
		}
		if (person.inEducation && person.university && !isPOW)
		{
			person.inEducation = false;
			person.university = false;
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI was kicked off of my " + person.degree + " university course.", false);
			}
			person.degree = string.Empty;
			person.degreeClassification = string.Empty;
		}
		if (person.partner != null && !isPOW && UnityEngine.Random.Range(1, 3) == 1)
		{
			GameObject.Find("Handlers").GetComponent<RomanceHandler>().partnerLeaves();
		}
		Dialog[] array = UnityEngine.Object.FindObjectsOfType(typeof(Dialog)) as Dialog[];
		Dialog[] array2 = array;
		foreach (Dialog dialog in array2)
		{
			if (dialog.gameObject.activeSelf)
			{
				dialog.Hide();
			}
		}
		if (person.name == "Player")
		{
			job.jobs.Clear();
		}
		person.policeWarnings = 0;
		if (person.name == "Player" && !isPOW)
		{
			You.instance.fugitive = false;
		}
		return true;
	}

	public void GetJailTime(Person person, string arrestReason, string situation)
	{
		int num = 0;
		string empty = string.Empty;
		bool flag = true;
		if (person.age < 18)
		{
			prisonLocation = "young offender institute";
		}
		else if (person.age >= 18)
		{
			prisonLocation = "prison";
		}
		switch (arrestReason)
		{
		case "assault":
			num = UnityEngine.Random.Range(1, 5);
			empty = "I was jailed for " + num + " years.";
			flag = true;
			break;
		case "attempted murder":
			num = UnityEngine.Random.Range(6, 10);
			empty = "I was jailed for " + num + " years for attempted murder.";
			flag = false;
			break;
		case "arguing":
			num = UnityEngine.Random.Range(1, 2);
			empty = "I was jailed for " + num + " year(s) for being a public nuisance.";
			flag = true;
			break;
		case "burglary":
			num = UnityEngine.Random.Range(2, 10);
			empty = "I was jailed for " + num + " year(s) for burglary.";
			flag = true;
			break;
		case "car theft":
			num = UnityEngine.Random.Range(2, 10);
			empty = "I was jailed for " + num + " year(s) for car theft.";
			flag = true;
			break;
		case "defecting":
			num = UnityEngine.Random.Range(person.age, person.age);
			empty = "I was jailed for " + num + " year(s) for defecting.";
			flag = false;
			break;
		case "desertion":
			num = 5;
			empty = "I was jailed for " + num + " year(s) for desertion. I was ordered to pay back my total earnings of " + You.instance.militaryEarnings.ToString("N0");
			flag = false;
			prisonLocation = "military prison";
			You.instance.bankBalance -= You.instance.militaryEarnings;
			break;
		case "drug dealing":
			if (person.crimes.Count > 0)
			{
				num = UnityEngine.Random.Range(person.age, person.age);
				empty = "I was jailed for life for dealing drugs because of my previous offences.";
				flag = true;
			}
			else
			{
				num = UnityEngine.Random.Range(1, 14);
				empty = "I was jailed for " + num + " year(s) for dealing drugs.";
				flag = true;
			}
			break;
		case "drug possession":
			num = UnityEngine.Random.Range(1, 2);
			empty = "I was jailed for " + num + " year(s) for the possession of drugs.";
			flag = true;
			break;
		case "fugitive":
			num = You.instance.crimes.Last().yearsRemaining + UnityEngine.Random.Range(1, 3);
			empty = "I was jailed for " + num + " year(s) for my previous crime and escaping.";
			flag = false;
			break;
		case "immigration":
			num = UnityEngine.Random.Range(4, 10);
			empty = "I was caught trying to immigrate to " + emigrationH.immigrationCountry + " and I was jailed for " + num + " years.";
			flag = true;
			break;
		case "manslaughter":
			num = UnityEngine.Random.Range(1, 10);
			empty = "I was jailed for " + num + " years for manslaughter.";
			flag = true;
			break;
		case "murder":
			if (player.partner != null && player.partner.alive && UnityEngine.Random.Range(0, 3) <= 1)
			{
				GameObject.Find("Handlers").GetComponent<RomanceHandler>().argument("I murdered someone");
			}
			num = UnityEngine.Random.Range(10, 29);
			empty = "I was jailed for " + num + " years for murder.";
			flag = false;
			break;
		case "noise complaint":
			num = UnityEngine.Random.Range(1, 1);
			empty = "I was jailed for " + num + " year for a noise complaint.";
			flag = true;
			break;
		case "obstruction of justice":
			num = UnityEngine.Random.Range(4, 10);
			empty = "I was jailed for " + num + " years for the obstruction of justice.";
			flag = false;
			break;
		case "online speech crime":
			num = UnityEngine.Random.Range(1, 1);
			empty = "I was jailed for " + num + " year for an online speech crime.";
			flag = true;
			break;
		case "prisoner of war":
			num = UnityEngine.Random.Range(2, 9);
			empty = "I was captured as a prisoner of war.";
			flag = false;
			break;
		case "protesting":
			num = UnityEngine.Random.Range(5, 10);
			empty = "I was jailed for " + num + " years for protesting against the Government.";
			flag = true;
			break;
		case "soliciting a prostitute":
			num = UnityEngine.Random.Range(1, 2);
			empty = "I was jailed for " + num + " years for soliciting a prostitute.";
			flag = true;
			break;
		default:
			num = UnityEngine.Random.Range(5, 15);
			empty = "I was jailed for " + num + " years for " + arrestReason + ".";
			flag = true;
			break;
		}
		if (person.name == "Player")
		{
			EventHandler.instance.GenericEvent("\n" + empty, false);
			EventHandler.instance.GenericEvent("\nI started serving my sentence in a " + prisonLocation + ".", false);
		}
		if (situation == "burglary")
		{
			EventHandler.instance.GenericEvent("\nThe burglar was jailed for " + num + " years.", false);
		}
		person.happiness -= num;
		PrisonSentence item = new PrisonSentence
		{
			crime = arrestReason,
			prisonTime = num,
			releaseAge = person.age + num,
			goodBehaviour = true,
			canAppeal = flag,
			yearsRemaining = num
		};
		person.crimes.Add(item);
		if (person.name == "Player" && !isPOW)
		{
			criminalHistory.interactable = true;
		}
	}

	private void PrisonFight(Person person)
	{
		if (person.name == "Player")
		{
			EventHandler.instance.GenericEvent("\nI was involved in a fight.", false);
		}
		int limbAmount = UnityEngine.Random.Range(1, 5);
		damage.getDamage(person, limbAmount, "BeAssaulted", "prison fight", false, null);
	}

	public void PrisonRiot(Person person)
	{
		Dialog dialog = joinRiotD.Clone();
		string title = "Riot!";
		string message = "There is a riot in the " + prisonLocation + ".\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Join",
				() => JoinPrisonRiot(person)
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Join";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool JoinPrisonRiot(Person person)
	{
		int num = UnityEngine.Random.Range(0, 15);
		int limbAmount = UnityEngine.Random.Range(2, 8);
		int num2 = UnityEngine.Random.Range(1, 5);
		int num3 = 0;
		int num4 = UnityEngine.Random.Range(1, 25);
		int num5 = UnityEngine.Random.Range(1, 10);
		if (num5 >= 5 && num5 < 7)
		{
			num3 = UnityEngine.Random.Range(0, 3);
		}
		if (person.name == "Player")
		{
			EventHandler.instance.GenericEvent("\nI was involved in a prison riot.", false);
			You.instance.prisonerReputation += 10;
		}
		if (num < 5)
		{
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI have been beaten but suffered no serious injuries.", false);
			}
			person.health -= num2;
		}
		else if ((num >= 5) & (num < 10))
		{
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI have been attacked with a " + damage.GetRandomWeapon("melee") + ".", false);
			}
			damage.getDamage(person, limbAmount, "BeAssaulted", "prison riot", false, null);
		}
		else if ((num >= 10) & (num < 15))
		{
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI have been beaten by a gang of people.", false);
			}
			damage.getDamage(person, limbAmount, "BeAssaulted", "fight", false, null);
		}
		if (!person.alive)
		{
			num3++;
		}
		EventHandler.instance.GenericEvent("\n" + num3.ToString("N0") + " people have died, and " + num4.ToString("N0") + " have been injured by the prison riot.", false);
		return true;
	}

	public void ReleasedFromJail(Person person)
	{
		if (!isPOW)
		{
			person.SetUnemployed(person);
		}
		person.prisoner = false;
		JobsHandler.instance.GenerateJobs();
		if (person.name == "Player")
		{
			EventHandler.instance.GenericEvent("\nI finished serving my sentence after " + person.crimes.Last().prisonTime + " year(s).", false);
			if (player.immigrant && !isPOW)
			{
				EventHandler.instance.GenericEvent("\nI was deported back to " + player.previousCountry.countryName.ToString() + ".", false);
				player.CountryLivingIn = player.previousCountry;
				player.immigrant = false;
			}
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQDg", 100.0, (bool success) =>
				{
				});
			}
			LocalAchievements.ReportScore(person.crimes.Last().prisonTime, "CgkI_7LkieQEEAIQFg", (bool success) =>
			{
			});
			if (isPOW && You.instance.age >= MilitaryHandler.instance.onTourEndAge)
			{
				MilitaryHandler.instance.ReturnHome();
			}
		}
		AgeHandler.instance.DeadButtonEnable();
	}

	public void ViewCrime()
	{
		string text = string.Empty;
		string text2;
		for (int i = 0; i < player.crimes.Count; i++)
		{
			if (!player.crimes[i].escaped)
			{
				text2 = text;
				text = text2 + "Served " + player.crimes[i].prisonTime + " year(s) for " + player.crimes[i].crime + " at age " + (player.crimes[i].releaseAge - player.crimes[i].prisonTime) + ".\n";
			}
			else
			{
				text2 = text;
				text = text2 + "Escaped from a " + player.crimes[i].prisonTime + " year sentence for " + player.crimes[i].crime + ".\n";
			}
		}
		Dialog dialog = convictionsD.Clone();
		text2 = "Convictions";
		string message = text;
		DialogActions buttons = new DialogActions { 
		{
			"Close",
			Dialog.Close
		} };
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(text2, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void StartPrisonRiot()
	{
		int num = UnityEngine.Random.Range(1, 10);
		int num2 = UnityEngine.Random.Range(0, 15);
		int limbAmount = UnityEngine.Random.Range(2, 8);
		int num3 = UnityEngine.Random.Range(1, 5);
		int num4 = 0;
		int num5 = UnityEngine.Random.Range(1, 25);
		int num6 = UnityEngine.Random.Range(1, 10);
		if (num6 >= 5 && num6 < 7)
		{
			num4 = UnityEngine.Random.Range(0, 3);
		}
		MenuHandler.instance.OpenEventsPage();
		EventHandler.instance.GenericEvent("\nI started a prison riot.", false);
		You.instance.prisonerReputation += 25;
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			if (num2 < 5)
			{
				EventHandler.instance.GenericEvent("\nI have been beaten but suffered no serious injuries.", false);
				player.health -= num3;
			}
			else if ((num2 >= 5) & (num2 < 10))
			{
				EventHandler.instance.GenericEvent("\nI have been attacked with a " + damage.GetRandomWeapon("melee") + ".", false);
				damage.getDamage(player, limbAmount, "BeAssaulted", "prison riot", false, null);
			}
			else if ((num2 >= 10) & (num2 < 15))
			{
				EventHandler.instance.GenericEvent("\nI have been beaten by a gang of people.", false);
				damage.getDamage(player, limbAmount, "BeAssaulted", "fight", false, null);
			}
		}
		if (!You.instance.alive)
		{
			num4++;
		}
		EventHandler.instance.GenericEvent("\n" + num4.ToString("N0") + " people have died, and " + num5.ToString("N0") + " have been injured by the prison riot.", false);
		if (num >= 5 && num < 7)
		{
			StartRiotCaught();
		}
	}

	private void StartRiotCaught()
	{
		if (You.instance.policeWarnings <= 1)
		{
			InJailWarning(You.instance, "starting a prison riot");
			return;
		}
		PrisonSentence value = You.instance.crimes.Last();
		value.releaseAge++;
		value.prisonTime++;
		value.yearsRemaining++;
		value.goodBehaviour = false;
		You.instance.crimes[You.instance.crimes.Count - 1] = value;
		EventHandler.instance.GenericEvent("\nMy sentence was extended for another year because I was caught starting a riot.", false);
		currentGoodBehaviourYears = 0;
		You.instance.policeWarnings = 0;
	}

	private void InJailWarning(Person person, string situation)
	{
		EventHandler.instance.GenericEvent("\nI was detained by the prison guards, and released with a warning for " + situation + ".", false);
		person.policeWarnings++;
		You.instance.prisonerReputation++;
	}

	public void AttemptToEscape()
	{
		int num = UnityEngine.Random.Range(0, 80);
		MenuHandler.instance.OpenEventsPage();
		escapeJailButton.interactable = false;
		if (num < 2)
		{
			SuccessfulEscape();
		}
		else
		{
			UnsuccessfulEscape();
		}
	}

	private void SuccessfulEscape()
	{
		You.instance.prisoner = false;
		You.instance.prisonerReputation += 100;
		You.instance.SetUnemployed(You.instance);
		PrisonSentence value = You.instance.crimes.Last();
		value.escaped = true;
		value.goodBehaviour = false;
		You.instance.crimes[You.instance.crimes.Count - 1] = value;
		EventHandler.instance.GenericEvent("\nI escaped from prison!", false);
		currentGoodBehaviourYears = 0;
		AgeHandler.instance.DeadButtonEnable();
		You.instance.fugitive = true;
	}

	private void UnsuccessfulEscape()
	{
		List<string> list = new List<string>();
		list.Add("motion sensors");
		list.Add("CCTV");
		list.Add("guards in towers");
		list.Add("guards patrolling");
		list.Add("floodlights");
		list.Add("microwave sensors");
		List<string> list2 = list;
		string text = list2[UnityEngine.Random.Range(0, list2.Count)];
		if (You.instance.fitness <= 25)
		{
			list2.Add("not being able to climb the high walls");
		}
		if (You.instance.intelligence <= 25)
		{
			list2.Add("getting stuck on barbed wire");
			list2.Add("getting shocked on electric fencing");
		}
		EventHandler.instance.GenericEvent("\nI was caught trying to escape prison by " + text + ".", false);
		if (You.instance.policeWarnings < 2)
		{
			InJailWarning(You.instance, "trying to escape");
		}
		else if (You.instance.policeWarnings >= 2)
		{
			EscapeCapture();
		}
	}

	private void EscapeCapture()
	{
		int num = UnityEngine.Random.Range(1, 4);
		PrisonSentence value = You.instance.crimes.Last();
		value.releaseAge += num;
		value.prisonTime += num;
		value.yearsRemaining += num;
		value.goodBehaviour = false;
		You.instance.crimes[You.instance.crimes.Count - 1] = value;
		You.instance.prisonerReputation += 3;
		currentGoodBehaviourYears = 0;
		EventHandler.instance.GenericEvent("\nMy sentence was extended for " + num.ToString("N0") + " year(s) because I was caught trying to escape.", false);
	}

	public void SentenceAppeal()
	{
		PrisonSentence value = You.instance.crimes.Last();
		bool flag = false;
		int num = UnityEngine.Random.Range(1, 10);
		int num2 = You.instance.age - You.instance.crimes.Last().prisonTime;
		appealSentenceButton.interactable = false;
		EventHandler.instance.GenericEvent("\nI attempted to appeal my sentence.", false);
		foreach (PrisonSentence crime in You.instance.crimes)
		{
			if (crime.escaped)
			{
				flag = true;
			}
		}
		if (value.yearsRemaining >= 5)
		{
			if (value.canAppeal)
			{
				if (!flag)
				{
					if (value.goodBehaviour)
					{
						int num3 = UnityEngine.Random.Range(1, 3);
						value.releaseAge -= num3;
						value.prisonTime -= num3;
						You.instance.crimes[You.instance.crimes.Count - 1] = value;
						EventHandler.instance.GeneralAlert("Granted", "Your appeal was approved, and your sentence has been reduced by " + num3.ToString("N0") + " year(s).");
						EventHandler.instance.GenericEvent("\nMy appeal was approved, and my sentence has been reduced by " + num3.ToString("N0") + " year(s).", false);
					}
					else
					{
						EventHandler.instance.GeneralAlert("Declined", "Your appeal was declined due to recent bad behaviour.");
					}
				}
				else
				{
					EventHandler.instance.GeneralAlert("Declined", "Your appeal was declined because you have escaped from prison in the past.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert("Declined", "Your appeal was declined because your crime is too severe.");
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Declined", "Your appeal was declined because your sentence ends soon.");
		}
		if (num >= 5 && num < 7)
		{
			You.instance.prisonerReputation -= 10;
			EventHandler.instance.GenericEvent("\nSome inmates discovered I appealed my sentence.", false);
		}
	}
}
