using UIWidgets;
using UnityEngine;

public class ChildrenPageManager : MonoBehaviour
{
	public You player;

	public ListView childrenList;

	public JobsHandler jobH;

	private int selectedChildInt;

	public Dialog childDialog;

	public Dialog abandonConfirmation;

	private void OnEnable()
	{
		LoadChildren();
	}

	private void LoadChildren()
	{
		childrenList.Clear();
		for (int i = 0; i < player.children.Count; i++)
		{
			childrenList.Add(player.children[i].fullName + " (Age " + player.children[i].age.ToString("N0") + ")");
		}
	}

	public void SelectChild()
	{
		selectedChildInt = childrenList.SelectedIndex;
	}

	public void ViewChild()
	{
		if (childrenList.SelectedIndex != -1)
		{
			Person person = player.children[selectedChildInt];
			Dialog dialog = childDialog.Clone();
			string title = person.fullName + " (Age " + person.age.ToString("N0") + ")";
			string message = string.Concat("<b>Personal</b>\nSex: ", person.gender, "\nSexuality: ", person.sexuality, "\nAdopted: ", person.adopted, "\nLiving with parents: ", !person.movedOutOfParents, "\n\nAlive: ", person.alive, "\n\n<b>Geographical</b>\nCountry of Birth: ", person.countryOfBirth.countryName, "\nCountry Living In: ", person.CountryLivingIn.countryName, "\n\n<b>Education</b>\nSchool: ", person.secondarySchool, "\nHigher Education: ", person.college, "\nUniversity: ", person.university, "\n\n<b>Work</b>\nJob Title: ", person.currentJob.jobTitle, " | Salary: ", person.currentJob.annualSalary.ToString("N0"), "\n\n<b>Stats</b>\nAppearance: ", person.appearance.ToString("N0"), "\nFitness: ", person.fitness.ToString("N0"), "\nIntelligence: ", person.intelligence.ToString("N0"), "\nMusical: ", person.musical.ToString("N0"), "\nPainting: ", person.painting.ToString("N0"), "\nSocial: ", person.social.ToString("N0"), "\n");
			DialogActions buttons = new DialogActions { 
			{
				"Close",
				Dialog.Close
			} };
			string focusButton = "Close";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a child...");
		}
	}

	public void KickOutChild()
	{
		if (childrenList.SelectedIndex != -1)
		{
			Person person = player.children[selectedChildInt];
			if (person.age < 12)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is too young to kick out.");
				return;
			}
			if (person.movedOutOfParents)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " does not live with you.");
				return;
			}
			if (!person.movedOutOfParents && person.CountryLivingIn.countryName != player.CountryLivingIn.countryName)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " lives in a different country, you can't kick them out.");
				return;
			}
			person.movedOutOfParents = true;
			EventHandler.instance.GeneralAlert("Harsh", "You kicked " + person.GetFirstName() + " out of the house.");
			EventHandler.instance.GenericEvent("\nI kicked " + person.GetFirstName() + " out of the house.", false);
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a child...");
		}
	}

	public void PressureChildJob()
	{
		if (childrenList.SelectedIndex != -1)
		{
			Person person = player.children[selectedChildInt];
			if (!person.alive)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is not alive.");
				return;
			}
			if (person.age < 16)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is too young to get a job.");
				return;
			}
			if (!person.unemployed)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " has a job.");
				return;
			}
			if (person.movedOutOfParents)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " does not live with you, and will not listen to you.");
				return;
			}
			if (!person.movedOutOfParents && person.CountryLivingIn.countryName != player.CountryLivingIn.countryName)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " lives in a different country, and will not listen to you.");
				return;
			}
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GeneralAlert("Still Unemployed", person.GetFirstName() + " does not want to get a job.");
				return;
			}
			int index = Random.Range(0, jobH.jobs.Count);
			person.currentJob = jobH.jobs[index];
			person.currentJob.company = jobH.companies[Random.Range(0, jobH.companies.Count)];
			person.unemployed = false;
			EventHandler.instance.GeneralAlert("Employed", person.GetFirstName() + " got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".");
			EventHandler.instance.GenericEvent("\n" + person.GetFirstName() + " got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".", false);
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a child...");
		}
	}

	public void AbandonChildDialog()
	{
		if (childrenList.SelectedIndex != -1)
		{
			Person tempChild = player.children[selectedChildInt];
			Dialog dialog = abandonConfirmation.Clone();
			string title = "Will You?";
			string message = "Are you sure you want to abandon " + tempChild.GetFirstName() + "?";
			DialogActions buttons = new DialogActions
			{
				{
					"Yes",
					() => AbandonChild(tempChild)
				},
				{
					"No",
					Dialog.Close
				}
			};
			string focusButton = "Close";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a child...");
		}
	}

	private bool AbandonChild(Person tempChild)
	{
		player.children.Remove(tempChild);
		LoadChildren();
		EventHandler.instance.GeneralAlert("Harsh", "You abandoned " + tempChild.GetFirstName() + ".");
		EventHandler.instance.GenericEvent("\nI abandoned " + tempChild.GetFirstName() + ".", false);
		return true;
	}

	public void ForceGrandchild()
	{
		if (childrenList.SelectedIndex != -1)
		{
			Person person = player.children[selectedChildInt];
			if (!person.alive)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is not alive.");
				return;
			}
			if (person.age < 16)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is too young to have a child.");
				return;
			}
			if (!person.partner)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " does not have a partner.");
				return;
			}
			if (!PregnancyHandler.instance.CanHaveBaby(person))
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " can not have a baby.");
				return;
			}
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GeneralAlert("Grandchildren 0", person.GetFirstName() + " does not want a child.");
				return;
			}
			FamilyManager.instance.ChildGetPregnant(person);
			EventHandler.instance.GeneralAlert("You're a Grandparent!", person.GetFirstName() + " is having a baby with " + person.partner.GetFirstName() + ".");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a child...");
		}
	}

	public void ForceGetPartner()
	{
		if (childrenList.SelectedIndex != -1)
		{
			Person person = player.children[selectedChildInt];
			if (!person.alive)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is not alive.");
				return;
			}
			if (person.age < 16)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " is too young to be in love.");
				return;
			}
			if (!person.hadFirstLove)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " has not decided their sexuality yet.");
				return;
			}
			if (person.partner != null)
			{
				EventHandler.instance.GeneralAlert("Try Again", person.GetFirstName() + " has a partner already.");
				return;
			}
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GeneralAlert("Single Life", person.GetFirstName() + " does not want a partner.");
				return;
			}
			FamilyManager.instance.ChildGetsRelationship(person);
			EventHandler.instance.GeneralAlert("Love", person.GetFirstName() + " is now in a relationship with " + person.partner.GetFirstName() + ".");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a child...");
		}
	}
}
