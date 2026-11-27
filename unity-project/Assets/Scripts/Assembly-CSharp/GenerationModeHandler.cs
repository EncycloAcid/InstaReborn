using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GenerationModeHandler : MonoBehaviour
{
	public static GenerationModeHandler instance;

	public GameObject GenerationModeDashboard;

	[Header("UI")]
	public Dropdown childrenDropdown;

	public Toggle passOnInheritanceBox;

	public Toggle passOnRealEstateBox;

	public Toggle passOnPaintingsBox;

	public Toggle passOnPetsBox;

	public Toggle passOnBusinessesBox;

	private List<Person> aliveChildren = new List<Person>();

	private void Awake()
	{
		instance = this;
	}

	private void OnEnable()
	{
		LoadChildren();
	}

	public void OpenGenerationModeDashboard()
	{
		GenerationModeDashboard.SetActive(true);
	}

	public void CloseGenerationModeDashboard()
	{
		GenerationModeDashboard.SetActive(false);
	}

	private void LoadChildren()
	{
		childrenDropdown.ClearOptions();
		aliveChildren.Clear();
		foreach (Person child in You.instance.children)
		{
			if (child.alive)
			{
				aliveChildren.Add(child);
			}
		}
		You.instance.children.Clear();
		foreach (Person aliveChild in aliveChildren)
		{
			childrenDropdown.options.Add(new Dropdown.OptionData
			{
				text = aliveChild.fullName
			});
		}
		foreach (Person aliveChild2 in aliveChildren)
		{
			You.instance.children.Add(aliveChild2);
		}
		childrenDropdown.RefreshShownValue();
		PreloadData();
	}

	public void PlayAsSelectedChild()
	{
		Person person = You.instance.children[childrenDropdown.value];
		LoadGenerationMode();
	}

	public void PreloadData()
	{
		Person person = You.instance.children[childrenDropdown.value];
		GenerationModeMaster.instance.data = person;
		GenerationModeMaster.instance.yearPlayerDied = YearHandler.instance.currentYear;
		GenerationModeMaster.instance.father = person.father;
		GenerationModeMaster.instance.mother = person.mother;
		GenerationModeMaster.instance.childsChildren.Clear();
		GenerationModeMaster.instance.childsSiblings.Clear();
		foreach (Person child in person.children)
		{
			GenerationModeMaster.instance.childsChildren.Add(child);
		}
		foreach (Person sibling in person.siblings)
		{
			GenerationModeMaster.instance.childsSiblings.Add(sibling);
		}
	}

	private void LoadGenerationMode()
	{
		GenerationModeMaster.instance.GenerationModeOn = true;
		OptionsHandler.instance.ObituaryNewLifeRandom();
	}

	public void ToggleInheritancePassOn()
	{
		GenerationModeMaster.instance.transferInheritance = passOnInheritanceBox.isOn;
		if (passOnInheritanceBox.isOn)
		{
			GenerationModeMaster.instance.playerMoneyToPassOn = You.instance.bankBalance;
		}
	}

	public void ToggleRealEstatePassOn()
	{
		GenerationModeMaster.instance.transferRealEstate = passOnRealEstateBox.isOn;
		if (passOnRealEstateBox.isOn)
		{
			GenerationModeMaster.instance.realEstateToPassOn = You.instance.houses;
		}
	}

	public void TogglePaintingPassOn()
	{
		GenerationModeMaster.instance.transferPaintings = passOnPaintingsBox.isOn;
		if (passOnPaintingsBox.isOn)
		{
			GenerationModeMaster.instance.paintingsToPassOn = You.instance.paintings;
		}
	}

	public void TogglePetsPassOn()
	{
		GenerationModeMaster.instance.transferPets = passOnPetsBox.isOn;
		if (passOnPetsBox.isOn)
		{
			GenerationModeMaster.instance.petsToPassOn = You.instance.ownedPets;
		}
	}

	public void ToggleBusinessesPassOn()
	{
		GenerationModeMaster.instance.transferBusinesses = passOnBusinessesBox.isOn;
		if (passOnBusinessesBox.isOn)
		{
			GenerationModeMaster.instance.businessesToPassOn = You.instance.playerOwnedBusinesses;
		}
	}
}
