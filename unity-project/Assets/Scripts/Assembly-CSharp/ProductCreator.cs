using System;
using UnityEngine;
using UnityEngine.UI;

public class ProductCreator : MonoBehaviour
{
	public string productName;

	public int productPrice;

	public int productQuantity;

	public int productionCost;

	public InputField productNameInput;

	public InputField productPriceInput;

	public InputField productQuantityInput;

	public Text quantityTipText;

	public Text productionCostText;

	public Text companyAvailableMoney;

	private void Start()
	{
		productNameInput.text = string.Empty;
		productPriceInput.text = string.Empty;
		productQuantityInput.text = string.Empty;
	}

	private void OnEnable()
	{
		productNameInput.text = string.Empty;
		productPriceInput.text = string.Empty;
		productQuantityInput.text = string.Empty;
		productPrice = 0;
		productQuantity = 0;
		quantityTipText.text = "How many will you make (you have " + BusinessOwnerDashboardController.instance.selectedCompany.companyFans.ToString("N0") + " customers).";
		companyAvailableMoney.text = "The companies available money: " + BusinessOwnerDashboardController.instance.selectedCompany.value.ToString("N0");
	}

	private void Update()
	{
		productName = productNameInput.text;
		if (productPriceInput.text != string.Empty && Convert.ToInt32(productPriceInput.text) > 0)
		{
			productPrice = Convert.ToInt32(productPriceInput.text);
		}
		if (productQuantityInput.text != string.Empty && Convert.ToInt32(productQuantityInput.text) > 0)
		{
			productQuantity = Convert.ToInt32(productQuantityInput.text);
		}
		productionCost = (int)((float)productQuantity * ((float)productPrice * 0.75f));
		productionCostText.text = "Production cost: " + productionCost.ToString("N0");
	}

	public bool Validate()
	{
		bool flag = productNameInput.text.Trim().Length > 0;
		bool flag2 = productionCost <= BusinessOwnerDashboardController.instance.selectedCompany.value;
		if (!flag)
		{
			productNameInput.Select();
		}
		else if (flag2)
		{
		}
		return flag && flag2;
	}
}
