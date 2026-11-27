using UnityEngine;
using UnityEngine.UI;

public class BusinessOwnerDashboardController : MonoBehaviour
{
	public static BusinessOwnerDashboardController instance;

	public JobsHandler.Company selectedCompany;

	[Header("UI")]
	public Dropdown yourSelectedBusiness;

	public GameObject CompanyInfoPanel;

	public Text selectedCompanyName;

	public Text selectedCompanyIndustry;

	public Text selectedCompanySubIndustry;

	public Text selectedCompanyValue;

	public Text selectedCompanyCustomers;

	public Text selectedCompanyEmployees;

	public Button createBusinessButton;

	public Button createProductButton;

	public Button createJobsButton;

	public Button searchForInvestorsButton;

	public Button sellBusinessButton;

	public Button getDividendsButton;

	private void Awake()
	{
		instance = this;
	}

	private void OnEnable()
	{
		RefreshCompanies(false);
	}

	public void RefreshCompanies(bool sellingCompany)
	{
		yourSelectedBusiness.options.Clear();
		yourSelectedBusiness.captionText.text = string.Empty;
		for (int i = 0; i < You.instance.playerOwnedBusinesses.Count; i++)
		{
			yourSelectedBusiness.options.Add(new Dropdown.OptionData
			{
				text = You.instance.playerOwnedBusinesses[i].name
			});
		}
		if (yourSelectedBusiness.options.Count > 0)
		{
			if (sellingCompany)
			{
				yourSelectedBusiness.value = 0;
				yourSelectedBusiness.captionText.text = yourSelectedBusiness.options[yourSelectedBusiness.value].text;
			}
			else
			{
				yourSelectedBusiness.captionText.text = yourSelectedBusiness.options[yourSelectedBusiness.value].text;
				yourSelectedBusiness.value = yourSelectedBusiness.value;
			}
			SelectBusiness();
		}
		else
		{
			DisableButtons();
		}
	}

	public void SelectBusiness()
	{
		selectedCompany = You.instance.playerOwnedBusinesses[yourSelectedBusiness.value];
		ShowPanelInfo();
		CompanyInfoPanel.SetActive(true);
		if (selectedCompany.canCreateProduct)
		{
			createProductButton.interactable = true;
		}
		else
		{
			createProductButton.interactable = false;
		}
		if (selectedCompany.canRecruit)
		{
			createJobsButton.interactable = true;
		}
		else
		{
			createJobsButton.interactable = false;
		}
		if (selectedCompany.canSearchForInvestors)
		{
			searchForInvestorsButton.interactable = true;
		}
		else
		{
			searchForInvestorsButton.interactable = false;
		}
		if (selectedCompany.canGetDividends)
		{
			getDividendsButton.interactable = true;
		}
		else
		{
			getDividendsButton.interactable = false;
		}
		sellBusinessButton.interactable = true;
	}

	public void ShowPanelInfo()
	{
		selectedCompanyName.text = selectedCompany.name;
		selectedCompanyIndustry.text = "Industry: " + selectedCompany.playerOwnedBusinessIndustry;
		selectedCompanySubIndustry.text = "Specialising in: " + selectedCompany.playerOwnedBusinessSubIndustry;
		selectedCompanyEmployees.text = "Employees: " + selectedCompany.amountOfEmployees.ToString("N0");
		selectedCompanyValue.text = "Value: " + selectedCompany.value.ToString("N0");
		selectedCompanyCustomers.text = "Customers: " + selectedCompany.companyFans.ToString("N0");
	}

	public void DisableButtons()
	{
		CompanyInfoPanel.SetActive(false);
		createProductButton.interactable = false;
		createJobsButton.interactable = false;
		searchForInvestorsButton.interactable = false;
		sellBusinessButton.interactable = false;
	}
}
