using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class RomanceHandler : MonoBehaviour
{
	[Serializable]
	public struct Wedding
	{
		public Person marriedTo;

		public bool catering;

		public bool cake;

		public bool entertainment;

		public bool flowers;

		public bool photographer;

		public bool stationary;

		public CountryHandler.Country honeymoonDestination;

		public int hotelRating;

		public int weddingCost;

		public WeddingData ToData(List<Pair<BasePerson, PersonData>> processedPeople)
		{
			WeddingData data = new WeddingData();
			data = DefaultDataConverter.ToData(data, this, "marriedTo");
			if (marriedTo == null)
			{
				return data;
			}
			data.marriedTo = marriedTo.ToData(null, processedPeople);
			return data;
		}

		public Wedding FromData(WeddingData data, List<Pair<BasePerson, PersonData>> processedPeople)
		{
			this = DefaultDataConverter.FromDataStruct(data, this, "marriedTo");
			if (data.marriedTo == null)
			{
				return this;
			}
			if (marriedTo == null)
			{
				GameObject gameObject = new GameObject();
				marriedTo = gameObject.AddComponent<Person>();
			}
			marriedTo.FromData(data.marriedTo, processedPeople);
			return this;
		}
	}

	public static RomanceHandler instance;

	public You player;

	public IllnessHandler illnessH;

	public HouseHandler houseH;

	public CurrentHouseChecker houseCheck;

	public PregnancyHandler pregH;

	public Button findPartner;

	public Button leavePartner;

	public Button proposeParner;

	public Button haveBabu;

	public Person tempPartner;

	public Person cheatingPartner;

	public Dialog dialogBox;

	public Dialog sexualityDialogBox;

	public Dialog MoveBackToParentsDialog;

	public int promisedAttraction;

	public string breakupReason;

	public string argumentReason;

	private EventHandler events;

	public PartnerPageHandler PPH;

	public Dialog weddingPlanner;

	public int marriageRejections;

	private int ageLastProposed;

	public HolidayHandler holiday;

	[Header("Data")]
	public TextAsset oneNightStandCaptureReasonsData;

	public string[] oneNightStandCaptureReasons;

	public TextAsset breakupReasonsData;

	public string[] breakupReasons;

	public List<string> dateLocations = new List<string>();

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		events = GameObject.Find("EventSystem").GetComponent<EventHandler>();
		dateLocations = new List<string>
		{
			"Restaurant", "Clubbing", "Bowling", "Darts", "Golf", "Hiking", "Swim with sharks", "Paddleboarding", "Paintballing", "Skydiving",
			"Airsoft", "Sleeping Competition", "Skiing", "Dancing", "Swimming", "Antiquing", "Walking", "Bird Watching", "Stargazing", "Shopping",
			"To The Zoo", "Metaldetecting", "Bungie-jumping"
		};
		LoadClubArgumentReasons();
		LoadBreakupReasons();
	}

	private void LoadClubArgumentReasons()
	{
		if (oneNightStandCaptureReasonsData != null)
		{
			oneNightStandCaptureReasons = oneNightStandCaptureReasonsData.text.Split('\n');
		}
	}

	private void LoadBreakupReasons()
	{
		if (breakupReasonsData != null)
		{
			breakupReasons = breakupReasonsData.text.Split('\n');
		}
	}

	public void Romance()
	{
		int num = UnityEngine.Random.Range(0, 10);
		int num2 = UnityEngine.Random.Range(0, 99);
		if (player.age >= 12 && player.age < 60 && player.partner == null && num <= 2)
		{
			if (num2 <= player.appearance && You.instance.firstLove)
			{
				if (CustomCharacterHandler.instance.automaticallyAssignSexuality)
				{
					AssignRandomSexuality();
				}
				else
				{
					getSexuality();
				}
			}
			else if (num2 <= player.appearance && !You.instance.firstLove)
			{
				getPartner();
			}
		}
		if (player.partner != null && num == 5 && player.age >= 18 && player.partner.age >= 18 && player.relationshipStatus == BasePerson.RelationshipStatus.Taken && player.relationshipStability >= 65)
		{
			proposedTo();
		}
		if (player.partner != null && player.relationshipStatus == BasePerson.RelationshipStatus.Taken && You.instance.partner.alive && player.relationshipStability < 50 && UnityEngine.Random.Range(0, 100) > player.relationshipStability)
		{
			partnerLeaves();
		}
	}

	public void getSexuality()
	{
		You.instance.firstLove = false;
		Dialog dialog = sexualityDialogBox.Clone();
		string title = "Feelings";
		string message = "What is your sexuality?";
		DialogActions buttons = new DialogActions
		{
			{
				"Heterosexual",
				() => setSexuality("heterosexual")
			},
			{
				"Bisexual",
				() => setSexuality("bisexual")
			},
			{
				"Homosexual",
				() => setSexuality("homosexual")
			}
		};
		string focusButton = "Heterosexual";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool setSexuality(string sexuality)
	{
		switch (sexuality)
		{
		case "heterosexual":
			player.sexuality = BasePerson._sexuality.heterosexual;
			break;
		case "bisexual":
			player.sexuality = BasePerson._sexuality.bisexual;
			break;
		case "homosexual":
			player.sexuality = BasePerson._sexuality.homosexual;
			break;
		}
		EventHandler.instance.GenericEvent("\nI am " + sexuality.ToLower() + ".", false);
		PPH.ButtonCheck();
		return true;
	}

	public void getPartner()
	{
		if (!You.instance.firstLove)
		{
			generatePartner();
			promisedAttraction = UnityEngine.Random.Range(0, 100);
			string text = string.Empty;
			if (DateTime.Now.Date.ToString("dd/MM").Equals("14/02"))
			{
				if (You.instance.gender.Equals("Male"))
				{
					text = "You received a Valentine's Day card from a " + tempPartner.gender.ToLower() + " called " + tempPartner.fullName;
				}
				else if (You.instance.gender.Equals("Female"))
				{
					text = "You received flowers for Valentine's Day from a " + tempPartner.gender.ToLower() + " called " + tempPartner.fullName;
				}
			}
			else
			{
				text = "You have met a " + tempPartner.gender.ToLower() + " called " + tempPartner.fullName;
			}
			Dialog dialog = dialogBox.Clone();
			string title = "Love <3";
			string message = text + ".\n\nAge: " + tempPartner.age + ".\nNationality: " + tempPartner.nationality + ".\n\nAppearance: " + promisedAttraction + ".";
			DialogActions buttons = new DialogActions
			{
				{ "Go For A Date", YesToRelationship },
				{ "Leave It", NoToRelationship }
			};
			string focusButton = "Go For A Date";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else if (CustomCharacterHandler.instance.automaticallyAssignSexuality)
		{
			AssignRandomSexuality();
		}
		else
		{
			getSexuality();
		}
	}

	public bool OneNightStand()
	{
		EventHandler.instance.GenericEvent("\nI had a one night stand with " + cheatingPartner.GetFirstName() + ".", false);
		if (UnityEngine.Random.Range(0, 4) == 0)
		{
			illnessH.GiveSTD(player);
		}
		if (UnityEngine.Random.Range(0, 100) < 15 && !You.instance.transgender)
		{
			if (player.sexuality == BasePerson._sexuality.heterosexual)
			{
				if (!player.pregnant && player.age <= 55)
				{
					pregH.GetCheatingPregnant(cheatingPartner);
				}
			}
			else if (player.sexuality == BasePerson._sexuality.bisexual)
			{
				if (player.gender == "Male" && cheatingPartner.gender == "Female")
				{
					if (!player.pregnant && player.age <= 55)
					{
						pregH.GetCheatingPregnant(cheatingPartner);
					}
				}
				else if (player.gender == "Female" && cheatingPartner.gender == "Male" && !player.pregnant && player.age <= 55)
				{
					pregH.GetCheatingPregnant(cheatingPartner);
				}
			}
			else if (player.sexuality != BasePerson._sexuality.homosexual)
			{
			}
		}
		if (player.partner != null && UnityEngine.Random.Range(0, 100) < 80)
		{
			OneNightStandFindOut();
		}
		return true;
	}

	private void OneNightStandFindOut()
	{
		string text = "I was caught cheating because " + oneNightStandCaptureReasons[UnityEngine.Random.Range(0, oneNightStandCaptureReasons.Length)];
		argument(text);
		player.relationshipStability = 0;
	}

	public bool getCheatingPartner()
	{
		if (player.partner != null)
		{
			youLeave();
		}
		if (player.previousPartners.Contains(cheatingPartner))
		{
			player.previousPartners.Remove(cheatingPartner);
		}
		tempPartner = cheatingPartner;
		player.partner = tempPartner;
		player.relationshipStatus = BasePerson.RelationshipStatus.Taken;
		tempPartner.partner = player;
		tempPartner.relationshipStatus = BasePerson.RelationshipStatus.Taken;
		player.livingWithPartner = false;
		player.happiness += 25;
		marriageRejections = 0;
		EventHandler.instance.GenericEvent("\nI'm now in a relationship with " + player.partner.GetFirstName() + ".", false);
		events.GeneralAlert("True Love", "You are in a relationship with " + player.partner.GetFirstName() + ".");
		Person partner = player.partner;
		partner.appearance = GameObject.Find("Handlers").GetComponent<SocialHandler>().randomAttractiveness;
		player.partner = partner;
		PPH.GetPartner();
		PPH.ButtonCheck();
		player.socialMediaFollowers++;
		return true;
	}

	public bool YesToRelationship()
	{
		int num = UnityEngine.Random.Range(0, 80);
		if (num <= 70)
		{
			marriageRejections = 0;
			player.partner = tempPartner;
			player.relationshipStatus = BasePerson.RelationshipStatus.Taken;
			Person partner = player.partner;
			partner.appearance = promisedAttraction;
			player.partner = partner;
			tempPartner.partner = player;
			tempPartner.relationshipStatus = BasePerson.RelationshipStatus.Taken;
			player.livingWithPartner = false;
			player.happiness += 25;
			EventHandler.instance.GenericEvent("\nI'm now in a relationship with " + player.partner.GetFirstName() + ".", false);
			events.GeneralAlert("True Love", "You are in a relationship with " + player.partner.GetFirstName() + ".");
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQBQ", 100.0, (bool success) =>
				{
				});
			}
			PPH.GetPartner();
			player.socialMediaFollowers++;
			int num2 = UnityEngine.Random.Range(0, 100);
			if ((num2 <= 10 && player.father.alive) || (num2 <= 10 && player.mother.alive))
			{
				ParentalDisapproval();
			}
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI was rejected by " + tempPartner.fullName + ".", false);
			events.GeneralAlert("</3", "You were rejected by " + tempPartner.GetFirstName() + ".");
			player.happiness -= 25;
		}
		return true;
	}

	private bool NoToRelationship()
	{
		return true;
	}

	public void generateCheatingPartner()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		cheatingPartner = gameObject.GetComponent<Person>();
		if (UnityEngine.Random.Range(0, 100) < 90)
		{
			cheatingPartner.countryOfBirth = player.CountryLivingIn;
		}
		else
		{
			int index = UnityEngine.Random.Range(0, CountryHandler.instance.country.Count);
			cheatingPartner.countryOfBirth = CountryHandler.instance.country[index];
		}
		cheatingPartner.nationality = cheatingPartner.countryOfBirth.nationality;
		if (player.sexuality == BasePerson._sexuality.heterosexual)
		{
			if (player.gender == "Male")
			{
				cheatingPartner.gender = "Female";
			}
			else if (player.gender == "Female")
			{
				cheatingPartner.gender = "Male";
			}
		}
		else if (player.sexuality == BasePerson._sexuality.bisexual)
		{
			int num = UnityEngine.Random.Range(0, 2);
			Debug.Log(num);
			switch (num)
			{
			case 0:
				cheatingPartner.gender = "Male";
				break;
			case 1:
				cheatingPartner.gender = "Female";
				break;
			}
		}
		else if (player.sexuality == BasePerson._sexuality.homosexual)
		{
			if (player.gender == "Male")
			{
				cheatingPartner.gender = "Male";
			}
			else if (player.gender == "Female")
			{
				cheatingPartner.gender = "Female";
			}
		}
		if (UnityEngine.Random.value > 0.95f && cheatingPartner.countryOfBirth.doubleBarrel)
		{
			cheatingPartner.firstName = cheatingPartner.GetName(cheatingPartner.gender) + " " + cheatingPartner.GetName(cheatingPartner.gender);
		}
		else
		{
			cheatingPartner.firstName = cheatingPartner.GetName(cheatingPartner.gender);
		}
		if (UnityEngine.Random.value > 0.95f && cheatingPartner.countryOfBirth.doubleBarrel)
		{
			cheatingPartner.surname = cheatingPartner.GetSurname() + "-" + cheatingPartner.GetSurname();
		}
		else
		{
			cheatingPartner.surname = cheatingPartner.GetSurname();
		}
		if (!cheatingPartner.countryOfBirth.reversedName)
		{
			cheatingPartner.firstName = cheatingPartner.GetName(cheatingPartner.gender);
			cheatingPartner.surname = cheatingPartner.GetSurname();
			cheatingPartner.fullName = cheatingPartner.firstName + " " + cheatingPartner.surname;
		}
		else
		{
			cheatingPartner.firstName = cheatingPartner.GetSurname();
			cheatingPartner.surname = cheatingPartner.GetName(cheatingPartner.gender);
			cheatingPartner.fullName = cheatingPartner.firstName + " " + cheatingPartner.surname;
		}
		gameObject.name = cheatingPartner.fullName;
		if (player.age > 50)
		{
			cheatingPartner.age = UnityEngine.Random.Range(player.age - 5, player.age + 5);
		}
		else if (player.age < 20)
		{
			cheatingPartner.age = UnityEngine.Random.Range(player.age - 2, player.age + 2);
		}
		else
		{
			cheatingPartner.age = UnityEngine.Random.Range(player.age / 2 + 7, player.age * 2 - 7);
		}
		cheatingPartner.happiness = UnityEngine.Random.Range(15, 100);
		cheatingPartner.CountryLivingIn = player.CountryLivingIn;
		cheatingPartner.health = UnityEngine.Random.Range(1, 100);
		cheatingPartner.unemployed = true;
		if (UnityEngine.Random.Range(0, 100) <= 75)
		{
			player.partnerPersonality = BasePerson.PartnerPersonalityType.Normal;
		}
		else
		{
			player.partnerPersonality = BasePerson.PartnerPersonalityType.Crazy;
		}
	}

	public void generatePartner()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		tempPartner = gameObject.GetComponent<Person>();
		if (UnityEngine.Random.Range(0, 100) < 90)
		{
			tempPartner.countryOfBirth = player.CountryLivingIn;
		}
		else
		{
			int index = UnityEngine.Random.Range(0, CountryHandler.instance.country.Count);
			tempPartner.countryOfBirth = CountryHandler.instance.country[index];
		}
		tempPartner.nationality = tempPartner.countryOfBirth.nationality;
		if (player.sexuality == BasePerson._sexuality.heterosexual)
		{
			if (player.gender == "Male")
			{
				tempPartner.gender = "Female";
			}
			else if (player.gender == "Female")
			{
				tempPartner.gender = "Male";
			}
		}
		else if (player.sexuality == BasePerson._sexuality.bisexual)
		{
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 0:
				tempPartner.gender = "Male";
				break;
			case 1:
				tempPartner.gender = "Female";
				break;
			}
		}
		else if (player.sexuality == BasePerson._sexuality.homosexual)
		{
			if (player.gender == "Male")
			{
				tempPartner.gender = "Male";
			}
			else if (player.gender == "Female")
			{
				tempPartner.gender = "Female";
			}
		}
		if (UnityEngine.Random.value > 0.95f && tempPartner.countryOfBirth.doubleBarrel)
		{
			tempPartner.firstName = tempPartner.GetName(tempPartner.gender) + " " + tempPartner.GetName(tempPartner.gender);
		}
		else
		{
			tempPartner.firstName = tempPartner.GetName(tempPartner.gender);
		}
		if (UnityEngine.Random.value > 0.95f && tempPartner.countryOfBirth.doubleBarrel)
		{
			tempPartner.surname = tempPartner.GetSurname() + "-" + tempPartner.GetSurname();
		}
		else
		{
			tempPartner.surname = tempPartner.GetSurname();
		}
		if (!tempPartner.countryOfBirth.reversedName)
		{
			tempPartner.firstName = tempPartner.GetName(tempPartner.gender);
			tempPartner.surname = tempPartner.GetSurname();
			tempPartner.fullName = tempPartner.firstName + " " + tempPartner.surname;
		}
		else
		{
			tempPartner.firstName = tempPartner.GetSurname();
			tempPartner.surname = tempPartner.GetName(tempPartner.gender);
			tempPartner.fullName = tempPartner.firstName + " " + tempPartner.surname;
		}
		gameObject.name = tempPartner.fullName;
		if (player.age > 50)
		{
			tempPartner.age = UnityEngine.Random.Range(player.age - 5, player.age + 5);
		}
		else if (player.age < 20)
		{
			tempPartner.age = UnityEngine.Random.Range(player.age - 2, player.age + 2);
		}
		else
		{
			tempPartner.age = UnityEngine.Random.Range(player.age / 2 + 7, player.age * 2 - 7);
		}
		tempPartner.happiness = UnityEngine.Random.Range(15, 100);
		tempPartner.CountryLivingIn = player.CountryLivingIn;
		tempPartner.health = UnityEngine.Random.Range(1, 100);
		tempPartner.unemployed = true;
		tempPartner.appearance = UnityEngine.Random.Range(0, 100);
		if (UnityEngine.Random.Range(0, 100) <= 90)
		{
			player.partnerPersonality = BasePerson.PartnerPersonalityType.Normal;
		}
		else
		{
			player.partnerPersonality = BasePerson.PartnerPersonalityType.Crazy;
		}
	}

	public void argument(string _argumentReason)
	{
		You.instance.happiness -= 5;
		You.instance.timesArgued++;
		You.instance.partner.happiness -= 5;
		You.instance.partner.timesArgued++;
		You.instance.relationshipStability -= 10;
		EventHandler.instance.GeneralAlert(":(", "You and your partner had an argument.");
		EventHandler.instance.GenericEvent("\n" + You.instance.partner.GetFirstName() + " and I had an argument because " + _argumentReason + ".", false);
		argumentReason = _argumentReason;
		if ((You.instance.relationshipStability <= 25 && You.instance.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Crazy) || (You.instance.relationshipStability <= 10 && You.instance.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Normal))
		{
			EventHandler.instance.GenericEvent("\n" + You.instance.partner.GetFirstName() + " assaulted me because " + _argumentReason + ".", false);
			SocialHandler.instance.BeAssaulted(You.instance.partner, false, true);
		}
	}

	public void partnerLeaves()
	{
		if (player.relationshipStatus != BasePerson.RelationshipStatus.Married)
		{
			if (!argumentReason.Equals(string.Empty))
			{
				breakupReason = " because " + argumentReason;
			}
			else
			{
				breakupReason = breakupReasons[UnityEngine.Random.Range(0, breakupReasons.Length)];
			}
			EventHandler.instance.GeneralAlert("</3", player.partner.name + " broke up with you.");
			EventHandler.instance.GenericEvent("\n" + player.partner.name + " broke up with me " + breakupReason + ".", false);
			player.previousPartners.Add(player.partner);
			argumentReason = string.Empty;
			player.MakeSingle(player, false);
			PPH.LosePartner();
		}
		else
		{
			PartnerDivorce();
		}
		player.socialMediaFollowers--;
		player.happiness -= 25;
	}

	public void LeavePartnerButton()
	{
		string empty = string.Empty;
		empty = ((player.relationshipStatus != BasePerson.RelationshipStatus.Married) ? "Leave" : "Divorce");
		Dialog dialog = dialogBox.Clone();
		string title = empty + " Partner";
		string message = "Are you sure you want to " + empty.ToLower() + " " + player.partner.GetFirstName() + " ?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", YesToLeave },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool YesToLeave()
	{
		PPH.noPartnerPanel.gameObject.SetActive(true);
		youLeave();
		return true;
	}

	public void youLeave()
	{
		if (player.relationshipStatus != BasePerson.RelationshipStatus.Married)
		{
			events.GeneralAlert("</3", "You broke up with " + player.partner.name + ".");
			EventHandler.instance.GenericEvent("\nI broke up with " + player.partner.name + ".", false);
			player.previousPartners.Add(player.partner);
			player.MakeSingle(player, false);
			PPH.LosePartner();
		}
		else
		{
			Divorce();
		}
		player.socialMediaFollowers--;
		player.happiness -= 25;
	}

	public void propose()
	{
		int num = UnityEngine.Random.Range(0, 2);
		EventHandler.instance.GenericEvent("\nI proposed to " + player.partner.GetFirstName() + ".", false);
		switch (num)
		{
		case 0:
			events.GeneralAlert("Maybe Next Time", "Your marriage proposal was rejected.");
			EventHandler.instance.GenericEvent("\nMy marriage proposal was rejected.", false);
			player.happiness -= 25;
			marriageRejections++;
			ageLastProposed = player.age;
			player.relationshipStability -= 10;
			if (marriageRejections == 2 && ageLastProposed == player.age)
			{
				argument("I keep proposing");
			}
			if (marriageRejections == 3)
			{
				EventHandler.instance.GenericEvent("\nI broke up with " + player.partner.name + ".", false);
				player.MakeSingle(player, false);
				PPH.LosePartner();
			}
			break;
		case 1:
			events.GeneralAlert("Soulmates", player.partner.GetFirstName() + " accepted your marriage proposal!");
			EventHandler.instance.GenericEvent("\n" + player.partner.GetFirstName() + " accepted my marriage proposal!", false);
			player.relationshipStatus = BasePerson.RelationshipStatus.Engaged;
			player.partner.relationshipStatus = BasePerson.RelationshipStatus.Engaged;
			player.happiness += 25;
			player.relationshipStability += 10;
			PPH.ButtonCheck();
			break;
		}
	}

	public void proposedTo()
	{
		Dialog dialog = dialogBox.Clone();
		string title = "Love <3";
		string message = "Your partner, " + player.partner.GetFirstName() + " has proposed.";
		DialogActions buttons = new DialogActions
		{
			{ "Accept", acceptPropose },
			{ "Decline", declinePropose }
		};
		string focusButton = "Accept";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool acceptPropose()
	{
		if (player.partner.alive)
		{
			events.GeneralAlert("<3", "You accepted " + player.partner.GetFirstName() + "'s marriage proposal.");
			EventHandler.instance.GenericEvent("\nI accepted " + player.partner.GetFirstName() + "'s marriage proposal.", false);
			player.relationshipStatus = BasePerson.RelationshipStatus.Engaged;
			player.partner.relationshipStatus = BasePerson.RelationshipStatus.Engaged;
			player.happiness += 25;
			player.relationshipStability += 10;
			PPH.ButtonCheck();
		}
		else if (!player.partner.alive)
		{
			events.GeneralAlert("</3", "Your partner died during their proposal.");
			EventHandler.instance.GenericEvent("\n" + player.partner.GetFirstName() + " passed away during their proposal.", false);
			player.happiness -= 25;
		}
		return true;
	}

	private bool declinePropose()
	{
		EventHandler.instance.GenericEvent("\nI didn't accept " + player.partner.name + "'s marriage proposal.", false);
		player.relationshipStability -= 10;
		return true;
	}

	public void PlanWedding()
	{
		Dialog wedPlan = weddingPlanner.Clone();
		Dialog dialog = wedPlan;
		string title = "Tying the Knot";
		DialogActions buttons = new DialogActions
		{
			{
				"Get Married!",
				() => ValidateWedding(wedPlan.GetComponent<WeddingPlanner>(), wedPlan.GetComponent<WeddingPlanner>().cake, wedPlan.GetComponent<WeddingPlanner>().catering, wedPlan.GetComponent<WeddingPlanner>().entertainment, wedPlan.GetComponent<WeddingPlanner>().flowers, wedPlan.GetComponent<WeddingPlanner>().photographer, wedPlan.GetComponent<WeddingPlanner>().stationary, wedPlan.GetComponent<WeddingPlanner>().flightClass, wedPlan.GetComponent<WeddingPlanner>().honeymoonDestination, wedPlan.GetComponent<WeddingPlanner>().hotelRating, wedPlan.GetComponent<WeddingPlanner>().weddingCost)
			},
			{
				"Cancel!",
				Dialog.Close
			}
		};
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Get Married!", null, null, true, null, modalColor);
	}

	private bool ValidateWedding(WeddingPlanner weddingBook, bool cake, bool catering, bool entertainment, bool flowers, bool photographer, bool stationary, string flightClass, string honeymoon, int hotelRate, int cost)
	{
		if (!weddingBook.Validate())
		{
			return false;
		}
		if (player.bankBalance >= cost)
		{
			HaveWedding(cake, catering, entertainment, flowers, photographer, stationary, honeymoon, flightClass, hotelRate, cost);
		}
		else
		{
			MoneyHandler.instance.CantAfford(cost);
		}
		return true;
	}

	private bool HaveWedding(bool cake, bool catering, bool entertainment, bool flowers, bool photographer, bool stationary, string honeymoon, string flightClass, int hotelRate, int cost)
	{
		weddingPlanner.Hide();
		int num = player.weddings.Length;
		Array.Resize(ref player.weddings, num + 1);
		player.weddings[num].marriedTo = player.partner;
		player.weddings[num].cake = cake;
		player.weddings[num].catering = catering;
		player.weddings[num].entertainment = entertainment;
		player.weddings[num].flowers = flowers;
		player.weddings[num].photographer = photographer;
		player.weddings[num].stationary = stationary;
		CountryHandler.Country honeymoonDestination = default(CountryHandler.Country);
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (CountryHandler.instance.country[i].countryName == honeymoon)
			{
				honeymoonDestination = CountryHandler.instance.country[i];
			}
		}
		player.weddings[num].honeymoonDestination = honeymoonDestination;
		player.weddings[num].hotelRating = hotelRate;
		player.weddings[num].weddingCost = cost;
		Marriage(player.weddings[num]);
		holiday.BookHoliday(honeymoon, flightClass, player.weddings[num].hotelRating, 1250 * player.weddings[num].hotelRating, false, false, player.age, true);
		return true;
	}

	public void Marriage(Wedding wedding)
	{
		events.GeneralAlert("Happy Ever After", "You are now married to " + player.partner.name + ".");
		EventHandler.instance.GenericEvent("\nI got married to " + player.partner.name + ".", false);
		EventHandler.instance.GenericEvent("\nThe wedding cost " + wedding.weddingCost.ToString("N0") + ".", false);
		ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
		obituaryEvent.EventDescription = You.instance.GetFirstName() + " married " + You.instance.partner.fullName;
		obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
		ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
		if (player.gender == "Female")
		{
			player.fullName = player.firstName + " " + player.partner.surname;
		}
		else
		{
			player.partner.fullName = player.partner.firstName + " " + player.surname;
		}
		player.relationshipStatus = BasePerson.RelationshipStatus.Married;
		player.partner.relationshipStatus = BasePerson.RelationshipStatus.Married;
		player.bankBalance -= wedding.weddingCost;
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQBg", 100.0, (bool success) =>
			{
			});
		}
		player.relationshipStability += 25;
		PPH.ButtonCheck();
	}

	public void PartnerDivorce()
	{
		events.GeneralAlert("</3", player.partner.GetFirstName() + " filed for divorce.");
		EventHandler.instance.GenericEvent("\n" + player.partner.GetFirstName() + " filed for divorce.", false);
		player.previousPartners.Add(player.partner);
		BGDivorce();
	}

	public void Divorce()
	{
		events.GeneralAlert("</3", "You filed for divorce.");
		EventHandler.instance.GenericEvent("\nI filed for divorce.", false);
		player.previousPartners.Add(player.partner);
		ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
		obituaryEvent.EventDescription = You.instance.GetFirstName() + " divorced " + You.instance.partner.fullName;
		obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
		ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
		BGDivorce();
	}

	private void BGDivorce()
	{
		int num = UnityEngine.Random.Range(0, 9);
		if (num >= 3)
		{
			if (num >= 3 && num < 6)
			{
				long num2 = 0L;
				if (player.bankBalance > 0)
				{
					num2 = player.bankBalance / 2;
				}
				EventHandler.instance.GenericEvent("\n" + player.partner.GetFirstName() + " was entitled to " + num2.ToString("N0") + ".", false);
				player.bankBalance -= num2;
				player.partner.bankBalance += num2;
			}
			else if (num >= 6 && num < 9 && player.children.Count <= 0)
			{
			}
		}
		player.MakeSingle(player, false);
		PPH.LosePartner();
	}

	public void InvitePartner()
	{
		if (!player.livingWithPartner)
		{
			events.GeneralAlert("Roommates", "Your partner has moved in with you.");
			EventHandler.instance.GenericEvent("\n" + player.partner.GetFirstName() + " moved in with me.", false);
			player.livingWithPartner = true;
			player.happiness += 15;
			houseCheck.PanelCheck();
			player.relationshipStability += 5;
		}
		else if (player.livingWithPartner)
		{
			events.GeneralAlert(string.Empty, "Your partner is already living with you.");
		}
	}

	public void MoveBackToParents()
	{
		Dialog dialog = MoveBackToParentsDialog.Clone();
		string title = "Move Back Home";
		string message = "Do you really want to move back to your parents?\n\nThis will sell all your houses.";
		DialogActions buttons = new DialogActions
		{
			{ "Move Back", MoveToParents },
			{
				"Stay",
				Dialog.Close
			}
		};
		string focusButton = "Move Back";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool MoveToParents()
	{
		for (int i = 0; i < player.houses.Count; i++)
		{
			houseH.HouseSold(player.houses[i]);
		}
		if (player.livingWithPartner)
		{
			player.livingWithPartner = false;
		}
		events.GeneralAlert(string.Empty, "You have moved back to your parents.");
		EventHandler.instance.GenericEvent("\nI moved back to my parents.", false);
		player.movedOutOfParents = false;
		houseCheck.PanelCheck();
		return true;
	}

	private void ParentalDisapproval()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (player.father.alive && player.mother.alive)
		{
			text = "My parents do ";
		}
		else if (player.father.alive)
		{
			text = "My Father does ";
		}
		else if (player.mother.alive)
		{
			text = "My Mother does ";
		}
		if (player.partner.gender == "Male")
		{
			text2 = "he";
		}
		else if (player.partner.gender == "Female")
		{
			text2 = "she";
		}
		if (player.partner.nationality != player.nationality)
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of " + player.partner.GetFirstName() + " because " + text2 + " is not the same nationality.", false);
		}
		else if (player.partner.currentJob.annualSalary < player.currentJob.annualSalary)
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of " + player.partner.GetFirstName() + " because " + text2 + " does not earn the same money as me.", false);
		}
		else if (!player.partner.university && player.partner.age >= 18)
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of " + player.partner.GetFirstName() + " because " + text2 + " does not have a university education.", false);
		}
		else if (player.sexuality == BasePerson._sexuality.homosexual)
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of my homosexual relationship.", false);
		}
		else if (player.partner.appearance < 25)
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of " + player.partner.GetFirstName() + " because " + text2 + " is ugly.", false);
		}
		else if (player.partner.age > player.age || player.partner.age < player.age)
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of " + player.partner.GetFirstName() + " because of the age difference.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\n" + text + "not approve of " + player.partner.GetFirstName() + " because they had a bad first impression.", false);
		}
		player.happiness -= 10;
		You.instance.relationshipStability -= UnityEngine.Random.Range(5, 10);
	}

	public void AssignRandomSexuality()
	{
		string[] array = new string[3] { "homosexual", "bisexual", "heterosexual" };
		string sexuality = array[UnityEngine.Random.Range(0, array.Length)];
		setSexuality(sexuality);
		You.instance.firstLove = false;
	}

	public void AssaultPartner()
	{
		EventHandler.instance.GenericEvent("\nI assaulted my partner.", false);
		SocialHandler.instance.AssaultThem(You.instance.partner, false);
		if (UnityEngine.Random.Range(0, 3) == 0 && You.instance.partner.alive)
		{
			argument("I assaulted them");
		}
	}
}
