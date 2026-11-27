using System;

[Serializable]
public class WeddingData
{
	public PersonData marriedTo;

	public bool catering;

	public bool cake;

	public bool entertainment;

	public bool flowers;

	public bool photographer;

	public bool stationary;

	public CountryHandler.Country honeymoonDestination;

	public int hotelRating;

	public int weddingCost;
}
