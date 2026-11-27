using UIWidgets;
using UnityEngine;

public class SiblingPageManager : MonoBehaviour
{
	public ListView siblingList;

	private int selectedSiblingInt;

	public Dialog siblingDialog;

	private void OnEnable()
	{
		LoadSiblings();
	}

	private void LoadSiblings()
	{
		siblingList.Clear();
		for (int i = 0; i < You.instance.siblings.Count; i++)
		{
			siblingList.Add(You.instance.siblings[i].GetFirstName() + " " + You.instance.siblings[i].surname + " (Age " + You.instance.siblings[i].age.ToString("N0") + ")");
		}
	}

	public void SelectSibling()
	{
		selectedSiblingInt = siblingList.SelectedIndex;
	}

	public void ViewSibling()
	{
		if (siblingList.SelectedIndex != -1)
		{
			Person person = You.instance.siblings[selectedSiblingInt];
			Dialog dialog = siblingDialog.Clone();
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
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a sibling...");
		}
	}
}
