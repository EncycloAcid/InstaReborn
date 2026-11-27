using UnityEngine;
using UnityEngine.UI;

public class CurrentJobHandler : MonoBehaviour
{
	public Text companyName;

	public Text jobTitle;

	public Text annualSalary;

	public Text timeInRole;

	public Text industry;

	public Text requirements;

	public GameObject noJobPanel;

	public Text noJobText;

	public Button askForRaiseButton;

	public Button quitJobButton;

	public Button ViewCompanyButton;

	public Button CEODashboardButton;

	public Button retirementButton;

	private void OnEnable()
	{
		if (You.instance.prisoner)
		{
			HidePanel();
			noJobText.text = "You are in prison!";
		}
		else if (You.instance.unemployed)
		{
			HidePanel();
			noJobText.text = "You have no job!";
		}
		else
		{
			ShowPanel();
			CurrentJobDetails();
			ButtonCheck();
		}
		if (You.instance.retired)
		{
			noJobText.text = "You have retired";
			HidePanel();
			ButtonCheck();
		}
	}

	private void CurrentJobDetails()
	{
		companyName.text = "<b>Company Name</b> \n" + You.instance.currentJob.company.name;
		jobTitle.text = "<b>Job Title</b> \n" + You.instance.currentJob.jobTitle;
		annualSalary.text = "<b>Salary</b> \n" + You.instance.currentJob.annualSalary.ToString("N0");
		timeInRole.text = "<b>Time In Role</b> \n" + You.instance.currentJob.timeInRole.ToString("N0") + " years";
		industry.text = "<b>Job Role</b> \n" + You.instance.currentJob.role.ToString().Replace("_", " ");
		requirements.text = "<b>Role Requirements</b> \n" + You.instance.currentJob.requirements;
	}

	public void ButtonCheck()
	{
		if (!JobsHandler.instance.askedForRaiseThisYear)
		{
			askForRaiseButton.interactable = true;
		}
		quitJobButton.interactable = true;
		if (!You.instance.currentJob.normalJob)
		{
			ViewCompanyButton.interactable = true;
		}
		else
		{
			ViewCompanyButton.interactable = false;
		}
		if (You.instance.age >= 65 && !You.instance.unemployed && !You.instance.retired)
		{
			retirementButton.interactable = true;
		}
		else if (You.instance.unemployed)
		{
			askForRaiseButton.interactable = false;
			quitJobButton.interactable = false;
			ViewCompanyButton.interactable = false;
		}
		else if (You.instance.retired)
		{
			askForRaiseButton.interactable = false;
			quitJobButton.interactable = false;
			ViewCompanyButton.interactable = false;
			retirementButton.interactable = false;
		}
		if (You.instance.currentJob.internalRank == 7 && !You.instance.currentJob.normalJob)
		{
			CEODashboardButton.interactable = true;
		}
		else
		{
			CEODashboardButton.interactable = false;
		}
		if (You.instance.currentJob.jobTitle != null && You.instance.currentJob.jobTitle.Equals("Beggar"))
		{
			askForRaiseButton.interactable = false;
		}
		if (You.instance.enlistedMilitary)
		{
			quitJobButton.interactable = false;
			askForRaiseButton.interactable = false;
			ViewCompanyButton.interactable = false;
		}
	}

	public void HidePanel()
	{
		noJobText.gameObject.SetActive(true);
		companyName.gameObject.SetActive(false);
		jobTitle.gameObject.SetActive(false);
		annualSalary.gameObject.SetActive(false);
		timeInRole.gameObject.SetActive(false);
		industry.gameObject.SetActive(false);
		requirements.gameObject.SetActive(false);
		CEODashboardButton.interactable = false;
	}

	public void ShowPanel()
	{
		noJobText.gameObject.SetActive(false);
		companyName.gameObject.SetActive(true);
		jobTitle.gameObject.SetActive(true);
		annualSalary.gameObject.SetActive(true);
		timeInRole.gameObject.SetActive(true);
		industry.gameObject.SetActive(true);
		requirements.gameObject.SetActive(true);
	}
}
