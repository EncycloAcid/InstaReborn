using UnityEngine;
using UnityEngine.UI;

public class MedicalPageDashboard : MonoBehaviour
{
	public Button cosmeticSurgeryButton;

	public Button transitionButton;

	private void OnEnable()
	{
		ButtonCriteria();
	}

	private void ButtonCriteria()
	{
		if (You.instance.age >= 18)
		{
			cosmeticSurgeryButton.interactable = true;
		}
		foreach (IllnessHandler.Illness illness in You.instance.illnesses)
		{
			if (illness.name == "gender dysphoria" && You.instance.age >= 18)
			{
				transitionButton.interactable = true;
				break;
			}
			transitionButton.interactable = false;
		}
	}
}
