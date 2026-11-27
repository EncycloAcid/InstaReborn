using System;

[Serializable]
public class JobData
{
	public string jobTitle;

	public CompanyData company;

	public int annualSalary;

	public JobsHandler.Job.jobRequirements requirements;

	public JobsHandler.Job.Role role;

	public int timeInRole;

	public int internalRank;

	public int jobWarnings;
}
