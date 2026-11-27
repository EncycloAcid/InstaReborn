using System;
using UnityEngine;
using UnityEngine.UI;

public class BusinessCreator : MonoBehaviour
{
	public string companyName;

	public string companyIndustry;

	public string companySubIndustry;

	public int initialInvestment;

	public InputField compnanyNameInput;

	public Dropdown companyIndustryDropdown;

	public Dropdown companySubIndustryDropdown;

	public InputField companyStartingInvestmentInput;

	public Text bankBalance;

	private void Start()
	{
		compnanyNameInput.text = string.Empty;
		UpdateIndustries();
	}

	private void OnEnable()
	{
		compnanyNameInput.text = string.Empty;
		companyStartingInvestmentInput.text = string.Empty;
		companyIndustryDropdown.RefreshShownValue();
		companySubIndustryDropdown.RefreshShownValue();
		bankBalance.text = "Your Bank Balance: " + You.instance.bankBalance.ToString("N0");
	}

	public void UpdateIndustries()
	{
		companyIndustryDropdown.options.Clear();
		companyIndustryDropdown.captionText.text = string.Empty;
		companySubIndustryDropdown.options.Clear();
		companySubIndustryDropdown.captionText.text = string.Empty;
		foreach (BusinessOwnerHandler.CustomBusiness customBusiness in BusinessOwnerHandler.instance.customBusinesses)
		{
			companyIndustryDropdown.options.Add(new Dropdown.OptionData
			{
				text = customBusiness.industry
			});
		}
		foreach (string subindustry in BusinessOwnerHandler.instance.customBusinesses[companyIndustryDropdown.value].subindustries)
		{
			companySubIndustryDropdown.options.Add(new Dropdown.OptionData
			{
				text = subindustry
			});
		}
		companyIndustryDropdown.RefreshShownValue();
		companySubIndustryDropdown.RefreshShownValue();
	}

	private void Update()
	{
		companyName = compnanyNameInput.text;
		companyIndustry = companyIndustryDropdown.captionText.text;
		companySubIndustry = companySubIndustryDropdown.captionText.text;
		if (companyStartingInvestmentInput.text != string.Empty && Convert.ToInt32(companyStartingInvestmentInput.text) > 0)
		{
			initialInvestment = Convert.ToInt32(companyStartingInvestmentInput.text);
		}
	}

	public bool Validate()
	{
		bool flag = compnanyNameInput.text.Trim().Length > 0;
		bool flag2 = companyIndustry.Trim().Length > 0;
		bool flag3 = companySubIndustry.Trim().Length > 0;
		bool flag4 = initialInvestment <= You.instance.bankBalance;
		if (!flag)
		{
			compnanyNameInput.Select();
		}
		else if (!flag2)
		{
			companyIndustryDropdown.Select();
		}
		else if (!flag3)
		{
			companySubIndustryDropdown.Select();
		}
		else if (!flag4)
		{
			MoneyHandler.instance.CantAfford(initialInvestment);
		}
		return flag && flag2 && flag3 && flag4;
	}
}
