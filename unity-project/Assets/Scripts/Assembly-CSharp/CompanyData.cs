using System;

[Serializable]
public class CompanyData
{
	public string name;

	public JobsHandler.Company.Industry industry;

	public int amountOfEmployees;

	public bool publicIPO;

	public bool privateIPO;

	public string stockTicker;

	public float sharePrice;

	public int sharesOutstanding;

	public long value;

	public PersonData CEO;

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
}
