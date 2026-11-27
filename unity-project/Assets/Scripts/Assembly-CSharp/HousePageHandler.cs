using UnityEngine;
using UnityEngine.UI;

public class HousePageHandler : MonoBehaviour
{
	public HouseHandler houses;

	public You player;

	public Button buyHouse;

	public Text playerBankAcc;

	private void OnEnable()
	{
		ButtonChecks();
		SetBankAccText();
	}

	private void ButtonChecks()
	{
		if (player.age >= 18 && !player.prisoner)
		{
			buyHouse.interactable = true;
		}
		else
		{
			buyHouse.interactable = false;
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
