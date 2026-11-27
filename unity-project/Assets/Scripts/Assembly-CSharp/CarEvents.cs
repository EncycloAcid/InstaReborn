using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class CarEvents : MonoBehaviour
{
	[Serializable]
	public struct throwableItem
	{
		public string itemName;

		public bool heavy;

		public int minInjuries;

		public int maxInjuries;
	}

	public static CarEvents instance;

	public SocialHandler socialH;

	public MenuHandler mph;

	public Dialog carTrafficDialog;

	public Dialog carAdmireLaughDialog;

	public TextAsset throwableItemXML;

	public List<throwableItem> throwables = new List<throwableItem>();

	private void Awake()
	{
		instance = this;
		importThrowableItemXML();
	}

	private void importThrowableItemXML()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(throwableItemXML.text));
		string xpath = "//throwableItems/throwableItem";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			XmlNode nextSibling3 = nextSibling2.NextSibling;
			throwableItem item = new throwableItem
			{
				itemName = firstChild.InnerText,
				heavy = Convert.ToBoolean(nextSibling.InnerText),
				minInjuries = int.Parse(nextSibling2.InnerText),
				maxInjuries = int.Parse(nextSibling3.InnerText)
			};
			throwables.Add(item);
		}
	}

	public void GoForADriveCheck()
	{
		if (You.instance.drivingLicense)
		{
			if (You.instance.cars.Count > 0)
			{
				if (CarHandler.instance.ownedCarList.SelectedIndex == -1)
				{
					EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a vehicle...");
				}
				else
				{
					GoForADrive(You.instance.cars[CarHandler.instance.ownedCarList.SelectedIndex]);
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert("Not Yet", "You do not own a vehicle.");
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Not Yet", "You have not passed your driving test.");
		}
	}

	public void GoForADrive(CarHandler.Car vehicle)
	{
		int num = UnityEngine.Random.Range(0, 4);
		EventHandler.instance.GenericEvent("\nI went for a drive in my " + vehicle.vehicleType.ToLower() + ".", false);
		You.instance.happiness++;
		switch (num)
		{
		case 0:
			CarTrafficEvent(vehicle);
			return;
		case 1:
			SomeoneThrowSomethingAtCar(vehicle);
			return;
		case 2:
			if (vehicle.vehicleType.Equals("Sports Car") || vehicle.vehicleType.Equals("Flying Car"))
			{
				SomeoneAdmireSlagOffCar(vehicle);
				return;
			}
			break;
		}
		EventHandler.instance.GeneralAlert("Drive", "You went for a drive in your " + vehicle.vehicleType.ToLower() + ".");
	}

	public void CarTrafficEvent(CarHandler.Car vehicle)
	{
		int num = UnityEngine.Random.Range(5, 55);
		int num2 = UnityEngine.Random.Range(5, 20);
		EventHandler.instance.GenericEvent("\nI got stuck behind a car.", false);
		mph.OpenEventsPage();
		Dialog dialog = carTrafficDialog.Clone();
		string title = "Road Rage";
		string message = "You've been trying to overtake a car that's been going " + num2.ToString("N0") + " miles per hour for the last " + num.ToString("N0") + " minutes, what will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Stay Behind", stayBehindCar },
			{ "Beep Them", honkCar },
			{
				"Overtake Them",
				() => overtakeCar(vehicle)
			}
		};
		string focusButton = "Stay Behind";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool stayBehindCar()
	{
		EventHandler.instance.GenericEvent("\nI stayed behind them.", false);
		You.instance.happiness += 5;
		return true;
	}

	private bool honkCar()
	{
		EventHandler.instance.GenericEvent("\nI honked them.", false);
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			EventHandler.instance.GenericEvent("\nThe driver infront got angry.", false);
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.age = UnityEngine.Random.Range(16, 50);
			component.CompleteGeneration();
			SocialHandler.instance.BeAssaulted(component, false, false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nThe driver infront let me past.", false);
			You.instance.happiness += 5;
		}
		return true;
	}

	private bool overtakeCar(CarHandler.Car vehicle)
	{
		EventHandler.instance.GenericEvent("\nI tried to overtake the car infront.", false);
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			EventHandler.instance.GenericEvent("\nI overtook the car successfully.", false);
			You.instance.happiness += 5;
		}
		else
		{
			carAccident(vehicle);
		}
		return true;
	}

	public void carAccident(CarHandler.Car vehicle)
	{
		int num = UnityEngine.Random.Range(0, 125);
		int num2 = UnityEngine.Random.Range(0, 5);
		if (num >= 25)
		{
			if (num2 == 0)
			{
				EventHandler.instance.GenericEvent("\nI was involved in a car accident, but have no serious injuries.", false);
				EventHandler.instance.GeneralAlert("Oh No!", "You were involved in a car accident, but had no serious injuries.");
				int num3 = UnityEngine.Random.Range(0, 5);
				You.instance.health -= num3;
			}
			else if (num2 > 0)
			{
				EventHandler.instance.GenericEvent("\nI was involved in a car accident.\n", false);
				EventHandler.instance.GeneralAlert("Oh No!", "You were involved in a car accident.");
				DamageHandler.instance.getDamage(You.instance, num2, "BeAssaulted", vehicle.vehicleType.ToLower() + " accident", false, null);
				IllnessHandler.Injuries item = new IllnessHandler.Injuries
				{
					ageInjured = You.instance.age,
					injuryType = IllnessHandler.Injuries.InjuryType.Car_Accident,
					name = "car accident"
				};
				You.instance.injuries.Add(item);
				DamageHandler.instance.getDamage(You.instance, num2, null, vehicle.vehicleType.ToLower() + " accident", false, null);
			}
		}
	}

	public void SomeoneThrowSomethingAtCar(CarHandler.Car vehicle)
	{
		mph.OpenEventsPage();
		throwableItem throwableItem2 = throwables[UnityEngine.Random.Range(0, throwables.Count)];
		EventHandler.instance.GenericEvent("\nSomeone threw a " + throwableItem2.itemName + " at my " + vehicle.vehicleType.ToLower() + ".", false);
		if (throwableItem2.heavy && UnityEngine.Random.Range(0, 2) == 0)
		{
			int limbAmount = UnityEngine.Random.Range(throwableItem2.minInjuries, throwableItem2.maxInjuries);
			EventHandler.instance.GenericEvent("\nThe " + throwableItem2.itemName + " smashed through the window and hit me.\n", false);
			DamageHandler.instance.getDamage(You.instance, limbAmount, "HitByObject", throwableItem2.itemName + " hitting them", false, null);
			return;
		}
		EventHandler.instance.GenericEvent("\nThe " + throwableItem2.itemName + " bounced off of my " + vehicle.vehicleType.ToLower() + ".", false);
	}

	private void SomeoneAdmireSlagOffCar(CarHandler.Car vehicle)
	{
		string[] array = new string[4] { "admiring", "laughing at", "taking a picture of", "spitting at" };
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _streetPerson = gameObject.GetComponent<Person>();
		_streetPerson.age = UnityEngine.Random.Range(18, 60);
		_streetPerson.CompleteGeneration();
		string text = array[UnityEngine.Random.Range(0, array.Length)];
		EventHandler.instance.GenericEvent("\nI saw someone " + text + " my " + vehicle.vehicleType.ToLower() + ".", false);
		Dialog dialog = carAdmireLaughDialog.Clone();
		string title = "Your Biggest Fan";
		string message = "You see someone " + text + " your " + vehicle.vehicleType.ToLower() + ", what will you do?";
		DialogActions buttons = new DialogActions
		{
			{ "Thanks", thankAdmirer },
			{
				"Argue",
				() => socialH.ArgueWithThem(_streetPerson)
			},
			{
				"Assault",
				() => socialH.AssaultThem(_streetPerson, false)
			},
			{
				"Ignore",
				Dialog.Close
			}
		};
		string focusButton = "Ignore";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool thankAdmirer()
	{
		EventHandler.instance.GenericEvent("\nI thanked the admirer.", false);
		You.instance.happiness += UnityEngine.Random.Range(2, 5);
		return true;
	}
}
