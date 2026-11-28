using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class DrivingHandler : MonoBehaviour
{
	public Text qualList;

	public Dialog dialogBox;

	public Button drivingTest;

	public int testCost = 60;

	public int testsTaken;

	public void DrivingTest()
	{
		Dialog dialog = dialogBox.Clone();
		string title = "Vroooooom";
		string message = "You are now old enough to take your driving test.\n\nWill you do it?";
		DialogActions buttons = new DialogActions
		{
			{ "Yes", Examination },
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool Examination()
	{
		ExaminationButton();
		return true;
	}

	public void ExaminationButton()
	{
		int cost = Economy.Price(testCost);
		if (You.instance.bankBalance >= cost && !You.instance.drivingLicense)
		{
			EventHandler.instance.GenericEvent("\nI took my driving test.", false);
			testsTaken++;
			You.instance.bankBalance -= cost;
			int num = Random.Range(0, 99);
			int num2 = Random.Range(0, 99);
			if (num2 <= 5)
			{
				FailDrivingExamCrash();
			}
			else if (num >= 47 && testsTaken == 0)
			{
				PassDrivingExam();
			}
			else if (num >= 60 && testsTaken >= 1)
			{
				PassDrivingExam();
			}
			else
			{
				FailDrivingExam();
			}
		}
		else
		{
			MoneyHandler.instance.CantAfford(cost);
		}
	}

	private void PassDrivingExam()
	{
		EventHandler.instance.GeneralAlert("Road Worthy", "You passed your driving test after " + testsTaken + " attempt(s).");
		You.instance.drivingLicense = true;
		You.instance.happiness += 5;
		EventHandler.instance.GenericEvent("\nI passed my driving test after " + testsTaken + " attempt(s).", false);
		qualList.text += "\n\nFull driving license.";
		drivingTest.interactable = false;
		You.instance._CVRank += "Transport";
	}

	private void FailDrivingExam()
	{
		if (You.instance.wealthyFamily && Random.Range(0, 3) == 0)
		{
			EventHandler.instance.GenericEvent("\nI failed my driving test, but my family bribed the driving examiner. I passed!", false);
			PassDrivingExam();
			return;
		}
		You.instance.happiness -= 5;
		EventHandler.instance.GeneralAlert("Road Unworthy", "You failed your driving test.");
		EventHandler.instance.GenericEvent("\nI failed my driving test.", false);
		if (!(You.instance.partner != null) || You.instance.partner.age > 20 || testsTaken < 3)
		{
			return;
		}
		if (You.instance.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Crazy)
		{
			if (Random.Range(0, 100) <= 50)
			{
				RomanceHandler.instance.argument("I failed my driving test");
			}
		}
		else if (Random.Range(0, 100) <= 5)
		{
			RomanceHandler.instance.argument("I failed my driving test");
		}
	}

	private void FailDrivingExamCrash()
	{
		You.instance.happiness -= 5;
		CarHandler.Car car = new CarHandler.Car();
		car.vehicleType = "car";
		MenuHandler.instance.OpenEventsPage();
		CarEvents.instance.carAccident(car);
		EventHandler.instance.GenericEvent("\nI failed my driving test.", false);
		EventHandler.instance.GeneralAlert("Road Unworthy", "You failed your driving test.");
	}
}
