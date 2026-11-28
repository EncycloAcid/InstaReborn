using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;

public class CarHandler : MonoBehaviour
{
	[Serializable]
	public class Car
	{
		public enum gearbox
		{
			Automatic = 0,
			Manual = 1
		}

		public string name;

		public float engineSize;

		public string vehicleType;

		public string fuelType;

		public gearbox _gearbox;

		public int numberOfDoors;

		public int value;

		public bool owned;

		public bool stolen;
	}

	public static CarHandler instance;

	public List<Car> cars = new List<Car>();

	public ListView carList;

	public ListView ownedCarList;

	public List<string> fuelTypes = new List<string> { "Petrol", "Diesel" };

	public string selectedCarName;

	public You player;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		carList.Start();
		ownedCarList.Start();
	}

	public void CarsAvailable()
	{
		cars.Clear();
		if (carList.DataSource.Count > 0)
		{
			carList.Clear();
		}
		for (int i = 0; i < 8; i++)
		{
			if (UnityEngine.Random.Range(0, 1) == 0)
			{
				generateCar();
			}
			if (UnityEngine.Random.Range(0, 5) == 0)
			{
				generateSUV();
			}
			if (UnityEngine.Random.Range(0, 10) == 0)
			{
				generateSportsCar();
			}
			if (UnityEngine.Random.Range(0, 10) == 0)
			{
				generateLimousine();
			}
		}
	}

	private void generateCar()
	{
		Car car = new Car();
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			car.numberOfDoors = 2;
		}
		else
		{
			car.numberOfDoors = 5;
		}
		car.engineSize = (float)Math.Round(UnityEngine.Random.Range(1f, 2.1f), 1);
		car.fuelType = fuelTypes[UnityEngine.Random.Range(0, fuelTypes.Count)];
		car._gearbox = (Car.gearbox)UnityEngine.Random.Range(0, 2);
		car.vehicleType = "Car";
		int num = UnityEngine.Random.Range(1200, 3500);
		int num2 = num * (11 * car.numberOfDoors) / 10;
		int num3 = 0;
		if (car.fuelType == "Petrol")
		{
			num3 = UnityEngine.Random.Range(500, 2500);
		}
		else if (car.fuelType == "Diesel")
		{
			num3 = UnityEngine.Random.Range(1000, 3000);
		}
		else if (car.fuelType == "Electric")
		{
			num3 = UnityEngine.Random.Range(4500, 6000);
		}
		else if (car.fuelType == "Flying")
		{
			num3 = UnityEngine.Random.Range(200000, 279000);
			car.vehicleType = "Flying Car";
		}
		if (car.fuelType == "Electric" || car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType.ToLower();
		}
		else
		{
			car.name = car.engineSize + "L engine, " + car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType.ToLower();
		}
		if (car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.vehicleType.ToLower();
		}
		car.value = Economy.Price(num + num2 + num3);
		cars.Add(car);
		int num4 = car.value / 1000;
		carList.DataSource.Add(car.name + " (" + num4 + "k)");
	}

	private void generateSUV()
	{
		Car car = new Car();
		car.numberOfDoors = 5;
		car.engineSize = (float)Math.Round(UnityEngine.Random.Range(1.4f, 2.1f), 1);
		car.fuelType = fuelTypes[UnityEngine.Random.Range(0, fuelTypes.Count)];
		car._gearbox = (Car.gearbox)UnityEngine.Random.Range(0, 2);
		car.vehicleType = "SUV";
		int num = UnityEngine.Random.Range(2000, 5000);
		int num2 = num * (11 * car.numberOfDoors) / 10;
		int num3 = 0;
		if (car.fuelType == "Petrol")
		{
			num3 = UnityEngine.Random.Range(500, 2500);
		}
		else if (car.fuelType == "Diesel")
		{
			num3 = UnityEngine.Random.Range(1000, 3000);
		}
		else if (car.fuelType == "Electric")
		{
			num3 = UnityEngine.Random.Range(4500, 6000);
		}
		else if (car.fuelType == "Flying")
		{
			num3 = UnityEngine.Random.Range(200000, 279000);
			car.vehicleType = "flying SUV";
		}
		if (car.fuelType == "Electric" || car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType;
		}
		else
		{
			car.name = car.engineSize + "L engine, " + car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType;
		}
		if (car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.vehicleType;
		}
		car.value = Economy.Price(num + num2 + num3);
		cars.Add(car);
		int num4 = car.value / 1000;
		carList.DataSource.Add(car.name + " (" + num4 + "k)");
	}

	private void generateLimousine()
	{
		Car car = new Car();
		car.numberOfDoors = 4;
		car.engineSize = (float)Math.Round(UnityEngine.Random.Range(1.4f, 2.1f), 1);
		car.fuelType = fuelTypes[UnityEngine.Random.Range(0, fuelTypes.Count)];
		car._gearbox = (Car.gearbox)UnityEngine.Random.Range(0, 2);
		car.vehicleType = "Limousine";
		int num = UnityEngine.Random.Range(15000, 35000);
		int num2 = num * (11 * car.numberOfDoors) / 10;
		int num3 = 0;
		if (car.fuelType == "Petrol")
		{
			num3 = UnityEngine.Random.Range(500, 2500);
		}
		else if (car.fuelType == "Diesel")
		{
			num3 = UnityEngine.Random.Range(1000, 3000);
		}
		else if (car.fuelType == "Electric")
		{
			num3 = UnityEngine.Random.Range(4500, 6000);
		}
		else if (car.fuelType == "Flying")
		{
			num3 = UnityEngine.Random.Range(200000, 279000);
			car.vehicleType = "flying Limo";
		}
		if (car.fuelType == "Electric" || car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType;
		}
		else
		{
			car.name = car.engineSize + "L engine, " + car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType;
		}
		if (car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.vehicleType;
		}
		car.value = Economy.Price(num + num2 + num3);
		cars.Add(car);
		int num4 = car.value / 1000;
		carList.DataSource.Add(car.name + " (" + num4 + "k)");
	}

	private void generateSportsCar()
	{
		Car car = new Car();
		car.numberOfDoors = 2;
		car.engineSize = (float)Math.Round(UnityEngine.Random.Range(5f, 8.1f), 1);
		car.fuelType = fuelTypes[UnityEngine.Random.Range(0, fuelTypes.Count)];
		car._gearbox = (Car.gearbox)UnityEngine.Random.Range(0, 2);
		car.vehicleType = "Sports Car";
		int num = UnityEngine.Random.Range(15000, 55000);
		int num2 = num * (11 * car.numberOfDoors) / 10;
		int num3 = 0;
		if (car.fuelType == "Petrol")
		{
			num3 = UnityEngine.Random.Range(500, 2500);
		}
		else if (car.fuelType == "Diesel")
		{
			num3 = UnityEngine.Random.Range(1000, 3000);
		}
		else if (car.fuelType == "Electric")
		{
			num3 = UnityEngine.Random.Range(4500, 6000);
		}
		else if (car.fuelType == "Flying")
		{
			num3 = UnityEngine.Random.Range(250000, 350000);
			car.vehicleType = "Flying Car";
		}
		if (car.fuelType == "Electric" || car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType.ToLower();
		}
		else
		{
			car.name = car.engineSize + "L engine, " + car.numberOfDoors + " door " + car.fuelType.ToString().ToLower() + " " + car.vehicleType.ToLower();
		}
		if (car.fuelType == "Flying")
		{
			car.name = car.numberOfDoors + " door " + car.vehicleType.ToLower();
		}
		car.value = Economy.Price(num + num2 + num3);
		cars.Add(car);
		int num4 = car.value / 1000;
		carList.DataSource.Add(car.name + " (" + num4 + "k)");
	}

	public void SelectCar()
	{
		selectedCarName = carList.DataSource[carList.SelectedIndex];
		int num = selectedCarName.IndexOf("(");
		if (num > 0)
		{
			selectedCarName = selectedCarName.Substring(0, num).Trim();
		}
	}

	public void SelectOwnedCar()
	{
		selectedCarName = ownedCarList.DataSource[ownedCarList.SelectedIndex];
		int num = selectedCarName.IndexOf("(");
		if (num > 0)
		{
			selectedCarName = selectedCarName.Substring(0, num).Trim();
		}
	}

	public void buyCar()
	{
		if (carList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a vehicle...");
			return;
		}
		Car car = cars[carList.SelectedIndex];
		if (player.bankBalance >= car.value)
		{
			GetCar(car);
		}
		else if (player.bankBalance < car.value)
		{
			EventHandler.instance.GeneralAlert(":(", "You can't afford this " + car.vehicleType.ToLower() + ".");
		}
	}

	public void GetCar(Car tempCar)
	{
		EventHandler.instance.GeneralAlert("Congratulations!", "You bought the " + tempCar.vehicleType.ToLower() + " for " + tempCar.value.ToString("N0"));
		EventHandler.instance.GenericEvent("\nI bought " + GrammarHandler.instance.AorAn(tempCar.vehicleType) + tempCar.vehicleType.ToLower() + " for " + tempCar.value.ToString("N0") + ".", false);
		player.bankBalance -= tempCar.value;
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQHA", 100.0, (bool success) =>
			{
			});
		}
		Car car = tempCar;
		car.owned = true;
		tempCar = car;
		player.cars.Add(tempCar);
		ownedCarList.Add(tempCar.name);
		cars.RemoveAt(carList.SelectedIndex);
		carList.DataSource.RemoveAt(carList.SelectedIndex);
	}

	public void sellCar()
	{
		if (ownedCarList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a vehicle...");
			return;
		}
		Car car = player.cars[ownedCarList.SelectedIndex];
		if (!car.stolen)
		{
			CarSold(car);
		}
		else if (UnityEngine.Random.Range(0, 2) == 0)
		{
			EventHandler.instance.GenericEvent("\nI was reported for selling a stolen " + car.name + ".", false);
			PrisonHandler.instance.Arrested(You.instance, "car theft", "selling a stolen vehicle");
			MenuHandler.instance.OpenEventsPage();
			EventHandler.instance.GenericEvent("\nThe police returned the " + car.name + " to it's owner.", false);
			You.instance.cars.Remove(car);
		}
		else
		{
			CarSold(car);
		}
	}

	public void CarSold(Car tempCar)
	{
		EventHandler.instance.GeneralAlert("Congratulations!", "You sold the " + tempCar.vehicleType.ToLower() + " for " + tempCar.value.ToString("N0"));
		EventHandler.instance.GenericEvent("\nI sold " + GrammarHandler.instance.AorAn(tempCar.vehicleType) + tempCar.vehicleType.ToLower() + " for " + tempCar.value.ToString("N0") + ".", false);
		player.bankBalance += tempCar.value;
		player.cars.Remove(tempCar);
		ownedCarList.DataSource.Remove(tempCar.name);
	}
}
