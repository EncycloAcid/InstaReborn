using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EmigrationDialog : MonoBehaviour
{
	public You player;

	public string emigrateDestination;

	public Dropdown emigrateSelector;

	public List<string> randomDestinations;

	public HashSet<string> unique_items;

	public Text warWarning;

	private void OnEnable()
	{
		emigrateSelector.options.Clear();
		randomDestinations.Clear();
		for (int i = 0; i < 10; i++)
		{
			int index = Random.Range(0, CountryHandler.instance.country.Count);
			randomDestinations.Add(CountryHandler.instance.country[index].countryName);
		}
		unique_items = new HashSet<string>(randomDestinations);
		foreach (string unique_item in unique_items)
		{
			emigrateSelector.options.Add(new Dropdown.OptionData
			{
				text = unique_item
			});
		}
		emigrateSelector.RefreshShownValue();
	}

	private void Update()
	{
		emigrateDestination = emigrateSelector.captionText.text;
		warCheck();
	}

	public void getCountry()
	{
		emigrateDestination = emigrateSelector.captionText.text;
		warCheck();
	}

	public bool Validate()
	{
		bool flag = emigrateSelector.captionText.text.Trim().Length > 0;
		if (!flag)
		{
			emigrateSelector.Select();
		}
		return flag;
	}

	private void warCheck()
	{
		for (int i = 0; i < WarHandler.instance.wars.Count; i++)
		{
			for (int j = 0; j < WarHandler.instance.wars[i].belligerents.Count; j++)
			{
				if (WarHandler.instance.wars[i].status == WarHandler.War.warStatus.Ongoing && WarHandler.instance.wars[i].belligerents[j].countryName == emigrateDestination)
				{
					warWarning.gameObject.SetActive(true);
					return;
				}
				warWarning.gameObject.SetActive(false);
			}
		}
	}
}
