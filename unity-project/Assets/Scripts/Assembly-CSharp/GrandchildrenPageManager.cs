using UIWidgets;
using UnityEngine;

public class GrandchildrenPageManager : MonoBehaviour
{
	public ListView grandchildrenList;

	private int selectedGrandchildInt;

	public Dialog grandchildDialog;

	private void OnEnable()
	{
		LoadGrandchildren();
	}

	private void LoadGrandchildren()
	{
		grandchildrenList.Clear();
		for (int i = 0; i < You.instance.grandchildren.Count; i++)
		{
			grandchildrenList.Add(You.instance.grandchildren[i].GetFirstName() + " " + You.instance.grandchildren[i].surname + " (Age " + You.instance.grandchildren[i].age.ToString("N0") + ")");
		}
	}

	public void SelectGrandchild()
	{
		selectedGrandchildInt = grandchildrenList.SelectedIndex;
	}

	public void ViewGrandchild()
	{
		if (grandchildrenList.SelectedIndex != -1)
		{
			Person person = You.instance.grandchildren[selectedGrandchildInt];
			Dialog dialog = grandchildDialog.Clone();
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
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a grandchild...");
		}
	}
}
