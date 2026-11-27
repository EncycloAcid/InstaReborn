using UnityEngine;
using UnityEngine.UI;

public class PetNamerDialog : MonoBehaviour
{
	public InputField petNameInput;

	public string petName;

	private void OnEnable()
	{
		petNameInput.text = string.Empty;
	}

	private void Update()
	{
		petName = petNameInput.text;
	}

	public bool Validate()
	{
		bool flag = petNameInput.text.Trim().Length > 0;
		if (!flag)
		{
			petNameInput.Select();
		}
		return flag;
	}
}
