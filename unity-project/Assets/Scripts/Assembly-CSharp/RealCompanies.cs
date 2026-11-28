using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

// Real companies (Resources/RealCompanies/real_companies.txt) mixed into each life's company list
// alongside the game's generated ones, so jobs can be at Google, Tesco or Toyota. Era-correct: a
// company only appears once it's been founded, is private until its IPO year (with its real ticker
// after that), takes its new name after a rename and disappears when it went under. As the years pass
// those moments show up in the events log. CEOs are still the game's generated characters.
public static class RealCompanies
{
	private class Entry
	{
		public string name;
		public string ticker;
		public JobsHandler.Company.Industry industry;
		public int founded;
		public int ipo;
		public int closed;
		public string size;
		public int renameYear;
		public string renamedTo;

		public bool ExistsIn(int year)
		{
			return founded <= year && (closed == 0 || year < closed);
		}

		public string NameIn(int year)
		{
			return renameYear > 0 && year >= renameYear ? renamedTo : name;
		}

		public bool Matches(string companyName)
		{
			return companyName == name || (renamedTo != null && companyName == renamedTo);
		}
	}

	// How many real companies join a new life's list (the game generates 30 fictional ones).
	private const int PerLife = 22;

	private static List<Entry> entries;

	private static List<Entry> Entries
	{
		get
		{
			if (entries == null)
			{
				entries = Load();
			}
			return entries;
		}
	}

	// New life (or a loaded save): replace any real companies in the list with a fresh,
	// era-correct selection for this year.
	public static void FillForYear(JobsHandler jobs, int year)
	{
		if (jobs == null)
		{
			return;
		}
		jobs.companies.RemoveAll((JobsHandler.Company c) => !c.playerOwnedBusiness && Find(c.name) != null);
		List<Entry> alive = Entries.FindAll((Entry e) => e.ExistsIn(year));
		for (int i = alive.Count - 1; i > 0; i--)
		{
			int j = UnityEngine.Random.Range(0, i + 1);
			Entry tmp = alive[i];
			alive[i] = alive[j];
			alive[j] = tmp;
		}
		for (int i = 0; i < alive.Count && i < PerLife; i++)
		{
			jobs.companies.Add(Build(jobs, alive[i], year));
		}
	}

	// Called once per in-game year (YearHandler.YearUnlocker).
	public static void YearlyUpdate(JobsHandler jobs, int year)
	{
		if (jobs == null || EventHandler.instance == null)
		{
			return;
		}
		foreach (Entry e in Entries)
		{
			int index = jobs.companies.FindIndex((JobsHandler.Company c) => !c.playerOwnedBusiness && e.Matches(c.name));
			if (e.founded == year && index < 0)
			{
				jobs.companies.Add(Build(jobs, e, year));
				EventHandler.instance.GenericEvent("\nA new company called " + e.name + " has been founded.", false);
				continue;
			}
			if (index < 0)
			{
				continue;
			}
			JobsHandler.Company company = jobs.companies[index];
			if (e.closed == year)
			{
				jobs.companies.RemoveAt(index);
				EventHandler.instance.GenericEvent("\n" + company.name + " has gone out of business.", false);
				StockMarket.OnCompanyClosed(company.name);
				if (WorksAt(company.name))
				{
					jobs.CompanyClosed(company.name);
				}
				continue;
			}
			if (e.ipo == year && !company.publicIPO)
			{
				MakePublic(ref company, e);
				jobs.companies[index] = company;
				EventHandler.instance.GenericEvent("\n" + company.name + " has gone public on the stock market as " + e.ticker + ".", false);
			}
			if (e.renameYear == year && company.name != e.renamedTo)
			{
				string old = company.name;
				company.name = e.renamedTo;
				jobs.companies[index] = company;
				if (WorksAt(old))
				{
					You.instance.currentJob.company.name = e.renamedTo;
				}
				EventHandler.instance.GenericEvent("\n" + old + " has renamed itself " + e.renamedTo + ".", false);
				StockMarket.OnCompanyRenamed(old, e.renamedTo);
			}
		}
	}

