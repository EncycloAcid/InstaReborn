using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class PetsManager : MonoBehaviour
{
	[Serializable]
	public struct Pet
	{
		[Header("General Info")]
		public string petName;

		public string nickname;

		public bool setNickname;

		public int age;

		public int minLifespan;

		public int maxLifespan;

		public int lifespan;

		public string gender;

		public int minCost;

		public int maxCost;

		public int cost;

		public string youngStage;

		public int youngStageAge;

		public string maleName;

		public string femaleName;

		public string deathWord;

		public int yearAvailableFrom;

		public bool walkable;

		public bool displayVariationOnly;

		[Header("Variations")]
		public List<string> variations;
	}

	public static PetsManager instance;

	[Header("Data")]
	public TextAsset petsData;

	public List<Pet> pets = new List<Pet>();

	public List<Pet> petsAvailable = new List<Pet>();

	public TextAsset petBurialData;

	public string[] petBurialLocations;

	public ListView petList;

	[Header("UI")]
	public Dialog PetFuneralDialog;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		LoadPetData();
		LoadPetBurialLocations();
	}

	private void LoadPetData()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(petsData.text));
		string xpath = "//pets/pet";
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
			Pet item = new Pet
			{
				petName = firstChild.InnerText,
				minLifespan = int.Parse(nextSibling.InnerText),
				maxLifespan = int.Parse(nextSibling2.InnerText),
				gender = GetPetGender(),
				minCost = int.Parse(nextSibling3.InnerText),
				maxCost = int.Parse(nextSibling4.InnerText),
				youngStage = nextSibling5.InnerText,
				youngStageAge = int.Parse(nextSibling6.InnerText),
				maleName = nextSibling7.InnerText,
				femaleName = nextSibling8.InnerText,
				deathWord = nextSibling9.InnerText,
				yearAvailableFrom = int.Parse(nextSibling10.InnerText),
				walkable = Convert.ToBoolean(nextSibling11.InnerText),
				displayVariationOnly = Convert.ToBoolean(nextSibling12.InnerText)
			};
			List<string> list = new List<string>();
			XmlNodeList xmlNodeList2 = item2.SelectNodes("./variations");
			foreach (XmlNode item3 in xmlNodeList2)
			{
				for (int i = 0; i < item3.ChildNodes.Count; i++)
				{
					list.Add(item3.ChildNodes[i].InnerText);
				}
			}
			item.variations = list;
			pets.Add(item);
		}
	}

	private void LoadPetBurialLocations()
	{
		if (petBurialData != null)
		{
			petBurialLocations = petBurialData.text.Split('\n');
		}
	}

	public void GeneratePets()
	{
		petsAvailable.Clear();
		if (petList.DataSource.Count > 0)
		{
			petList.Clear();
		}
		for (int i = 0; i < 15; i++)
		{
			Pet pet = default(Pet);
			pet = pets[UnityEngine.Random.Range(0, pets.Count)];
			Pet pet2 = default(Pet);
			pet2 = pet;
			pet2.lifespan = UnityEngine.Random.Range(pet2.minLifespan, pet2.maxLifespan);
			pet2.cost = Economy.Price(UnityEngine.Random.Range(pet2.minCost, pet2.maxCost));
			pet2.age = UnityEngine.Random.Range(0, pet2.minLifespan / 2);
			if (pet2.displayVariationOnly)
			{
				pet2.petName = pet2.variations[UnityEngine.Random.Range(0, pet2.variations.Count)];
			}
			else
			{
				pet2.petName = pet2.variations[UnityEngine.Random.Range(0, pet2.variations.Count)] + " " + pet2.petName;
			}
			pet2.petName = GrammarHandler.instance.RemoveLeadingSpace(pet2.petName);
			if (pet2.yearAvailableFrom <= YearHandler.instance.currentYear)
			{
				petsAvailable.Add(pet2);
				petList.Add(pet2.petName + " (" + pet2.cost + ")");
			}
		}
	}

	public void PetsUnlocked()
	{
		foreach (Pet pet in pets)
		{
			if (pet.yearAvailableFrom == YearHandler.instance.currentYear)
			{
				EventHandler.instance.GenericEvent("\n" + pet.petName + "s are now available to buy as pets.", false);
				break;
			}
		}
	}

	public void PetsAging()
	{
		for (int i = 0; i < You.instance.ownedPets.Count; i++)
		{
			Pet value = You.instance.ownedPets[i];
			value.age++;
			You.instance.ownedPets[i] = value;
			You.instance.happiness += UnityEngine.Random.Range(0, 3);
			if (You.instance.ownedPets[i].age >= You.instance.ownedPets[i].lifespan)
			{
				PetDies(You.instance.ownedPets[i]);
			}
		}
	}

	public void PetDies(Pet pet)
	{
		EventHandler.instance.GenericEvent("\nMy " + GetPetName(pet) + " " + pet.deathWord + " at the age of " + pet.age + " years old.", false);
		PetFuneral(pet);
		You.instance.happiness -= pet.age;
	}

	private void PetFuneral(Pet selectedPet)
	{
		Dialog dialog = PetFuneralDialog.Clone();
		string title = "Pet Cemetery";
		string message = "Your " + instance.GetPetName(selectedPet) + " " + selectedPet.deathWord + " at the age of " + selectedPet.age + " years old.\n\nWhat will you do?";
		DialogActions buttons = new DialogActions
		{
			{
				"Bury",
				() => PetFuneralOutcome(selectedPet, "Burial")
			},
			{
				"Cremate",
				() => PetFuneralOutcome(selectedPet, "Cremate")
			},
			{
				"Flush",
				() => PetFuneralOutcome(selectedPet, "Flush")
			}
		};
		string focusButton = "Burial";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool PetFuneralOutcome(Pet pet, string selection)
	{
		if (selection.Equals("Burial"))
		{
			string text = petBurialLocations[UnityEngine.Random.Range(0, petBurialLocations.Length)];
			EventHandler.instance.GenericEvent("\nI buried my " + GetPetName(pet) + " " + text + ".", false);
		}
		else if (selection.Equals("Cremate"))
		{
			EventHandler.instance.GenericEvent("\nI cremated my " + GetPetName(pet) + ".", false);
		}
		else if (selection.Equals("Flush"))
		{
			EventHandler.instance.GenericEvent("\nI flushed my " + GetPetName(pet) + " down the toilet.", false);
			if (UnityEngine.Random.Range(0, 4) == 0)
			{
				EventHandler.instance.GenericEvent("\nMy dead " + GetPetName(pet) + " is stuck in the toilet!", false);
				if (You.instance.houses.Count > 0)
				{
					HouseEvents.instance.pipesBurst("my " + GetPetName(pet) + " is stuck in the toilet");
				}
			}
		}
		You.instance.ownedPets.Remove(pet);
		return true;
	}

	public string GetPetName(Pet pet)
	{
		string empty = string.Empty;
		if (!pet.setNickname)
		{
			return pet.petName;
		}
		return pet.petName + " (" + pet.nickname + ")";
	}

	public string GetPetGender()
	{
		string empty = string.Empty;
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			return "Male";
		}
		return "Female";
	}
}
