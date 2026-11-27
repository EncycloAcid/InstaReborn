using UnityEngine;
using UnityEngine.UI;

public class NameChanger : MonoBehaviour
{
	[SerializeField]
	public InputField inputName;

	public string newName;

	private void OnEnable()
	{
		inputName.text = string.Empty;
	}

	private void Update()
	{
		newName = inputName.text;
	}

	public bool Validate()
	{
		bool flag = inputName.text.Trim().Length > 0;
		if (!flag)
		{
			inputName.Select();
		}
		return flag;
	}

	public void RandomName()
	{
		if (You.instance.gender.Equals("Female"))
		{
			inputName.text = You.instance.CountryLivingIn.femaleNames[Random.Range(0, You.instance.CountryLivingIn.femaleNames.Count)];
		}
		else
		{
			inputName.text = You.instance.CountryLivingIn.maleNames[Random.Range(0, You.instance.CountryLivingIn.maleNames.Count)];
		}
	}
}
