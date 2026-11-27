using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;

public class FamilyManager : MonoBehaviour
{
	public static FamilyManager instance;

	public Person newChildPartner;

	public List<Person> grandchildrenToBeBorn = new List<Person>();

	private int grandchildProbability = 20;

	public Dialog familyFuneralDialog;

	private void Awake()
	{
		instance = this;
	}

	public void familyEvents()
	{
		ChildHaveBaby();
		int num = Random.Range(0, 7);
		if (num == 0 && You.instance.children.Count > 0)
		{
			childMoveOut();
		}
		else if (num == 1 && You.instance.children.Count > 0)
		{
			Person person = You.instance.children[Random.Range(0, You.instance.children.Count)];
			if (person.age >= 10 && person.alive && person.hadFirstLove && person.partner == null)
			{
				ChildGetsRelationship(person);
			}
		}
		else if (num == 2 && You.instance.children.Count > 0)
		{
			Person person2 = You.instance.children[Random.Range(0, You.instance.children.Count)];
			if (person2.age >= 10 && person2.alive && !person2.hadFirstLove)
			{
				AssignChildSexuality(person2);
			}
		}
		else if (num == 3 && You.instance.children.Count > 0)
		{
			Person person3 = You.instance.children[Random.Range(0, You.instance.children.Count)];
			if (person3.alive && person3.partner != null)
			{
				ChildBreaksUpRelationship(person3);
			}
		}
		foreach (Person child in You.instance.children)
		{
			if (!child.drivingLicense && child.CountryLivingIn.drivingAge == child.age)
			{
				TakeDrivingTest(child);
				return;
			}
		}
		if (You.instance.children.Count > 0 && Random.Range(0, 75) <= grandchildProbability)
		{
			Person person4 = You.instance.children[Random.Range(0, You.instance.children.Count)];
			if (person4.alive && person4.partner != null && (person4.sexuality == BasePerson._sexuality.heterosexual || (person4.sexuality == BasePerson._sexuality.bisexual && person4.gender == "Male" && person4.partner.gender == "Female") || (person4.sexuality == BasePerson._sexuality.bisexual && person4.gender == "Female" && person4.partner.gender == "Male")) && person4.age >= 12 && person4.age <= 50)
			{
				ChildGetPregnant(person4);
			}
		}
	}

