using UnityEngine;
using UnityEngine.UI;

public class BabyNamerDialog : MonoBehaviour
{
	[SerializeField]
	public InputField inputBaby;

	public string babyName;

	public Text description;

	private void OnEnable()
	{
		inputBaby.text = string.Empty;
	}

	private void Update()
	{
		babyName = inputBaby.text;
	}

	public bool Validate()
	{
		bool flag = inputBaby.text.Trim().Length > 0;
		if (!flag)
		{
			inputBaby.Select();
		}
		return flag;
	}

	public void RandomBabyName()
	{
		if (description.text.Contains("Female"))
		{
			inputBaby.text = GameObject.Find("Player").GetComponent<You>().CountryLivingIn.femaleNames[Random.Range(0, GameObject.Find("Player").GetComponent<You>().CountryLivingIn.femaleNames.Count)];
		}
		else
		{
			inputBaby.text = GameObject.Find("Player").GetComponent<You>().CountryLivingIn.maleNames[Random.Range(0, GameObject.Find("Player").GetComponent<You>().CountryLivingIn.maleNames.Count)];
		}
	}
}
