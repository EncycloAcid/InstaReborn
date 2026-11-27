using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class JobPageHandler : MonoBehaviour
{
	public JobsHandler jobs;

	public ListView jobList;

	public You player;

	public Button applyJobs;

	public Button viewCompanyB;

	public Button viewJobReq;

	public Text currentSalary;

	private void OnEnable()
	{
		if (!player.prisoner)
		{
			LoadJobs();
		}
		else
		{
			jobList.Clear();
		}
		ButtonChecks();
		UpdateJobPageSalary();
	}

	private void ButtonChecks()
	{
		if (player.age >= 16 && !player.prisoner)
		{
			applyJobs.interactable = true;
			viewCompanyB.interactable = true;
			viewJobReq.interactable = true;
		}
		else
		{
			applyJobs.interactable = false;
			viewCompanyB.interactable = false;
			viewJobReq.interactable = false;
		}
	}

	private void LoadJobs()
	{
		jobList.Clear();
		for (int i = 0; i < jobs.jobs.Count; i++)
		{
			int num = jobs.jobs[i].annualSalary / 1000;
			jobList.Add(jobs.jobs[i].jobTitle + " (" + num + "k)");
		}
	}

	public void UpdateJobPageSalary()
	{
		int num = player.currentJob.annualSalary / 1000;
		currentSalary.text = "Your current salary is " + num + "k";
	}
}
