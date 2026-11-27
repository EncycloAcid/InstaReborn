using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class AvailablePetsPage : MonoBehaviour
{
	public Dialog viewPetDetailsDialog;

	public ListView availablePetList;

	public Button buyPet;

	public Text playerBankAcc;

	private void OnEnable()
	{
		LoadAvailablePets();
		SetBankAccText();
	}

	private void LoadAvailablePets()
	{
		availablePetList.Clear();
		for (int i = 0; i < PetsManager.instance.petsAvailable.Count; i++)
		{
			availablePetList.Add(PetsManager.instance.petsAvailable[i].petName + " (" + PetsManager.instance.petsAvailable[i].cost + ")");
		}
	}

	public void SetBankAccText()
	{
		if (You.instance.bankBalance >= 1000000000)
		{
			playerBankAcc.text = "Your bank balance is " + You.instance.bankBalance.ToString("#,##0,,,B");
		}
		else if (You.instance.bankBalance >= 1000000 && You.instance.bankBalance < 1000000000)
		{
			playerBankAcc.text = "Your bank balance is " + You.instance.bankBalance.ToString("#,##0,,M");
		}
		else
		{
			playerBankAcc.text = "Your bank balance is " + You.instance.bankBalance.ToString("#,##0,K");
		}
	}

	public void ViewPetDetails()
	{
		if (availablePetList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a pet...");
			return;
		}
		PetsManager.Pet pet = PetsManager.instance.petsAvailable[availablePetList.SelectedIndex];
		Dialog dialog = viewPetDetailsDialog.Clone();
		string petName = PetsManager.instance.GetPetName(pet);
		string message = "<b>Personal</b>\nAnimal: " + pet.petName + "\nGender: " + pet.gender + "\nExpected Lifespan: ~" + pet.lifespan.ToString("N0") + " years\nCost: " + pet.cost.ToString("N0") + "\n\n";
		DialogActions buttons = new DialogActions { 
		{
			"Close",
			Dialog.Close
		} };
		string focusButton = "Close";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(petName, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void BuyPet()
	{
		if (availablePetList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a pet to buy...");
			return;
		}
		if (You.instance.age < 18)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You're too young to buy a pet!");
			return;
		}
		PetsManager.Pet tempPet = PetsManager.instance.petsAvailable[availablePetList.SelectedIndex];
		if (You.instance.bankBalance >= tempPet.cost)
		{
			GetPet(tempPet);
		}
		else if (You.instance.bankBalance < tempPet.cost)
		{
			EventHandler.instance.GeneralAlert(":(", "You can't afford the " + tempPet.petName + ".");
		}
	}

	public void GetPet(PetsManager.Pet tempPet)
	{
		EventHandler.instance.GeneralAlert("Congratulations!", "You bought the " + tempPet.petName.ToLower() + " for " + tempPet.cost.ToString("N0") + ".");
		EventHandler.instance.GenericEvent("\nI bought " + GrammarHandler.instance.AorAn(tempPet.petName) + tempPet.petName + " for " + tempPet.cost.ToString("N0") + ".", false);
		You.instance.bankBalance -= tempPet.cost;
		if (You.instance.partner != null && tempPet.petName.ToLower().Equals("sex android"))
		{
			if (You.instance.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Crazy)
			{
				if (Random.Range(0, 100) <= 45)
				{
					RomanceHandler.instance.argument("I bought a " + tempPet.petName.ToLower());
				}
			}
			else if (Random.Range(0, 100) <= 25)
			{
				RomanceHandler.instance.argument("I bought a " + tempPet.petName.ToLower());
			}
		}
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
		}
		You.instance.ownedPets.Add(tempPet);
		PetsManager.instance.petsAvailable.RemoveAt(availablePetList.SelectedIndex);
		availablePetList.DataSource.RemoveAt(availablePetList.SelectedIndex);
	}
}
