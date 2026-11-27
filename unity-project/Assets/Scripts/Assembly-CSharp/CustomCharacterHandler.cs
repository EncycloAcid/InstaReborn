using UnityEngine;

public class CustomCharacterHandler : MonoBehaviour
{
	public static CustomCharacterHandler instance;

	public bool CustomCharacter;

	public string firstname;

	public string surname;

	public string gender;

	public string nationality;

	public CountryHandler.Country countryOfBirth;

	public int birthYear;

	public int birthMonth;

	public int birthDay;

	public int generationNumber = 1;

	[Header("Custom Character Perks")]
	public bool disableAchievements;

	public bool automaticallyAssignSexuality;

	public bool startWithGenderDysphoria;

	public long startingBankBalance;

	public IllnessHandler.Illness startingIllness;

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
		You.instance.generationNumber = generationNumber;
	}

	public void DisableBools()
	{
		automaticallyAssignSexuality = false;
		startWithGenderDysphoria = false;
	}
}
