using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class JobsHandler : MonoBehaviour
{
	[Serializable]
	public struct Job
	{
		public enum jobRequirements
		{
			None = 0,
			Low = 1,
			Medium = 2,
			High = 3,
			Experienced = 4,
			Xtreme = 5,
			Education = 6,
			Science = 7,
			Graduate = 8,
			Computer = 9,
			Medical = 10,
			Transport = 11,
			Veterinarian = 12,
			Trade = 13
		}

		public enum Role
		{
			Non_Specific = 0,
			Education = 1,
			Financial_Services = 2,
			Information_Technology = 3,
			Machinery = 4,
			Management = 5,
			Manufacturing = 6,
			Medical_Practice = 7,
			Retail = 8,
			Science = 9,
			Transportation = 10,
			Military = 11
		}

		public string jobTitle;

		public Company company;

		public int annualSalary;

		public jobRequirements requirements;

		public Role role;

		public int timeInRole;

		public int internalRank;

		public int jobWarnings;

		public bool normalJob;

		public JobData ToData(List<Pair<BasePerson, PersonData>> processedPeople)
		{
			JobData data = new JobData();
			data = DefaultDataConverter.ToData(data, this, "company");
			data.company = company.ToData(processedPeople);
			return data;
		}

		public Job FromData(JobData data, List<Pair<BasePerson, PersonData>> processedPeople)
		{
			this = DefaultDataConverter.FromDataStruct(data, this, "company");
			company = company.FromData(data.company, processedPeople);
			return this;
		}
	}

	[Serializable]
	public struct RegularJob
	{
		public enum jobRequirements
		{
			None = 0,
			Low = 1,
			Medium = 2,
			High = 3,
			Experienced = 4,
			Xtreme = 5,
			Education = 6,
			Science = 7,
			Graduate = 8,
			Computer = 9,
			Medical = 10,
			Transport = 11,
			Veterinarian = 12,
			Trade = 13
		}

		public enum Role
		{
			Non_Specific = 0,
			Education = 1,
			Financial_Services = 2,
			Information_Technology = 3,
			Machinery = 4,
			Management = 5,
			Manufacturing = 6,
			Medical_Practice = 7,
			Retail = 8,
			Science = 9,
			Transportation = 10,
			Military = 11
		}

		public string jobTitle;

		public int minAnnualSalary;

		public int maxAnnualSalary;

		public jobRequirements requirements;

		public Role role;

		public int internalRank;

		public string companyName;

		public bool normalJob;

		// Optional YearHandler milestone key (jobs.txt <unlockedBy>); the job is only offered after it.
		public string unlockedBy;
	}

	[Serializable]
	public struct Company
	{
		public enum Industry
		{
			Non_Specific = 0,
			Education = 1,
			Financial_Services = 2,
			Information_Technology = 3,
			Machinery = 4,
			Manufacturing = 5,
			Marketing = 6,
			Medical_Practice = 7,
			Real_Estate = 8,
			Recruitment = 9,
			Retail = 10,
			Science = 11,
			Transportation = 12,
			Military = 13
		}

		public string name;

		public Industry industry;

		public int amountOfEmployees;

		public bool publicIPO;

		public bool privateIPO;

		public string stockTicker;

		public float sharePrice;

		public int sharesOutstanding;

		public long value;

		public Person CEO;

		public long valueBenchmark;

		public int fiveYearCheck;

		public int yearFounded;

		public bool playerOwnedBusiness;

		public string playerOwnedBusinessIndustry;

		public string playerOwnedBusinessSubIndustry;

		public long companyFans;

		public bool canCreateProduct;

		public bool canRecruit;

		public bool canSearchForInvestors;

		public bool canGetDividends;

		public CompanyData ToData(List<Pair<BasePerson, PersonData>> processedPeople)
		{
			CompanyData data = new CompanyData();
			data = DefaultDataConverter.ToData(data, this, "CEO");
			if (CEO == null)
			{
				return data;
			}
			data.CEO = CEO.ToData(null, processedPeople);
			return data;
		}

		public Company FromData(CompanyData data, List<Pair<BasePerson, PersonData>> processedPeople)
		{
			this = DefaultDataConverter.FromDataStruct(data, this, "CEO");
			if (data.CEO == null)
			{
				return this;
			}
			if (CEO == null)
			{
				GameObject gameObject = new GameObject();
				CEO = gameObject.AddComponent<Person>();
			}
			CEO.FromData(data.CEO, processedPeople);
			return this;
		}
	}

	public static JobsHandler instance;

	public TextAsset jobNamesOne;

	public TextAsset jobNamesTwo;

	public TextAsset jobNamesThree;

	public Button quitJob;

	public Button raiseButton;

	public Button viewCompanyDeets;

	public Image qual;

	public List<Job> jobs = new List<Job>();

	public TextAsset regularJobsXML;

	public List<RegularJob> regularJobs = new List<RegularJob>();

	public string[] FirstPart;

	public string[] SecondPart;

	public string[] ThirdPart;

	public ListView jobList;

	public ListView jobHistory;

	public string selectedJobName;

	private You player;

	public JobPageHandler JPH;

	public bool askedForRaiseThisYear;

	public TextAsset companyNamesOne;

	public TextAsset companyNamesTwo;

	public string[] companyFirstPart;

	public string[] companySecondPart;

	public List<Company> companies = new List<Company>();

	public TextAsset promotionTitles;

	public string[] promotionList;

	public Sprite tick;

	public Sprite cross;

	public Dialog dialogBox;

	public Dialog companyDetails;

	public Dialog jobPromotionDialog;

	public CurrentJobHandler CJH;

	[Header("CEO")]
	private Person _CEO;

	public Dialog SellCompanyD;

	public GameObject CEODashboard;

	public Dialog stockSplit;

	public Dialog reverseSplit;

	public CEODashboardController CEODC;

	public bool recruitmentDriveUsed;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player").GetComponent<You>();
		LoadJobNamesOne();
		LoadJobNamesTwo();
		LoadJobNamesThree();
		LoadCompanyNamesOne();
		LoadCompanyNamesTwo();
		LoadPromotionTitles();
		LoadRegularJobs();
	}

	public void LoadJobNamesOne()
	{
		if (jobNamesOne != null)
		{
			FirstPart = jobNamesOne.text.Split('\n');
		}
	}

	public void LoadJobNamesTwo()
	{
		if (jobNamesTwo != null)
		{
			SecondPart = jobNamesTwo.text.Split('\n');
		}
	}

	public void LoadJobNamesThree()
	{
		if (jobNamesThree != null)
		{
			ThirdPart = jobNamesThree.text.Split('\n');
		}
	}

	public void LoadPromotionTitles()
	{
		if (promotionTitles != null)
		{
			promotionList = promotionTitles.text.Split('\n');
		}
	}

	public void LoadCompanyNamesOne()
	{
		if (companyNamesOne != null)
		{
			companyFirstPart = companyNamesOne.text.Split('\n');
		}
	}

	public void LoadCompanyNamesTwo()
	{
		if (companyNamesTwo != null)
		{
			companySecondPart = companyNamesTwo.text.Split('\n');
		}
	}

	private void LoadRegularJobs()
	{
		regularJobs.Clear();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(regularJobsXML.text));
		string xpath = "//jobs/job";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			XmlNode nextSibling3 = nextSibling2.NextSibling;
			XmlNode nextSibling4 = nextSibling3.NextSibling;
			XmlNode nextSibling5 = nextSibling4.NextSibling;
			XmlNode nextSibling6 = nextSibling5.NextSibling;
			XmlNode nextSibling7 = nextSibling6.NextSibling;
			RegularJob item = new RegularJob
			{
				jobTitle = firstChild.InnerText,
				minAnnualSalary = int.Parse(nextSibling.InnerText),
				maxAnnualSalary = int.Parse(nextSibling2.InnerText),
				requirements = (RegularJob.jobRequirements)Enum.Parse(typeof(RegularJob.jobRequirements), nextSibling3.InnerText),
				role = (RegularJob.Role)Enum.Parse(typeof(RegularJob.Role), nextSibling4.InnerText),
				internalRank = int.Parse(nextSibling5.InnerText),
				companyName = nextSibling6.InnerText,
				normalJob = true,
				unlockedBy = (nextSibling7 != null) ? nextSibling7.InnerText.Trim() : string.Empty
			};
			regularJobs.Add(item);
		}
	}

	// A random listed job whose world milestone (if any) has happened, e.g. no streamers in 1985.
	private RegularJob PickAvailableRegularJob()
	{
		RegularJob job = regularJobs[UnityEngine.Random.Range(0, regularJobs.Count)];
		for (int i = 0; i < 20 && !JobAvailable(job); i++)
		{
			job = regularJobs[UnityEngine.Random.Range(0, regularJobs.Count)];
		}
		if (!JobAvailable(job))
		{
			RegularJob fallback = regularJobs.Find((RegularJob j) => JobAvailable(j));
			if (fallback.jobTitle != null)
			{
				job = fallback;
			}
		}
		return job;
	}

	private static bool JobAvailable(RegularJob job)
	{
		return YearHandler.instance == null || YearHandler.instance.IsUnlocked(job.unlockedBy);
	}

	public void GenerateJobs()
	{
		jobs.Clear();
		jobList.DataSource.Clear();
		int num = 0;
		for (int i = 0; i < 30; i++)
		{
			num = UnityEngine.Random.Range(0, 99);
			if (num <= 30)
			{
				RegularJob regularJob = default(RegularJob);
				regularJob = PickAvailableRegularJob();
				Job item = new Job
				{
					jobTitle = regularJob.jobTitle,
					annualSalary = Economy.Price(UnityEngine.Random.Range(regularJob.minAnnualSalary, regularJob.maxAnnualSalary))
				};
				if (regularJob.companyName.Equals("random"))
				{
					item.company.name = companies[UnityEngine.Random.Range(0, companies.Count)].name;
				}
				else
				{
					item.company.name = regularJob.companyName;
				}
				item.role = (Job.Role)Enum.Parse(typeof(RegularJob.Role), regularJob.role.ToString());
				item.requirements = (Job.jobRequirements)Enum.Parse(typeof(RegularJob.jobRequirements), regularJob.requirements.ToString());
				item.internalRank = regularJob.internalRank;
				item.normalJob = true;
				jobs.Add(item);
				int num2 = item.annualSalary / 1000;
				jobList.Add(item.jobTitle + " (" + num2 + "k)");
				continue;
			}
			Job item2 = default(Job);
			int index = UnityEngine.Random.Range(0, FirstPart.Length);
			int index2 = UnityEngine.Random.Range(0, SecondPart.Length);
			int index3 = UnityEngine.Random.Range(0, ThirdPart.Length);
			if (SecondPart.GetValue(index2) == FirstPart.GetValue(index))
			{
				Debug.Log("Repicking " + SecondPart.GetValue(index2));
				index2 = UnityEngine.Random.Range(0, SecondPart.Length);
				SecondPart.GetValue(index2);
			}
			if (ThirdPart.GetValue(index3) == SecondPart.GetValue(index2))
			{
				Debug.Log("Repicking " + ThirdPart.GetValue(index3));
				index3 = UnityEngine.Random.Range(0, SecondPart.Length);
				ThirdPart.GetValue(index3);
			}
			if (SecondPart.GetValue(index2).ToString().Contains("0"))
			{
				item2.jobTitle = string.Concat(FirstPart.GetValue(index), " ", ThirdPart.GetValue(index3));
			}
			else
			{
				item2.jobTitle = string.Concat(FirstPart.GetValue(index), " ", SecondPart.GetValue(index2), " ", ThirdPart.GetValue(index3));
			}
			item2.annualSalary = Economy.Price(getSalary(item2.jobTitle));
			item2.company.name = companies[UnityEngine.Random.Range(0, companies.Count)].name;
			item2.role = GetJobRole(item2.jobTitle);
			item2.requirements = GetRoleRequirements(item2.jobTitle);
			item2.internalRank = getInternalRank(item2.jobTitle);
			jobs.Add(item2);
			int num3 = item2.annualSalary / 1000;
			jobList.Add(item2.jobTitle + " (" + num3 + "k)");
		}
	}

	public void AssignParents()
	{
		for (int i = 0; i < 30; i++)
		{
			Job item = default(Job);
			int index = UnityEngine.Random.Range(0, FirstPart.Length);
			int index2 = UnityEngine.Random.Range(0, SecondPart.Length);
			int index3 = UnityEngine.Random.Range(0, ThirdPart.Length);
			if (SecondPart.GetValue(index2).ToString().Contains("0"))
			{
				item.jobTitle = string.Concat(FirstPart.GetValue(index), " ", ThirdPart.GetValue(index3));
			}
			else
			{
				item.jobTitle = string.Concat(FirstPart.GetValue(index), " ", SecondPart.GetValue(index2), " ", ThirdPart.GetValue(index3));
			}
			item.annualSalary = Economy.Price(getSalary(item.jobTitle));
			item.company.name = companies[UnityEngine.Random.Range(0, companies.Count)].name;
			item.role = GetJobRole(item.jobTitle);
			item.requirements = GetRoleRequirements(item.jobTitle);
			item.internalRank = getInternalRank(item.jobTitle);
			jobs.Add(item);
		}
		player.father.currentJob = jobs[UnityEngine.Random.Range(0, jobs.Count)];
		player.mother.currentJob = jobs[UnityEngine.Random.Range(0, jobs.Count)];
	}

	public void ConstructJobNames()
	{
		jobs.Clear();
		for (int i = 0; i < 30; i++)
		{
			Job item = default(Job);
			int index = UnityEngine.Random.Range(0, FirstPart.Length);
			int index2 = UnityEngine.Random.Range(0, SecondPart.Length);
			int index3 = UnityEngine.Random.Range(0, ThirdPart.Length);
			if (SecondPart.GetValue(index2) == FirstPart.GetValue(index))
			{
				index2 = UnityEngine.Random.Range(0, SecondPart.Length);
				SecondPart.GetValue(index2);
			}
			if (ThirdPart.GetValue(index3) == SecondPart.GetValue(index2))
			{
				index3 = UnityEngine.Random.Range(0, SecondPart.Length);
				ThirdPart.GetValue(index3);
			}
			if (SecondPart.GetValue(index2).ToString().Contains("0"))
			{
				item.jobTitle = string.Concat(FirstPart.GetValue(index), " ", ThirdPart.GetValue(index3));
			}
			else
			{
				item.jobTitle = string.Concat(FirstPart.GetValue(index), " ", SecondPart.GetValue(index2), " ", ThirdPart.GetValue(index3));
			}
			item.annualSalary = Economy.Price(getSalary(item.jobTitle));
			item.company = companies[UnityEngine.Random.Range(0, companies.Count)];
			item.role = GetJobRole(item.jobTitle);
			item.requirements = GetRoleRequirements(item.jobTitle);
			item.internalRank = getInternalRank(item.jobTitle);
			jobs.Add(item);
		}
	}

	public void ConstructCompanyNames()
	{
		companies.Clear();
		for (int i = 0; i < 30; i++)
		{
			Company company = default(Company);
			int index = UnityEngine.Random.Range(0, companyFirstPart.Length);
			int num = UnityEngine.Random.Range(0, companySecondPart.Length);
			if (companyFirstPart.GetValue(index).ToString().Contains("<randomSurname>"))
			{
				if (UnityEngine.Random.Range(0, 2) == 1)
				{
					company.name = player.CountryLivingIn.surnames[UnityEngine.Random.Range(0, player.CountryLivingIn.surnames.Count)] + " " + companySecondPart.GetValue(num);
				}
				else
				{
					company.name = player.CountryLivingIn.surnames[UnityEngine.Random.Range(0, player.CountryLivingIn.surnames.Count)] + " & Sons";
				}
			}
			else if (companyFirstPart.GetValue(index).ToString().Contains("<nationality>"))
			{
				company.name = player.CountryLivingIn.nationality + " " + companySecondPart.GetValue(num);
			}
			else
			{
				company.name = string.Concat(companyFirstPart.GetValue(index), " ", companySecondPart.GetValue(num));
				if (companyFirstPart.GetValue(index).ToString().Contains("Inst"))
				{
					company.name = string.Concat(companyFirstPart.GetValue(index), string.Empty, companySecondPart.GetValue(num));
				}
				if (companyFirstPart.GetValue(index).ToString().Contains("InstCoffee"))
				{
					company.name = "InstCoffee";
				}
			}
			company.industry = GetCompanyIndustry(companySecondPart[num]);
			if (company.name.Contains("Ltd") || company.name.Contains("Limited"))
			{
				company.amountOfEmployees = UnityEngine.Random.Range(5, 16);
				company.privateIPO = true;
				company.value = UnityEngine.Random.Range(10, 750000);
			}
			else if (company.name.Contains("Airway") || company.name.Contains("Corp") || company.name.Contains("Corporation") || company.name.Contains("Inc"))
			{
				company.amountOfEmployees = UnityEngine.Random.Range(1000, 25000);
				company = companyGoesPublic(company);
			}
			else
			{
				company.amountOfEmployees = UnityEngine.Random.Range(16, 1000);
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					company = companyGoesPublic(company);
				}
				else
				{
					company.privateIPO = true;
					company.value = UnityEngine.Random.Range(0, company.amountOfEmployees);
				}
			}
			company.CEO = CEOGenerate(company);
			company.yearFounded = UnityEngine.Random.Range(1920, YearHandler.instance.currentYear);
			if (company.name.Contains("Inst"))
			{
				company.value *= 10L;
			}
			company.playerOwnedBusiness = false;
			companies.Add(company);
		}
		if (YearHandler.instance != null)
		{
			RealCompanies.FillForYear(this, YearHandler.instance.currentYear);
			StockMarket.Reset(YearHandler.instance.currentYear); // new life: no investments yet
		}
	}

	private void MakeCompaniesUnique()
	{
		for (int i = 0; i < companies.Count; i++)
		{
			string value = companies[i].name.Split(' ')[0];
			if (companies[i].name.Contains(value))
			{
				companies.Remove(companies[i]);
			}
		}
	}

	public int getInternalRank(string keyword)
	{
		int result = 0;
		if (keyword.Contains("Team Leader"))
		{
			result = 1;
		}
		else if (keyword.Contains("Manager"))
		{
			result = 2;
		}
		else if (keyword.Contains("Director"))
		{
			result = 3;
		}
		else if (keyword.Contains("VP"))
		{
			result = 4;
		}
		else if (keyword.Contains("SVP"))
		{
			result = 5;
		}
		else if (keyword.Contains("EVP"))
		{
			result = 6;
		}
		else if (keyword.Contains("CEO"))
		{
			result = 7;
		}
		return result;
	}

	public int getSalary(string keyword)
	{
		int result = 0;
		if (keyword.Contains("Administrator"))
		{
			result = UnityEngine.Random.Range(19000, 23000);
		}
		if (keyword.Contains("Aid"))
		{
			result = UnityEngine.Random.Range(19000, 21000);
		}
		if (keyword.Contains("Agent"))
		{
			result = UnityEngine.Random.Range(14000, 23000);
		}
		if (keyword.Contains("Analyst"))
		{
			result = UnityEngine.Random.Range(35000, 50000);
		}
		if (keyword.Contains("Cashier"))
		{
			result = UnityEngine.Random.Range(10000, 12000);
		}
		if (keyword.Contains("Counselor"))
		{
			result = UnityEngine.Random.Range(30000, 40000);
		}
		if (keyword.Contains("Director"))
		{
			result = UnityEngine.Random.Range(45000, 80000);
		}
		if (keyword.Contains("Doctor"))
		{
			result = UnityEngine.Random.Range(55000, 80000);
		}
		if (keyword.Contains("Engineer"))
		{
			result = UnityEngine.Random.Range(17000, 30000);
		}
		if (keyword.Contains("Graduate"))
		{
			result = UnityEngine.Random.Range(20000, 27000);
		}
		if (keyword.Contains("Inspector"))
		{
			result = UnityEngine.Random.Range(12000, 19000);
		}
		if (keyword.Contains("Intern"))
		{
			result = UnityEngine.Random.Range(10000, 14000);
		}
		if (keyword.Contains("Manager"))
		{
			result = UnityEngine.Random.Range(27000, 35000);
		}
		if (keyword.Contains("Operator") || keyword.Contains("Controller") || keyword.Contains("Monitor"))
		{
			result = UnityEngine.Random.Range(13000, 19000);
		}
		if (keyword.Contains("Packer"))
		{
			result = UnityEngine.Random.Range(10000, 15000);
		}
		if (keyword.Contains("Practitioner"))
		{
			result = UnityEngine.Random.Range(18000, 24000);
		}
		if (keyword.Contains("Professor"))
		{
			result = UnityEngine.Random.Range(35000, 50000);
		}
		if (keyword.Contains("VP"))
		{
			result = UnityEngine.Random.Range(65000, 104000);
		}
		if (keyword.Contains("Programmer") || keyword.Contains("Developer"))
		{
			result = UnityEngine.Random.Range(42000, 62000);
		}
		if (keyword.Contains("Representative"))
		{
			result = UnityEngine.Random.Range(14000, 19000);
		}
		if (keyword.Contains("Salesperson"))
		{
			result = UnityEngine.Random.Range(35000, 45000);
		}
		if (keyword.Contains("Scientist") || keyword.Contains("Biologist"))
		{
			result = UnityEngine.Random.Range(37000, 46000);
		}
		if (keyword.Contains("Specialist"))
		{
			result = UnityEngine.Random.Range(15000, 21000);
		}
		if (keyword.Contains("Technician"))
		{
			result = UnityEngine.Random.Range(20000, 29000);
		}
		if (keyword.Contains("Teacher"))
		{
			result = UnityEngine.Random.Range(25000, 30000);
		}
		if (keyword.Contains("Team Leader"))
		{
			result = UnityEngine.Random.Range(26000, 30000);
		}
		if (keyword.Contains("Transporter"))
		{
			result = UnityEngine.Random.Range(25000, 29000);
		}
		if (keyword.Contains("Worker"))
		{
			result = UnityEngine.Random.Range(15000, 19000);
		}
		return result;
	}

	public string GetCompanyName()
	{
		int index = UnityEngine.Random.Range(0, companies.Count);
		string text = companies[index].name;
		return text.Trim();
	}

	public Job.Role GetJobRole(string keyword)
	{
		Job.Role result = Job.Role.Non_Specific;
		if (keyword.Contains("Administrator"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Aid"))
		{
			result = Job.Role.Medical_Practice;
		}
		if (keyword.Contains("Agent"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Analyst"))
		{
			result = Job.Role.Information_Technology;
		}
		if (keyword.Contains("Cashier"))
		{
			result = Job.Role.Retail;
		}
		if (keyword.Contains("Counselor"))
		{
			result = Job.Role.Medical_Practice;
		}
		if (keyword.Contains("Director"))
		{
			result = Job.Role.Management;
		}
		if (keyword.Contains("Doctor"))
		{
			result = Job.Role.Medical_Practice;
		}
		if (keyword.Contains("Engineer"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Graduate"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Inspector"))
		{
			result = Job.Role.Manufacturing;
		}
		if (keyword.Contains("Intern"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Manager"))
		{
			result = Job.Role.Management;
		}
		if (keyword.Contains("Operator") || keyword.Contains("Controller") || keyword.Contains("Monitor"))
		{
			result = Job.Role.Machinery;
		}
		if (keyword.Contains("Packer"))
		{
			result = Job.Role.Manufacturing;
		}
		if (keyword.Contains("Practitioner"))
		{
			result = Job.Role.Medical_Practice;
		}
		if (keyword.Contains("Professor"))
		{
			result = Job.Role.Education;
		}
		if (keyword.Contains("VP"))
		{
			result = Job.Role.Management;
		}
		if (keyword.Contains("Programmer") || keyword.Contains("Developer"))
		{
			result = Job.Role.Information_Technology;
		}
		if (keyword.Contains("Representative"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Salesperson"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Scientist") || keyword.Contains("Biologist"))
		{
			result = Job.Role.Science;
		}
		if (keyword.Contains("Specialist"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Technician"))
		{
			result = Job.Role.Non_Specific;
		}
		if (keyword.Contains("Teacher"))
		{
			result = Job.Role.Education;
		}
		if (keyword.Contains("Team Leader"))
		{
			result = Job.Role.Management;
		}
		if (keyword.Contains("Transporter"))
		{
			result = Job.Role.Transportation;
		}
		if (keyword.Contains("Worker"))
		{
			result = Job.Role.Non_Specific;
		}
		return result;
	}

	public Job.jobRequirements GetRoleRequirements(string keyword)
	{
		Job.jobRequirements result = Job.jobRequirements.None;
		if (keyword.Contains("Administrator"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Aid"))
		{
			result = Job.jobRequirements.Low;
		}
		if (keyword.Contains("Agent"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Analyst"))
		{
			result = Job.jobRequirements.Computer;
		}
		if (keyword.Contains("Cashier"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("CEO"))
		{
			result = Job.jobRequirements.Xtreme;
		}
		if (keyword.Contains("Counselor"))
		{
			result = Job.jobRequirements.Medium;
		}
		if (keyword.Contains("Director"))
		{
			result = Job.jobRequirements.Experienced;
		}
		if (keyword.Contains("Doctor"))
		{
			result = Job.jobRequirements.Medical;
		}
		if (keyword.Contains("Engineer"))
		{
			result = Job.jobRequirements.Medium;
		}
		if (keyword.Contains("Graduate"))
		{
			result = Job.jobRequirements.Graduate;
		}
		if (keyword.Contains("Inspector"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Intern"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Manager"))
		{
			result = Job.jobRequirements.Medium;
		}
		if (keyword.Contains("Operator") || keyword.Contains("Controller") || keyword.Contains("Monitor"))
		{
			result = Job.jobRequirements.Low;
		}
		if (keyword.Contains("Packer"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Practitioner"))
		{
			result = Job.jobRequirements.Medical;
		}
		if (keyword.Contains("Professor"))
		{
			result = Job.jobRequirements.Education;
		}
		if (keyword.Contains("VP"))
		{
			result = Job.jobRequirements.Xtreme;
		}
		if (keyword.Contains("Programmer") || keyword.Contains("Developer"))
		{
			result = Job.jobRequirements.Computer;
		}
		if (keyword.Contains("Representative"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Salesperson"))
		{
			result = Job.jobRequirements.Medium;
		}
		if (keyword.Contains("Scientist") || keyword.Contains("Biologist"))
		{
			result = Job.jobRequirements.Science;
		}
		if (keyword.Contains("Specialist"))
		{
			result = Job.jobRequirements.Low;
		}
		if (keyword.Contains("Technician"))
		{
			result = Job.jobRequirements.Low;
		}
		if (keyword.Contains("Teacher"))
		{
			result = Job.jobRequirements.Education;
		}
		if (keyword.Contains("Team Leader"))
		{
			result = Job.jobRequirements.Low;
		}
		if (keyword.Contains("Transporter"))
		{
			result = Job.jobRequirements.None;
		}
		if (keyword.Contains("Worker"))
		{
			result = Job.jobRequirements.None;
		}
		return result;
	}

	public Company.Industry GetCompanyIndustry(string keyword)
	{
		Company.Industry industry = Company.Industry.Non_Specific;
		if (keyword.Contains("Airways") || keyword.Contains("Motors") || keyword.Contains("Rail") || keyword.Contains("Mechanics"))
		{
			return Company.Industry.Transportation;
		}
		if (keyword.Contains("Finance") || keyword.Contains("Money") || keyword.Contains("Capital"))
		{
			return Company.Industry.Financial_Services;
		}
		if (keyword.Contains("Labs") || keyword.Contains("Research"))
		{
			return Company.Industry.Science;
		}
		if (keyword.Contains("Marketing"))
		{
			return Company.Industry.Marketing;
		}
		if (keyword.Contains("Real Estate"))
		{
			return Company.Industry.Real_Estate;
		}
		if (keyword.Contains("Recruitment"))
		{
			return Company.Industry.Recruitment;
		}
		if (keyword.Contains("Retail") || keyword.Contains("Supermarket") || keyword.Contains("Vape"))
		{
			return Company.Industry.Retail;
		}
		if (keyword.Contains("Steel") || keyword.Contains("Electronics"))
		{
			return Company.Industry.Manufacturing;
		}
		if (keyword.Contains("Tech") || keyword.Contains("Games") || keyword.Contains("Systems") || keyword.Contains("Digital") || keyword.Contains("Computers"))
		{
			return Company.Industry.Information_Technology;
		}
		return (Company.Industry)Enum.ToObject(typeof(Company.Industry), UnityEngine.Random.Range(0, 11));
	}

	public void SelectJob()
	{
		selectedJobName = jobList.DataSource[jobList.SelectedIndex];
		int num = selectedJobName.IndexOf("(");
		if (num > 0)
		{
			selectedJobName = selectedJobName.Substring(0, num).Trim();
		}
		qualJob();
	}

	public void qualJob()
	{
		Job job = default(Job);
		job = jobs[jobList.SelectedIndex];
		if (job.requirements == Job.jobRequirements.Transport && !player.drivingLicense)
		{
			qual.sprite = cross;
		}
		else if (EducationPlus.Qualifies(player, job) && EducationPlus.GpaRejection(job) == null)
		{
			qual.sprite = tick;
		}
		else
		{
			qual.sprite = cross;
		}
		if (job.normalJob && (job.company.name.Contains("local") || job.company.name.Contains("street corner") || job.company.name.Contains("abandoned warehouse")))
		{
			JPH.viewCompanyB.interactable = false;
		}
		else
		{
			JPH.viewCompanyB.interactable = true;
		}
	}

	public void ApplyForJob()
	{
		Job tempJob = default(Job);
		tempJob = jobs[jobList.SelectedIndex];
		int num = UnityEngine.Random.Range(0, 100);
		if (You.instance.enlistedMilitary)
		{
			EventHandler.instance.GeneralAlert("Denied", "You cannot apply for a civilian role whilst in the military!");
			return;
		}
		if (You.instance.playerOwnedBusinesses.Count > 0)
		{
			EventHandler.instance.GeneralAlert("Denied", "You cannot apply for a job as you have commitments to your own businesses!");
			return;
		}
		bool flag = false;
		if (You.instance.fugitive && UnityEngine.Random.Range(0, 10) <= 3)
		{
			flag = true;
		}
		if (jobList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a job...");
			return;
		}
		if (flag)
		{
			EventHandler.instance.GenericEvent("\nThe interviewer recognised me, and called the police.", false);
			EventHandler.instance.GeneralAlert("Fugitive", "The interviewer recognised you, and called the police.");
			PrisonHandler.instance.Arrested(You.instance, "fugitive", null);
			return;
		}
		if (!player.fitToWork)
		{
			EventHandler.instance.GeneralAlert("Health Issues", "You are not fit to work.");
			return;
		}
		if (jobList.SelectedIndex != -1 && tempJob.requirements == Job.jobRequirements.Transport && !player.drivingLicense)
		{
			EventHandler.instance.GeneralAlert("No License", "You need a driving license for this job.");
			return;
		}
		if (tempJob.requirements == Job.jobRequirements.Trade && !EducationPlus.HasTradeFor(tempJob.jobTitle))
		{
			string trade = EducationPlus.TradeForJob(tempJob.jobTitle);
			EventHandler.instance.GeneralAlert("Qualification Needed", "This job needs a " + (trade != null ? trade.ToLowerInvariant() + " " : "") + "trade qualification. Train at trade school or as an apprentice (School > Trades & Apprenticeships).");
			return;
		}
		if (EducationPlus.Qualifies(player, tempJob) && EducationPlus.GpaRejection(tempJob) != null)
		{
			EventHandler.instance.GeneralAlert("Grades Too Low", EducationPlus.GpaRejection(tempJob));
			return;
		}
		if (UnityEngine.Random.Range(0, 100) <= 3 && player.timesPicturesOfYouDrunk >= 1 && player.onSocialMedia)
		{
			EventHandler.instance.GeneralAlert("Whoops!", "The company saw your drunk pictures on social media and decided not to go ahead with an interview.");
			jobs.Remove(tempJob);
			string item = jobList.DataSource.Find((string x) => x.Contains(tempJob.jobTitle));
			jobList.DataSource.Remove(item);
			jobList.UpdateItems();
			return;
		}
		int num2 = UnityEngine.Random.Range(0, 100);
		bool gotTheJob = false;
		if (!player.unemployed && !player.retired && num2 <= 10)
		{
			if (EducationPlus.Qualifies(player, tempJob) && num >= EducationPlus.InterviewBar(tempJob))
			{
				gotTheJob = true;
			}
			findOutAboutInterview(gotTheJob);
		}
		if (EducationPlus.Qualifies(player, tempJob) && num >= EducationPlus.InterviewBar(tempJob))
		{
			jobSuccess(tempJob);
			jobs.Remove(tempJob);
			string item2 = jobList.DataSource.Find((string x) => x.Contains(tempJob.jobTitle));
			jobList.DataSource.Remove(item2);
			jobList.UpdateItems();
		}
		else
		{
			EventHandler.instance.GeneralAlert("Bad News", "You didn't get an interview.");
			jobs.Remove(tempJob);
			string item3 = jobList.DataSource.Find((string x) => x.Contains(tempJob.jobTitle));
			jobList.DataSource.Remove(item3);
			jobList.UpdateItems();
		}
	}

	public void jobSuccess(Job tempJob)
	{
		if (!player.unemployed)
		{
			player.previousJob = player.currentJob.jobTitle;
		}
		if (player.retired)
		{
			player.retired = false;
			EventHandler.instance.GenericEvent("\nI have come out of retirement.", false);
		}
		player.currentJob = tempJob;
		EventHandler.instance.GeneralAlert("Nice One", "You got the job as a " + player.currentJob.jobTitle + " at " + player.currentJob.company.name + ".");
		EventHandler.instance.GenericEvent("\nI started my new job as a " + player.currentJob.jobTitle + " at " + player.currentJob.company.name + ".", false);
		player.jobHistory.Add(tempJob);
		player.unemployed = false;
		raiseButton.interactable = true;
		quitJob.interactable = true;
		viewCompanyDeets.interactable = true;
		JPH.UpdateJobPageSalary();
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQEQ", 100.0, (bool success) =>
			{
			});
		}
		if (tempJob.company.name == "InstCoffee" && !CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQEA", 100.0, (bool success) =>
			{
			});
		}
	}

	private void findOutAboutInterview(bool gotTheJob)
	{
		EventHandler.instance.GeneralAlert("Bad News", "Your manager has found out about your job application!");
		EventHandler.instance.GenericEvent("\nMy manager found out about my job application for another role!", false);
		player.happiness -= 5;
		int num = UnityEngine.Random.Range(0, 100);
		if (num < 10)
		{
			GetFired(player, gotTheJob);
		}
	}

	public void jobPromotion(Person person)
	{
		string empty = string.Empty;
		int num = 0;
		person.currentJob.internalRank++;
		if (person.currentJob.internalRank < 7)
		{
			num = UnityEngine.Random.Range(5, 25);
			empty = person.currentJob.jobTitle.Replace(person.currentJob.jobTitle.Substring(person.currentJob.jobTitle.LastIndexOf(' ') + 1).Trim(), promotionList[person.currentJob.internalRank - 1]).Trim();
			if (person.currentJob.internalRank == 3)
			{
				empty = empty.Replace("Team", null).Trim();
			}
			person.currentJob.jobTitle = empty;
			PromoteMSG(person, num);
		}
		else if (person.currentJob.internalRank == 7 && person.currentJob.company.CEO == null)
		{
			num = 50;
			person.currentJob.jobTitle = person.currentJob.company.name + " " + promotionList[person.currentJob.internalRank - 1].Trim();
			for (int i = 0; i < companies.Count; i++)
			{
				if (companies[i].name == person.currentJob.company.name)
				{
					Company value = companies[i];
					value.CEO = person;
					companies[i] = value;
				}
			}
			if (person.name == "Player" && !CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQDQ", 100.0, (bool success) =>
				{
				});
			}
			PromoteMSG(person, num);
		}
		else
		{
			person.currentJob.internalRank--;
		}
	}

	public void jobPromotionPlayer()
	{
		int num = player.currentJob.internalRank + 1;
		string text = player.currentJob.jobTitle.Replace(player.currentJob.jobTitle.Substring(player.currentJob.jobTitle.LastIndexOf(' ') + 1).Trim(), promotionList[num - 1]).Trim();
		if (player.currentJob.internalRank == 3)
		{
			text = text.Replace("Team", null).Trim();
		}
		Dialog dialog = jobPromotionDialog.Clone();
		string title = "Promotion!";
		string message = "You have been offered a promotion! \n\nYour new job role will be <b>" + text + "</b>.";
		DialogActions buttons = new DialogActions
		{
			{ "Accept", acceptJobPromotion },
			{
				"Decline",
				Dialog.Close
			}
		};
		string focusButton = "Accept";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool acceptJobPromotion()
	{
		string empty = string.Empty;
		int num = 0;
		player.currentJob.internalRank++;
		if (player.currentJob.internalRank < 7)
		{
			num = UnityEngine.Random.Range(5, 25);
			empty = player.currentJob.jobTitle.Replace(player.currentJob.jobTitle.Substring(player.currentJob.jobTitle.LastIndexOf(' ') + 1), promotionList[player.currentJob.internalRank - 1]).Trim();
			if (player.currentJob.internalRank == 3)
			{
				empty = empty.Replace("Team", null).Trim();
			}
			player.currentJob.jobTitle = empty;
			PromoteMSG(player, num);
		}
		else if (player.currentJob.internalRank == 7 && player.currentJob.company.CEO == null)
		{
			num = 50;
			player.currentJob.jobTitle = player.currentJob.company.name + " " + promotionList[player.currentJob.internalRank - 1].Trim();
			for (int i = 0; i < companies.Count; i++)
			{
				if (companies[i].name == player.currentJob.company.name)
				{
					Company value = companies[i];
					value.CEO = player;
					companies[i] = value;
				}
			}
			if (player.name == "Player" && !CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQDQ", 100.0, (bool success) =>
				{
				});
			}
			PromoteMSG(player, num);
		}
		else
		{
			player.currentJob.internalRank--;
		}
		return true;
	}

	private void PromoteMSG(Person person, int payriseBracket)
	{
		if (person.name == "Player")
		{
			EventHandler.instance.GeneralAlert("Nice One", "You have been promoted!");
			player.previousJob = player.currentJob.jobTitle;
			EventHandler.instance.GenericEvent("\nI have been promoted to " + person.currentJob.jobTitle + ", with a payrise of " + payriseBracket + "%.", false);
		}
		person.currentJob.annualSalary += payriseBracket * person.currentJob.annualSalary / 100;
		person.currentJob.timeInRole = 0;
		person.currentJob.role = Job.Role.Management;
		person.happiness += 5;
		person.jobHistory.Add(person.currentJob);
	}

	public void AskForRaise()
	{
		int num = UnityEngine.Random.Range(0, 8);
		askedForRaiseThisYear = true;
		if (num <= 1)
		{
			if (player.currentJob.jobTitle.Contains("CEO"))
			{
				EventHandler.instance.GeneralAlert("Work Raise", "Your raise request was approved by the board of directors.");
			}
			else
			{
				EventHandler.instance.GeneralAlert("Work Raise", "Your raise request was approved by your manager.");
			}
			GetARaise();
		}
		else if (player.currentJob.jobTitle.Contains("CEO"))
		{
			EventHandler.instance.GeneralAlert("Work Raise", "Your raise request was dismissed by the board of directors.");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Work Raise", "Your raise request was dismissed by your manager.");
		}
		raiseButton.interactable = false;
	}

	private void GetARaise()
	{
		int num = UnityEngine.Random.Range(1, 5);
		EventHandler.instance.GenericEvent("\nI got a raise of " + num + "% at work.", false);
		player.currentJob.annualSalary += num * player.currentJob.annualSalary / 100;
		player.happiness += num * 2;
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQDw", 100.0, (bool success) =>
			{
			});
		}
	}

	public void QuitJobButton()
	{
		Dialog dialog = dialogBox.Clone();
		string title = "Quit Job";
		string message = "Are you sure you want to quit your job?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", YesQuitJob },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool YesQuitJob()
	{
		QuitJob("I wanted to");
		return true;
	}

	public void QuitJob(string reason)
	{
		if (!player.unemployed)
		{
			EventHandler.instance.GeneralAlert("Finally", "You quit your job.");
			player.previousJob = player.currentJob.jobTitle;
			EventHandler.instance.GenericEvent("\nI left my job working as a " + player.currentJob.jobTitle + " because " + reason + ".", false);
			player.SetUnemployed(player);
			quitJob.interactable = false;
			raiseButton.interactable = false;
			viewCompanyDeets.interactable = false;
			CJH.HidePanel();
		}
	}

	// A real company the player works for went under (RealCompanies).
	public void CompanyClosed(string companyName)
	{
		if (!player.unemployed && player.currentJob.company.name == companyName)
		{
			EventHandler.instance.GeneralAlert("Out of Business", companyName + " has gone out of business, so you've lost your job.");
			player.previousJob = player.currentJob.jobTitle;
			EventHandler.instance.GenericEvent("\nI lost my job as " + GrammarHandler.instance.AorAn(player.currentJob.jobTitle) + player.currentJob.jobTitle + " when " + companyName + " shut down.", false);
			player.SetUnemployed(player);
			quitJob.interactable = false;
			raiseButton.interactable = false;
			viewCompanyDeets.interactable = false;
			CJH.HidePanel();
		}
	}

	public void QuitJobHealth()
	{
		player.fitToWork = false;
		if (!player.unemployed && !You.instance.enlistedMilitary)
		{
			player.previousJob = player.currentJob.jobTitle;
			EventHandler.instance.GeneralAlert("Health Issues", "You are no longer fit for work due to health issues.");
			EventHandler.instance.GenericEvent("\nI left my job working as a " + player.currentJob.jobTitle + " because of my health.", false);
			player.SetUnemployed(player);
			quitJob.interactable = false;
			raiseButton.interactable = false;
			viewCompanyDeets.interactable = false;
			CJH.HidePanel();
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.MilitaryDischarge("health issues", false);
		}
	}

	public void QuitJobWashedAshore()
	{
		if (!player.unemployed)
		{
			player.previousJob = player.currentJob.jobTitle;
			EventHandler.instance.GenericEvent("\nI have lost my job as a " + player.currentJob.jobTitle + " because I'm in a different country.", false);
			player.SetUnemployed(player);
			quitJob.interactable = false;
			raiseButton.interactable = false;
			viewCompanyDeets.interactable = false;
			CJH.HidePanel();
		}
	}

	public void GetFired(Person person, bool gotTheJob)
	{
		if (person.name == "Player")
		{
			EventHandler.instance.GeneralAlert("Bad News", "You have been fired!");
			EventHandler.instance.GenericEvent("\nI was fired from my job as a " + person.currentJob.jobTitle + ".", false);
		}
		player.previousJob = player.currentJob.jobTitle;
		person.happiness -= 10;
		person.SetUnemployed(person);
		quitJob.interactable = false;
		raiseButton.interactable = false;
		viewCompanyDeets.interactable = false;
		CJH.HidePanel();
		if (!gotTheJob && player.partner != null)
		{
			if (player.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Crazy)
			{
				RomanceHandler.instance.argument("I was fired from my job");
			}
			else if (UnityEngine.Random.Range(0, 100) <= 90)
			{
				RomanceHandler.instance.argument("I was fired from my job");
			}
		}
	}

	public void yearlyJobStuff()
	{
		BoardCheckCompany();
		if (!player.unemployed && !player.retired && player.fitToWork)
		{
			UpdateJobHistory();
			jobEvents();
		}
	}

	public Company companyGoesPublic(Company _company)
	{
		_company.publicIPO = true;
		string[] array = _company.name.Split(' ');
		foreach (string text in array)
		{
			// Rebuild fix: names can contain empty words (double/leading spaces), which crashed character creation.
			if (!string.IsNullOrEmpty(text))
			{
				_company.stockTicker += text.Substring(0, 1);
			}
		}
		_company.stockTicker.ToUpper();
		int num = _company.amountOfEmployees * UnityEngine.Random.Range(1, 75);
		_company.sharesOutstanding = UnityEngine.Random.Range(num, num * 2) - num;
		if (_company.name.Contains("Inst"))
		{
			_company.sharePrice = UnityEngine.Random.Range(150f, 300f);
		}
		else
		{
			_company.sharePrice = UnityEngine.Random.Range(1f, 150f);
		}
		_company.value = _company.sharesOutstanding * (int)_company.sharePrice;
		_company.valueBenchmark = _company.value;
		_company.fiveYearCheck = 0;
		return _company;
	}

	public void jobEvents()
	{
		int num = UnityEngine.Random.Range(0, 100);
		if ((num < 15 && player.currentJob.timeInRole >= 2 && player.currentJob.internalRank < 7 && player._CVRank.Contains("Business")) || (num < 10 && player.currentJob.timeInRole >= 2 && player.currentJob.internalRank < 7 && player.currentJob.requirements == Job.jobRequirements.High) || (num < 10 && player.currentJob.timeInRole >= 2 && player.currentJob.internalRank < 7 && player.currentJob.requirements == Job.jobRequirements.Experienced) || (num < 15 && player.currentJob.timeInRole >= 2 && player.currentJob.internalRank < 7 && player.currentJob.company.name.Contains("Corp")))
		{
			if (player.social >= player.currentJob.internalRank * 10 && !You.instance.currentJob.normalJob && !You.instance.enlistedMilitary)
			{
				if (player.currentJob.internalRank < 6)
				{
					jobPromotionPlayer();
				}
				else if (player.currentJob.internalRank == 6 && player.currentJob.company.CEO == null)
				{
					jobPromotionPlayer();
				}
			}
		}
		else if (num == 13)
		{
			GetARaise();
		}
		else if (num >= 95 && !player.currentJob.jobTitle.Contains("CEO"))
		{
			RandomDrugTest();
		}
		player.socialMediaFollowers += UnityEngine.Random.Range(2, 10);
		ModernCareers.YearlyCheck(player);
	}

	public void retirementConditions()
	{
		if (player.bankBalance > 0 && ((player.gender == "Male" && player.age == player.CountryLivingIn.retirementAgeMale) || (player.gender == "Female" && player.age == player.CountryLivingIn.retirementAgeFemale)) && !player.retired && !player.unemployed)
		{
			long num = 0L;
			if (player.monthlyOutgoings > 0)
			{
				num = player.bankBalance / (player.monthlyOutgoings * 12) + player.age;
				Dialog dialog = dialogBox.Clone();
				string title = "Hard Work Pays Off!";
				string message = "You're old enough to retire.\n\nYou have enough savings to live comfortably until you're " + num.ToString("N0") + " years old.";
				DialogActions buttons = new DialogActions
				{
					{ "Retire", retire },
					{ "Keep Working", notRetire }
				};
				string focusButton = "Retire";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
			}
			else
			{
				Dialog dialog2 = dialogBox.Clone();
				string focusButton = "Hard Work Pays Off!";
				string message = "You're old enough to retire.\n\nYou do not have enough money to live comfortably.";
				DialogActions buttons = new DialogActions
				{
					{ "Retire Anyway", retire },
					{ "Keep Working", notRetire }
				};
				string title = "Retire Anyway";
				Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
				dialog2.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
			}
		}
	}

	public void retireButtonFunction()
	{
		retire();
		CJH.ButtonCheck();
		CJH.HidePanel();
		CJH.retirementButton.interactable = false;
	}

	public bool retire()
	{
		if (!player.unemployed)
		{
			QuitJob("I retired");
		}
		if (You.instance.enlistedMilitary)
		{
			MilitaryHandler.instance.MilitaryDischarge("being at the retirement age", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI decided to retire.", false);
		}
		player.retired = true;
		player.unemployed = false;
		player.happiness += 25;
		return true;
	}

	public bool notRetire()
	{
		EventHandler.instance.GenericEvent("\nI decided not to retire.", false);
		return true;
	}

	public void viewCompanyDetails()
	{
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		Dialog dialog = companyDetails.Clone();
		string title = company.name;
		DialogActions buttons = new DialogActions { 
		{
			"Close",
			Dialog.Close
		} };
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Close", null, null, true, null, modalColor);
		if (company.CEO != null)
		{
			dialog.GetComponent<CurrentCompanyDetails>().CEOName = company.CEO.fullName;
		}
		else
		{
			dialog.GetComponent<CurrentCompanyDetails>().CEOName = "No CEO";
		}
		dialog.GetComponent<CurrentCompanyDetails>().industry = company.industry.ToString();
		dialog.GetComponent<CurrentCompanyDetails>().amountEmployees = company.amountOfEmployees;
		dialog.GetComponent<CurrentCompanyDetails>().publicIPO = company.publicIPO;
		dialog.GetComponent<CurrentCompanyDetails>().stockTicker = company.stockTicker;
		dialog.GetComponent<CurrentCompanyDetails>().sharePrice = company.sharePrice;
		dialog.GetComponent<CurrentCompanyDetails>().value = company.value;
		dialog.GetComponent<CurrentCompanyDetails>().yearFounded = company.yearFounded;
	}

	public void viewJobDetails()
	{
		string empty = string.Empty;
		if (jobList.SelectedIndex != -1)
		{
			Job job = default(Job);
			job = jobs[jobList.SelectedIndex];
			empty = ((job.requirements == Job.jobRequirements.Transport) ? "a driving license" : ((job.requirements == Job.jobRequirements.None) ? "no qualifications or experience" : ((job.requirements == Job.jobRequirements.Low) ? "a secondary school education" : ((job.requirements == Job.jobRequirements.Medium) ? "a college and university education" : ((job.requirements == Job.jobRequirements.High) ? "a college and university education + 10 years of working experience" : ((job.requirements == Job.jobRequirements.Experienced) ? "a college and university education + 10 years of working experience" : ((job.requirements == Job.jobRequirements.Xtreme) ? "a college and university education + 25 years of working experience" : ((job.requirements == Job.jobRequirements.Graduate) ? "a university education" : ((job.requirements == Job.jobRequirements.Medical) ? "a medical degree" : ((job.requirements == Job.jobRequirements.Computer) ? "a computer science degree" : ((job.requirements == Job.jobRequirements.Education) ? "an education degree" : ((job.requirements == Job.jobRequirements.Science) ? "a science degree" : ((job.requirements != Job.jobRequirements.Veterinarian) ? ("a " + GetRoleRequirements(selectedJobName).ToString() + " degree") : "a veterinary degree")))))))))))));
			EventHandler.instance.GeneralAlert(selectedJobName, "This job requires " + empty + ".");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a job...");
		}
	}

	public void viewCompanyDetailsMarket()
	{
		if (jobList.SelectedIndex != -1)
		{
			Job tempJob = jobs[jobList.SelectedIndex];
			Company company = companies.Find((Company x) => x.name.Contains(tempJob.company.name));
			Dialog dialog = companyDetails.Clone();
			string title = company.name;
			DialogActions buttons = new DialogActions { 
			{
				"Close",
				Dialog.Close
			} };
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, null, buttons, "Close", null, null, true, null, modalColor);
			if (company.CEO != null)
			{
				dialog.GetComponent<CurrentCompanyDetails>().CEOName = company.CEO.fullName;
			}
			else
			{
				dialog.GetComponent<CurrentCompanyDetails>().CEOName = "No CEO";
			}
			dialog.GetComponent<CurrentCompanyDetails>().industry = company.industry.ToString();
			dialog.GetComponent<CurrentCompanyDetails>().amountEmployees = company.amountOfEmployees;
			dialog.GetComponent<CurrentCompanyDetails>().publicIPO = company.publicIPO;
			dialog.GetComponent<CurrentCompanyDetails>().stockTicker = company.stockTicker;
			dialog.GetComponent<CurrentCompanyDetails>().sharePrice = company.sharePrice;
			dialog.GetComponent<CurrentCompanyDetails>().value = company.value;
			dialog.GetComponent<CurrentCompanyDetails>().yearFounded = company.yearFounded;
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a job...");
		}
	}

	public void RandomDrugTest()
	{
		EventHandler.instance.GenericEvent("\nI had to take a drug test at work.", false);
		if (player.drugsTaken.Length > 0)
		{
			VicesHandler.Drug drug = player.drugsTaken.Last();
			if (player.age - drug.ageTaken <= 2 && drug.detectable)
			{
				EventHandler.instance.GenericEvent("\nThe drug test found " + drug.name + " in my body.", false);
				EventHandler.instance.GeneralAlert("Drug Test Results", "The drug test found " + drug.name + " in your body.");
				GetFired(player, false);
			}
			else
			{
				EventHandler.instance.GenericEvent("\nThe drug test results were clear.", false);
			}
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe drug test results were clear.", false);
		}
	}

	public void CEODeath(Person person)
	{
		if (person.currentJob.company.name == player.currentJob.company.name && person.name != "Player")
		{
			EventHandler.instance.GenericEvent("\n" + person.fullName + ", CEO of " + person.currentJob.company.name + ", has passed away from " + person.causeOfDeath + " at the age of " + person.age + ".", false);
		}
		for (int i = 0; i < companies.Count; i++)
		{
			if (companies[i].name == person.currentJob.company.name)
			{
				Company value = companies[i];
				value.CEO = null;
				companies[i] = value;
			}
		}
	}

	public void NewCEO(Person person)
	{
		if (person.currentJob.company.name == player.currentJob.company.name && person.name != "Player")
		{
			EventHandler.instance.GenericEvent("\n" + person.fullName + ", has become CEO of " + person.currentJob.company.name + ".", false);
		}
	}

	public void CEORetire(Person person)
	{
		if (person.currentJob.company.name == player.currentJob.company.name && person.name != "Player")
		{
			EventHandler.instance.GenericEvent("\n" + person.fullName + ", CEO of " + person.currentJob.company.name + ", has retired.", false);
		}
		for (int i = 0; i < companies.Count; i++)
		{
			if (companies[i].name == person.currentJob.company.name)
			{
				Company value = companies[i];
				value.CEO = null;
				companies[i] = value;
			}
		}
		person.SetUnemployed(person);
		person.retired = true;
		person.happiness += 25;
	}

	public void CEOHealthResign(Person person)
	{
		if (person.currentJob.company.name == player.currentJob.company.name && person.name != "Player")
		{
			EventHandler.instance.GenericEvent("\n" + person.fullName + " has stepped down as CEO of " + person.currentJob.company.name + " due to their health.", false);
		}
		else if (person.currentJob.company.name == player.currentJob.company.name && person.name == "Player")
		{
			EventHandler.instance.GenericEvent("\nI was forced to step down as CEO of " + person.currentJob.company.name + " because of my health.", false);
		}
		for (int i = 0; i < companies.Count; i++)
		{
			if (companies[i].name == person.currentJob.company.name)
			{
				Company value = companies[i];
				value.CEO = null;
				companies[i] = value;
			}
		}
		person.SetUnemployed(person);
	}

	private void RemoveCEO(Person person)
	{
		Company company = companies.Find((Company x) => x.CEO.fullName.Contains(person.fullName));
		company.CEO = null;
	}

	private string ResignReason(Person person)
	{
		int num = UnityEngine.Random.Range(1, 5);
		string empty = string.Empty;
		string text = string.Empty;
		if (person.name != "Player")
		{
			if (person.gender == "Male")
			{
				text = "he";
			}
			else if (person.gender == "Female")
			{
				text = "she";
			}
			if (num == 1 && person.age >= 55)
			{
				return text + " is too old";
			}
			if (num == 2 && person.crimes.Count > 0)
			{
				return text + " has a criminal record";
			}
			if (num == 3 && person.illnesses.Count > 0)
			{
				return text + " is ill";
			}
			if (num == 4)
			{
				return " of personal reasons";
			}
			return text + " is not the right person for the job";
		}
		if (num == 1 && person.age >= 55)
		{
			return "I am too old";
		}
		if (num == 2 && person.crimes.Count > 0)
		{
			return "I have a criminal record";
		}
		if (num == 3 && person.illnesses.Count > 0)
		{
			return "I am ill";
		}
		if (num == 4)
		{
			return " of personal reasons";
		}
		return text + " I am not the right person for the job";
	}

	public Person CEOGenerate(Company company)
	{
		GameObject gameObject = new GameObject();
		_CEO = gameObject.AddComponent<Person>();
		int index = UnityEngine.Random.Range(0, CountryHandler.instance.country.Count);
		_CEO.countryOfBirth = CountryHandler.instance.country[index];
		_CEO.CountryLivingIn = player.CountryLivingIn;
		switch (UnityEngine.Random.Range(0, 2))
		{
		case 0:
			_CEO.gender = "Male";
			break;
		case 1:
			_CEO.gender = "Female";
			break;
		}
		if (UnityEngine.Random.value > 0.95f && _CEO.countryOfBirth.doubleBarrel)
		{
			_CEO.firstName = _CEO.GetName(_CEO.gender) + " " + _CEO.GetName(_CEO.gender);
		}
		else
		{
			_CEO.firstName = _CEO.GetName(_CEO.gender);
		}
		if (UnityEngine.Random.value > 0.95f && _CEO.countryOfBirth.doubleBarrel)
		{
			_CEO.surname = _CEO.GetSurname() + "-" + _CEO.GetSurname();
		}
		else
		{
			_CEO.surname = _CEO.GetSurname();
		}
		if (!_CEO.countryOfBirth.reversedName)
		{
			_CEO.fullName = _CEO.firstName + " " + _CEO.surname;
		}
		else
		{
			_CEO.fullName = _CEO.surname + " " + _CEO.firstName;
		}
		gameObject.name = _CEO.fullName;
		_CEO.age = UnityEngine.Random.Range(25, 55);
		_CEO.happiness = UnityEngine.Random.Range(15, 100);
		_CEO.nationality = _CEO.countryOfBirth.nationality;
		_CEO.health = UnityEngine.Random.Range(1, 100);
		_CEO.unemployed = false;
		_CEO.currentJob.company = company;
		_CEO.currentJob.annualSalary = Economy.Price(UnityEngine.Random.Range(100000, 175000));
		_CEO.currentJob.internalRank = 7;
		_CEO.currentJob.jobTitle = company.name + " CEO";
		_CEO.currentJob.requirements = Job.jobRequirements.Xtreme;
		_CEO.currentJob.role = Job.Role.Management;
		_CEO.currentJob.timeInRole = UnityEngine.Random.Range(0, 5);
		_CEO.yearsOfExperience = _CEO.currentJob.timeInRole + _CEO.age / 5;
		for (int i = 0; i < companies.Count; i++)
		{
			if (companies[i].name == company.name)
			{
				Company value = companies[i];
				value.CEO = _CEO;
				companies[i] = value;
			}
		}
		_CEO.currentJob.company.CEO = _CEO;
		return _CEO;
	}

	public void SellCompanyDialog()
	{
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		Dialog dialog = SellCompanyD.Clone();
		string title = "Time To Sell?";
		string message = "Do you want to sell your company for " + company.value.ToString("N0") + "?";
		DialogActions buttons = new DialogActions
		{
			{
				"Keep Profit",
				() => SellCompany("Keep Profit")
			},
			{
				"Split Profit",
				() => SellCompany("Split With Employees")
			},
			{
				"Retract Sale",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool SellCompany(string sellSituation)
	{
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		EventHandler.instance.GenericEvent("\nI have sold, and stepped down as CEO of " + company.name + ".", false);
		EventHandler.instance.GenericEvent("\n" + CEOGenerate(company).fullName + " has been appointed CEO of " + company.name + " after the sale.", false);
		if (sellSituation == "Keep Profit")
		{
			if (company.value >= 0)
			{
				EventHandler.instance.GenericEvent("\nI kept all of the profit and made " + company.value.ToString("N0") + ".", false);
				player.bankBalance += company.value;
			}
			else
			{
				EventHandler.instance.GenericEvent("\nThe company was in debt so I did not make any money.", false);
			}
		}
		else if (sellSituation == "Split With Employees")
		{
			int num = 0;
			num = ((player.currentJob.company.value > 0) ? ((int)company.value / company.amountOfEmployees) : 0);
			if (company.value >= 0)
			{
				EventHandler.instance.GenericEvent("\nI split the profit with all of the employees, we made " + num.ToString("N0") + " each.", false);
				player.bankBalance += num;
				player.happiness += 25;
			}
			else
			{
				EventHandler.instance.GenericEvent("\nThe company was in debt so I did not make any money.", false);
			}
		}
		player.SetUnemployed(player);
		CJH.ButtonCheck();
		CJH.HidePanel();
		CEODashboard.SetActive(false);
		return true;
	}

	public void UpdatePlayerCompany()
	{
		for (int i = 0; i < companies.Count; i++)
		{
			if (companies[i].name == player.currentJob.company.name)
			{
				Company company = player.currentJob.company;
				company.CEO = companies[i].CEO;
				company.amountOfEmployees = companies[i].amountOfEmployees;
				company.sharesOutstanding = companies[i].sharesOutstanding;
				company.sharePrice = companies[i].sharePrice;
				company.value = companies[i].value;
				player.currentJob.company = company;
			}
		}
	}

	public void UpdateAllCompanies()
	{
		for (int i = 0; i < companies.Count; i++)
		{
			Company value = companies[i];
			if (value.amountOfEmployees <= 50)
			{
				int num = Convert.ToInt32((double)value.amountOfEmployees * 0.33);
				value.amountOfEmployees += num;
			}
			else
			{
				int num2 = Convert.ToInt32((double)value.amountOfEmployees * 0.02);
				value.amountOfEmployees = UnityEngine.Random.Range(value.amountOfEmployees - num2, value.amountOfEmployees + num2);
			}
			if (companies[i].publicIPO)
			{
				int num3 = Convert.ToInt32((double)value.sharesOutstanding * 0.01);
				if (UnityEngine.Random.Range(0, 10) <= 2)
				{
					value.sharesOutstanding -= num3 * 2;
				}
				else
				{
					value.sharesOutstanding += num3;
				}
				int num4 = Convert.ToInt32((double)value.sharePrice * 0.02);
				float num5 = 0f;
				num5 = ((UnityEngine.Random.Range(0, 2) != 0) ? (num5 + (value.sharePrice + (float)num4)) : (value.sharePrice - (float)num4));
				value.sharePrice = num5;
				value.value = companies[i].sharesOutstanding * (int)companies[i].sharePrice;
			}
			companies[i] = value;
		}
	}

	public void StockSplitDialog()
	{
		Dialog dialog = stockSplit.Clone();
		string title = "Stock Split";
		string message = "Choose your stock split.";
		DialogActions buttons = new DialogActions
		{
			{
				"2-for-1",
				() => SplitStock("2-for-1")
			},
			{
				"3-for-1",
				() => SplitStock("3-for-1")
			},
			{
				"3-for-2",
				() => SplitStock("3-for-2")
			}
		};
		string focusButton = "2-for-1";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool SplitStock(string splitSituation)
	{
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			switch (splitSituation)
			{
			case "2-for-1":
				company.sharePrice /= 2f;
				company.sharesOutstanding *= 2;
				StockMarket.OnSplit(company.name, 2f);
				break;
			case "3-for-1":
				company.sharePrice /= 3f;
				company.sharesOutstanding *= 3;
				StockMarket.OnSplit(company.name, 3f);
				break;
			case "3-for-2":
				company.sharePrice /= 1.5f;
				company.sharesOutstanding = (int)((float)company.sharesOutstanding * 1.5f);
				StockMarket.OnSplit(company.name, 1.5f);
				break;
			}
			EventHandler.instance.GeneralAlert("Approved", "The board of directors approved a " + splitSituation + " stock split.");
			EventHandler.instance.GenericEvent("\nThe board of directors approved a " + splitSituation + " stock split.", false);
			for (int num = 0; num < companies.Count; num++)
			{
				if (companies[num].name == company.name)
				{
					Company value = companies[num];
					value.sharePrice = company.sharePrice;
					value.sharesOutstanding = company.sharesOutstanding;
					companies[num] = value;
				}
			}
			CEODC.updateCompanyStats();
		}
		else
		{
			EventHandler.instance.GeneralAlert("Not Approved", "The board of directors did not approve a " + splitSituation + " stock split.");
		}
		return true;
	}

	public void ReverseSplit()
	{
		string text = "1-for-10";
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			company.sharePrice *= 2f;
			company.sharesOutstanding /= 2;
			StockMarket.OnSplit(company.name, 0.5f);
			EventHandler.instance.GeneralAlert("Approved", "The board of directors approved a " + text + " reverse stock split.");
			EventHandler.instance.GenericEvent("\nThe board of directors approved a " + text + " reverse stock split.", false);
			for (int num = 0; num < companies.Count; num++)
			{
				if (companies[num].name == company.name)
				{
					Company value = companies[num];
					value.sharePrice = company.sharePrice;
					value.sharesOutstanding = company.sharesOutstanding;
					companies[num] = value;
				}
			}
			CEODC.updateCompanyStats();
		}
		else
		{
			EventHandler.instance.GeneralAlert("Not Approved", "The board of directors did not approve a " + text + " reverse stock split.");
		}
	}

	public void CEOGoPublic()
	{
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			for (int num = 0; num < companies.Count; num++)
			{
				if (companies[num].name == company.name)
				{
					Company company2 = companies[num];
					company2 = companyGoesPublic(company2);
					companies[num] = company2;
				}
			}
			company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
			EventHandler.instance.GeneralAlert("Approved", "The board of directors approved an IPO. \n\nYou now run a public company under the stock ticker " + company.stockTicker + ".");
			EventHandler.instance.GenericEvent("\nThe board of directors approved an IPO.", false);
			EventHandler.instance.GenericEvent("\n" + company.name + " has gone public with the stock ticker " + company.stockTicker + ".", false);
			CEODC.updateCompanyStats();
		}
		else
		{
			EventHandler.instance.GeneralAlert("Not Approved", "The board of directors did not approve an IPO.");
		}
	}

	public void BoardCheckCompany()
	{
		for (int i = 0; i < companies.Count; i++)
		{
			Company value = companies[i];
			recruitmentDriveUsed = false;
			value.fiveYearCheck++;
			if (value.fiveYearCheck > 5)
			{
				value.fiveYearCheck = 0;
				if (value.value < value.valueBenchmark && !You.instance.currentJob.company.playerOwnedBusiness)
				{
					if (value.CEO != null && value.CEO.currentJob.company.name == player.currentJob.company.name && value.CEO == player)
					{
						EventHandler.instance.GenericEvent("\nI was forced to step down as CEO of " + player.currentJob.company.name + " because I failed to keep the value of the company in line with the board's expectations.", false);
						GetFired(player, false);
					}
					else if (value.CEO != null && value.name == player.currentJob.company.name)
					{
						EventHandler.instance.GenericEvent("\n" + value.CEO.fullName + ", CEO of " + value.CEO.currentJob.company.name + ", was forced to step down due to failing to keep the value of the company in line with the board's expectations.", false);
					}
					if (value.CEO != null)
					{
						value.CEO.SetUnemployed(value.CEO);
						value.CEO = null;
					}
					value.valueBenchmark = (long)UnityEngine.Random.Range(value.value, value.valueBenchmark);
				}
				else
				{
					value.valueBenchmark = (long)UnityEngine.Random.Range(value.valueBenchmark, value.value);
				}
			}
			companies[i] = value;
		}
	}

	public void CEO_RecruitmentDrive()
	{
		Company company = companies.Find((Company x) => x.name.Contains(player.currentJob.company.name));
		int num = 0;
		for (int num2 = 0; num2 < companies.Count; num2++)
		{
			if (companies[num2].name == company.name)
			{
				Company value = companies[num2];
				num = (int)((float)value.amountOfEmployees * 0.1f);
				value.amountOfEmployees += (int)((float)value.amountOfEmployees * 0.1f);
				value.sharePrice -= (int)(value.sharePrice * 0.05f);
				companies[num2] = value;
			}
		}
		EventHandler.instance.GenericEvent("\nWe hired " + num.ToString("N0") + " staff.", false);
		EventHandler.instance.GeneralAlert("Recruitment", "You hired " + num.ToString("N0") + " staff.");
		recruitmentDriveUsed = true;
		CEODC.updateCompanyStats();
	}

	public void GameLoadCEOCheck(Person person)
	{
		for (int i = 0; i < companies.Count; i++)
		{
			if (companies[i].name == person.currentJob.company.name)
			{
				if (You.instance.currentJob.internalRank < 7)
				{
					Company value = companies[i];
					value.CEO = null;
					companies[i] = value;
				}
				else
				{
					Company value2 = companies[i];
					value2.CEO = You.instance;
					companies[i] = value2;
				}
			}
		}
	}

	private void UpdateJobHistory()
	{
		Job job = You.instance.jobHistory.Last();
		job = You.instance.currentJob;
		You.instance.jobHistory[You.instance.jobHistory.Count - 1] = job;
	}

	public void ReceiveJobWarning(string warningReason)
	{
		EventHandler.instance.GeneralAlert(":(", "You received a warning from your employer.");
		EventHandler.instance.GenericEvent("\nI received a warning from my employer because " + warningReason + ".", false);
		You.instance.currentJob.jobWarnings++;
		if (You.instance.currentJob.jobWarnings >= 3)
		{
			GetFired(You.instance, false);
		}
	}
}
