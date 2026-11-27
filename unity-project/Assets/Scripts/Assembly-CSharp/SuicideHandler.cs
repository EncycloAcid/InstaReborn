using UIWidgets;
using UnityEngine;

public class SuicideHandler : MonoBehaviour
{
	public static SuicideHandler instance;

	public Dialog dialogBox;

	public DamageHandler damageH;

	private void Awake()
	{
		instance = this;
	}

	public void SuicideConfirmation()
	{
		EventHandler.instance.GenericEvent("\nI went to sleep.", false);
		Dialog dialog = dialogBox.Clone();
		string title = "End Game?";
		string message = "Are you sure you want to end your game?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", dyingInSleep },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool dyingInSleep()
	{
		You.instance.death(You.instance, "dying in their sleep");
		return true;
	}

	public bool suicideYes()
	{
		string[] array = new string[7] { "a train", "hanging", "overdosing", "toaster in the bath", "cutting", "the stairs", "traffic" };
		string text = array[Random.Range(0, array.Length)];
		int num = Random.Range(0, 100);
		EventHandler.instance.GenericEvent("\nI attempted to commit suicide via " + text + ".", false);
		if (num > 35)
		{
			SuicideSuccess(text);
		}
		else
		{
			suicideFailure(text);
		}
		return true;
	}

	private void SuicideSuccess(string suicideMethod)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (You.instance.gender == "Male")
		{
			text = "His";
			text2 = "He";
		}
		else if (You.instance.gender == "Female")
		{
			text = "Her";
			text2 = "She";
		}
		if (suicideMethod == "a train")
		{
			int num = Random.Range(1, 10);
			You.instance.death(You.instance, "jumping in front of a train, which delayed the trains by " + num + " hour(s),");
		}
		else if (suicideMethod.Contains("hanging"))
		{
			You.instance.death(You.instance, "hanging themself");
		}
		else if (suicideMethod.Contains("overdosing"))
		{
			You.instance.death(You.instance, "overdosing");
		}
		else if (suicideMethod.Contains("bath"))
		{
			You.instance.death(You.instance, "getting into the bath with a toaster");
		}
		else if (suicideMethod.Contains("cutting"))
		{
			string text3 = string.Empty;
			if (You.instance.gender == "Male")
			{
				int num2 = Random.Range(0, damageH.maleBodyParts.Length);
				text3 = damageH.maleBodyParts[num2];
			}
			if (You.instance.gender == "Female")
			{
				int num3 = Random.Range(0, damageH.femaleBodyParts.Length);
				text3 = damageH.femaleBodyParts[num3];
			}
			You.instance.death(You.instance, "blood loss because " + text2.ToLower() + " cut off " + text.ToLower() + " " + text3);
		}
		else if (suicideMethod.Contains("stairs"))
		{
			You.instance.death(You.instance, "throwing themselves down the stairs");
		}
		else if (suicideMethod.Contains("traffic"))
		{
			You.instance.death(You.instance, "running into traffic");
		}
	}

	private void suicideFailure(string suicideMethod)
	{
		MenuHandler.instance.OpenEventsPage();
		if (suicideMethod.Contains("a train"))
		{
			EventHandler.instance.GenericEvent("\nI stood on the train tracks.", false);
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GenericEvent("\nThe train stopped in time.", false);
			}
			else
			{
				EventHandler.instance.GenericEvent("\nA gust of wind blew me off the tracks.", false);
			}
		}
		else if (suicideMethod.Contains("hanging"))
		{
			string[] array = new string[3] { "box", "chair", "stool" };
			string text = array[Random.Range(0, array.Length)];
			EventHandler.instance.GenericEvent("\nThe " + text + " collapsed as I stood on it.", false);
		}
		else if (suicideMethod.Contains("overdosing"))
		{
			EventHandler.instance.GenericEvent("\nI swallowed placebo pills.", false);
		}
		else if (suicideMethod.Contains("bath"))
		{
			EventHandler.instance.GenericEvent("\nI don't own a toaster.", false);
		}
		else if (suicideMethod.Contains("cutting"))
		{
			string[] array2 = new string[2] { "blade", "knife" };
			string text2 = array2[Random.Range(0, array2.Length)];
			EventHandler.instance.GenericEvent("\nI couldn't find a " + text2 + ".", false);
		}
		else if (suicideMethod.Contains("stairs"))
		{
			EventHandler.instance.GenericEvent("\nI landed safely at the bottom of the stairs.", false);
		}
		else
		{
			if (!suicideMethod.Contains("traffic"))
			{
				return;
			}
			if (Random.Range(0, 2) == 0)
			{
				EventHandler.instance.GenericEvent("\nThere was no traffic.", false);
				return;
			}
			string[] array3 = new string[4] { "bus", "car", "truck", "van" };
			string text3 = array3[Random.Range(0, array3.Length)];
			string empty = string.Empty;
			if (Random.Range(0, 2) == 0)
			{
				int num = Random.Range(0, damageH.maleBodyParts.Length);
				empty = damageH.maleBodyParts[num];
			}
			else
			{
				int num2 = Random.Range(0, damageH.femaleBodyParts.Length);
				empty = damageH.femaleBodyParts[num2];
			}
			EventHandler.instance.GenericEvent("\nI jumped in front of a " + text3 + ", it swerved out of the way and ended up in a crash.", false);
			EventHandler.instance.GenericEvent("\nThe driver " + damageH.damageTypes[Random.Range(0, damageH.damageTypes.Length)] + " their " + empty + ".", false);
		}
	}
}
