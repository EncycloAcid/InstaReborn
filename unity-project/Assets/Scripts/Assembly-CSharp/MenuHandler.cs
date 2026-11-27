using UnityEngine;

public class MenuHandler : MonoBehaviour
{
	public static MenuHandler instance;

	[Header("Normal Pages")]
	public CanvasGroup eventPage;

	public CanvasGroup educationPage;

	public CanvasGroup workPage;

	public CanvasGroup romancePage;

	public CanvasGroup housePage;

	public CanvasGroup personalPage;

	public CanvasGroup settingsPage;

	[Header("Career Pages")]
	public GameObject prisonerDashboard;

	public GameObject criminalDashboard;

	public GameObject criminalDashboardPropertyRobbery;

	public GameObject criminalDashboardStoreRobbery;

	public GameObject MilitaryDashboard;

	public GameObject BeggarDashboard;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		OpenEventsPage();
	}

	public void OpenEventsPage()
	{
		eventPage.gameObject.SetActive(true);
		educationPage.gameObject.SetActive(false);
		workPage.gameObject.SetActive(false);
		romancePage.gameObject.SetActive(false);
		housePage.gameObject.SetActive(false);
		personalPage.gameObject.SetActive(false);
		settingsPage.gameObject.SetActive(false);
		prisonerDashboard.gameObject.SetActive(false);
		criminalDashboard.gameObject.SetActive(false);
		criminalDashboardPropertyRobbery.gameObject.SetActive(false);
		criminalDashboardStoreRobbery.gameObject.SetActive(false);
		MilitaryDashboard.gameObject.SetActive(false);
		BeggarDashboard.gameObject.SetActive(false);
	}

	public void OpenEducationPage()
	{
		eventPage.gameObject.SetActive(false);
		educationPage.gameObject.SetActive(true);
		workPage.gameObject.SetActive(false);
		romancePage.gameObject.SetActive(false);
		housePage.gameObject.SetActive(false);
		personalPage.gameObject.SetActive(false);
		settingsPage.gameObject.SetActive(false);
	}

	public void OpenWorkPage()
	{
		eventPage.gameObject.SetActive(false);
		educationPage.gameObject.SetActive(false);
		workPage.gameObject.SetActive(true);
		romancePage.gameObject.SetActive(false);
		housePage.gameObject.SetActive(false);
		personalPage.gameObject.SetActive(false);
		settingsPage.gameObject.SetActive(false);
	}

	public void OpenRomancePage()
	{
		eventPage.gameObject.SetActive(false);
		educationPage.gameObject.SetActive(false);
		workPage.gameObject.SetActive(false);
		romancePage.gameObject.SetActive(true);
		housePage.gameObject.SetActive(false);
		personalPage.gameObject.SetActive(false);
		settingsPage.gameObject.SetActive(false);
	}

	public void OpenHousePage()
	{
		eventPage.gameObject.SetActive(false);
		educationPage.gameObject.SetActive(false);
		workPage.gameObject.SetActive(false);
		romancePage.gameObject.SetActive(false);
		housePage.gameObject.SetActive(true);
		personalPage.gameObject.SetActive(false);
		settingsPage.gameObject.SetActive(false);
	}

	public void OpenPesonalPage()
	{
		eventPage.gameObject.SetActive(false);
		educationPage.gameObject.SetActive(false);
		workPage.gameObject.SetActive(false);
		romancePage.gameObject.SetActive(false);
		housePage.gameObject.SetActive(false);
		personalPage.gameObject.SetActive(true);
		settingsPage.gameObject.SetActive(false);
	}

	public void OpenSettingsPage()
	{
		eventPage.gameObject.SetActive(false);
		educationPage.gameObject.SetActive(false);
		workPage.gameObject.SetActive(false);
		romancePage.gameObject.SetActive(false);
		housePage.gameObject.SetActive(false);
		personalPage.gameObject.SetActive(false);
		settingsPage.gameObject.SetActive(true);
	}
}
