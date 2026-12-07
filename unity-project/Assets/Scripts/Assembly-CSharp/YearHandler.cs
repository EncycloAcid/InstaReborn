using System.Collections.Generic;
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

	// Milestone keys other systems can check (e.g. jobs.txt <unlockedBy>). The four original milestones
	// keep their own fields and effects above; these keys map onto them.
	public const string ElectricCars = "electriccars";
	public const string FlyingCars = "flyingcars";
	public const string SocialMediaKey = "socialmedia";
	public const string SpaceTourismKey = "spacetourism";
	public const string Smartphones = "smartphones";
	public const string Crypto = "crypto";
	public const string Streaming = "streaming";
	public const string Esports = "esports";
	public const string GigEconomy = "gigeconomy";
	public const string RemoteWork = "remotework";
	public const string AI = "ai";
	public const string SelfDrivingCars = "selfdrivingcars";
	public const string HomeRobots = "homerobots";

	private class Milestone
	{
		public string key;
		public int year;
		public string message;
	}

	// Newer world events: each fires once, in a random year from its range (like the originals).
	private readonly List<Milestone> milestones = new List<Milestone>();

	private readonly HashSet<string> unlocked = new HashSet<string>();

	private void Awake()
	{
		instance = this;
		LifeTimeline.Reset(); // statics outlive the scene; a scene load is a new life
		EducationPlus.Reset();
		electricCarYear = Random.Range(2010, 2014);
		flyingCarYear = Random.Range(2077, 2082);
		socialMediaYear = Random.Range(2004, 2007);
		spaceTourismYear = Random.Range(2030, 2046);
		Add(Smartphones, 2007, 2010, "Smartphones are now in almost everyone's pocket.");
		Add(Crypto, 2009, 2012, "A new digital currency called Bitcoin has appeared online. Most people think it's a fad.");
		Add(Streaming, 2011, 2014, "Live streaming has taken off. Some people now make a living broadcasting themselves online.");
		Add(Esports, 2012, 2016, "Esports tournaments are now selling out stadiums, with huge prize pools.");
		Add(GigEconomy, 2012, 2016, "App-based delivery and ride-hailing services have taken over the high street.");
		Add(RemoteWork, 2020, 2021, "Working from home has become normal for millions of people.");
		Add(AI, 2022, 2025, "AI assistants that can write, talk and code have gone mainstream.");
		Add(SelfDrivingCars, 2032, 2041, "Self-driving cars are now a common sight on the roads.");
		Add(HomeRobots, 2045, 2061, "Household robots have become affordable for ordinary families.");
	}

	private void Add(string key, int fromYear, int toYear, string message)
	{
		milestones.Add(new Milestone
		{
			key = key,
			year = Random.Range(fromYear, toYear + 1),
			message = message
		});
	}

	// True once the milestone has happened in this life's world (empty key = always).
	public bool IsUnlocked(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return true;
		}
		switch (key)
		{
		case ElectricCars:
			return electricCarsAvailable;
		case FlyingCars:
			return flyingCarsAvailable;
		case SocialMediaKey:
			return socialMediaAvailable;
		case SpaceTourismKey:
			return spaceTourisAvailable;
		}
		return unlocked.Contains(key);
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
		unlocked.Clear();
		foreach (Milestone m in milestones)
		{
			if (currentYear >= m.year)
			{
				unlocked.Add(m.key);
			}
		}
	}

	public void YearUnlocker()
	{
		if (currentYear == electricCarYear)
		{
			ElectricCarsArrive();
		}
		if (currentYear == flyingCarYear)
		{
			FlyingCarsArrive();
		}
		if (currentYear == socialMediaYear)
		{
			SocialMedia();
		}
		if (currentYear == spaceTourismYear)
		{
			SpaceTourism();
		}
		RealCompanies.YearlyUpdate(JobsHandler.instance, currentYear);
		StockMarket.YearlyUpdate(currentYear);
		foreach (Milestone m in milestones)
		{
			if (currentYear == m.year && unlocked.Add(m.key))
			{
				EventHandler.instance.GenericEvent("\n" + m.message, false);
			}
		}
	}

	private void ElectricCarsArrive()
	{
		EventHandler.instance.GenericEvent("\nElectric cars have entered mainstream production.", false);
		electricCarsAvailable = true;
		CarHandler.instance.fuelTypes.Add("Electric");
	}

	private void FlyingCarsArrive()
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
