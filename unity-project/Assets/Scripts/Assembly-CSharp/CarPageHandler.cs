using UnityEngine;
using UnityEngine.UI;

public class CarPageHandler : MonoBehaviour
{
	public CarHandler cars;

	public You player;

	public Button buyCar;

	public Text playerBankAcc;

	private void OnEnable()
	{
		ButtonChecks();
		SetBankAccText();
	}

	private void ButtonChecks()
	{
		if (player.age >= player.CountryLivingIn.drivingAge && !player.prisoner)
		{
			buyCar.interactable = true;
		}
		else
		{
			buyCar.interactable = false;
		}
	}

	public void SetBankAccText()
	{
		if (player.bankBalance >= 1000000000)
		{
			playerBankAcc.text = "Your bank balance is " + player.bankBalance.ToString("#,##0,,,B");
		}
		else if (player.bankBalance >= 1000000 && player.bankBalance < 1000000000)
		{
			playerBankAcc.text = "Your bank balance is " + player.bankBalance.ToString("#,##0,,M");
		}
		else
		{
			playerBankAcc.text = "Your bank balance is " + player.bankBalance.ToString("#,##0,K");
		}
	}
}
