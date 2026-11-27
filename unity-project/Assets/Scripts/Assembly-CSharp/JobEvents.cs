using UnityEngine;

public class JobEvents : MonoBehaviour
{
	public static JobEvents instance;

	private void Awake()
	{
		instance = this;
	}

	public void JobBasedEvents()
	{
		if (Random.Range(0, 16) == 0 && You.instance.currentJob.jobTitle.Equals("Taxi Driver"))
		{
			switch (Random.Range(0, 2))
			{
			case 0:
				TaxiDriverSlowDriver();
				break;
			case 1:
				TaxiDriverThrownObject();
				break;
			}
		}
	}

	private void TaxiDriverSlowDriver()
	{
		CarHandler.Car car = new CarHandler.Car();
		car = CarHandler.instance.cars[Random.Range(0, CarHandler.instance.cars.Count)];
		car.vehicleType = "Taxi";
		CarEvents.instance.CarTrafficEvent(car);
	}

	private void TaxiDriverThrownObject()
	{
		CarHandler.Car car = new CarHandler.Car();
		car = CarHandler.instance.cars[Random.Range(0, CarHandler.instance.cars.Count)];
		car.vehicleType = "Taxi";
		CarEvents.instance.SomeoneThrowSomethingAtCar(car);
	}
}
