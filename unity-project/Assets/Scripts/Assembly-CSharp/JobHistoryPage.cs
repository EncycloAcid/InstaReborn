using System;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class JobHistoryPage : MonoBehaviour
{
	public ListView jobHistory;

	public Button viewJobHistory;

	private void Awake()
	{
		jobHistory.Start();
	}

	private void OnEnable()
	{
		if (You.instance.jobHistory.Count > 0)
		{
			viewJobHistory.interactable = true;
		}
		else
		{
			viewJobHistory.interactable = true;
		}
		if (jobHistory.DataSource.Count > 0)
		{
			jobHistory.DataSource.Clear();
		}
		JobsHandler.Job[] array = You.instance.jobHistory.ToArray();
		Array.Reverse(array);
		for (int i = 0; i < array.Length; i++)
		{
			jobHistory.DataSource.Add("<b>" + array[i].jobTitle + "</b>\n<i>" + array[i].company.name + "</i>");
		}
	}

	public void UpdateJobHistory()
	{
		if (jobHistory.DataSource.Count > 0)
		{
			jobHistory.DataSource.Clear();
		}
		JobsHandler.Job[] array = You.instance.jobHistory.ToArray();
		Array.Reverse(array);
		for (int i = 0; i < array.Length; i++)
		{
			jobHistory.DataSource.Add("<b>" + array[i].jobTitle + "</b>\n<i>" + array[i].company.name + "</i>");
		}
	}

	public void ViewJobHistoryDetails()
	{
		if (jobHistory.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a job...");
		}
		else if (jobHistory.SelectedIndex != -1)
		{
			JobsHandler.Job[] array = You.instance.jobHistory.ToArray();
			Array.Reverse(array);
			JobsHandler.Job job = array[jobHistory.SelectedIndex];
			EventHandler.instance.GeneralAlert(job.jobTitle, "<b>Company: </b>" + job.company.name + "\n\n<b>Salary: </b>" + job.annualSalary.ToString("N0") + "\n\n<b>Time In Role: </b>" + job.timeInRole.ToString("N0") + " years\n<b>Role Type: </b>" + job.role.ToString().Replace("_", " "));
		}
	}
}
