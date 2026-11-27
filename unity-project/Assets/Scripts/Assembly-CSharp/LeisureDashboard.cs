using UnityEngine;
using UnityEngine.UI;

public class LeisureDashboard : MonoBehaviour
{
	public You player;

	public LeisureHandler LeisureH;

	[Header("Activties")]
	public Button publicSpeakingToggle;

	public Button studyingToggle;

	[Header("Memberships")]
	public Button artClassToggle;

	public Button gymToggle;

	public Button musicLessonsToggle;

	private void OnEnable()
	{
		if (player.age >= 6)
		{
			studyingToggle.interactable = true;
		}
		if (player.age >= 10)
		{
			artClassToggle.interactable = true;
			musicLessonsToggle.interactable = true;
		}
		if (player.age >= 12)
		{
			publicSpeakingToggle.interactable = true;
		}
		if (player.age >= 16)
		{
			gymToggle.interactable = true;
		}
	}

	public void PublicSpeaking()
	{
		LeisureH.publicSpeaking = !LeisureH.publicSpeaking;
		if (LeisureH.publicSpeaking)
		{
			EventHandler.instance.GenericEvent("\nI started speaking in public.", false);
			publicSpeakingToggle.GetComponentInChildren<Text>().text = "Stop Public Speaking";
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI stopped speaking in public.", false);
			publicSpeakingToggle.GetComponentInChildren<Text>().text = "Start Public Speaking";
		}
	}

	public void Studying()
	{
		LeisureH.studying = !LeisureH.studying;
		if (LeisureH.studying)
		{
			EventHandler.instance.GenericEvent("\nI started studying in my free time.", false);
			studyingToggle.GetComponentInChildren<Text>().text = "Stop Studying";
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI stopped studying in my free time.", false);
			studyingToggle.GetComponentInChildren<Text>().text = "Start Studying";
		}
	}

	public void artClass()
	{
		LeisureH.artClass = !LeisureH.artClass;
		if (LeisureH.artClass)
		{
			EventHandler.instance.GenericEvent("\nI started going to art classes.", false);
			artClassToggle.GetComponentInChildren<Text>().text = "Stop Going To Art Class";
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI stopped going to art classes.", false);
			artClassToggle.GetComponentInChildren<Text>().text = "Go To Art Class";
		}
	}

	public void gym()
	{
		LeisureH.gym = !LeisureH.gym;
		if (LeisureH.gym)
		{
			EventHandler.instance.GenericEvent("\nI started going to the gym.", false);
			gymToggle.GetComponentInChildren<Text>().text = "Stop Gym Membership";
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI stopped going to the gym.", false);
			gymToggle.GetComponentInChildren<Text>().text = "Start Gym Membership";
		}
	}

	public void musicLessons()
	{
		LeisureH.musicLessons = !LeisureH.musicLessons;
		if (LeisureH.musicLessons)
		{
			EventHandler.instance.GenericEvent("\nI started having music lessons.", false);
			musicLessonsToggle.GetComponentInChildren<Text>().text = "Stop Music Lessons";
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI stopped having music lessons.", false);
			musicLessonsToggle.GetComponentInChildren<Text>().text = "Start Music Lessons";
		}
	}
}
