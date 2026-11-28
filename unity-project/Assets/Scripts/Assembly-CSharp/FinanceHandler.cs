using UnityEngine;
using UnityEngine.UI;

public class FinanceHandler : MonoBehaviour
{
	public You player;

	public WorldHandler world;

	public Text yourSal;

	public Text bankBalance;

	public Text monthlyOutgoings;

	public Text taxRate;

	public Text netWorth;

	public Text annualSalaryLabel;

	public Text bankBalanceLabel;

	public Text countryAvg;

	public Text worldAvg;

	private void OnEnable()
	{
		world.updateNetWorth(player);
		if (player.partner != null)
		{
			if (player.livingWithPartner || player.relationshipStatus == BasePerson.RelationshipStatus.Married)
			{
				annualSalaryLabel.text = "Combined Annual Salary";
				int num = player.currentJob.annualSalary + player.partner.currentJob.annualSalary;
				yourSal.text = num.ToString("N0");
				bankBalanceLabel.text = "Combined Bank Balance";
				bankBalance.text = player.bankBalance.ToString("N0");
			}
			else
			{
				annualSalaryLabel.text = "Annual Salary";
				yourSal.text = player.currentJob.annualSalary.ToString("N0");
				bankBalanceLabel.text = "Bank Balance";
				bankBalance.text = player.bankBalance.ToString("N0");
			}
		}
		else
		{
			annualSalaryLabel.text = "Annual Salary";
			yourSal.text = player.currentJob.annualSalary.ToString("N0");
			bankBalanceLabel.text = "Bank Balance";
			bankBalance.text = player.bankBalance.ToString("N0");
		}
		if (player.bankBalance >= 0)
		{
			bankBalance.color = M3Palette.GoodText(new Color32(75, 188, 127, byte.MaxValue));
		}
		else
		{
			bankBalance.color = M3Palette.Bad(new Color32(195, 60, 37, byte.MaxValue));
		}
		monthlyOutgoings.text = player.monthlyOutgoings.ToString("N0");
		taxRate.text = player.taxRate.ToString("N0") + "%";
		netWorth.text = player.netWorth.ToString("N0");
		int avgCountryIncome = player.CountryLivingIn.avgCountryIncome;
		countryAvg.text = avgCountryIncome.ToString("N0");
		CalcWorldSal();
	}

	private void CalcWorldSal()
	{
		int num = 0;
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			num += CountryHandler.instance.country[i].avgCountryIncome;
		}
		num /= CountryHandler.instance.country.Count;
		worldAvg.text = num.ToString("N0");
	}
}
