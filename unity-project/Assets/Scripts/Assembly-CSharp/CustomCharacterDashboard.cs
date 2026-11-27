using System;
using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CustomCharacterDashboard : MonoBehaviour
{
	public GameObject CustomCharacterDesignerObj;

	public GameObject CustomCharacterExtrasObj;

	[Header("Character Details")]
	public InputField firstname;

	public InputField surname;

	public Dropdown gender;

	private List<string> countryNames = new List<string>();

	public Dropdown countryOfBirth;

	public InputField nationality;

	public Spinner birthYear;

	public Spinner birthMonth;

	public Spinner birthDay;

	[Header("Character Extras")]
	public InputField startingBankBalance;

	private void OnEnable()
	{
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			countryNames.Add(CountryHandler.instance.country[i].countryName);
		}
		countryNames.Sort();
		for (int j = 0; j < countryNames.Count; j++)
		{
			countryOfBirth.options.Add(new Dropdown.OptionData
			{
				text = countryNames[j]
			});
		}
		countryOfBirth.RefreshShownValue();
	}

	private void Update()
	{
		CustomCharacterHandler.instance.firstname = firstname.text;
		CustomCharacterHandler.instance.surname = surname.text;
		CustomCharacterHandler.instance.gender = gender.captionText.text;
		GetCountry();
		CustomCharacterHandler.instance.nationality = nationality.text;
		CustomCharacterHandler.instance.birthYear = birthYear.Value;
		CustomCharacterHandler.instance.birthMonth = birthMonth.Value;
		CustomCharacterHandler.instance.birthDay = birthDay.Value;
	}

	private void GetCountry()
	{
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (countryOfBirth.captionText.text == CountryHandler.instance.country[i].countryName)
			{
				CustomCharacterHandler.instance.countryOfBirth = CountryHandler.instance.country[i];
			}
		}
	}

	private bool validate()
	{
		bool flag = firstname.text.Trim().Length > 0;
		bool flag2 = surname.text.Trim().Length > 0;
		if (!flag)
		{
			firstname.Select();
		}
		else if (!flag2)
		{
			surname.Select();
		}
		return flag;
	}

	public void PopulateNationality()
	{
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (countryOfBirth.captionText.text == CountryHandler.instance.country[i].countryName)
			{
				nationality.text = CountryHandler.instance.country[i].nationality;
			}
		}
	}

	public void CreateCustomCharacter()
	{
		if (validate())
		{
			CustomCharacterHandler.instance.CustomCharacter = true;
			SceneManager.LoadScene("InstLife");
		}
	}

	public void CloseCCD()
	{
		CustomCharacterDesignerObj.SetActive(false);
	}

	public void RandomiseCharacter()
	{
		int num = UnityEngine.Random.Range(0, CountryHandler.instance.country.Count);
		CountryHandler.Country country = CountryHandler.instance.country[num];
		countryOfBirth.captionText.text = country.countryName;
		countryOfBirth.value = num;
		for (int i = 0; i < CountryHandler.instance.country.Count; i++)
		{
			if (countryOfBirth.captionText.text == CountryHandler.instance.country[i].countryName)
			{
				nationality.text = CountryHandler.instance.country[i].nationality;
			}
		}
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			gender.captionText.text = "Male";
		}
		else
		{
			gender.captionText.text = "Female";
		}
		if (!country.reversedName)
		{
			if (gender.captionText.text == "Male")
			{
				firstname.text = country.maleNames[UnityEngine.Random.Range(0, country.maleNames.Count)];
			}
			else if (gender.captionText.text == "Female")
			{
				firstname.text = country.femaleNames[UnityEngine.Random.Range(0, country.femaleNames.Count)];
			}
			surname.text = country.surnames[UnityEngine.Random.Range(0, country.surnames.Count)].Trim();
		}
		else
		{
			if (gender.captionText.text == "Male")
			{
				surname.text = country.maleNames[UnityEngine.Random.Range(0, country.maleNames.Count)].Trim();
			}
			else if (gender.captionText.text == "Female")
			{
				surname.text = country.femaleNames[UnityEngine.Random.Range(0, country.femaleNames.Count)].Trim();
			}
			firstname.text = country.surnames[UnityEngine.Random.Range(0, country.surnames.Count)].Trim();
		}
		birthYear.Min = 1970;
		birthYear.Max = 2050;
		birthMonth.Min = 1;
		birthMonth.Max = 12;
		birthDay.Min = 1;
		birthYear.Value = UnityEngine.Random.Range(1970, 2050);
		birthMonth.Value = UnityEngine.Random.Range(1, 12);
		int max = DateTime.DaysInMonth(birthYear.Value, birthMonth.Value);
		birthDay.Value = UnityEngine.Random.Range(1, max);
		birthDay.Max = max;
		CheckMaxBirthDays();
	}

	public void RandomiseCharacterName()
	{
		if (countryOfBirth.captionText.text.Length > 0)
		{
			CountryHandler.Country country = default(CountryHandler.Country);
			for (int i = 0; i < CountryHandler.instance.country.Count; i++)
			{
				if (countryOfBirth.captionText.text == CountryHandler.instance.country[i].countryName)
				{
					country = CountryHandler.instance.country[i];
				}
			}
			if (!country.reversedName)
			{
				if (gender.captionText.text == "Male")
				{
					firstname.text = country.maleNames[UnityEngine.Random.Range(0, country.maleNames.Count)].Trim();
				}
				else if (gender.captionText.text == "Female")
				{
					firstname.text = country.femaleNames[UnityEngine.Random.Range(0, country.femaleNames.Count)].Trim();
				}
				surname.text = country.surnames[UnityEngine.Random.Range(0, country.surnames.Count)].Trim();
			}
			else
			{
				if (gender.captionText.text == "Male")
				{
					surname.text = country.maleNames[UnityEngine.Random.Range(0, country.maleNames.Count)].Trim();
				}
				else if (gender.captionText.text == "Female")
				{
					surname.text = country.femaleNames[UnityEngine.Random.Range(0, country.femaleNames.Count)].Trim();
				}
				firstname.text = country.surnames[UnityEngine.Random.Range(0, country.surnames.Count)].Trim();
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert(":(", "You haven't selected a country to pick a random name from!");
		}
	}

	public void CheckMaxBirthDays()
	{
		if (birthDay.Value > birthDay.Max)
		{
			birthDay.Value = birthDay.Max;
		}
		if (birthMonth.Value == 2 && birthDay.Value >= 28)
		{
			birthDay.Value = 28;
		}
	}

	public void OpenCCExtas()
	{
		CustomCharacterExtrasObj.SetActive(true);
		CustomCharacterHandler.instance.disableAchievements = true;
	}

	public void CloseCCExtas()
	{
		CustomCharacterExtrasObj.SetActive(false);
		CustomCharacterHandler.instance.disableAchievements = false;
	}

	public void AutomaticallyAssignSexuality()
	{
		CustomCharacterHandler.instance.automaticallyAssignSexuality = !CustomCharacterHandler.instance.automaticallyAssignSexuality;
	}

	public void StartWithGenderDys()
	{
		CustomCharacterHandler.instance.startWithGenderDysphoria = !CustomCharacterHandler.instance.startWithGenderDysphoria;
	}

	public void StartingBankBalanceChange()
	{
		if (startingBankBalance.text.Any(char.IsDigit))
		{
			CustomCharacterHandler.instance.startingBankBalance = long.Parse(startingBankBalance.text);
		}
	}
}
