using System;
using UIWidgets;
using UnityEngine;

public class SeasonalEvents : MonoBehaviour
{
	public static SeasonalEvents instance;

	[Header("Dates")]
	private DateTime christmasStart;

	private DateTime christmasEnd;

	[Header("Christmas Events")]
	public Dialog christmasCarolersDialog;

	public Dialog houseBurglaryChristmasDialog;

	public Dialog buildSnowmanDialog;

	public Dialog snowballFightDialog;

	public Dialog workChristmasPartyDialog;

	[Header("Halloween Events")]
	public Dialog trickOrTreatersDialog;

	[Header("New Year's Eve")]
	public Dialog newYearsEvePartyDialog;

	[Header("Valentine's Day Events")]
	public Dialog GoOnValentinesDateEventDialog;

	private void Awake()
	{
		instance = this;
	}

	public void SelectSeasonalEvent()
	{
		if (DateTime.Now.Date.ToString("dd/MM").Equals("31/10") && UnityEngine.Random.Range(0, 1) == 0 && You.instance.age >= 18 && You.instance.houses.Count > 0)
		{
			Halloween_TrickOrTreat();
		}
		if (DateTime.Now.Date.ToString("dd/MM").Equals("31/12") && UnityEngine.Random.Range(0, 1) == 0 && You.instance.age >= 18 && You.instance.age <= 65)
		{
			NewYearsEve_Party();
		}
		if (DateTime.Now.Month == 12 && DateTime.Now.Day >= 20 && DateTime.Now.Day <= 31)
		{
			switch (UnityEngine.Random.Range(0, 5))
			{
			case 0:
				if (You.instance.houses.Count > 0 && (You.instance.bankBalance > 0 || You.instance.currentJob.annualSalary >= Economy.Price(You.instance.CountryLivingIn.avgCountryIncome) || You.instance.famous))
				{
					Christmas_PresentBurglar();
				}
				break;
			case 1:
				if (You.instance.age >= 12 && You.instance.age <= 35)
				{
					Christmas_SnowballFight();
				}
				break;
			case 2:
				if (You.instance.age >= 4 && You.instance.age <= 12)
				{
					Christmas_BuildSnowman();
				}
				break;
			case 3:
				if (!You.instance.unemployed && !You.instance.retired)
				{
					Christmas_WorkParty();
				}
				break;
			case 4:
				if (You.instance.age >= 12 && You.instance.age <= 80)
				{
					Christmas_SingCarols();
				}
				break;
			}
		}
		if (DateTime.Now.Date.ToString("dd/MM").Equals("14/02") && UnityEngine.Random.Range(0, 1) == 0 && You.instance.age >= 18 && You.instance.partner != null)
		{
			Valentines_GoOnDate();
		}
	}

