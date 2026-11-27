using System;
using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class BandCreator : MonoBehaviour
{
	public BandHandler bandH;

	public string artistName;

	public int amountOfMembers;

	public string genre;

	public List<string> tempGenres = new List<string>();

	public InputField artistNameInput;

	public Spinner amountMembersSpinner;

	public Dropdown genresDropdown;

	[Header("Seasonal Dates")]
	private DateTime christmasStart;

	private DateTime christmasEnd;

	private void Start()
	{
		tempGenres = bandH.genres.Cast<string>().ToList();
		if (SettingsHandler.instance.seasonalEvents.isOn)
		{
			AddSeasonalGenres();
		}
		artistNameInput.text = string.Empty;
		genresDropdown.options.Clear();
		genresDropdown.captionText.text = string.Empty;
		foreach (string tempGenre in tempGenres)
		{
			genresDropdown.options.Add(new Dropdown.OptionData
			{
				text = tempGenre
			});
		}
		genresDropdown.RefreshShownValue();
	}

	private void OnEnable()
	{
		genresDropdown.RefreshShownValue();
	}

	private void AddSeasonalGenres()
	{
		if (DateTime.Now.Month == 12 && DateTime.Now.Day >= 20 && DateTime.Now.Day <= 31)
		{
			tempGenres.Add("Christmas");
		}
		else if (DateTime.Now.Month == 4 && DateTime.Now.Day == 21)
		{
			tempGenres.Add("Easter");
		}
		tempGenres.Sort();
	}

	private void Update()
	{
		artistName = artistNameInput.text;
		amountOfMembers = amountMembersSpinner.Value;
		genre = genresDropdown.captionText.text;
	}

	public bool Validate()
	{
		bool flag = artistNameInput.text.Trim().Length > 0;
		bool flag2 = genresDropdown.captionText.text.Trim().Length > 0;
		if (!flag)
		{
			artistNameInput.Select();
		}
		else if (!flag2)
		{
			genresDropdown.Select();
		}
		return flag && flag2;
	}
}
