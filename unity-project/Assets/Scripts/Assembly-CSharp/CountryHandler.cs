using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

public class CountryHandler : MonoBehaviour
{
	[Serializable]
	public struct Country
	{
		public enum GovernmentType
		{
			Democracy = 0,
			Dictatorship = 1
		}

		public enum HurricaneType
		{
			Hurricane = 0,
			Typhoon = 1
		}

		[Header("General Info")]
		public string countryName;

		public int population;

		public int areaInSqKm;

		public int populationDensityInSqKm;

		public string nationality;

		public string capital;

		[Header("Geography")]
		public string continent;

		public List<string> borderingCountries;

		public bool landLocked;

		[Header("Financial")]
		public long GDP;

		public long GDPPerCapita;

		public int avgCountryIncome;

		[Header("Government")]
		public bool rogueState;

		public GovernmentType governmentType;

		public int internationalRelationIndex;

		[Header("Names")]
		public bool reversedName;

		public bool doubleBarrel;

		public bool patronymic;

		public List<string> maleNames;

		public List<string> femaleNames;

		public List<string> surnames;

		[Header("Ages")]
		public int retirementAgeMale;

		public int retirementAgeFemale;

		public int drivingAge;

		[Header("Policies")]
		public bool allowProstitution;

		public bool allowRefugees;

		public bool freeHealthcare;

		public bool allowSocialMedia;

		public bool allowCitizenLeave;

		public bool canBeJailedForOnlineStatus;

		[Header("Disasters")]
		public bool hasFloods;

		public bool hasEarthquakes;

		public bool hasMudslides;

		public bool hasStorms;

		public bool hasTornadoes;

		public bool hasHurricanes;

		public HurricaneType hurricaneType;

		public float maximumRichterScale;

		[Header("Military")]
		public float activeArmyPerCapita;

		public int armySize;
	}

	[Serializable]
	public class relations
	{
		public Country country;

		public int relationship;
	}

	[Serializable]
	public class Union
	{
		public string name;

		public bool economic;

		public bool political;

		public List<Country> members = new List<Country>();
	}

	public TextAsset countryNames;

	public string[] dialogLines;

	public List<Country> country = new List<Country>();

	public TextAsset countryData;

	public static CountryHandler instance;

	public bool applyForCitizenship;

