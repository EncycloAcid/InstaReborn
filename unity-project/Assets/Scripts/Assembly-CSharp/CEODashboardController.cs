using UnityEngine;
using UnityEngine.UI;

public class CEODashboardController : MonoBehaviour
{
	[Header("Core")]
	public You player;

	public JobsHandler jobH;

	[Header("Company Labels")]
	public Text companyNameText;

	public Text amountOfEmployeesText;

	public Text stockTickerText;

	public Text SharePriceText;

	public Text SharesOutstandingText;

	public Text CompanyValueText;

	public Text BoardExpectValueText;

	[Header("Company Buttons")]
	public Button IPOButton;

	public Button stockSplit;

	public Button reverseSplit;

	public Button RecruitmentDrive;

	private void OnEnable()
	{
		updateCompanyStats();
	}

	public void updateCompanyStats()
	{
		JobsHandler.Company company = jobH.companies.Find((JobsHandler.Company x) => x.name.Contains(player.currentJob.company.name));
		companyNameText.text = "<b>" + company.name + "</b>";
		amountOfEmployeesText.text = "<b>Amount of Employees</b> \n" + company.amountOfEmployees.ToString("N0");
		stockTickerText.text = "<b>Stock Ticker</b> \n" + company.stockTicker;
		SharePriceText.text = "<b>Share Price</b> \n" + company.sharePrice.ToString("N0");
		SharesOutstandingText.text = "<b>Shares Outstanding</b> \n" + company.sharesOutstanding.ToString("N0");
		CompanyValueText.text = "<b>Company Value</b> \n" + company.value.ToString("N0");
		if (!You.instance.currentJob.company.playerOwnedBusiness)
		{
			int num = 5 - company.fiveYearCheck;
			BoardExpectValueText.text = "<b>Board's Expectations</b> \n" + company.valueBenchmark.ToString("N0") + "\n <i><size=30>(next review in " + num + " years)</size></i>";
			BoardExpectValueText.gameObject.SetActive(true);
		}
		else
		{
			BoardExpectValueText.gameObject.SetActive(false);
		}
		ButtonCheck();
	}

	private void ButtonCheck()
	{
		JobsHandler.Company company = jobH.companies.Find((JobsHandler.Company x) => x.name.Contains(player.currentJob.company.name));
		if (company.publicIPO)
		{
			IPOButton.interactable = false;
			if (company.sharePrice >= 2f)
			{
				stockSplit.interactable = true;
			}
			else
			{
				stockSplit.interactable = false;
			}
			if (company.sharesOutstanding >= 10)
			{
				reverseSplit.interactable = true;
			}
			else
			{
				reverseSplit.interactable = false;
			}
		}
		else
		{
			IPOButton.interactable = true;
			stockSplit.interactable = false;
			reverseSplit.interactable = false;
		}
		if (!jobH.recruitmentDriveUsed)
		{
			RecruitmentDrive.interactable = true;
		}
		else
		{
			RecruitmentDrive.interactable = false;
		}
	}
}
