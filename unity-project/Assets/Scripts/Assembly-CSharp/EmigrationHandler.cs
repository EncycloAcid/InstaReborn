using UIWidgets;
using UnityEngine;

public class EmigrationHandler : MonoBehaviour
{
	public static EmigrationHandler instance;

	public Dialog emigrationDialog;

	public Dialog immigrationDialog;

	public Dialog defectDialog;

	public string immigrationCountry;

	private void Awake()
	{
		instance = this;
	}

	public void LoadEmigrationDialog()
	{
		if (You.instance.CountryLivingIn.countryName == "North Korea" && !You.instance.CountryLivingIn.allowCitizenLeave && !You.instance.enlistedMilitary)
		{
			Dialog dialog = defectDialog.Clone();
			string title = "Defector";
			string message = "You unable to leave the country. \n\n Will you try to defect to South Korea?";
			DialogActions buttons = new DialogActions
			{
				{ "Defect", defection },
				{
					"Cancel",
					Dialog.Close
				}
			};
			string focusButton = "Defect";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else if (You.instance.enlistedMilitary)
		{
			EventHandler.instance.GeneralAlert("Wait a minute, " + MilitaryHandler.instance.ranks[You.instance.currentMilitaryRank].rankName + "!", "You are not allowed to emigrate whilst enlisted in the military!");
		}
		else
		{
			Dialog emiD = emigrationDialog.Clone();
			Dialog dialog2 = emiD;
			string focusButton = "Migrate";
			DialogActions buttons = new DialogActions
			{
				{
					"Emigrate",
					() => ValidateEmigrateDestination(emiD.GetComponent<EmigrationDialog>(), emiD.GetComponent<EmigrationDialog>().emigrateDestination)
				},
				{
					"Cancel",
					Dialog.Close
				}
			};
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog2.Show(focusButton, null, buttons, "Emigrate", null, null, true, null, modalColor);
		}
	}

	private bool ValidateEmigrateDestination(EmigrationDialog emigrateD, string country)
	{
		if (!emigrateD.Validate())
		{
			return false;
		}
		emigrate(country);
		return true;
	}

	public bool emigrate(string place)
	{
		CountryHandler.Country country = default(CountryHandler.Country);
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (CountryHandler.instance.country[i].countryName == place)
			{
				country = CountryHandler.instance.country[i];
			}
		}
		bool flag = false;
		if (You.instance.fugitive && Random.Range(0, 10) <= 3)
		{
			flag = true;
		}
		if (flag)
		{
			EventHandler.instance.GenericEvent("\nI attempted to emigrate to " + country.countryName + ".", false);
			EventHandler.instance.GenericEvent("\nThe border guard recognised me, and called the police.", false);
			EventHandler.instance.GeneralAlert("Fugitive", "The border guard recognised you, and called the police.");
			PrisonHandler.instance.Arrested(You.instance, "fugitive", null);
		}
		else
		{
			FullEmigration(country);
		}
		return true;
	}