	public void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		loadCountryXML();
		loadRelations();
	}

	private void loadCountryXML()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(countryData.text));
		string xpath = "//countries/country";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			XmlNode nextSibling3 = nextSibling2.NextSibling;
			XmlNode nextSibling4 = nextSibling3.NextSibling;
			XmlNode nextSibling5 = nextSibling4.NextSibling;
			XmlNode nextSibling6 = nextSibling5.NextSibling;
			XmlNode nextSibling7 = nextSibling6.NextSibling;
			XmlNode nextSibling8 = nextSibling7.NextSibling;
			XmlNode nextSibling9 = nextSibling8.NextSibling;
			XmlNode nextSibling10 = nextSibling9.NextSibling;
			XmlNode nextSibling11 = nextSibling10.NextSibling;
			XmlNode nextSibling12 = nextSibling11.NextSibling;
			XmlNode nextSibling13 = nextSibling12.NextSibling;
			XmlNode nextSibling14 = nextSibling13.NextSibling;
			XmlNode nextSibling15 = nextSibling14.NextSibling;
			XmlNode nextSibling16 = nextSibling15.NextSibling;
			XmlNode nextSibling17 = nextSibling16.NextSibling;
			XmlNode nextSibling18 = nextSibling17.NextSibling;
			XmlNode nextSibling19 = nextSibling18.NextSibling;
			XmlNode nextSibling20 = nextSibling19.NextSibling;
			XmlNode nextSibling21 = nextSibling20.NextSibling;
			XmlNode nextSibling22 = nextSibling21.NextSibling;
			XmlNode nextSibling23 = nextSibling22.NextSibling;
			XmlNode nextSibling24 = nextSibling23.NextSibling;
			XmlNode nextSibling25 = nextSibling24.NextSibling;
			XmlNode nextSibling26 = nextSibling25.NextSibling;
			XmlNode nextSibling27 = nextSibling26.NextSibling;
			XmlNode nextSibling28 = nextSibling27.NextSibling;
			XmlNode nextSibling29 = nextSibling28.NextSibling;
			Country item = default(Country);
			item.countryName = firstChild.InnerText;
			item.population = int.Parse(nextSibling.InnerText);
			item.areaInSqKm = int.Parse(nextSibling2.InnerText);
			item.populationDensityInSqKm = item.population / item.areaInSqKm;
			item.nationality = nextSibling3.InnerText;
			item.capital = nextSibling4.InnerText;
			item.continent = nextSibling5.InnerText;
			item.landLocked = Convert.ToBoolean(nextSibling6.InnerText);
			item.GDP = long.Parse(nextSibling7.InnerText);
			item.GDPPerCapita = item.GDP / item.population;
			item.avgCountryIncome = int.Parse(nextSibling8.InnerText);
			item.governmentType = (Country.GovernmentType)Enum.Parse(typeof(Country.GovernmentType), nextSibling9.InnerText);
			item.rogueState = Convert.ToBoolean(nextSibling10.InnerText);
			item.reversedName = Convert.ToBoolean(nextSibling11.InnerText);
			item.doubleBarrel = Convert.ToBoolean(nextSibling12.InnerText);
			item.retirementAgeMale = int.Parse(nextSibling13.InnerText);
			item.retirementAgeFemale = int.Parse(nextSibling14.InnerText);
			item.drivingAge = int.Parse(nextSibling15.InnerText);
			item.allowProstitution = Convert.ToBoolean(nextSibling16.InnerText);
			item.allowRefugees = Convert.ToBoolean(nextSibling17.InnerText);
			item.freeHealthcare = Convert.ToBoolean(nextSibling18.InnerText);
			item.allowSocialMedia = Convert.ToBoolean(nextSibling19.InnerText);
			item.canBeJailedForOnlineStatus = Convert.ToBoolean(nextSibling20.InnerText);
			item.allowCitizenLeave = Convert.ToBoolean(nextSibling21.InnerText);
			item.hasFloods = Convert.ToBoolean(nextSibling22.InnerText);
			item.hasEarthquakes = Convert.ToBoolean(nextSibling23.InnerText);
			item.hasMudslides = Convert.ToBoolean(nextSibling24.InnerText);
			item.hasStorms = Convert.ToBoolean(nextSibling25.InnerText);
			item.hasTornadoes = Convert.ToBoolean(nextSibling26.InnerText);
			item.hasHurricanes = Convert.ToBoolean(nextSibling27.InnerText);
			item.maximumRichterScale = float.Parse(nextSibling28.InnerText);
			item.activeArmyPerCapita = float.Parse(nextSibling29.InnerText);
			item.armySize = (int)item.activeArmyPerCapita * (item.population / 1000);
			List<string> list = new List<string>();
			XmlNodeList xmlNodeList2 = item2.SelectNodes("./maleFirstnames");
			foreach (XmlNode item3 in xmlNodeList2)
			{
				for (int i = 0; i < item3.ChildNodes.Count; i++)
				{
					list.Add(item3.ChildNodes[i].InnerText);
				}
			}
			item.maleNames = list;
			List<string> list2 = new List<string>();
			XmlNodeList xmlNodeList3 = item2.SelectNodes("./femaleFirstnames");
			foreach (XmlNode item4 in xmlNodeList3)
			{
				for (int j = 0; j < item4.ChildNodes.Count; j++)
				{
					list2.Add(item4.ChildNodes[j].InnerText);
				}
			}
			item.femaleNames = list2;
			List<string> list3 = new List<string>();
			XmlNodeList xmlNodeList4 = item2.SelectNodes("./surnames");
			foreach (XmlNode item5 in xmlNodeList4)
			{
				for (int k = 0; k < item5.ChildNodes.Count; k++)
				{
					list3.Add(item5.ChildNodes[k].InnerText);
				}
			}
			item.surnames = list3;
			country.Add(item);
		}
	}

	public void loadRelations()
	{
		for (int i = 0; i < country.Count; i++)
		{
			Country value = country[i];
			if (country[i].rogueState)
			{
				value.internationalRelationIndex = 0;
			}
			else
			{
				value.internationalRelationIndex = 25;
			}
			country[i] = value;
		}
	}

	public void CountryYearlyUpdate()
	{
		for (int i = 0; i < country.Count; i++)
		{
			Country value = country[i];
			int num = Convert.ToInt32((double)value.population * 0.01);
			value.population = UnityEngine.Random.Range(value.population - num, value.population + num);
			value.GDPPerCapita = value.GDP / value.population;
			country[i] = value;
		}
		WarHandler.instance.updateRelations();
	}
}
