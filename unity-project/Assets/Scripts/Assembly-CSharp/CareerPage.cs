using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class CareerPage : MonoBehaviour
{
	public ListView careerList;

	public Button openDashboard;

	private void OnEnable()
	{
		openDashboard.interactable = false;
		careerList.SelectedIndex = -1;
	}
}