	private void Halloween_TrickOrTreat()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _trickOrTreater = gameObject.GetComponent<Person>();
		_trickOrTreater.age = UnityEngine.Random.Range(5, 12);
		_trickOrTreater.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nThere are Trick-or-treaters at my door.", false);
		Dialog dialog = trickOrTreatersDialog.Clone();
		string title = "Trick-or-treat!";
		string message = "There are Trick-or-treaters at your door.\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Give Candy", Halloween_GiveCandy },
			{
				"Argue",
				() => SocialHandler.instance.ArgueWithThem(_trickOrTreater)
			},
			{
				"Assault",
				() => SocialHandler.instance.AssaultThem(_trickOrTreater, false)
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Give Candy";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool Halloween_GiveCandy()
	{
		EventHandler.instance.GenericEvent("\nI gave the Trick-or-treaters some candy.", false);
		You.instance.happiness += 5;
		return true;
	}

	private void NewYearsEve_Party()
	{
		Dialog dialog = newYearsEvePartyDialog.Clone();
		string title = "New Year's Eve Party";
		string message = "You have been invited to a New Year's Eve Party.\n\nDo you want to go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => SocialHandler.instance.GoToHousePartyYes("New Year's Eve party")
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

	private void Christmas_PresentBurglar()
	{
		int stolenMoney = UnityEngine.Random.Range(0, 5000);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _burglar = gameObject.GetComponent<Person>();
		_burglar.age = UnityEngine.Random.Range(18, 50);
		_burglar.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nBurglars broke into the house to steal Christmas presents.", false);
		Dialog dialog = houseBurglaryChristmasDialog.Clone();
		string title = "The Grinch!";
		string message = "Your house has been broken into and they're stealing Christmas presents!\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Confront",
				() => SocialHandler.instance.ConfrontBurglar(_burglar, stolenMoney)
			},
			{
				"Nothing",
				() => SocialHandler.instance.DontConfrontBurglar(_burglar, stolenMoney)
			},
			{
				"Call Police",
				() => SocialHandler.instance.CallPoliceBurglar(_burglar, stolenMoney)
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void Christmas_SnowballFight()
	{
		EventHandler.instance.GenericEvent("\nI was hit by a snowball.", false);
		if (UnityEngine.Random.Range(0, 4) == 0)
		{
			DamageHandler.instance.getDamage(You.instance, 1, "BeAssaulted", "snowball fight", false, null);
		}
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _snowballThrower = gameObject.GetComponent<Person>();
		_snowballThrower.age = UnityEngine.Random.Range(18, 50);
		_snowballThrower.CompleteGeneration();
		Dialog dialog = snowballFightDialog.Clone();
		string title = "Ouch!";
		string message = "Someone has thrown a snowball at you!\n\nWhat will you throw back?";
		DialogActions buttons = new DialogActions
		{
			{
				"Snowball",
				() => Christmas_ThrowSnowballBack(_snowballThrower)
			},
			{
				"Iceball",
				() => Christmas_ThrowIceballBack(_snowballThrower)
			},
			{
				"Nothing",
				Dialog.Close
			}
		};
		string focusButton = "Snowball";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool Christmas_ThrowSnowballBack(Person snowballThrower)
	{
		EventHandler.instance.GenericEvent("\nI threw a snowball back.", false);
		if (UnityEngine.Random.Range(0, 4) == 0)
		{
			DamageHandler.instance.getDamage(snowballThrower, 1, "AssaultThem", "snowball fight", false, null);
		}
		return true;
	}

	private bool Christmas_ThrowIceballBack(Person snowballThrower)
	{
		EventHandler.instance.GenericEvent("\nI threw an iceball back.", false);
		DamageHandler.instance.getDamage(snowballThrower, 1, "AssaultThem", "snowball fight", false, null);
		return true;
	}

	private void Christmas_BuildSnowman()
	{
		Dialog dialog = buildSnowmanDialog.Clone();
		string title = "Do You Want to Build a Snowman?";
		string message = "Your parents what to build a snowman with you.\n\nWill you do it?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", Christmas_BuildSnowmanYes },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool Christmas_BuildSnowmanYes()
	{
		EventHandler.instance.GenericEvent("\nI built a snowman with my parents.", false);
		You.instance.happiness += 5;
		return true;
	}

	private void Christmas_WorkParty()
	{
		Dialog dialog = workChristmasPartyDialog.Clone();
		string title = "Work Christmas Party";
		string message = "The company you work for is having a Christmas party.\n\nDo you want to go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => SocialHandler.instance.GoToHousePartyYes("work Christmas party")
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

	private void Christmas_SingCarols()
	{
		Dialog dialog = christmasCarolersDialog.Clone();
		string title = "'Tis The Season To Be Jolly";
		string message = "You have been invited to go to people's houses and sing Christmas Carols.\n\nDo you want to go?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", Christmas_SingCarolsYes },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool Christmas_SingCarolsYes()
	{
		switch (UnityEngine.Random.Range(0, 5))
		{
		case 0:
			EventHandler.instance.GenericEvent("\nI sang Christmas Carols all evening!", true);
			You.instance.happiness += 10;
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				int num2 = UnityEngine.Random.Range(5, 150);
				You.instance.bankBalance += num2;
				EventHandler.instance.GenericEvent("\nI made " + num2.ToString("N0") + " in tips!", true);
			}
			break;
		case 1:
		{
			EventHandler.instance.GenericEvent("\nI sang Christmas Carols outside someone's house.", true);
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.age = UnityEngine.Random.Range(8, 18);
			component.CompleteGeneration();
			SocialHandler.instance.Argument(component, "sang Christmas Carols outside their house");
			break;
		}
		case 2:
			EventHandler.instance.GenericEvent("\nI sang Christmas Carols outside someone's house.", true);
			SocialHandler.instance.BeAssaulted(You.instance, false, false);
			break;
		case 3:
			EventHandler.instance.GenericEvent("\nI sang Christmas Carols outside someone's house.", true);
			PrisonHandler.instance.PoliceWarning(You.instance, "anti-social behaviour", null);
			break;
		case 4:
		{
			EventHandler.instance.GenericEvent("\nI was robbed whilst singing Christmas Carols outside someone's house.", true);
			int limbAmount = UnityEngine.Random.Range(1, 3);
			DamageHandler.instance.getDamage(You.instance, limbAmount, "BeAssaulted", "singing Christmas Carols", false, null);
			int num = UnityEngine.Random.Range(5, 150);
			You.instance.bankBalance -= num;
			EventHandler.instance.GenericEvent("\nThey stole " + num.ToString("N0") + " from me!", true);
			break;
		}
		}
		return true;
	}

	private void Valentines_GoOnDate()
	{
		string dateChoice = RomanceHandler.instance.dateLocations[UnityEngine.Random.Range(0, RomanceHandler.instance.dateLocations.Count)].ToLower();
		Dialog dialog = GoOnValentinesDateEventDialog.Clone();
		string title = "Date Night";
		string message = "Your partner wants to go for a Valentine's Day date!\n\nWill you go " + dateChoice + "?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => SocialHandler.instance.CompanyOutingYes("with my partner", dateChoice)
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
}
