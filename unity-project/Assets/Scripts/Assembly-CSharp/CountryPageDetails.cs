using UnityEngine;
using UnityEngine.UI;

public class CountryPageDetails : MonoBehaviour
{
	public Text countryOfBirth;

	public Text countryName;

	public Text countryDemonym;

	public Text countryGovernment;

	public Text countryPopulation;

	public Text countryArea;

	public Text nationalityText;

	public Button applyForCitizenshipButton;

	public bool applyForCitizenship;

	private void OnEnable()
	{
		UpdateDetails();
		ButtonCheck();
	}

	private void ButtonCheck()
	{
		if (!You.instance.nationality.Equals(You.instance.CountryLivingIn.nationality) && CountryHandler.instance.applyForCitizenship)
		{
			applyForCitizenshipButton.interactable = true;
		}
		else
		{
			applyForCitizenshipButton.interactable = false;
		}
	}

	private void UpdateDetails()
	{
		countryOfBirth.text = "<b>Country of Birth</b> \n" + You.instance.countryOfBirth.countryName;
		nationalityText.text = "You are a <b>" + You.instance.nationality + "</b> citizen";
		CountryHandler.Country country = CountryHandler.instance.country.Find((CountryHandler.Country x) => x.countryName.Contains(You.instance.CountryLivingIn.countryName));
		countryName.text = "<size=40>You are living in...</size>\n <b>" + You.instance.CountryLivingIn.countryName + "</b>";
		countryDemonym.text = "<b>Demonym</b> \n" + You.instance.CountryLivingIn.nationality;
		countryGovernment.text = "<b>Government</b> \n" + country.governmentType;
		countryPopulation.text = "<b>Population</b> \n" + country.population.ToString("N0") + "\n<i><size=30>Density: " + country.populationDensityInSqKm.ToString("N0") + "/km2</size></i>";
		countryArea.text = "<b>Area</b> \n" + country.areaInSqKm.ToString("N0") + " km2";
	}

	public void ApplyForCitizenship()
	{
		EventHandler.instance.GenericEvent("\nI applied for citizenship in " + You.instance.CountryLivingIn.countryName + ".", false);
		if (You.instance.university || You.instance.jobHistory.Count >= 5 || You.instance.currentJob.annualSalary >= Economy.Price(You.instance.CountryLivingIn.avgCountryIncome) * 2 || You.instance.netWorth >= Economy.Price(You.instance.CountryLivingIn.avgCountryIncome) * 12)
		{
			EventHandler.instance.GenericEvent("\nI became a " + You.instance.CountryLivingIn.nationality + " citizen!", false);
			EventHandler.instance.GeneralAlert("Application Accepted", "\nYou are now a " + You.instance.CountryLivingIn.nationality + " citizen!");
			You.instance.nationality = You.instance.CountryLivingIn.nationality;
			ButtonCheck();
			UpdateDetails();
		}
		else
		{
			EventHandler.instance.GeneralAlert("Application Rejected", "\nYou failed to become a " + You.instance.CountryLivingIn.nationality + " citizen.");
			EventHandler.instance.GenericEvent("\nMy application to become a " + You.instance.CountryLivingIn.countryName + " citizen was rejected.", false);
			applyForCitizenship = false;
			ButtonCheck();
		}
	}
}