	private void childMoveOut()
	{
		foreach (Person child in You.instance.children)
		{
			if (child.age >= 18 && child.currentJob.jobTitle != null && !child.movedOutOfParents && child.alive)
			{
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\n" + child.GetFirstName() + " has moved out.", false);
				}
				child.movedOutOfParents = true;
				break;
			}
		}
	}

	public void inheritance(string relation)
	{
		int num = 0;
		if (Random.Range(0, 100) <= 75)
		{
			num = Random.Range(0, 150000);
		}
		if (SettingsHandler.instance.familyNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\nI was left " + num.ToString("N0") + " from my " + relation + ".", false);
		}
		You.instance.bankBalance += num;
	}

	public void ChildGetsRelationship(Person child)
	{
		generateChildPartner(child);
		child.partner = newChildPartner;
		child.relationshipStatus = BasePerson.RelationshipStatus.Taken;
		if (SettingsHandler.instance.familyNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + child.GetFirstName() + " is in a relationship with " + child.partner.GetFirstName() + ".", false);
		}
	}

	private void ChildBreaksUpRelationship(Person child)
	{
		if (SettingsHandler.instance.familyNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + child.GetFirstName() + " has broken up with " + child.partner.GetFirstName() + ".", false);
		}
		child.partner = null;
		child.relationshipStatus = BasePerson.RelationshipStatus.Single;
	}

	public void generateChildPartner(Person child)
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		newChildPartner = gameObject.GetComponent<Person>();
		if (Random.Range(0, 100) < 90)
		{
			newChildPartner.countryOfBirth = child.CountryLivingIn;
		}
		else
		{
			int index = Random.Range(0, CountryHandler.instance.country.Count);
			newChildPartner.countryOfBirth = CountryHandler.instance.country[index];
		}
		newChildPartner.nationality = newChildPartner.countryOfBirth.nationality;
		if (child.sexuality == BasePerson._sexuality.heterosexual)
		{
			if (child.gender == "Male")
			{
				newChildPartner.gender = "Female";
			}
			else if (child.gender == "Female")
			{
				newChildPartner.gender = "Male";
			}
		}
		else if (child.sexuality == BasePerson._sexuality.bisexual)
		{
			switch (Random.Range(0, 2))
			{
			case 0:
				newChildPartner.gender = "Male";
				break;
			case 1:
				newChildPartner.gender = "Female";
				break;
			}
		}
		else if (child.sexuality == BasePerson._sexuality.homosexual)
		{
			if (child.gender == "Male")
			{
				newChildPartner.gender = "Male";
			}
			else if (child.gender == "Female")
			{
				newChildPartner.gender = "Female";
			}
		}
		if (Random.value > 0.95f && newChildPartner.countryOfBirth.doubleBarrel)
		{
			newChildPartner.firstName = newChildPartner.GetName(newChildPartner.gender) + " " + newChildPartner.GetName(newChildPartner.gender);
		}
		else
		{
			newChildPartner.firstName = newChildPartner.GetName(newChildPartner.gender);
		}
		if (Random.value > 0.95f && newChildPartner.countryOfBirth.doubleBarrel)
		{
			newChildPartner.surname = newChildPartner.GetSurname() + "-" + newChildPartner.GetSurname();
		}
		else
		{
			newChildPartner.surname = newChildPartner.GetSurname();
		}
		if (!newChildPartner.countryOfBirth.reversedName)
		{
			newChildPartner.firstName = newChildPartner.GetName(newChildPartner.gender);
			newChildPartner.surname = newChildPartner.GetSurname();
			newChildPartner.fullName = newChildPartner.firstName + " " + newChildPartner.surname;
		}
		else
		{
			newChildPartner.firstName = newChildPartner.GetSurname();
			newChildPartner.surname = newChildPartner.GetName(newChildPartner.gender);
			newChildPartner.fullName = newChildPartner.firstName + " " + newChildPartner.surname;
		}
		gameObject.name = newChildPartner.fullName;
		if (child.age > 50)
		{
			newChildPartner.age = Random.Range(child.age - 5, child.age + 5);
		}
		else if (child.age < 20)
		{
			newChildPartner.age = Random.Range(child.age - 2, child.age + 2);
		}
		else
		{
			newChildPartner.age = Random.Range(child.age / 2 + 7, child.age * 2 - 7);
		}
		newChildPartner.happiness = Random.Range(15, 100);
		newChildPartner.CountryLivingIn = child.CountryLivingIn;
		newChildPartner.health = Random.Range(1, 100);
		newChildPartner.unemployed = true;
		newChildPartner.appearance = Random.Range(0, 100);
		if (Random.Range(0, 100) <= 90)
		{
			child.partnerPersonality = BasePerson.PartnerPersonalityType.Normal;
		}
		else
		{
			child.partnerPersonality = BasePerson.PartnerPersonalityType.Crazy;
		}
	}

	private void AssignChildSexuality(Person child)
	{
		int num = Random.Range(0, 100);
		if (num <= 70)
		{
			child.sexuality = BasePerson._sexuality.heterosexual;
		}
		else
		{
			child.sexuality = (BasePerson._sexuality)Random.Range(1, 3);
		}
		child.hadFirstLove = true;
		if (SettingsHandler.instance.familyNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + child.GetFirstName() + " is " + child.sexuality.ToString() + ".", false);
		}
	}

	public void ChildGetPregnant(Person child)
	{
		if (SettingsHandler.instance.familyNofitications.isOn)
		{
			EventHandler.instance.GenericEvent("\n" + child.GetFirstName() + " is having a baby with " + child.partner.GetFirstName() + ".", false);
		}
		child.pregnant = true;
		grandchildrenToBeBorn.Add(child);
	}

	private void ChildHaveBaby()
	{
		foreach (Person item in grandchildrenToBeBorn)
		{
			Person person = null;
			Person person2 = null;
			if (item.gender == "Male")
			{
				person2 = item;
				person = item.partner;
			}
			else
			{
				person2 = item.partner;
				person = item;
			}
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.AssignGender();
			component.CountryLivingIn = person.CountryLivingIn;
			component.countryOfBirth = person.CountryLivingIn;
			if (!component.countryOfBirth.reversedName)
			{
				component.firstName = component.GetName(component.gender);
				if (item.gender == "Male")
				{
					component.surname = item.surname;
				}
				else if (item.partner != null)
				{
					component.surname = item.partner.surname;
				}
				else
				{
					component.surname = person.surname;
				}
				component.fullName = component.firstName + " " + component.surname;
			}
			else
			{
				if (item.gender == "Male")
				{
					component.firstName = item.firstName;
				}
				else if (item.partner != null)
				{
					component.firstName = item.partner.firstName;
				}
				else
				{
					component.firstName = component.GetName(component.gender);
				}
				component.surname = component.GetName(component.gender.ToLower());
				component.fullName = component.firstName + " " + component.surname;
			}
			component.name = component.fullName;
			component.age = 0;
			component.nationality = person.nationality;
			component.happiness = Random.Range(15, 100);
			component.StatsGeneration(component);
			component.unemployed = true;
			component.father = person2;
			component.mother = person;
			You.instance.grandchildren.Add(component);
			item.children.Add(component);
			if (SettingsHandler.instance.familyNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\nMy grandchild, " + component.GetFirstName() + ", has been born. The parents are " + item.GetFirstName() + " and " + item.partner.GetFirstName() + ".", false);
			}
			item.pregnant = false;
		}
		grandchildrenToBeBorn.Clear();
	}

	private void TakeDrivingTest(Person person)
	{
		int num = Random.Range(0, 99);
		if (num >= 60)
		{
			if (SettingsHandler.instance.familyNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\n" + person.GetFirstName() + " passed their driving test.", false);
			}
			person.drivingLicense = true;
			person.happiness += 2;
		}
		else
		{
			if (SettingsHandler.instance.familyNofitications.isOn)
			{
				EventHandler.instance.GenericEvent("\n" + person.GetFirstName() + " failed their driving test.", false);
			}
			person.happiness -= 5;
		}
	}

	public void FamilyMemberFuneral(Person familyMember, string relation)
	{
		if (!You.instance.prisoner)
		{
			FuneralDisplayDialog(familyMember, relation);
		}
		else if (You.instance.prisoner && !You.instance.crimes.Last().canAppeal)
		{
			EventHandler.instance.GenericEvent("\nThe " + PrisonHandler.instance.prisonLocation + " denied my attendance to the funeral of my " + relation + ", " + familyMember.GetFirstName() + ".", false);
		}
		else
		{
			FuneralDisplayDialog(familyMember, relation);
		}
	}

	private void FuneralDisplayDialog(Person familyMember, string relation)
	{
		Dialog dialog = familyFuneralDialog.Clone();
		string title = "Sorry For Your Loss";
		string message = "Your " + relation + ", " + familyMember.firstName + ", has died.\n\nWill you go to their funeral?";
		DialogActions buttons = new DialogActions
		{
			{
				"Go",
				() => GoToFuneral(familyMember, relation)
			},
			{
				"Don't Go",
				() => DontGoToFuneral(familyMember, relation)
			}
		};
		string focusButton = "Go";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GoToFuneral(Person familyMember, string relation)
	{
		EventHandler.instance.GenericEvent("\nI went to my " + relation + "'s funeral.", false);
		if (familyMember == You.instance.mother)
		{
			inheritance("Mother");
		}
		else if (familyMember == You.instance.father)
		{
			inheritance("Father");
		}
		You.instance.happiness += 15;
		return true;
	}

	private bool DontGoToFuneral(Person familyMember, string relation)
	{
		EventHandler.instance.GenericEvent("\nI did not go to my " + relation + "'s funeral.", false);
		int num = Random.Range(0, 99);
		if (familyMember == You.instance.mother)
		{
			if (num <= 25)
			{
				inheritance("Mother");
			}
			else
			{
				EventHandler.instance.GenericEvent("\nI did not receive any inheritance because I did not attend the funeral.", false);
				You.instance.happiness -= 20;
			}
		}
		else if (familyMember == You.instance.father)
		{
			if (num <= 25)
			{
				inheritance("Father");
			}
			else
			{
				EventHandler.instance.GenericEvent("\nI did not receive any inheritance because I did not attend the funeral.", false);
				You.instance.happiness -= 20;
			}
		}
		You.instance.happiness -= 5;
		return true;
	}
}
