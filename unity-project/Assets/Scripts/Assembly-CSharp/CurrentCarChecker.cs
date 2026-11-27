using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class CurrentCarChecker : MonoBehaviour
{
	public Text noCarText;

	public ListView ownedCarList;

	public Button sellCar;

	public Button driveCar;

	public You player;

	private void OnEnable()
	{
		LoadCars();
		PanelCheck();
		ButtonChecks();
	}

	private void ButtonChecks()
	{
		if (player.age >= player.CountryLivingIn.drivingAge && !player.prisoner)
		{
			driveCar.interactable = true;
		}
		else
		{
			driveCar.interactable = false;
		}
	}

	public void PanelCheck()
	{
		if (player.cars.Count > 0)
		{
			HidePanel();
			sellCar.interactable = true;
		}
		else
		{
			ShowPanel();
		}
	}

	private void ShowPanel()
	{
		noCarText.gameObject.SetActive(true);
		ownedCarList.gameObject.SetActive(false);
		sellCar.interactable = false;
	}

	private void HidePanel()
	{
		noCarText.gameObject.SetActive(false);
		ownedCarList.gameObject.SetActive(true);
	}

	private void LoadCars()
	{
		ownedCarList.Clear();
		for (int i = 0; i < player.cars.Count; i++)
		{
			ownedCarList.Add(player.cars[i].name);
		}
	}
}
