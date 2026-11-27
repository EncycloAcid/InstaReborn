using UnityEngine;
using UnityEngine.UI;

public class MortgageDialog : MonoBehaviour
{
	public Text houseValueText;

	public int houseValue;

	public Text depositHeader;

	public Text repaymentHeader;

	public Text monthlyCost;

	[SerializeField]
	public Slider deposit;

	[SerializeField]
	public Slider repaymentTerm;

	public int _deposit;

	public int repayments;

	public int monthlyAmount;

	private void OnEnable()
	{
		repaymentTerm.value = 25f;
		deposit.value = deposit.minValue * 2f;
	}

	private void Update()
	{
		houseValueText.text = "Property Value: " + houseValue.ToString("N0");
		deposit.minValue = houseValue / 10;
		deposit.maxValue = GameObject.Find("Player").GetComponent<You>().bankBalance;
	}

	public void UpdateDeposit()
	{
		depositHeader.text = "Deposit: " + deposit.value.ToString("N0");
		_deposit = (int)deposit.value;
		MonthlyCost();
	}

	public void UpdateRepaymentTerm()
	{
		repaymentHeader.text = "Repayment Term: " + repaymentTerm.value;
		repayments = (int)repaymentTerm.value;
		MonthlyCost();
	}

	private void MonthlyCost()
	{
		int num = houseValue - (int)deposit.value;
		monthlyAmount = num / (int)repaymentTerm.value / 12;
		monthlyCost.text = "Monthly Payment: " + monthlyAmount.ToString("N0");
	}
}
