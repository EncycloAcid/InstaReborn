using System.Collections.Generic;
using UnityEngine;

public class GenerationModeMaster : MonoBehaviour
{
	public static GenerationModeMaster instance;

	public Person data;

	public int yearPlayerDied;

	public Person father;

	public Person mother;

	public List<Person> childsChildren = new List<Person>();

	public List<Person> childsSiblings = new List<Person>();

	[Header("Inheritance Settings")]
	public bool transferInheritance;

	public long playerMoneyToPassOn;

	public bool transferRealEstate;

	public List<HouseHandler.House> realEstateToPassOn = new List<HouseHandler.House>();

	public bool transferPaintings;

	public List<ArtistHandler.Painting> paintingsToPassOn = new List<ArtistHandler.Painting>();

	public bool transferPets;

	public List<PetsManager.Pet> petsToPassOn = new List<PetsManager.Pet>();

	public bool transferBusinesses;

	public List<JobsHandler.Company> businessesToPassOn = new List<JobsHandler.Company>();

	public bool GenerationModeOn;

	public void Awake()
	{
		Object.DontDestroyOnLoad(this);
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
