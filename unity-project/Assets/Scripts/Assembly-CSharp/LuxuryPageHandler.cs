using UnityEngine;

public class LuxuryPageHandler : MonoBehaviour
{
	public GameObject carPage;

	public GameObject countryPage;

	public GameObject medicalPage;

	public GameObject housePage;

	public GameObject petsPage;

	public void OpenHousePage()
	{
		housePage.SetActive(true);
	}

	public void CloseHousePage()
	{
		housePage.SetActive(false);
	}

	public void OpenCarPage()
	{
		carPage.SetActive(true);
	}

	public void CloseCarPage()
	{
		carPage.SetActive(false);
	}

	public void OpenCountryPage()
	{
		countryPage.SetActive(true);
	}

	public void CloseCountryPage()
	{
		countryPage.SetActive(false);
	}

	public void OpenPetsPage()
	{
		petsPage.SetActive(true);
	}

	public void ClosePetsPage()
	{
		petsPage.SetActive(false);
	}

	public void OpenMedicalPage()
	{
		medicalPage.SetActive(true);
	}

	public void CloseMedicalPage()
	{
		medicalPage.SetActive(false);
	}

	public void CloseAllLuxuryPages()
	{
		carPage.SetActive(false);
		countryPage.SetActive(false);
		housePage.SetActive(false);
		medicalPage.SetActive(false);
		petsPage.SetActive(false);
	}
}
