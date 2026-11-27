using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class BusinessOwnerHandler : MonoBehaviour
{
	[Serializable]
	public class CustomBusiness
	{
		public string industry;

		public List<string> subindustries = new List<string>();
	}

	public static BusinessOwnerHandler instance;

	[Header("Data")]
	public TextAsset customBusinessData;

	public List<CustomBusiness> customBusinesses = new List<CustomBusiness>();

	public TextAsset businessStaffPartiesData;

	public TextAsset businessTripData;

	public TextAsset staffDismissalReasonsData;

	[Header("Variables")]
	private string[] businessStaffParties;

	private string[] businessTripReasons;

	private string[] staffDismissalReasons;

	[Header("UI")]
	public Dialog createBusinessDialog;

	public Dialog createProductDialog;

	public Dialog businessPartyDialog;

	public Dialog sellCompanyDialog;

	public Dialog staffDismissalEventDialog;

	public Dialog businessTripDialog;

	public Dialog businessGetDividendsDialog;

	private void Awake()
	{
		instance = this;
		LoadBusinessTypes();
		LoadStaffParties();
		LoadBusinessTripReasons();
		LoadStaffDismissalReasons();
	}

	private void LoadBusinessTypes()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(customBusinessData.text));
		string xpath = "//businesses/business";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode firstChild = item.FirstChild;
			CustomBusiness customBusiness = new CustomBusiness();
			customBusiness.industry = firstChild.InnerText;
			List<string> list = new List<string>();
			XmlNodeList xmlNodeList2 = item.SelectNodes("./subindustries");
			foreach (XmlNode item2 in xmlNodeList2)
			{
				for (int i = 0; i < item2.ChildNodes.Count; i++)
				{
					list.Add(item2.ChildNodes[i].InnerText);
				}
			}
			customBusiness.subindustries = list;
			customBusinesses.Add(customBusiness);
		}
	}

	private void LoadStaffParties()
	{
		if (businessStaffPartiesData != null)
		{
			businessStaffParties = businessStaffPartiesData.text.Split('\n');
		}
	}

	private void LoadBusinessTripReasons()
	{
		if (businessTripData != null)
		{
			businessTripReasons = businessTripData.text.Split('\n');
		}
	}

	private void LoadStaffDismissalReasons()
	{
		if (staffDismissalReasonsData != null)
		{
			staffDismissalReasons = staffDismissalReasonsData.text.Split('\n');
		}
	}

	public void YearlyPlayerBusinessUpdates()
	{
		for (int i = 0; i < You.instance.playerOwnedBusinesses.Count; i++)
		{
			JobsHandler.Company value = You.instance.playerOwnedBusinesses[i];
			value.canCreateProduct = true;
			value.canRecruit = true;
			value.canSearchForInvestors = true;
			value.canGetDividends = true;
			You.instance.playerOwnedBusinesses[i] = value;
		}
		if (You.instance.playerOwnedBusinesses.Count > 0)
		{
			CustomBusinessEvents();
		}
	}

	private void CustomBusinessEvents()
	{
		switch (UnityEngine.Random.Range(0, 20))
		{
		case 0:
			StaffDismissalEvent();
			break;
		case 1:
			BusinessParty();
			break;
		case 2:
			BusinessAttendTrip();
			break;
		}
	}

	private void StaffDismissalEvent()
	{
		JobsHandler.Company selectedCompany = You.instance.playerOwnedBusinesses[UnityEngine.Random.Range(0, You.instance.playerOwnedBusinesses.Count)];
		if (selectedCompany.amountOfEmployees > 1)
		{
			string staffDismissalReason = staffDismissalReasons[UnityEngine.Random.Range(0, staffDismissalReasons.Length)];
			EventHandler.instance.GenericEvent("\nAn employee of " + selectedCompany.name + " has been caught " + staffDismissalReason + ".", false);
			Dialog dialog = staffDismissalEventDialog.Clone();
			string title = "Disciplinary";
			string message = "An employee of " + selectedCompany.name + " has been caught " + staffDismissalReason + ".\n\nWhat will you do?";
			DialogActions buttons = new DialogActions
			{
				{
					"Fire",
					() => StaffDismissalEventFire(selectedCompany, staffDismissalReason)
				},
				{
					"Warning",
					() => StaffDismissalEventWarning(selectedCompany, staffDismissalReason)
				},
				{
					"Ignore",
					Dialog.Close
				}
			};
			string focusButton = "Warning";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
	}

	private bool StaffDismissalEventFire(JobsHandler.Company selectedCompany, string dismissalReason)
	{
		EventHandler.instance.GenericEvent("\nI fired " + GrammarHandler.instance.AorAn(selectedCompany.name) + selectedCompany.name + " employee for " + dismissalReason + ".", false);
		JobsHandler.Company company = selectedCompany;
		company.amountOfEmployees--;
		selectedCompany = company;
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = UnityEngine.Random.Range(18, 50);
		component.CompleteGeneration();
		if (UnityEngine.Random.Range(0, 100) <= 25)
		{
			EventHandler.instance.GenericEvent("\nI was assaulted by " + GrammarHandler.instance.AorAn(selectedCompany.name) + " ex-" + selectedCompany.name + " employee.", false);
			SocialHandler.instance.AssaultDialog(component, "because you fired them", true);
		}
		else if (UnityEngine.Random.Range(0, 100) <= 40)
		{
			EventHandler.instance.GenericEvent("\nThe ex-" + selectedCompany.name + " employee is arguing with me for firing them.", false);
			SocialHandler.instance.ArgueDialog("Disgruntled Employee!", component, "because you fired them");
		}
		return true;
	}

	private bool StaffDismissalEventWarning(JobsHandler.Company selectedCompany, string dismissalReason)
	{
		EventHandler.instance.GenericEvent("\nI warned " + GrammarHandler.instance.AorAn(selectedCompany.name) + selectedCompany.name + " employee for " + dismissalReason + ".", false);
		return true;
	}

	private void BusinessParty()
	{
		JobsHandler.Company selectedCompany = You.instance.playerOwnedBusinesses[UnityEngine.Random.Range(0, You.instance.playerOwnedBusinesses.Count)];
		string businessPartyReason = businessStaffParties[UnityEngine.Random.Range(0, businessStaffParties.Length)];
		Dialog dialog = businessPartyDialog.Clone();
		string title = "Business Party";
		string message = selectedCompany.name + " is having " + GrammarHandler.instance.AorAn(businessPartyReason) + businessPartyReason + ".\n\nDo you want to go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => SocialHandler.instance.GoToHousePartyYes(selectedCompany.name + " " + businessPartyReason)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void BusinessAttendTrip()
	{
		JobsHandler.Company selectedCompany = You.instance.playerOwnedBusinesses[UnityEngine.Random.Range(0, You.instance.playerOwnedBusinesses.Count)];
		string businessTripReason = businessTripReasons[UnityEngine.Random.Range(0, businessTripReasons.Length)];
		EventHandler.instance.GenericEvent("\nI have been invited to " + GrammarHandler.instance.AorAn(businessTripReason) + businessTripReason + " on behalf of " + selectedCompany.name + ".", false);
		Dialog dialog = businessTripDialog.Clone();
		string title = "Business Trip";
		string message = "You have been invited to " + GrammarHandler.instance.AorAn(businessTripReason) + businessTripReason + " on behalf of " + selectedCompany.name + ".\n\nWill you go?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => GoToBusinessTrip(selectedCompany, businessTripReason)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GoToBusinessTrip(JobsHandler.Company selectedCompany, string businessTripReason)
	{
		int num = UnityEngine.Random.Range(100, 500);
		EventHandler.instance.GenericEvent("\nI attended the " + businessTripReason + ", drawing in " + num.ToString("N0") + " new customers.", false);
		JobsHandler.Company company = selectedCompany;
		company.companyFans = num;
		selectedCompany = company;
		return true;
	}

	public void CreateBusinessButton()
	{
		CreateBusiness();
	}

	public bool CreateBusiness()
	{
		Dialog createBusinessD = createBusinessDialog.Clone();
		Dialog dialog = createBusinessD;
		DialogActions buttons = new DialogActions
		{
			{
				"Create Business",
				() => ValidateBusiness(createBusinessD.GetComponent<BusinessCreator>(), createBusinessD.GetComponent<BusinessCreator>().companyName, createBusinessD.GetComponent<BusinessCreator>().companyIndustry, createBusinessD.GetComponent<BusinessCreator>().companySubIndustry, createBusinessD.GetComponent<BusinessCreator>().initialInvestment)
			},
			{
				"Back Out",
				Dialog.Close
			}
		};
		dialog.Show(null, null, buttons, "Create Business", null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
		return true;
	}

	private bool ValidateBusiness(BusinessCreator businessCreator, string companyName, string companyIndustry, string companySubIndustry, int startingInvestment)
	{
		if (!businessCreator.Validate())
		{
			return false;
		}
		BusinessCreation(companyName, companyIndustry, companySubIndustry, startingInvestment);
		return true;
	}

	private void BusinessCreation(string companyName, string companyIndustry, string companySubIndustry, int startingInvestment)
	{
		JobsHandler.Company item = new JobsHandler.Company
		{
			name = companyName,
			amountOfEmployees = 1,
			privateIPO = true,
			publicIPO = false
		};
		string[] array = item.name.Split(' ');
		foreach (string text in array)
		{
			item.stockTicker += text.Substring(0, 1);
		}
		item.stockTicker.ToUpper();
		item.sharePrice = UnityEngine.Random.Range(1f, 150f);
		item.sharesOutstanding = 0;
		item.value = startingInvestment;
		item.yearFounded = YearHandler.instance.currentYear;
		item.playerOwnedBusiness = true;
		item.playerOwnedBusinessIndustry = companyIndustry;
		item.playerOwnedBusinessSubIndustry = companySubIndustry;
		item.companyFans = You.instance.social * UnityEngine.Random.Range(40, 100);
		if (You.instance.bands.Count > 0)
		{
			foreach (BandHandler.Artist band in You.instance.bands)
			{
				item.companyFans += (int)((double)band.amountOfFans * 0.1);
			}
		}
		if (You.instance.onSocialMedia)
		{
			item.companyFans += (int)((double)You.instance.socialMediaFollowers * 0.1);
		}
		item.canCreateProduct = true;
		You.instance.playerOwnedBusinesses.Add(item);
		You.instance.bankBalance -= startingInvestment;
		EventHandler.instance.GenericEvent("\nI created a " + item.playerOwnedBusinessIndustry.ToLower() + " company called " + item.name + ", it specialises in " + item.playerOwnedBusinessSubIndustry.ToLower() + ".\nI invested " + startingInvestment.ToString("N0") + ".", false);
		BusinessOwnerDashboardController.instance.RefreshCompanies(false);
		if (!You.instance.unemployed && !You.instance.retired)
		{
			JobsHandler.instance.QuitJob("I started my own business");
		}
		ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
		obituaryEvent.EventDescription = You.instance.GetFirstName() + " created a " + item.playerOwnedBusinessSubIndustry.ToLower() + " company called " + item.name;
		obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
		ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
	}

	public void CreateProductButton()
	{
		CreateProduct();
	}

	public bool CreateProduct()
	{
		Dialog createProductD = createProductDialog.Clone();
		Dialog dialog = createProductD;
		DialogActions buttons = new DialogActions
		{
			{
				"Create Product",
				() => ValidateProduct(createProductD.GetComponent<ProductCreator>(), createProductD.GetComponent<ProductCreator>().productName, createProductD.GetComponent<ProductCreator>().productPrice, createProductD.GetComponent<ProductCreator>().productQuantity, createProductD.GetComponent<ProductCreator>().productionCost)
			},
			{
				"Back Out",
				Dialog.Close
			}
		};
		dialog.Show(null, null, buttons, "Create Product", null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
		return true;
	}

	private bool ValidateProduct(ProductCreator productCreator, string productName, int productPrice, int productQuantity, int productionCost)
	{
		if (!productCreator.Validate())
		{
			return false;
		}
		ProductCreation(productName, productPrice, productQuantity, productionCost);
		return true;
	}

	private void ProductCreation(string productName, int productPrice, int productQuantity, int productionCost)
	{
		int productSales = GetProductSales(productQuantity);
		float num = (float)productSales / (float)productQuantity * 100f;
		int profit = productSales * productPrice - productionCost;
		JobsHandler.Company value = You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value];
		value.value += LimitedProfit(profit);
		value.companyFans += (int)((double)productSales * 0.25);
		value.canCreateProduct = false;
		You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value] = value;
		EventHandler.instance.GenericEvent("\n" + BusinessOwnerDashboardController.instance.selectedCompany.name + " released a new product called " + productName + ". " + num.ToString("0") + "% of its stock sold, which resulted in " + profit.ToString("N0") + " profit.", false);
		EventHandler.instance.GeneralAlert(productName + " Has Been Released!", BusinessOwnerDashboardController.instance.selectedCompany.name + " released a new product called " + productName + ". " + num.ToString("0") + "% of its stock sold, which resulted in " + profit.ToString("N0") + " profit.");
		BusinessOwnerDashboardController.instance.SelectBusiness();
	}

	private int LimitedProfit(int profit)
	{
		int num = 0;
		if (num >= 1000000000)
		{
			return UnityEngine.Random.Range(profit / 20, profit / 10);
		}
		return profit;
	}

	private int GetProductSales(int quantity)
	{
		int num = 0;
		float num2 = UnityEngine.Random.Range(0.75f, 1f);
		int num3 = (int)((float)BusinessOwnerDashboardController.instance.selectedCompany.companyFans * num2);
		if (num3 >= quantity)
		{
			return quantity;
		}
		return num3;
	}

	public void SellCompanyButton()
	{
		Dialog dialog = sellCompanyDialog.Clone();
		string title = "Time to Sell?";
		string message = "Are you sure you want to sell " + BusinessOwnerDashboardController.instance.selectedCompany.name + "? ";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", SellCompany },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool SellCompany()
	{
		JobsHandler.instance.companies.Add(BusinessOwnerDashboardController.instance.selectedCompany);
		EventHandler.instance.GenericEvent("\nI sold my " + BusinessOwnerDashboardController.instance.selectedCompany.playerOwnedBusinessSubIndustry.ToLower() + " company, " + BusinessOwnerDashboardController.instance.selectedCompany.name + ", for " + BusinessOwnerDashboardController.instance.selectedCompany.value.ToString("N0") + ".", false);
		EventHandler.instance.GeneralAlert("Entrepreneur", "I sold my " + BusinessOwnerDashboardController.instance.selectedCompany.playerOwnedBusinessSubIndustry.ToLower() + " company, " + BusinessOwnerDashboardController.instance.selectedCompany.name + ", for " + BusinessOwnerDashboardController.instance.selectedCompany.value.ToString("N0") + ".");
		You.instance.bankBalance += BusinessOwnerDashboardController.instance.selectedCompany.value;
		You.instance.happiness += 25;
		You.instance.playerOwnedBusinesses.Remove(BusinessOwnerDashboardController.instance.selectedCompany);
		BusinessOwnerDashboardController.instance.RefreshCompanies(true);
		return true;
	}

	public void RecruitmentDrive()
	{
		int num = 0;
		JobsHandler.Company value = You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value];
		num = ((value.amountOfEmployees > 250) ? ((int)((float)value.amountOfEmployees * 0.1f)) : UnityEngine.Random.Range(25, 75));
		value.amountOfEmployees += num;
		value.companyFans += num;
		value.value -= (int)((float)value.value * 0.05f);
		value.canRecruit = false;
		You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value] = value;
		EventHandler.instance.GenericEvent("\n" + BusinessOwnerDashboardController.instance.selectedCompany.name + " hired " + num.ToString("N0") + " staff.", false);
		EventHandler.instance.GeneralAlert("Recruitment", BusinessOwnerDashboardController.instance.selectedCompany.name + " hired " + num.ToString("N0") + " staff.");
		BusinessOwnerDashboardController.instance.RefreshCompanies(false);
	}

	public void SearchforInvestors()
	{
		JobsHandler.Company value = You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value];
		if (PassedInvestorCriteria())
		{
			int num = UnityEngine.Random.Range(100000, 5000000);
			value.value += num;
			EventHandler.instance.GeneralAlert("Investment Secured!", "Investors injected " + num.ToString("N0") + " into " + value.name + ".");
			EventHandler.instance.GenericEvent("\nInvestors injected " + num.ToString("N0") + " into " + value.name + ".", false);
		}
		value.canSearchForInvestors = false;
		You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value] = value;
		BusinessOwnerDashboardController.instance.RefreshCompanies(false);
	}

	private bool PassedInvestorCriteria()
	{
		bool flag = false;
		JobsHandler.Company company = You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value];
		int num = YearHandler.instance.currentYear - company.yearFounded;
		if (UnityEngine.Random.Range(0, 99) <= 75)
		{
			if (company.value > 0)
			{
				if (num >= 5)
				{
					if (UnityEngine.Random.Range(0, 5) == 0)
					{
						return true;
					}
					EventHandler.instance.GeneralAlert("No Investors Found!", "There are no interested investors.");
					return false;
				}
				EventHandler.instance.GeneralAlert("No Investors Found!", "Investors will not invest as your business is still young.");
				return false;
			}
			EventHandler.instance.GeneralAlert("No Investors Found!", "Investors will not invest as you are in debt.");
			return false;
		}
		return true;
	}

	public void GetDividendsButton()
	{
		int dividends = (int)((float)BusinessOwnerDashboardController.instance.selectedCompany.value * 0.1f);
		Dialog dialog = businessGetDividendsDialog.Clone();
		string title = "Dividends";
		string message = "Do you want to cash in your dividends of " + dividends.ToString("N0") + " from " + BusinessOwnerDashboardController.instance.selectedCompany.name + "? ";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => GetBusinessDividends(dividends)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GetBusinessDividends(int dividends)
	{
		EventHandler.instance.GenericEvent("\nI withdrew " + dividends.ToString("N0") + " in dividends from " + BusinessOwnerDashboardController.instance.selectedCompany.name + ".", false);
		JobsHandler.Company value = You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value];
		value.value -= dividends;
		value.canGetDividends = false;
		You.instance.playerOwnedBusinesses[BusinessOwnerDashboardController.instance.yourSelectedBusiness.value] = value;
		You.instance.bankBalance += dividends;
		BusinessOwnerDashboardController.instance.RefreshCompanies(false);
		return true;
	}
}
