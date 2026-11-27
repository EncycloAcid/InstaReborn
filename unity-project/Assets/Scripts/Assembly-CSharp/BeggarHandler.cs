using UIWidgets;
using UnityEngine;

public class BeggarHandler : MonoBehaviour
{
	public TextAsset throwableFoodData;

	public string[] throwableFood;

	public TextAsset danceData;

	public string[] dances;

	public Dialog askForMoneyDialog;

	public Dialog askForFoodDialog;

	public Dialog getAggressiveDialog;

	private void Start()
	{
		LoadThrowableFoodData();
		LoadDancesData();
	}

	private void LoadThrowableFoodData()
	{
		if (throwableFoodData != null)
		{
			throwableFood = throwableFoodData.text.Split('\n');
		}
	}

	private void LoadDancesData()
	{
		if (danceData != null)
		{
			dances = danceData.text.Split('\n');
		}
	}

	public void AskForMoney()
	{
		int num = Random.Range(0, 4);
		EventHandler.instance.GenericEvent("\nI begged for money in the street", false);
		switch (num)
		{
		case 0:
		{
			int num2 = Random.Range(2, 20);
			EventHandler.instance.GeneralAlert("Spare a Coin?", "People gave me " + num2.ToString("N0") + ".");
			EventHandler.instance.GenericEvent("\nI was given " + num2.ToString("N0") + ".", false);
			You.instance.bankBalance += num2;
			break;
		}
		case 1:
			EventHandler.instance.GeneralAlert("Spare a Coin?", "People were scared of you, and moved along swiftly.");
			EventHandler.instance.GenericEvent("\nI scared people away.", false);
			break;
		case 2:
		{
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.age = Random.Range(18, 50);
			component.CompleteGeneration();
			SocialHandler.instance.BeAssaulted(component, false, false);
			break;
		}
		case 3:
			EventHandler.instance.GeneralAlert("Spare a Coin?", "People ignored you.");
			EventHandler.instance.GenericEvent("\nI was ignored.", false);
			break;
		}
	}

	public void AskForFood()
	{
		int num = Random.Range(0, 5);
		EventHandler.instance.GenericEvent("\nI begged for food in the street", false);
		switch (num)
		{
		case 0:
		{
			string text = throwableFood[Random.Range(0, throwableFood.Length)].ToLower();
			EventHandler.instance.GeneralAlert("Spare some food?", "Someone gave me " + GrammarHandler.instance.AorAn(text) + text + ".");
			EventHandler.instance.GenericEvent("\nI was given " + GrammarHandler.instance.AorAn(text) + text + ".", false);
			break;
		}
		case 1:
			EventHandler.instance.GeneralAlert("Spare some food?", "People were scared of you, and moved along swiftly.");
			EventHandler.instance.GenericEvent("\nI scared people away.", false);
			break;
		case 2:
		{
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.age = Random.Range(18, 50);
			component.CompleteGeneration();
			SocialHandler.instance.BeAssaulted(component, false, false);
			break;
		}
		case 3:
			EventHandler.instance.GeneralAlert("Spare some food?", "People ignored you.");
			EventHandler.instance.GenericEvent("\nI was ignored.", false);
			break;
		case 4:
		{
			string itemName = CarEvents.instance.throwables[Random.Range(0, CarEvents.instance.throwables.Count)].itemName;
			EventHandler.instance.GenericEvent("\nSomeone threw a " + itemName + " at me whilst I was begging.", false);
			EventHandler.instance.GeneralAlert("Ouch!", "Someone threw a " + itemName + " at you whilst you were begging.");
			DamageHandler.instance.getDamage(You.instance, 1, "BeAssaulted", itemName + " hitting them", false, null);
			break;
		}
		}
	}

	public void GetAggressive()
	{
		int num = Random.Range(0, 4);
		EventHandler.instance.GenericEvent("\nI become aggressive in the street", false);
		switch (num)
		{
		case 0:
		{
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Person>();
			Person component = gameObject.GetComponent<Person>();
			component.age = Random.Range(18, 50);
			component.CompleteGeneration();
			SocialHandler.instance.BeAssaulted(component, false, false);
			break;
		}
		case 1:
			PrisonHandler.instance.PoliceWarning(You.instance, "anti-social behaviour", null);
			MenuHandler.instance.OpenEventsPage();
			break;
		case 2:
		{
			int num2 = Random.Range(20, 100);
			EventHandler.instance.GeneralAlert("A Price For Peace", "Someone gave me " + num2.ToString("N0") + " to calm down.");
			EventHandler.instance.GenericEvent("\nI was given " + num2.ToString("N0") + " to calm down.", false);
			You.instance.bankBalance += num2;
			break;
		}
		case 3:
		{
			string itemName = CarEvents.instance.throwables[Random.Range(0, CarEvents.instance.throwables.Count)].itemName;
			EventHandler.instance.GenericEvent("\nSomeone threw a " + itemName + " at me because I was being aggressive.", false);
			EventHandler.instance.GeneralAlert("Ouch!", "Someone threw a " + itemName + " at you because you were being aggressive.");
			DamageHandler.instance.getDamage(You.instance, 1, "BeAssaulted", itemName + " hitting them", false, null);
			break;
		}
		}
	}

	public void Dance()
	{
		string text = dances[Random.Range(0, dances.Length)].ToLower();
		string text2 = "You did the " + text + " in the street.";
		if (You.instance.onSocialMedia && Random.Range(0, 4) == 0)
		{
			text2 += " \n\nSomeone recorded you and posted it online. It went viral!";
			You.instance.socialMediaFollowers += Random.Range(500, 3000);
		}
		EventHandler.instance.GeneralAlert("Dancing Queen", text2);
		EventHandler.instance.GenericEvent("\nI danced in the street.", false);
	}
}
