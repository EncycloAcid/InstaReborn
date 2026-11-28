using System;
using UIWidgets;
using UnityEngine;

public class HolidayHandler : MonoBehaviour
{
	[Serializable]
	public struct Holiday
	{
		public enum holidayType
		{
			holiday = 0,
			honeymoon = 1,
			cruise = 2,
			space = 3
		}

		public CountryHandler.Country destination;

		public string travelClass;

		public int hotelRating;

		public int cost;

		public holidayType type;

		public int yearToGo;

		public bool been;

		public bool partnerGoing;

		public bool childrenGoing;
	}

	public You player;

	public Dialog holidayBookerD;

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player").GetComponent<You>();
	}

	public void HolidayCheck()
	{
		for (int i = 0; i < You.instance.holidays.Length; i++)
		{
			if (player.age == player.holidays[i].yearToGo && !player.holidays[i].been && player.alive)
			{
				HolidayEvents(player.holidays[i]);
			}
		}
	}

	public void BookHoliday(string place, string travelClass, int hotelRating, int cost, bool partnerGoing, bool childrenGoing, int yearToGo, bool honeymoon)
	{
		int num = player.holidays.Length;
		Array.Resize(ref player.holidays, num + 1);
		CountryHandler.Country destination = default(CountryHandler.Country);
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (CountryHandler.instance.country[i].countryName == place)
			{
				destination = CountryHandler.instance.country[i];
			}
		}
		player.holidays[num].travelClass = travelClass;
		player.holidays[num].destination = destination;
		player.holidays[num].hotelRating = hotelRating;
		player.holidays[num].cost = cost;
		player.holidays[num].yearToGo = yearToGo;
		player.holidays[num].partnerGoing = partnerGoing;
		player.holidays[num].childrenGoing = childrenGoing;
		if (honeymoon)
		{
			player.holidays[num].type = Holiday.holidayType.honeymoon;
		}
		else if (travelClass == "Cruise")
		{
			player.holidays[num].type = Holiday.holidayType.cruise;
		}
		else if (travelClass == "Space Travel")
		{
			player.holidays[num].type = Holiday.holidayType.space;
		}
		else
		{
			player.holidays[num].type = Holiday.holidayType.holiday;
		}
		player.bankBalance -= player.holidays[num].cost;
		if (travelClass == "Space Travel")
		{
			EventHandler.instance.GenericEvent("\nI booked a flight into space.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent(string.Concat("\nI booked a ", player.holidays[num].type, " to ", player.holidays[num].destination.countryName, "."), false);
		}
		if (!honeymoon)
		{
			if (partnerGoing && childrenGoing)
			{
				EventHandler.instance.GenericEvent("\nMy family is coming with me.", false);
				player.relationshipStability += 10;
			}
			else if (partnerGoing)
			{
				EventHandler.instance.GenericEvent("\nMy partner is coming with me.", false);
				player.relationshipStability += 10;
			}
			else if (childrenGoing)
			{
				if (player.children.Count == 1)
				{
					EventHandler.instance.GenericEvent("\nMy child is coming with me.", false);
				}
				if (player.children.Count > 1)
				{
					EventHandler.instance.GenericEvent("\nMy children are coming with me.", false);
				}
			}
		}
		player.holidays[num].been = false;
		HolidayCheck();
	}

	public void HolidayEvents(Holiday holiday)
	{
		int num = UnityEngine.Random.Range(0, 100);
		int num2 = UnityEngine.Random.Range(1, 15);
		if (holiday.travelClass.Contains("Economy"))
		{
			if (num <= 75)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had a fantastic ", holiday.type, " in ", holiday.destination.countryName, "."), false);
				player.happiness += 25;
			}
			else if (num > 75 && num <= 90)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had an okay ", holiday.type, " in ", holiday.destination.countryName, "."), false);
				EventHandler.instance.GenericEvent("My flight was delayed for " + num2 + " hour(s).", false);
				player.happiness -= num2;
			}
			else if (num > 90 && num <= 100)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had an okay ", holiday.type, " in ", holiday.destination.countryName, "."), false);
				EventHandler.instance.GenericEvent("My luggage was lost.", false);
				player.happiness -= 10;
			}
		}
		else if (holiday.travelClass == "Space Travel")
		{
			if (num <= 90)
			{
				EventHandler.instance.GenericEvent("\nI had a fantastic flight into space.", false);
				player.happiness += 25;
			}
			else if (num > 90 && num <= 95)
			{
				EventHandler.instance.GenericEvent("\nI had an okay flight into space.", false);
				EventHandler.instance.GenericEvent("Takeoff was delayed for " + num2 + " hour(s).", false);
				player.happiness -= num2;
			}
			else if (num > 95 && num <= 100)
			{
				EventHandler.instance.GenericEvent("\nI had an okay flight into space.", false);
				EventHandler.instance.GenericEvent("My luggage was sucked out of the rocket.", false);
				player.happiness -= 10;
			}
		}
		else if (holiday.travelClass != "Cruise")
		{
			if (num <= 90)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had a fantastic ", holiday.type, " in ", holiday.destination.countryName, "."), false);
				player.happiness += 25;
			}
			else if (num > 90 && num <= 95)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had an okay ", holiday.type, " in ", holiday.destination.countryName, "."), false);
				EventHandler.instance.GenericEvent("My flight was delayed for " + num2 + " hour(s).", false);
				player.happiness -= num2;
			}
			else if (num > 95 && num <= 100)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had an okay ", holiday.type, " in ", holiday.destination.countryName, "."), false);
				EventHandler.instance.GenericEvent("My luggage was lost.", false);
				player.happiness -= 10;
			}
		}
		else if (holiday.travelClass == "Cruise")
		{
			if (num <= 90)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had a fantastic ", holiday.type, " to ", holiday.destination.countryName, "."), false);
				player.happiness += 25;
			}
			else if (num > 90 && num <= 95)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had an okay ", holiday.type, " to ", holiday.destination.countryName, "."), false);
				EventHandler.instance.GenericEvent("The weather was bad.", false);
				player.happiness -= num2;
			}
			else if (num > 95 && num <= 98)
			{
				EventHandler.instance.GenericEvent(string.Concat("\nI had an okay ", holiday.type, " to ", holiday.destination.countryName, "."), false);
				EventHandler.instance.GenericEvent("There were frequent power outages.", false);
				player.happiness -= num2;
			}
			else if (num > 98 && num <= 100)
			{
				string[] array = new string[4] { "the cruise ship hit an underwater rock", "the cruise ship hit an iceberg", "the cruise ship was lost during a storm", "the cruise ship was overloaded and capsized" };
				string text = array[UnityEngine.Random.Range(0, array.Length)];
				if (!CustomCharacterHandler.instance.disableAchievements)
				{
					LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQGg", 100.0, (bool success) =>
					{
					});
				}
				if (holiday.partnerGoing)
				{
					player.partner.death(player.partner, "drowning because " + text);
				}
				if (holiday.childrenGoing)
				{
					for (int num3 = 0; num3 < player.children.Count; num3++)
					{
						player.children[num3].death(player.children[num3], "drowning because " + text);
					}
				}
				int num4 = UnityEngine.Random.Range(0, 100);
				if (num4 <= 95)
				{
					player.death(player, "drowning because " + text);
				}
				else
				{
					SocialHandler.instance.SwimAshoreAfterSinking(text);
				}
			}
		}
		for (int num5 = 0; num5 < player.holidays.Length; num5++)
		{
			if (player.holidays[num5].destination.countryName == holiday.destination.countryName && player.holidays[num5].yearToGo == holiday.yearToGo)
			{
				Holiday holiday2 = player.holidays[num5];
				holiday2.been = true;
				player.holidays[num5] = holiday2;
			}
		}
	}

	public void BookHolidayDialog()
	{
		Dialog holsBook = holidayBookerD.Clone();
		Dialog dialog = holsBook;
		string title = "Getaway";
		DialogActions buttons = new DialogActions
		{
			{
				"Book Holiday",
				() => ValidateHolidayDestination(holsBook.GetComponent<HolidayBooker>(), holsBook.GetComponent<HolidayBooker>().holidayDestination, holsBook.GetComponent<HolidayBooker>().flightClass, holsBook.GetComponent<HolidayBooker>().hotelRating, holsBook.GetComponent<HolidayBooker>().cost, holsBook.GetComponent<HolidayBooker>().partnerGoing, holsBook.GetComponent<HolidayBooker>().childrenGoing, holsBook.GetComponent<HolidayBooker>().yearFor, false)
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Book Holiday", null, null, true, null, modalColor);
	}

	private bool ValidateHolidayDestination(HolidayBooker holidayBook, string place, string travelClass, int hotelRating, int cost, bool partnerGoing, bool childrenGoing, int yearToGo, bool honeymoon)
	{
		if (!holidayBook.Validate())
		{
			return false;
		}
		if (player.bankBalance >= cost)
		{
			bookHols(place, travelClass, hotelRating, cost, partnerGoing, childrenGoing, yearToGo, honeymoon);
		}
		else
		{
			MoneyHandler.instance.CantAfford(cost);
		}
		return true;
	}

	public bool bookHols(string place, string travelClass, int hotelRating, int cost, bool partnerGoing, bool childrenGoing, int yearToGo, bool honeymoon)
	{
		BookHoliday(place, travelClass, hotelRating, cost, partnerGoing, childrenGoing, yearToGo, honeymoon);
		return true;
	}
}
