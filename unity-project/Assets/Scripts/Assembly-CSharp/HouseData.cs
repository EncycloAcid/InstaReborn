using System;
using System.Collections.Generic;

[Serializable]
public class HouseData
{
	public string name;

	public List<PersonData> occupants;

	public string propertyType;

	public int bills;

	public HouseHandler.Mortgage mortgage;

	public bool houseInsurance;

	public int numberOfBedrooms;

	public int numberOfBathrooms;

	public bool parking;

	public bool garden;

	public int value;

	public int boughtForPrice;

	public string taxBand;

	public int annualTax;

	public bool livingIn;

	public bool owned;
}
