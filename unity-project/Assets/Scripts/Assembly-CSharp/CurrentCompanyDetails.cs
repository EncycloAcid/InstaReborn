using UnityEngine;
using UnityEngine.UI;

public class CurrentCompanyDetails : MonoBehaviour
{
	public string CEOName;

	public string companyName;

	public string industry;

	public int amountEmployees;

	public bool publicIPO;

	public string stockTicker;

	public float sharePrice;

	public long value;

	public int yearFounded;

	public Text CEOText;

	public Text industryText;

	public Text employeesText;

	public Text IPOText;

	public Text tickerText;

	public Text sharePriceText;

	public Text valueText;

	public Text yearFoundedText;

	private void Update()
	{
		CEOText.text = "CEO: " + CEOName;
		industryText.text = "Industry: " + industry.Replace("_", " ");
		employeesText.text = "Amount of Employees: " + amountEmployees.ToString("N0");
		if (publicIPO)
		{
			IPOText.text = "On Stock Market: Yes";
			tickerText.text = "Stock Ticker: " + stockTicker;
			sharePriceText.text = "Share Price: " + sharePrice.ToString("N0");
		}
		else
		{
			IPOText.text = "On Stock Market: No";
			tickerText.text = "Stock Ticker: --";
			sharePriceText.text = "Share Price: --";
		}
		valueText.text = "Company Value: " + value.ToString("N0");
		yearFoundedText.text = "Founded: " + yearFounded;
	}
}