	public void FullEmigration(CountryHandler.Country country)
	{
		if (You.instance.university || You.instance.jobHistory.Count >= 5 || You.instance.currentJob.annualSalary >= Economy.Price(country.avgCountryIncome) || You.instance.netWorth >= Economy.Price(country.avgCountryIncome) * 12)
		{
			if (!You.instance.unemployed && !You.instance.retired)
			{
				JobsHandler.instance.QuitJob("I moved to a different country");
			}
			EventHandler.instance.GenericEvent("\nI emigrated to " + country.countryName + ".", false);
			You.instance.immigrant = false;
			You.instance.fugitive = false;
			ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
			obituaryEvent.EventDescription = You.instance.GetFirstName() + " emigrated to " + country.countryName;
			obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
			ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
			You.instance.previousCountry = You.instance.CountryLivingIn;
			You.instance.CountryLivingIn = country;
			You.instance.movedOutOfParents = true;
			if (You.instance.partner != null)
			{
				if (Random.Range(0, 100) <= You.instance.relationshipStability)
				{
					EventHandler.instance.GenericEvent("\nMy partner " + You.instance.partner.GetFirstName() + " came with me.", false);
					You.instance.partner.CountryLivingIn = country;
					You.instance.partner.SetUnemployed(You.instance.partner);
				}
				else
				{
					EventHandler.instance.GenericEvent("\nMy partner " + You.instance.partner.GetFirstName() + " didn't come with me.", false);
					RomanceHandler.instance.youLeave();
				}
			}
			if (You.instance.children.Count > 0)
			{
				string text = "Your children:\n";
				foreach (Person child in You.instance.children)
				{
					if (child.age < 18)
					{
						text = text + child.GetFirstName() + " is coming with you\n";
						child.CountryLivingIn = country;
					}
					else if (child.movedOutOfParents)
					{
						text = text + child.GetFirstName() + " is <b>not</b> coming with you\n";
					}
					else if (child.age >= 18 && child.currentJob.jobTitle == null && !child.movedOutOfParents)
					{
						text = text + child.GetFirstName() + " is coming with you\n";
						child.CountryLivingIn = country;
					}
					else if (child.age >= 18 && child.currentJob.jobTitle != null)
					{
						text = text + child.GetFirstName() + " is <b>not</b> coming with you\n";
					}
					else
					{
						text = text + child.GetFirstName() + " is coming with you\n";
						child.CountryLivingIn = country;
					}
				}
			}
			if (!You.instance.CountryLivingIn.allowSocialMedia && You.instance.onSocialMedia)
			{
				EventHandler.instance.GenericEvent("\nMy social media account was deactivated.", false);
				You.instance.onSocialMedia = false;
			}
			JobsHandler.instance.ConstructJobNames();
			HouseHandler.instance.HousesAvailable();
		}
		else
		{
			Dialog dialog = immigrationDialog.Clone();
			string title = "Sneaky";
			string message = "You can't emigrate to " + country.countryName + ". You have the chance to immigrate illegally. \n\n Will you try?";
			DialogActions buttons = new DialogActions
			{
				{
					"Yes",
					() => ImmigrateYes(country)
				},
				{
					"No",
					() => ImmigrateNo(country)
				}
			};
			string focusButton = "No";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
	}

	private bool ImmigrateYes(CountryHandler.Country country)
	{
		switch (Random.Range(0, 4))
		{
		case 0:
		{
			EventHandler.instance.GenericEvent("\nI immigrated to " + country.countryName + ".", false);
			Emigrate(country, true);
			MenuHandler.instance.OpenEventsPage();
			ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
			obituaryEvent.EventDescription = You.instance.GetFirstName() + " immigrated to " + country.countryName;
			obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
			ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
			break;
		}
		case 1:
			EventHandler.instance.GenericEvent("\nI was caught trying to immigrate to " + country.countryName + " and I was deported.", false);
			MenuHandler.instance.OpenEventsPage();
			break;
		case 2:
			immigrationCountry = country.countryName;
			PrisonHandler.instance.Arrested(You.instance, "immigration", string.Empty);
			break;
		case 3:
			You.instance.CountryLivingIn = country;
			You.instance.death(You.instance, "trying to cross the border");
			break;
		}
		return true;
	}

	private bool ImmigrateNo(CountryHandler.Country country)
	{
		EventHandler.instance.GenericEvent("\nI didn't immigrate to " + country.countryName + ".", false);
		return true;
	}

	public void Emigrate(CountryHandler.Country country, bool immigrated)
	{
		if (!You.instance.unemployed)
		{
			JobsHandler.instance.QuitJob("I moved to a different country");
		}
		if (!immigrated)
		{
			EventHandler.instance.GenericEvent("\nI emigrated to " + country.countryName + ".", false);
			You.instance.immigrant = false;
			You.instance.fugitive = false;
			ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
			obituaryEvent.EventDescription = You.instance.GetFirstName() + " emigrated to " + country.countryName;
			obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
			ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
		}
		if (immigrated)
		{
			You.instance.immigrant = true;
		}
		You.instance.previousCountry = You.instance.CountryLivingIn;
		You.instance.CountryLivingIn = country;
		You.instance.movedOutOfParents = true;
		if (You.instance.partner != null)
		{
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GenericEvent("\nMy partner " + You.instance.partner.GetFirstName() + " came with me.", false);
				You.instance.partner.CountryLivingIn = country;
			}
			else
			{
				EventHandler.instance.GenericEvent("\nMy partner " + You.instance.partner.GetFirstName() + " didn't come with me.", false);
				RomanceHandler.instance.youLeave();
			}
		}
		if (You.instance.children.Count > 0)
		{
			string text = "Your children:\n";
			foreach (Person child in You.instance.children)
			{
				if (child.age < 18)
				{
					text = text + child.GetFirstName() + " is coming with you\n";
					child.CountryLivingIn = country;
				}
				else if (child.movedOutOfParents)
				{
					text = text + child.GetFirstName() + " is <b>not</b> coming with you\n";
				}
				else if (child.age >= 18 && child.currentJob.jobTitle == null && !child.movedOutOfParents)
				{
					text = text + child.GetFirstName() + " is coming with you\n";
					child.CountryLivingIn = country;
				}
				else if (child.age >= 18 && child.currentJob.jobTitle != null)
				{
					text = text + child.GetFirstName() + " is <b>not</b> coming with you\n";
				}
				else
				{
					text = text + child.GetFirstName() + " is coming with you\n";
					child.CountryLivingIn = country;
				}
			}
		}
		if (!You.instance.CountryLivingIn.allowSocialMedia && You.instance.onSocialMedia)
		{
			EventHandler.instance.GenericEvent("\nMy social media account was deactivated.", false);
			You.instance.onSocialMedia = false;
		}
		JobsHandler.instance.ConstructJobNames();
		HouseHandler.instance.HousesAvailable();
	}

	private bool defection()
	{
		int num = Random.Range(0, 100);
		CountryHandler.Country country = default(CountryHandler.Country);
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (CountryHandler.instance.country[i].countryName == "South Korea")
			{
				country = CountryHandler.instance.country[i];
			}
		}
		if (num <= 100 && num > 60)
		{
			You.instance.CountryLivingIn = country;
			You.instance.death(You.instance, "trying to defect");
		}
		else if (num <= 60 && num > 20)
		{
			immigrationCountry = "South Korea";
			PrisonHandler.instance.Arrested(You.instance, "defecting", string.Empty);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI defected to " + country.countryName + ".", false);
			Emigrate(country, true);
			MenuHandler.instance.OpenEventsPage();
		}
		return true;
	}
}
