using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class HolidayBooker : MonoBehaviour
{
	public You player;

	public string holidayDestination;

	public string flightClass;

	public bool partnerGoing;

	public bool childrenGoing;

	public int hotelRating;

	public int cost;

	public int yearFor;

	public Dropdown holidaySelector;

	public Dropdown classOfTravelSelector;

	public Spinner hotelRatingSpin;

	public Toggle InvitePartnerToggle;

	public Toggle InviteChildrenToggle;

	public Spinner YearToGoSpin;

	public Spinner daysForCruiseSpin;

	public Text holidayLocationText;

	public Text holidayCost;

	public Text durationText;

	public Text hotelRatingText;

	public Text warWarning;

	public GameObject durationSpinner;

	public GameObject hotelRatingSpinner;

	public List<string> randomDestinations;

	public HashSet<string> unique_items;

	private void OnEnable()
	{
		holidaySelector.options.Clear();
		randomDestinations.Clear();
		GetHolidayDestinations();
		if (player.partner == null)
		{
			InvitePartnerToggle.isOn = false;
			InvitePartnerToggle.gameObject.SetActive(false);
		}
		else if (player.partner != null)
		{
			InvitePartnerToggle.gameObject.SetActive(true);
		}
		if (player.children.Count == 0)
		{
			InviteChildrenToggle.isOn = false;
			InviteChildrenToggle.gameObject.SetActive(false);
		}
		else if (player.children.Count > 0)
		{
			InviteChildrenToggle.gameObject.SetActive(true);
		}
		holidaySelector.RefreshShownValue();
		holidayDestination = holidaySelector.captionText.text;
		RefreshTravelOptions();
	}

	private void GetHolidayDestinations()
	{
		if (!You.instance.CountryLivingIn.allowCitizenLeave)
		{
			holidaySelector.options.Add(new Dropdown.OptionData
			{
				text = You.instance.CountryLivingIn.countryName
			});
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			int index = Random.Range(0, CountryHandler.instance.country.Count);
			randomDestinations.Add(CountryHandler.instance.country[index].countryName);
		}
		unique_items = new HashSet<string>(randomDestinations);
		foreach (string unique_item in unique_items)
		{
			holidaySelector.options.Add(new Dropdown.OptionData
			{
				text = unique_item
			});
		}
	}

	public void TravelCheck()
	{
		if (classOfTravelSelector.captionText.text == "Cruise")
		{
			holidaySelector.gameObject.SetActive(true);
			holidayLocationText.gameObject.SetActive(true);
			durationText.gameObject.SetActive(true);
			durationSpinner.gameObject.SetActive(true);
			hotelRatingText.gameObject.SetActive(false);
			hotelRatingSpinner.gameObject.SetActive(false);
		}
		else if (classOfTravelSelector.captionText.text == "Space Travel")
		{
			holidaySelector.gameObject.SetActive(false);
			holidayLocationText.gameObject.SetActive(false);
			durationText.gameObject.SetActive(false);
			durationSpinner.gameObject.SetActive(false);
			hotelRatingText.gameObject.SetActive(false);
			hotelRatingSpinner.gameObject.SetActive(false);
		}
		else
		{
			holidaySelector.gameObject.SetActive(true);
			holidayLocationText.gameObject.SetActive(true);
			durationText.gameObject.SetActive(false);
			durationSpinner.gameObject.SetActive(false);
			hotelRatingText.gameObject.SetActive(true);
			hotelRatingSpinner.gameObject.SetActive(true);
		}
	}

	private void RefreshTravelOptions()
	{
		classOfTravelSelector.options.Clear();
		classOfTravelSelector.options.Add(new Dropdown.OptionData
		{
			text = "Economy"
		});
		classOfTravelSelector.options.Add(new Dropdown.OptionData
		{
			text = "Premium Economy"
		});
		classOfTravelSelector.options.Add(new Dropdown.OptionData
		{
			text = "Business"
		});
		classOfTravelSelector.options.Add(new Dropdown.OptionData
		{
			text = "First Class"
		});
		TravelCheck();
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (holidayDestination.Equals(CountryHandler.instance.country[i].countryName) && !CountryHandler.instance.country[i].landLocked)
			{
				classOfTravelSelector.options.Add(new Dropdown.OptionData
				{
					text = "Cruise"
				});
			}
		}
		if (YearHandler.instance.spaceTourisAvailable)
		{
			classOfTravelSelector.options.Add(new Dropdown.OptionData
			{
				text = "Space Travel"
			});
		}
		classOfTravelSelector.RefreshShownValue();
	}

	private void Update()
	{
		flightClass = classOfTravelSelector.captionText.text;
		hotelRating = hotelRatingSpin.Value;
		yearFor = player.age + YearToGoSpin.Value;
		holidayDestination = holidaySelector.captionText.text;
		if (InvitePartnerToggle.isOn)
		{
			partnerGoing = true;
		}
		else
		{
			partnerGoing = false;
		}
		if (InviteChildrenToggle.isOn)
		{
			childrenGoing = true;
		}
		else
		{
			childrenGoing = false;
		}
		GetCost();
		holidayCost.text = "Holiday Cost: " + cost.ToString("N0");
		warCheck();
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
		else if (classOfTravelSelector.captionText.text == "Cruise")
		{
			num = daysForCruiseSpin.Value * 188;
		}
		else if (classOfTravelSelector.captionText.text == "Space Travel")
		{
			num = 150000;
		}
		num2 += num;
		if (partnerGoing)
		{
			num2 += num;
		}
		if (childrenGoing)
		{
			num2 += num * player.children.Count;
		}
		int num3 = 87 * hotelRatingSpin.Value;
		num2 += num3;
		cost = Economy.Price(num2);
	}

	public void getCountry()
	{
		holidayDestination = holidaySelector.captionText.text;
		RefreshTravelOptions();
		warCheck();
	}

	public bool Validate()
	{
		bool flag = holidaySelector.captionText.text.Trim().Length > 0;
		bool flag2 = cost <= You.instance.bankBalance;
		if (!flag)
		{
			holidaySelector.Select();
		}
		else if (!flag2)
		{
			MoneyHandler.instance.CantAfford(cost);
		}
		return flag && flag2;
	}

	private void warCheck()
	{
		for (int i = 0; i < WarHandler.instance.wars.Count; i++)
		{
			for (int j = 0; j < WarHandler.instance.wars[i].belligerents.Count; j++)
			{
				if (WarHandler.instance.wars[i].status == WarHandler.War.warStatus.Ongoing && holidayDestination.Equals(WarHandler.instance.wars[i].belligerents[j].countryName))
				{
					warWarning.gameObject.SetActive(true);
					return;
				}
				warWarning.gameObject.SetActive(false);
			}
		}
	}
}
