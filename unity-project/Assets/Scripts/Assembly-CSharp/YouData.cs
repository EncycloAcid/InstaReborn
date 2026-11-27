using System;
using System.Collections.Generic;

[Serializable]
public class YouData : PersonData
{
	public string previousJob;

	public string qualificationText;

	public string savedGameVersion;

	public bool firstLove;

	public int generationNumber;

	public bool newLifePotenialBool;

	public List<string> newLifePotentialString;

	public List<string> newLifeBonusesString;

	public int birthYear;

	public int birthMonth;

	public int birthDay;

	public List<BandHandler.Artist> bands;

	public List<ArtistHandler.Painting> paintings;

	public int artistReputation;

	public int totalPaintingsPainted;

	public int totalPaintingsSold;

	public int totalPaintingsSoldValue;

	public int amountOfFights;

	public int amountOfOwnedHouses;

	public bool onSocialMedia;

	public long socialMediaFollowers;

	public int timesPicturesOfYouDrunk;

	public int timesCelebritySelfies;

	public int prisonerReputation;

	public bool fugitive;

	public bool enlistedMilitary;

	public int currentMilitaryRank;

	public int yearsOfMilitaryExperience;

	public int yearsInCurrentMilitaryRank;

	public long militaryEarnings;

	public bool veteran;

	public int militaryBehaviourStrikes;

	public bool onMilitaryTour;

	public List<JobsHandler.Company> playerOwnedBusinesses;
}
