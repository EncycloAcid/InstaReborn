using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class WeddingPlanner : MonoBehaviour
{
	public int weddingNumber;

	public bool catering;

	public bool cake;

	public bool entertainment;

	public bool flowers;

	public bool photographer;

	public bool stationary;

	public string honeymoonDestination;

	public string flightClass;

	public int hotelRating;

	public int weddingCost;

	public Toggle checkCatering;

	public Toggle checkCake;

	public Toggle checkEntertainment;

	public Toggle checkFlowers;

	public Toggle checkPhotographer;

	public Toggle checkStationary;

	public Dropdown honeymoonSelector;

	public Dropdown classOfTravelSelector;

	public Spinner hotelRatingSpin;

	public Text tweddingCost;

	public List<string> randomDestinations;

	public HashSet<string> unique_items;

	private void OnEnable()
	{
		GetHoneymoonDestinations();
	}

	private void Update()
	{
		catering = checkCatering.isOn;
		cake = checkCake.isOn;
		entertainment = checkEntertainment.isOn;
		flowers = checkFlowers.isOn;
		photographer = checkPhotographer.isOn;
		stationary = checkStationary.isOn;
		hotelRating = hotelRatingSpin.Value;
		GetCost();
		tweddingCost.text = "Wedding Cost: " + weddingCost.ToString("N0");
		honeymoonDestination = honeymoonSelector.captionText.text;
		flightClass = classOfTravelSelector.captionText.text;
	}

	private void GetHoneymoonDestinations()
	{
		honeymoonSelector.options.Clear();
		randomDestinations.Clear();
		if (!You.instance.CountryLivingIn.allowCitizenLeave)
		{
			honeymoonSelector.options.Add(new Dropdown.OptionData
			{
				text = You.instance.CountryLivingIn.countryName
			});
		}
		else
		{
			for (int i = 0; i < 10; i++)
			{
				int index = Random.Range(0, CountryHandler.instance.country.Count);
				randomDestinations.Add(CountryHandler.instance.country[index].countryName);
			}
			unique_items = new HashSet<string>(randomDestinations);
			foreach (string unique_item in unique_items)
			{
				honeymoonSelector.options.Add(new Dropdown.OptionData
				{
					text = unique_item
				});
			}
		}
		honeymoonSelector.RefreshShownValue();
	}

	private void GetCost()
	{
		int num = 0;
		int num2 = 0;
		if (classOfTravelSelector.captionText.text == "Economy")
		{
			num = 250;
		}
		else if (classOfTravelSelector.captionText.text == "Premium Economy")
		{
			num = 350;
		}
		else if (classOfTravelSelector.captionText.text == "Business")
		{
			num = 600;
		}
		else if (classOfTravelSelector.captionText.text == "First Class")
		{
			num = 1000;
		}
		if (catering)
		{
			num2 += 3063;
		}
		if (cake)
		{
			num2 += 296;
		}
		if (entertainment)
		{
			num2 += 682;
		}
		if (flowers)
		{
			num2 += 560;
		}
		if (photographer)
		{
			num2 += 1399;
		}
		if (stationary)
		{
			num2 += 240;
		}
		num2 += num * 2;
		int num3 = 87 * hotelRatingSpin.Value;
		num2 += num3;
		weddingCost = Economy.Price(num2);
	}

	public void getCountry()
	{
		honeymoonDestination = honeymoonSelector.captionText.text;
	}

	public bool Validate()
	{
		bool flag = honeymoonSelector.captionText.text.Trim().Length > 0;
		if (!flag)
		{
			honeymoonSelector.Select();
		}
		return flag;
	}
}
