using UIWidgets;
using UnityEngine;

public class CriminalCareer : MonoBehaviour
{
	public static CriminalCareer instance;

	[Header("Dialog")]
	public Dialog carStealDialog;

	[Header("Panels")]
	public GameObject HouseRobberyPanel;

	public GameObject ShopRobberyPanel;

	private void Awake()
	{
		instance = this;
	}

	public void OpenHouseRobberyPanel()
	{
		HouseRobberyPanel.SetActive(true);
	}

	public void CloseHouseRobberyPanel()
	{
		HouseRobberyPanel.SetActive(false);
	}

	public void OpenShopRobberyPanel()
	{
		ShopRobberyPanel.SetActive(true);
	}

	public void CloseShopRobberyPanel()
	{
		ShopRobberyPanel.SetActive(false);
	}

	public void CarTheft()
	{
		CarHandler.Car propertyCar = new CarHandler.Car();
		propertyCar = CarHandler.instance.cars[Random.Range(0, CarHandler.instance.cars.Count)];
		propertyCar.stolen = true;
		Dialog dialog = carStealDialog.Clone();
		string title = "Nice Whip";
		string message = "You see a " + propertyCar.name + " parked outside a house.\n\n What will you do? ";
		DialogActions buttons = new DialogActions
		{
			{
				"Steal",
				() => StealCar(propertyCar)
			},
			{
				"Run",
				Dialog.Close
			}
		};
		string focusButton = "Steal";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool StealCar(CarHandler.Car propertyCar)
	{
		if (Random.Range(0, 3) == 0)
		{
			EventHandler.instance.GenericEvent("\nThe police pulled me over whilst driving the stolen " + propertyCar.name + ".", false);
			PrisonHandler.instance.Arrested(You.instance, "car theft", "driving a stolen vehicle");
			MenuHandler.instance.OpenEventsPage();
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI managed to steal the " + propertyCar.name + ".", false);
			You.instance.cars.Add(propertyCar);
			MenuHandler.instance.OpenEventsPage();
		}
		return true;
	}
}
