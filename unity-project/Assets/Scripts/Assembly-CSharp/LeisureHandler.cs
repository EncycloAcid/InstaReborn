using UnityEngine;

public class LeisureHandler : MonoBehaviour
{
	public GameObject LeisureDashboard;

	public You player;

	[Header("Activties")]
	public bool publicSpeaking;

	public bool studying;

	[Header("Memberships")]
	public bool artClass;

	public bool gym;

	public bool musicLessons;

	public void OpenLeisureDashboard()
	{
		LeisureDashboard.SetActive(true);
	}

	public void CloseLeisureDashboard()
	{
		LeisureDashboard.SetActive(false);
	}

	public void LeisureActivityBoosts()
	{
		if (publicSpeaking)
		{
			int num = Random.Range(1, 5);
			player.social += num;
			player.happiness -= num;
		}
		if (studying)
		{
			int num2 = Random.Range(1, 5);
			player.intelligence += num2;
			player.happiness -= num2;
		}
		if (artClass)
		{
			int num3 = Random.Range(1, 5);
			player.painting += num3;
		}
		if (gym)
		{
			int num4 = Random.Range(1, 5);
			player.fitness += num4;
			player.appearance += Random.Range(0, 2);
			player.health += Random.Range(0, 1);
		}
		if (musicLessons)
		{
			int num5 = Random.Range(1, 5);
			player.musical += num5;
		}
		EndMembershipsIfInDebt();
	}

	private void EndMembershipsIfInDebt()
	{
		if (player.bankBalance <= 0)
		{
			if (artClass)
			{
				LeisureDashboard.GetComponent<LeisureDashboard>().artClass();
			}
			if (gym)
			{
				LeisureDashboard.GetComponent<LeisureDashboard>().gym();
			}
			if (musicLessons)
			{
				LeisureDashboard.GetComponent<LeisureDashboard>().musicLessons();
			}
		}
	}

	public void Transition()
	{
		player.transgender = true;
		player.happiness = 100;
		if (player.gender == "Male")
		{
			player.gender = "Female";
		}
		else if (player.gender == "Female")
		{
			player.gender = "Male";
		}
		You.instance.SetIcon();
		EventHandler.instance.GeneralAlert("Transitioning", "You transitioned to a " + player.gender.ToLower() + ".");
		EventHandler.instance.GenericEvent("\nI transitioned to a " + player.gender.ToLower() + ".", false);
		ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
		obituaryEvent.EventDescription = You.instance.GetFirstName() + " transitioned to a " + player.gender.ToLower();
		obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
		ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
		foreach (IllnessHandler.Illness illness in player.illnesses)
		{
			if (illness.name == "gender dysphoria" && player.age >= 18)
			{
				IllnessHandler.instance.cureIllness(illness, player);
				break;
			}
		}
		You.instance.ChangeName("transition");
	}

	public void NameChange()
	{
		if (You.instance.bankBalance < 0)
		{
			MoneyHandler.instance.CantAfford(1500);
		}
		else
		{
			You.instance.ChangeName("leisure");
		}
	}
}
