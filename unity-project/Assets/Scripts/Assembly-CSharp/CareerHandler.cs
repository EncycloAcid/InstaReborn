using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class CareerHandler : MonoBehaviour
{
	public static CareerHandler instance;

	public ListView careerList;

	public string selectedCareerName;

	public Button openCareerDashboard;

	[Header("Artist")]
	public GameObject ArtistCareerDashboard;

	[Header("Beggar")]
	public GameObject BeggarCareerDashboard;

	[Header("Business Owner")]
	public GameObject BusinessOwnerCareerDashboard;

	[Header("CEO")]
	public GameObject CEOCareerDashboard;

	[Header("Criminal")]
	public GameObject CriminalCareerDashboard;

	[Header("Military")]
	public GameObject MilitaryCareerDashboard;

	[Header("Music")]
	public GameObject MusicCareerDashboard;

	[Header("Prisoner")]
	public GameObject PrisonerCareerDashboard;

	[Header("Real Estate")]
	public GameObject RealEstateCareerDashboard;

	private void Awake()
	{
		instance = this;
	}

	public void SelectCareer()
	{
		selectedCareerName = careerList.DataSource[careerList.SelectedIndex];
		openCareerDashboard.interactable = true;
	}

	private void CheckCareerElgibility(string careerName)
	{
		switch (careerName)
		{
		case "Artist":
			if (You.instance.age >= 10)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Beggar":
			if (You.instance.age >= 12)
			{
				if (You.instance.houses.Count == 0 && You.instance.unemployed)
				{
					openCareerDashboard.interactable = true;
				}
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Business Owner":
			if (You.instance.age >= 18)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "CEO":
			if (You.instance.currentJob.internalRank == 7)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Criminal":
			if (You.instance.age >= 10)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Music":
			if (You.instance.age >= 10)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Prisoner":
			if (You.instance.prisoner)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Real Estate":
			if (You.instance.age >= 18)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		case "Social Media":
			if (You.instance.age >= 12)
			{
				openCareerDashboard.interactable = true;
			}
			else
			{
				openCareerDashboard.interactable = false;
			}
			break;
		}
	}

	public void OpenDashboard()
	{
		if (selectedCareerName == "Artist")
		{
			if (You.instance.age >= 10)
			{
				ArtistCareerDashboard.SetActive(true);
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You have to be 10 or older to access this career.");
			}
		}
		else if (selectedCareerName.Equals("Beggar"))
		{
			if (You.instance.age >= 12)
			{
				if (You.instance.houses.Count == 0 && You.instance.unemployed)
				{
					BeggarCareerDashboard.SetActive(true);
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be unemployed with no property.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You have to be 12 or older to access this career.");
			}
		}
		else if (selectedCareerName == "Business Owner")
		{
			if (!You.instance.prisoner)
			{
				if (You.instance.age >= 18)
				{
					BusinessOwnerCareerDashboard.SetActive(true);
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be 18 or older to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
		else if (selectedCareerName == "CEO")
		{
			if (!You.instance.prisoner)
			{
				if (You.instance.currentJob.internalRank == 7)
				{
					CEOCareerDashboard.SetActive(true);
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be CEO of a company to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
		else if (selectedCareerName == "Criminal")
		{
			if (!You.instance.prisoner)
			{
				if (You.instance.age >= 10)
				{
					CriminalCareerDashboard.SetActive(true);
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be 10 or older to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
		else if (selectedCareerName == "Military")
		{
			if (!You.instance.prisoner)
			{
				if (You.instance.age >= 18)
				{
					if (You.instance.nationality == You.instance.CountryLivingIn.nationality)
					{
						MilitaryCareerDashboard.SetActive(true);
					}
					else
					{
						EventHandler.instance.GeneralAlert(":(", "You have to be a citizen of the country you are living in.");
					}
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be 18 or older to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
		else if (selectedCareerName == "Music")
		{
			if (!You.instance.prisoner)
			{
				if (You.instance.age >= 10)
				{
					MusicCareerDashboard.SetActive(true);
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be 10 or older to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
		else if (selectedCareerName == "Prisoner")
		{
			if (You.instance.prisoner)
			{
				PrisonerCareerDashboard.SetActive(true);
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when not in prison.");
			}
		}
		else if (selectedCareerName == "Real Estate")
		{
			if (!You.instance.prisoner)
			{
				if (You.instance.age >= 18)
				{
					if (You.instance.houses.Count > 0)
					{
						RealEstateCareerDashboard.SetActive(true);
					}
					else
					{
						EventHandler.instance.GeneralAlert(":(", "You have to own a property to access this career.");
					}
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be 18 or older to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
		else
		{
			if (!(selectedCareerName == "Social Media"))
			{
				return;
			}
			if (!You.instance.prisoner)
			{
				if (You.instance.age >= 12)
				{
					if (YearHandler.instance.socialMediaAvailable)
					{
						if (You.instance.CountryLivingIn.allowSocialMedia)
						{
							SocialMediaHandler.instance.OpenSocialDashboard();
						}
						else
						{
							EventHandler.instance.GeneralAlert(":(", "Social Media is banned in " + You.instance.CountryLivingIn.countryName + ".");
						}
					}
					else
					{
						EventHandler.instance.GeneralAlert(":(", "Social Media has not been invented yet.");
					}
				}
				else
				{
					EventHandler.instance.GeneralAlert(":(", "You have to be 12 or older to access this career.");
				}
			}
			else
			{
				EventHandler.instance.GeneralAlert(":(", "You can't access this career when in prison.");
			}
		}
	}

	public void OpenCEODashboard()
	{
		CEOCareerDashboard.SetActive(true);
	}

	public void CloseArtistDashboard()
	{
		ArtistCareerDashboard.SetActive(false);
	}

	public void CloseBeggarDashboard()
	{
		BeggarCareerDashboard.SetActive(false);
	}

	public void CloseCEODashboard()
	{
		CEOCareerDashboard.SetActive(false);
	}

	public void CloseCriminalDashboard()
	{
		CriminalCareerDashboard.SetActive(false);
	}

	public void CloseMilitaryDashboard()
	{
		MilitaryCareerDashboard.SetActive(false);
	}

	public void CloseMusicDashboard()
	{
		MusicCareerDashboard.SetActive(false);
	}

	public void ClosePrisonerDashboard()
	{
		PrisonerCareerDashboard.SetActive(false);
	}

	public void CloseRealEstateDashboard()
	{
		RealEstateCareerDashboard.SetActive(false);
	}

	public void CloseBusinessDashboard()
	{
		BusinessOwnerCareerDashboard.SetActive(false);
	}
}