	private static bool WorksAt(string companyName)
	{
		return You.instance != null && !You.instance.unemployed && You.instance.currentJob.company.name == companyName;
	}

	private static Entry Find(string companyName)
	{
		if (string.IsNullOrEmpty(companyName))
		{
			return null;
		}
		return Entries.Find((Entry e) => e.Matches(companyName));
	}

	private static JobsHandler.Company Build(JobsHandler jobs, Entry e, int year)
	{
		JobsHandler.Company c = default(JobsHandler.Company);
		c.name = e.NameIn(year);
		c.industry = e.industry;
		c.amountOfEmployees = Employees(e.size);
		c.yearFounded = e.founded;
		c.playerOwnedBusiness = false;
		if (e.ipo > 0 && year >= e.ipo && !string.IsNullOrEmpty(e.ticker))
		{
			MakePublic(ref c, e);
		}
		else
		{
			c.privateIPO = true;
			c.value = (long)c.amountOfEmployees * UnityEngine.Random.Range(20000, 120000);
		}
		c.CEO = jobs.CEOGenerate(c);
		return c;
	}

	private static void MakePublic(ref JobsHandler.Company c, Entry e)
	{
		c.publicIPO = true;
		c.privateIPO = false;
		c.stockTicker = e.ticker;
		c.sharePrice = SharePrice(e.size);
		c.sharesOutstanding = c.amountOfEmployees * UnityEngine.Random.Range(20, 75);
		c.value = (long)c.sharesOutstanding * (long)c.sharePrice;
		c.valueBenchmark = c.value;
		c.fiveYearCheck = 0;
	}

	// Employee counts are on the game's scale (its biggest generated firms have 25,000).
	private static int Employees(string size)
	{
		switch (size)
		{
		case "XL":
			return UnityEngine.Random.Range(35000, 50000);
		case "L":
			return UnityEngine.Random.Range(15000, 35000);
		case "M":
			return UnityEngine.Random.Range(3000, 15000);
		default:
			return UnityEngine.Random.Range(400, 3000);
		}
	}

	private static float SharePrice(string size)
	{
		switch (size)
		{
		case "XL":
			return UnityEngine.Random.Range(150f, 400f);
		case "L":
			return UnityEngine.Random.Range(60f, 220f);
		case "M":
			return UnityEngine.Random.Range(20f, 120f);
		default:
			return UnityEngine.Random.Range(5f, 60f);
		}
	}

	private static List<Entry> Load()
	{
		List<Entry> list = new List<Entry>();
		TextAsset asset = Resources.Load<TextAsset>("RealCompanies/real_companies");
		if (asset == null)
		{
			Debug.LogWarning("[RealCompanies] real_companies.txt not found");
			return list;
		}
		try
		{
			XmlDocument doc = new XmlDocument();
			doc.Load(new StringReader(asset.text));
			foreach (XmlNode node in doc.SelectNodes("//companies/company"))
			{
				Entry e = new Entry
				{
					name = Field(node, "name"),
					ticker = Field(node, "ticker"),
					industry = (JobsHandler.Company.Industry)Enum.Parse(typeof(JobsHandler.Company.Industry), Field(node, "industry")),
					founded = int.Parse(Field(node, "founded")),
					ipo = int.Parse(Field(node, "ipo")),
					closed = int.Parse(Field(node, "closed")),
					size = Field(node, "size")
				};
				string renamed = Field(node, "renamed");
				int colon = renamed.IndexOf(':');
				if (colon > 0)
				{
					e.renameYear = int.Parse(renamed.Substring(0, colon));
					e.renamedTo = renamed.Substring(colon + 1).Trim();
				}
				list.Add(e);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[RealCompanies] Could not read real_companies.txt: " + ex.Message);
		}
		return list;
	}

	private static string Field(XmlNode node, string name)
	{
		XmlNode child = node.SelectSingleNode(name);
		return child != null ? child.InnerText.Trim() : string.Empty;
	}
}
