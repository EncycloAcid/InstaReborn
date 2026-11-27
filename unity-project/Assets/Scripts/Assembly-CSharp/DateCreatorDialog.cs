using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DateCreatorDialog : MonoBehaviour
{
	public Dropdown dateTypeDropdown;

	public Text relationshipStabilityText;

	public List<string> dateLocations = new List<string>();

	private void Start()
	{
		LoadDropdownOptions();
		relationshipStabilityText.text = "Relationship Stability: " + You.instance.relationshipStability.ToString("N0");
		dateTypeDropdown.RefreshShownValue();
	}

	private void LoadDropdownOptions()
	{
		dateTypeDropdown.options.Clear();
		List<string> list = RomanceHandler.instance.dateLocations;
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			dateTypeDropdown.options.Add(new Dropdown.OptionData
			{
				text = list[i]
			});
		}
	}
}
