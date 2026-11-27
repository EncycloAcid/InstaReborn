using UnityEngine;

public class YearHandler : MonoBehaviour
{
	public static YearHandler instance;

	public int currentYear;

	[Header("Cars")]
	public int electricCarYear;

	public bool electricCarsAvailable;

	public int flyingCarYear;

	public bool flyingCarsAvailable;

	[Header("Social Media")]
	public int socialMediaYear;

	public bool socialMediaAvailable;

	[Header("Space Tourism")]
	public int spaceTourismYear;

	public bool spaceTourisAvailable;

	private void Awake()
	{
		instance = this;
		electricCarYear = Random.Range(2007, 2010);
		flyingCarYear = Random.Range(2077, 2082);
		socialMediaYear = Random.Range(2002, 2004);
		spaceTourismYear = Random.Range(2025, 2050);
	}

	public void InitialUnlockCheck()
	{
		if (currentYear >= electricCarYear)
		{
			electricCarsAvailable = true;
			CarHandler.instance.fuelTypes.Add("Electric");
		}
		if (currentYear >= flyingCarYear)
		{
			flyingCarsAvailable = true;
			CarHandler.instance.fuelTypes.Add("Flying");
		}
		if (currentYear >= socialMediaYear)
		{
			socialMediaAvailable = true;
		}
		if (currentYear >= spaceTourismYear)
		{
			spaceTourisAvailable = true;
		}
	}

	public void YearUnlocker()
	{
		if (currentYear == electricCarYear)
		{
			ElectricCars();
		}
		if (currentYear == flyingCarYear)
		{
			FlyingCars();
		}
		if (currentYear == socialMediaYear)
		{
			SocialMedia();
		}
		if (currentYear == spaceTourismYear)
		{
			SpaceTourism();
		}
	}

	private void ElectricCars()
	{
		EventHandler.instance.GenericEvent("\nElectric cars have entered mainstream production.", false);
		electricCarsAvailable = true;
		CarHandler.instance.fuelTypes.Add("Electric");
	}

	private void FlyingCars()
	{
		EventHandler.instance.GenericEvent("\nFlying cars have been invented.", false);
		flyingCarsAvailable = true;
		CarHandler.instance.fuelTypes.Add("Flying");
	}

	private void SocialMedia()
	{
		EventHandler.instance.GenericEvent("\nSocial Media has become widespread.", false);
		socialMediaAvailable = true;
	}

	private void SpaceTourism()
	{
		EventHandler.instance.GenericEvent("\nPersonal spaceflight is now available to the public.", false);
		spaceTourisAvailable = true;
	}
}
