using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class PregnancyHandler : MonoBehaviour
{
	[Serializable]
	public class Pregnancy
	{
		public Person mother;

		public int agePregnant;

		public int dueDate;

		public int amountOfBabies;

		public PregnancyData ToData(List<Pair<BasePerson, PersonData>> processedPeople)
		{
			PregnancyData data = new PregnancyData();
			data = DefaultDataConverter.ToData(data, this, "mother");
			if (mother == null)
			{
				return data;
			}
			data.mother = mother.ToData(null, processedPeople);
			return data;
		}

		public void FromData(PregnancyData data, List<Pair<BasePerson, PersonData>> processedPeople)
		{
			DefaultDataConverter.FromData(data, this, "mother");
			if (data.mother != null)
			{
				if (mother == null)
				{
					GameObject gameObject = new GameObject();
					mother = gameObject.AddComponent<Person>();
				}
				mother.FromData(data.mother, processedPeople);
			}
		}
	}

	public static PregnancyHandler instance;

	public Dialog pregnancyChooser;

	public Dialog babyNamer;

	public Dialog adoptionWindow;

	public Dialog tryForBabyDialog;

	public Button tryforBabyButton;

	public Person mother;

	private void Awake()
	{
		instance = this;
	}

	public void BabyChanceCheck()
	{
		if (You.instance.partner != null && You.instance.partner.age <= 55 && You.instance.partner.age >= 14)
		{
			int num = UnityEngine.Random.Range(1, 100);
			if (num <= 7 && !You.instance.prisoner && !You.instance.partner.prisoner)
			{
				if (You.instance.transgender)
				{
					return;
				}
				if (You.instance.sexuality == BasePerson._sexuality.heterosexual || (You.instance.sexuality == BasePerson._sexuality.bisexual && You.instance.gender == "Male" && You.instance.partner.gender == "Female") || (You.instance.sexuality == BasePerson._sexuality.bisexual && You.instance.gender == "Female" && You.instance.partner.gender == "Male"))
				{
					if (You.instance.gender == "Male")
					{
						if (!You.instance.partner.pregnant && !You.instance.partner.infertile && !You.instance.infertile)
						{
							mother = You.instance.partner;
							GetPregnant(You.instance.partner);
							You.instance.partner.pregnant = true;
						}
					}
					else if (You.instance.gender == "Female" && !You.instance.pregnant && !You.instance.partner.infertile && !You.instance.infertile)
					{
						mother = You.instance;
						GetPregnant(You.instance);
						You.instance.pregnant = true;
					}
				}
			}
		}
		if (You.instance.partner != null && You.instance.partner.pregnant)
		{
			for (int i = 0; i < You.instance.partner.pregnancies.Count; i++)
			{
				if (You.instance.partner.pregnancies[i].dueDate == You.instance.partner.age)
				{
					Birth(You.instance.partner, You.instance.partner.pregnancies[i]);
				}
			}
		}
		if (You.instance.pregnant)
		{
			for (int j = 0; j < You.instance.pregnancies.Count; j++)
			{
				if (You.instance.pregnancies[j].dueDate == You.instance.age)
				{
					Birth(You.instance, You.instance.pregnancies[j]);
				}
			}
		}
		for (int k = 0; k < You.instance.previousPartners.Count; k++)
		{
			if (!You.instance.previousPartners[k].pregnant)
			{
				continue;
			}
			for (int l = 0; l < You.instance.previousPartners[k].pregnancies.Count; l++)
			{
				if (You.instance.previousPartners[k].pregnancies[l].dueDate == You.instance.previousPartners[k].age)
				{
					Birth(You.instance.previousPartners[k], You.instance.previousPartners[k].pregnancies[l]);
				}
			}
		}
		for (int m = 0; m < You.instance.flings.Count; m++)
		{
			if (!You.instance.flings[m].pregnant)
			{
				continue;
			}
			for (int n = 0; n < You.instance.flings[m].pregnancies.Count; n++)
			{
				if (You.instance.flings[m].pregnancies[n].dueDate == You.instance.flings[m].age)
				{
					Birth(You.instance.flings[m], You.instance.flings[m].pregnancies[n]);
				}
			}
		}
	}

	public bool CanHaveBaby(Person person)
	{
		if (person.age < 14)
		{
			return false;
		}
		bool flag = true;
		if (person.age >= 65 && person.gender.Equals("Male"))
		{
			return false;
		}
		flag = true;
		if (person.age >= 55 && person.gender.Equals("Female"))
		{
			return false;
		}
		flag = true;
		if ((person.sexuality == BasePerson._sexuality.heterosexual && person.gender == "Male" && person.partner.gender == "Female") || (person.sexuality == BasePerson._sexuality.heterosexual && person.gender == "Female" && person.partner.gender == "Male"))
		{
			flag = true;
		}
		if ((person.sexuality == BasePerson._sexuality.bisexual && person.gender == "Male" && person.partner.gender == "Female") || (person.sexuality == BasePerson._sexuality.bisexual && person.gender == "Female" && person.partner.gender == "Male"))
		{
			flag = true;
		}
		if ((person.sexuality == BasePerson._sexuality.heterosexual && person.gender == "Male" && person.partner.gender == "Male") || (person.sexuality == BasePerson._sexuality.heterosexual && person.gender == "Female" && person.partner.gender == "Female"))
		{
			return false;
		}
		if ((person.sexuality == BasePerson._sexuality.bisexual && person.gender == "Male" && person.partner.gender == "Male") || (person.sexuality == BasePerson._sexuality.bisexual && person.gender == "Female" && person.partner.gender == "Female"))
		{
			return false;
		}
		if (person.sexuality == BasePerson._sexuality.homosexual)
		{
			return false;
		}
		if (person.partner.infertile || person.infertile)
		{
			return false;
		}
		if (person.pregnant)
		{
			return false;
		}
		if (person.partner.pregnant)
		{
			return false;
		}
		if (person.transgender)
		{
			return false;
		}
		return flag;
	}

	public void TryForBabyButton()
	{
		if (CanHaveBaby(You.instance))
		{
			Dialog dialog = tryForBabyDialog.Clone();
			string title = "The Mood Is Right";
			string message = "Will you have safe sex or try for a baby?";
			DialogActions buttons = new DialogActions
			{
				{ "Safe Sex", SafeSex },
				{ "Try for Baby", UnsafeSex }
			};
			string focusButton = "Yes";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			SafeSex();
		}
	}

	private bool SafeSex()
	{
		EventHandler.instance.GenericEvent("\nI had a romantic evening with " + You.instance.partner.GetFirstName() + ".", false);
		MenuHandler.instance.OpenEventsPage();
		You.instance.relationshipStability += UnityEngine.Random.Range(1, 3);
		if (UnityEngine.Random.Range(0, 6) == 0 && CanHaveBaby(You.instance))
		{
			EventHandler.instance.GenericEvent("\nThe birth control failed.", false);
			EventHandler.instance.GeneralAlert("Uh Oh!", "The birth control failed.");
			if (You.instance.gender == "Male" && !You.instance.partner.pregnant)
			{
				mother = You.instance.partner;
				GetPregnant(You.instance.partner);
			}
			else if (You.instance.gender == "Female" && !You.instance.pregnant)
			{
				mother = You.instance;
				GetPregnant(You.instance);
			}
		}
		return true;
	}

	private bool UnsafeSex()
	{
		TryForBaby();
		return true;
	}

	public void TryForBaby()
	{
		if (You.instance.partner != null && You.instance.partner.age <= 50)
		{
			if (UnityEngine.Random.Range(0, 100) > You.instance.relationshipStability)
			{
				EventHandler.instance.GeneralAlert("Pregnancy", "Your partner is not ready for a baby.");
				return;
			}
			int num = UnityEngine.Random.Range(1, 60);
			if (num < 15 && !You.instance.prisoner && !You.instance.partner.prisoner)
			{
				if (You.instance.sexuality == BasePerson._sexuality.heterosexual || (You.instance.sexuality == BasePerson._sexuality.bisexual && You.instance.gender == "Male" && You.instance.partner.gender == "Female") || (You.instance.sexuality == BasePerson._sexuality.bisexual && You.instance.gender == "Female" && You.instance.partner.gender == "Male"))
				{
					if (You.instance.gender == "Male" && !You.instance.partner.pregnant)
					{
						mother = You.instance.partner;
						GetPregnant(You.instance.partner);
					}
					else if (You.instance.gender == "Female" && !You.instance.pregnant)
					{
						mother = You.instance;
						GetPregnant(You.instance);
					}
				}
			}
			else if (You.instance.gender == "Male")
			{
				EventHandler.instance.GeneralAlert("Pregnancy", "Your partner failed to get pregnant.");
			}
			else if (You.instance.gender == "Female")
			{
				EventHandler.instance.GeneralAlert("Pregnancy", "You failed to get pregnant.");
			}
		}
		else if (You.instance.gender == "Male")
		{
			EventHandler.instance.GeneralAlert("Pregnancy", "Your partner failed to get pregnant.");
		}
		else if (You.instance.gender == "Female")
		{
			EventHandler.instance.GeneralAlert("Pregnancy", "You failed to get pregnant.");
		}
	}

	public void GetPregnant(Person person)
	{
		string text = string.Empty;
		Person pregnantPerson = null;
		if (You.instance.gender == "Female")
		{
			EventHandler.instance.GenericEvent("\nI've become pregnant.", false);
			text = "You've become pregnant.";
			pregnantPerson = You.instance;
		}
		else if (You.instance.gender == "Male")
		{
			EventHandler.instance.GenericEvent("\nMy partner, " + You.instance.partner.GetFirstName() + ", has become pregnant.", false);
			text = "Your partner, " + You.instance.partner.GetFirstName() + ", has become pregnant.";
			pregnantPerson = person;
		}
		Dialog dialog = pregnancyChooser.Clone();
		string title = "Pregnant!";
		string message = text;
		DialogActions buttons = new DialogActions
		{
			{
				"Keep",
				() => Keep(pregnantPerson)
			},
			{
				"Adopt",
				() => Adopt(pregnantPerson)
			},
			{
				"Abort",
				() => Abort(pregnantPerson)
			}
		};
		string focusButton = "Keep";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		tryforBabyButton.interactable = false;
		if (You.instance.relationshipStability >= 40)
		{
			You.instance.relationshipStability += 15;
		}
		else if (UnityEngine.Random.Range(0, 2) == 0)
		{
			You.instance.relationshipStability -= 10;
		}
		else
		{
			You.instance.relationshipStability += 10;
		}
	}

	public void GetCheatingPregnant(Person person)
	{
		string text = string.Empty;
		Person pregnantPerson = null;
		if (You.instance.gender == "Female")
		{
			EventHandler.instance.GenericEvent("\nI've become pregnant.", false);
			text = "You've become pregnant.";
			pregnantPerson = You.instance;
			mother = You.instance;
		}
		else if (You.instance.gender == "Male")
		{
			EventHandler.instance.GenericEvent("\nMy fling, " + person.GetFirstName() + ", has become pregnant.", false);
			text = "Your fling, " + person.GetFirstName() + ", has become pregnant.";
			pregnantPerson = person;
			You.instance.flings.Add(pregnantPerson);
			mother = pregnantPerson;
		}
		Dialog dialog = pregnancyChooser.Clone();
		string title = "Pregnant!";
		string message = text;
		DialogActions buttons = new DialogActions
		{
			{
				"Keep",
				() => Keep(pregnantPerson)
			},
			{
				"Adopt",
				() => Adopt(pregnantPerson)
			},
			{
				"Abort",
				() => Abort(pregnantPerson)
			}
		};
		string focusButton = "Keep";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool Abort(Person person)
	{
		int num = UnityEngine.Random.Range(0, 10);
		if (num < 3)
		{
			if (You.instance.gender == "Female")
			{
				EventHandler.instance.GeneralAlert(string.Empty, "Your partner wants to keep the baby.\n\nGo to the clinic and have your pregnancy terminated if you still wish to have an abortion.");
			}
			else if (You.instance.gender == "Male")
			{
				EventHandler.instance.GeneralAlert(string.Empty, "Your partner wants to keep the baby.");
			}
			Keep(person);
		}
		else
		{
			EventHandler.instance.GeneralAlert(string.Empty, "Your partner agrees with your choice.");
			EventHandler.instance.GenericEvent("\nWe decided to have an abortion.", false);
			tryforBabyButton.interactable = true;
			if (You.instance.gender == "Female")
			{
				You.instance.pregnant = false;
			}
			else if (You.instance.gender == "Male")
			{
				You.instance.partner.pregnant = false;
			}
		}
		return true;
	}

	private bool Adopt(Person person)
	{
		int num = UnityEngine.Random.Range(0, 10);
		if (num < 3)
		{
			EventHandler.instance.GeneralAlert(string.Empty, "Your partner wants to keep the baby.");
			Keep(person);
		}
		else
		{
			EventHandler.instance.GeneralAlert(string.Empty, "Your partner agrees with your choice.");
			EventHandler.instance.GenericEvent("\nWe decided to put the baby up for adoption once it's born.", false);
			tryforBabyButton.interactable = true;
			if (You.instance.gender == "Female")
			{
				You.instance.pregnant = false;
			}
			else if (You.instance.gender == "Male")
			{
				You.instance.partner.pregnant = false;
			}
		}
		return true;
	}

	private bool Keep(Person person)
	{
		EventHandler.instance.GenericEvent("\nWe decided to keep the child.", false);
		person.pregnant = true;
		Pregnancy pregnancy = new Pregnancy();
		pregnancy.agePregnant = person.age;
		pregnancy.dueDate = person.age + 1;
		pregnancy.mother = mother;
		if (You.instance.gender == "Male")
		{
			You.instance.mothersOfChildren.Add(mother);
		}
		int num = UnityEngine.Random.Range(1, 100);
		if (num <= 95)
		{
			pregnancy.amountOfBabies = 1;
		}
		else if (num > 95)
		{
			int num2 = UnityEngine.Random.Range(1, 100);
			if (num2 <= 70)
			{
				EventHandler.instance.GenericEvent("\nWe are having twins.", false);
				pregnancy.amountOfBabies = 2;
			}
			else if (num2 > 70 && num2 <= 90)
			{
				EventHandler.instance.GenericEvent("\nWe are having triplets.", false);
				pregnancy.amountOfBabies = 3;
			}
			else if (num2 > 90 && num2 <= 100)
			{
				EventHandler.instance.GenericEvent("\nWe are having quadruplets.", false);
				pregnancy.amountOfBabies = 4;
			}
		}
		person.pregnancies.Add(pregnancy);
		return true;
	}

	public void Birth(Person person, Pregnancy pregnancy)
	{
		person.pregnant = false;
		int num = UnityEngine.Random.Range(0, 2);
		string text = string.Empty;
		switch (num)
		{
		case 0:
			text = "Male";
			break;
		case 1:
			text = "Female";
			break;
		}
		for (int i = 0; i < pregnancy.amountOfBabies; i++)
		{
			if (person.name == "Player")
			{
				NameBaby(person, pregnancy, text, i);
				continue;
			}
			if (person == You.instance.partner)
			{
				NameBaby(person, pregnancy, text, i);
				continue;
			}
			if (You.instance.previousPartners.Contains(person))
			{
				NameBaby(person, pregnancy, text, i);
				continue;
			}
			if (You.instance.flings.Contains(person))
			{
				NameBaby(person, pregnancy, text, i);
				continue;
			}
			for (int j = 0; j < pregnancy.amountOfBabies; j++)
			{
				if (text == "Male")
				{
					GenerateBaby(string.Empty, pregnancy, person, text);
				}
				else if (text == "Female")
				{
					GenerateBaby(string.Empty, pregnancy, person, text);
				}
			}
		}
	}

	private void NameBaby(Person person, Pregnancy pregnancy, string gender, int babyNumber)
	{
		babyNumber++;
		int num = You.instance.children.Count + 1;
		Dialog babyNamerD = babyNamer.Clone();
		Dialog dialog = babyNamerD;
		string title = "Pregnant!";
		string message = "Name baby #" + num.ToString("N0") + ", it's a " + gender + "!";
		DialogActions buttons = new DialogActions { 
		{
			"Select Name",
			() => ValidateBabyName(babyNamerD.GetComponent<BabyNamerDialog>(), babyNamerD.GetComponent<BabyNamerDialog>().babyName, pregnancy, person, gender)
		} };
		string focusButton = "Select Name";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool ValidateBabyName(BabyNamerDialog babyNamer, string name, Pregnancy pregnancy, Person parent, string gender)
	{
		if (!babyNamer.Validate())
		{
			return false;
		}
		GenerateBaby(name, pregnancy, parent, gender);
		return true;
	}

	private bool GenerateBaby(string firstName, Pregnancy pregnancy, Person parent, string gender)
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.CountryLivingIn = pregnancy.mother.CountryLivingIn;
		component.countryOfBirth = pregnancy.mother.CountryLivingIn;
		if (!component.countryOfBirth.reversedName)
		{
			component.firstName = firstName;
			if (You.instance.gender == "Male")
			{
				component.surname = You.instance.surname;
			}
			else if (You.instance.partner != null)
			{
				component.surname = You.instance.partner.surname;
			}
			else
			{
				component.surname = parent.surname;
			}
			component.fullName = component.firstName + " " + component.surname;
		}
		else
		{
			if (You.instance.gender == "Male")
			{
				component.firstName = You.instance.firstName;
			}
			else if (You.instance.partner != null)
			{
				component.firstName = You.instance.partner.firstName;
			}
			else
			{
				component.firstName = firstName;
			}
			component.surname = firstName;
			component.fullName = component.firstName + " " + component.surname;
		}
		component.name = component.fullName;
		component.gender = gender;
		if (You.instance.children.Count > 0)
		{
			for (int i = 0; i < You.instance.children.Count; i++)
			{
				You.instance.children[i].siblings.Add(component);
				component.siblings.Add(You.instance.children[i]);
			}
		}
		You.instance.children.Add(component);
		component.age = 0;
		component.nationality = parent.nationality;
		component.happiness = UnityEngine.Random.Range(15, 100);
		component.StatsGeneration(component);
		component.unemployed = true;
		if (You.instance.netWorth >= 1000000)
		{
			component.wealthyFamily = true;
		}
		component.socialMediaFollowers += (int)((float)You.instance.socialMediaFollowers * 0.15f);
		if (You.instance.bands.Count > 0)
		{
			foreach (BandHandler.Artist band in You.instance.bands)
			{
				if (band.records.Count > 0)
				{
					component.baseMusicFans += (int)((float)band.amountOfFans * 0.05f);
				}
			}
		}
		if (You.instance.gender == "Female")
		{
			EventHandler.instance.GenericEvent("\nI gave birth to " + component.GetFirstName() + ".", false);
			You.instance.pregnant = false;
			component.mother = You.instance;
			component.father = You.instance.partner;
		}
		else if (You.instance.gender == "Male")
		{
			if (You.instance.partner != null)
			{
				EventHandler.instance.GenericEvent("\n" + pregnancy.mother.GetFirstName() + " gave birth to " + component.GetFirstName() + ".", false);
				You.instance.partner.pregnant = false;
				component.mother = You.instance.partner;
				component.father = You.instance;
			}
			else
			{
				EventHandler.instance.GenericEvent("\n" + component.GetFirstName() + " was born.", false);
			}
		}
		tryforBabyButton.interactable = true;
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQEw", 100.0, (bool success) =>
			{
			});
		}
		return true;
	}

	public void Adopt()
	{
		if (canAdopt())
		{
			SelectChild();
		}
		else
		{
			EventHandler.instance.GeneralAlert("Declined", "You are not eligible to adopt. \n\nYou need a personal happiness of 75 or above, and have enough bedrooms to support your children.");
		}
	}

	private bool canAdopt()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < You.instance.houses.Count; i++)
		{
			num += You.instance.houses[i].numberOfBedrooms;
		}
		for (int j = 0; j < You.instance.children.Count; j++)
		{
			if (!You.instance.children[j].movedOutOfParents)
			{
				num2++;
			}
		}
		if (((You.instance.happiness >= 75 && You.instance.houses.Count > 0) || You.instance.famous) && num2 < num)
		{
			return true;
		}
		return false;
	}

	private void SelectChild()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person adoptedChild = gameObject.GetComponent<Person>();
		adoptedChild.countryOfBirth = CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)];
		adoptedChild.CountryLivingIn = You.instance.CountryLivingIn;
		adoptedChild.AssignGender();
		adoptedChild.firstName = adoptedChild.GetName(adoptedChild.gender);
		adoptedChild.surname = You.instance.surname;
		adoptedChild.fullName = adoptedChild.firstName + " " + adoptedChild.surname;
		adoptedChild.name = adoptedChild.fullName;
		adoptedChild.age = UnityEngine.Random.Range(1, 16);
		adoptedChild.nationality = adoptedChild.countryOfBirth.nationality;
		adoptedChild.happiness = UnityEngine.Random.Range(15, 100);
		adoptedChild.StatsGeneration(adoptedChild);
		adoptedChild.unemployed = true;
		adoptedChild.adopted = true;
		string empty = string.Empty;
		empty = ((!(adoptedChild.gender == "Female")) ? "boy" : "girl");
		Dialog dialog = adoptionWindow.Clone();
		string title = "Accepted";
		string message = "You have been put forward to adopt a " + empty + " called " + adoptedChild.GetFirstName() + ", age " + adoptedChild.age + ".\n\nThey are from " + adoptedChild.countryOfBirth.countryName + ".\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Adopt",
				() => adoptChild(adoptedChild)
			},
			{
				"Leave",
				Dialog.Close
			}
		};
		string focusButton = "Adopt";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool adoptChild(Person child)
	{
		You.instance.children.Add(child);
		EventHandler.instance.GenericEvent("\nI adopted " + child.GetFirstName() + ".", false);
		if (You.instance.partner != null)
		{
			if (You.instance.relationshipStability >= 40)
			{
				You.instance.relationshipStability += 15;
			}
			else if (UnityEngine.Random.Range(0, 2) == 0)
			{
				You.instance.relationshipStability -= 10;
			}
			else
			{
				You.instance.relationshipStability += 10;
			}
		}
		return true;
	}

	public void AssignCorrectMotherToPregnancies()
	{
		for (int i = 0; i < You.instance.pregnancies.Count; i++)
		{
			if (You.instance.gender == "Male")
			{
				Person person = You.instance.pregnancies[i].mother;
				person = You.instance.mothersOfChildren[i];
				You.instance.pregnancies[i].mother = person;
			}
			else
			{
				Person person2 = You.instance.pregnancies[i].mother;
				person2 = You.instance;
				You.instance.pregnancies[i].mother = person2;
			}
		}
	}
}
