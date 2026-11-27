using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class CurrentPetHandler : MonoBehaviour
{
	[Header("UI")]
	public Dialog viewPetDetailsDialog;

	public ListView ownedPetList;

	public Button walkPet;

	public Dialog petNamerDialog;

	public Dialog petWalkFindPetRock;

	private void OnEnable()
	{
		LoadPets();
	}

	private void LoadPets()
	{
		ownedPetList.Clear();
		for (int i = 0; i < You.instance.ownedPets.Count; i++)
		{
			ownedPetList.Add(PetsManager.instance.GetPetName(You.instance.ownedPets[i]));
		}
	}

	public void NamePet()
	{
		if (ownedPetList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a pet...");
			return;
		}
		PetsManager.Pet pet = You.instance.ownedPets[ownedPetList.SelectedIndex];
		Dialog petNamerD = petNamerDialog.Clone();
		Dialog dialog = petNamerD;
		string title = "Name Your " + pet.petName;
		DialogActions buttons = new DialogActions { 
		{
			"Select Name",
			() => ValidatePetName(petNamerD.GetComponent<PetNamerDialog>(), petNamerD.GetComponent<PetNamerDialog>().petName, ownedPetList.SelectedIndex)
		} };
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Select Name", null, null, true, null, modalColor);
	}

	private bool ValidatePetName(PetNamerDialog petNamer, string name, int petIndex)
	{
		if (!petNamer.Validate())
		{
			return false;
		}
		PetsManager.Pet value = You.instance.ownedPets[petIndex];
		value.nickname = name;
		value.setNickname = true;
		You.instance.ownedPets[petIndex] = value;
		return true;
	}

	public void ViewPetDetails()
	{
		if (ownedPetList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a pet...");
			return;
		}
		PetsManager.Pet pet = You.instance.ownedPets[ownedPetList.SelectedIndex];
		Dialog dialog = viewPetDetailsDialog.Clone();
		string petName = PetsManager.instance.GetPetName(pet);
		string message = "Animal: " + pet.petName + "\nNickname: " + pet.nickname + "\nAge: " + pet.age + "\nGender: " + pet.gender + "\nExpected Lifespan: ~" + pet.lifespan.ToString("N0") + " years\nCost: " + pet.cost.ToString("N0") + "\n\n";
		DialogActions buttons = new DialogActions { 
		{
			"Close",
			Dialog.Close
		} };
		string focusButton = "Close";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(petName, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void WalkPet()
	{
		if (ownedPetList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a pet...");
			return;
		}
		PetsManager.Pet pet = You.instance.ownedPets[ownedPetList.SelectedIndex];
		if (pet.walkable)
		{
			EventHandler.instance.GenericEvent("\nI took my " + PetsManager.instance.GetPetName(pet) + " for a walk.", false);
			EventHandler.instance.GeneralAlert("Walkies", "You took your " + PetsManager.instance.GetPetName(pet) + " for a walk.");
			You.instance.happiness += Random.Range(1, 3);
			You.instance.fitness += Random.Range(0, 2);
			int num = Random.Range(0, 3);
			if (num == 0 && Random.Range(0, 5) == 0)
			{
				SocialHandler.instance.HitByFrisbee();
			}
			else if (num == 1 && Random.Range(0, 5) == 0)
			{
				HomelessPersonAttack();
			}
			else if (num == 2)
			{
				FindPetRock();
			}
		}
		else
		{
			EventHandler.instance.GeneralAlert("Try Again", "This pet can't be walked!");
		}
	}

	public void AbandonPet()
	{
		if (ownedPetList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a pet...");
			return;
		}
		PetsManager.Pet pet = You.instance.ownedPets[ownedPetList.SelectedIndex];
		You.instance.ownedPets.Remove(pet);
		LoadPets();
		EventHandler.instance.GeneralAlert("Harsh", "You abandoned your " + PetsManager.instance.GetPetName(pet) + ".");
		EventHandler.instance.GenericEvent("\nI abandoned my " + PetsManager.instance.GetPetName(pet) + ".", false);
	}

	private void HomelessPersonAttack()
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person component = gameObject.GetComponent<Person>();
		component.age = Random.Range(16, 50);
		component.CompleteGeneration();
		EventHandler.instance.GenericEvent("\nI was attacked by a homeless person.", false);
		SocialHandler.instance.BeAssaulted(component, false, true);
	}

	private void FindPetRock()
	{
		PetsManager.Pet tempPet = PetsManager.instance.petsAvailable[Random.Range(0, PetsManager.instance.petsAvailable.Count)];
		if (tempPet.petName.ToLower().Contains("pet rock"))
		{
			EventHandler.instance.GenericEvent("\nI tripped over a " + PetsManager.instance.GetPetName(tempPet) + " on my walk.", false);
			Dialog dialog = petWalkFindPetRock.Clone();
			string title = "Ouch!";
			string message = "You tripped over a " + PetsManager.instance.GetPetName(tempPet) + " on your walk.\n\nWill you take it home?";
			DialogActions buttons = new DialogActions
			{
				{
					"Yes",
					() => TakeHomePetRock(tempPet)
				},
				{
					"No",
					Dialog.Close
				}
			};
			string focusButton = "Yes";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
	}

	private bool TakeHomePetRock(PetsManager.Pet tempPet)
	{
		EventHandler.instance.GenericEvent("\nI took the " + PetsManager.instance.GetPetName(tempPet) + " home.", false);
		You.instance.ownedPets.Add(tempPet);
		LoadPets();
		return true;
	}
}
