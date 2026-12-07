using UnityEngine;
using UnityEngine.UI;

public class EducationPage : MonoBehaviour
{
	public static EducationPage instance;

	public Text qualifications;

	public Text qualRank;

	public Button dropoutButton;

	public Button educationalDevelopmentButton;

	public Button GoBackToUniversityButton;

	private void Awake()
	{
		instance = this;
	}

	private void OnEnable()
	{
		LoadQualifications();
		StoreQualifications();
		SetQualRank();
		ButtonCheck();
	}

	private void StoreQualifications()
	{
		You.instance.qualificationText = qualifications.text;
	}

	public void SetQualRank()
	{
		if (You.instance.age < 6)
		{
			qualRank.text = "You are too young to be judged.";
		}
		else if (You.instance.college && You.instance.university && You.instance.yearsOfExperience >= 10 && You.instance.degreeList.Count >= 5)
		{
			qualRank.text = "You are Einstein.";
		}
		else if (You.instance.college && You.instance.university && You.instance.yearsOfExperience >= 10)
		{
			qualRank.text = "You are super qualified.";
		}
		else if (You.instance.college && You.instance.university)
		{
			qualRank.text = "You have a great amount of qualifications.";
		}
		else if (You.instance.college)
		{
			qualRank.text = "You have a good amount of qualifications.";
		}
		else if (You.instance.secondarySchool)
		{
			qualRank.text = "You have a low amount of qualifications.";
		}
		else if (!You.instance.secondarySchool && You.instance.drivingLicense)
		{
			qualRank.text = "At least you can drive...";
		}
		else
		{
			qualRank.text = "You are not qualified for much (or anything).";
		}
	}

	public void ButtonCheck()
	{
		if (You.instance.age > 16 && You.instance.GCSEAmount == 0 && !You.instance.educationDevelopment && EducationHandler.instance.canCompleteEducationalDevelopment)
		{
			educationalDevelopmentButton.interactable = true;
		}
		else
		{
			educationalDevelopmentButton.interactable = false;
		}
		if (You.instance.age >= 18 && You.instance.eligbleForUni && !You.instance.inEducation)
		{
			GoBackToUniversityButton.interactable = true;
		}
	}

	private void TitleCV()
	{
		string text = "CV";
		if (You.instance.surname.Trim().EndsWith("s"))
		{
			Text text2 = qualifications;
			string text3 = text2.text;
			text2.text = text3 + "\n\n<size=60><b>" + You.instance.fullName + "' " + text + "</b></size>";
		}
		else
		{
			Text text4 = qualifications;
			string text3 = text4.text;
			text4.text = text3 + "\n\n<size=60><b>" + You.instance.fullName + "'s " + text + "</b></size>";
		}
	}

	private void LoadQualifications()
	{
		qualifications.text = string.Empty;
		TitleCV();
		if (You.instance.educationDevelopment)
		{
			qualifications.text += "\n\nCompleted educational development.";
		}
		if (You.instance.GCSEAmount != 0)
		{
			Text text = qualifications;
			string text2 = text.text;
			text.text = text2 + "\n\n" + You.instance.GCSEAmount + " Secondary Diploma qualification(s) at " + You.instance.GCSEGrade + " grade.";
		}
		else
		{
			Text text3 = qualifications;
			string text2 = text3.text;
			text3.text = text2 + "\n\n" + You.instance.GCSEAmount + " qualifications from Secondary School.";
		}
		if (You.instance.ALevelAmount != 0)
		{
			Text text4 = qualifications;
			string text2 = text4.text;
			text4.text = text2 + "\n\n" + You.instance.ALevelAmount + " qualification(s) from Higher Education at " + You.instance.ALevelGrade + " grade.";
		}
		if (You.instance.university)
		{
			for (int i = 0; i < You.instance.degreeList.Count; i++)
			{
				Text text5 = qualifications;
				string text2 = text5.text;
				text5.text = text2 + "\n\n" + You.instance.degreeList[i].classification + " in " + You.instance.degreeList[i].name + " from University.";
			}
		}
		if (You.instance.drivingLicense && !You.instance.paralysed)
		{
			qualifications.text += "\n\nFull driving license.";
		}
		// Offline rebuild: GPA, trade qualifications and the student loan.
		if (EducationPlus.HasRecord())
		{
			qualifications.text += "\n\nGPA " + EducationPlus.Gpa().ToString("0.00") + " (" + EducationPlus.Data.years.Count + " report cards).";
		}
		foreach (string cert in EducationPlus.Data.certificates)
		{
			EducationPlus.Trade trade = EducationPlus.TradeNamed(cert);
			qualifications.text += "\n\nQualified " + (trade != null ? trade.Qualified.ToLowerInvariant() : cert.ToLowerInvariant() + " tradesperson") + ".";
		}
		if (EducationPlus.Data.program.Length > 0)
		{
			qualifications.text += "\n\nTraining in " + EducationPlus.Data.program.ToLowerInvariant() + " (" + EducationPlus.Data.programType.ToLowerInvariant() + ").";
		}
		if (EducationPlus.Data.loanBalance > 0)
		{
			qualifications.text += "\n\nStudent loan: " + EducationPlus.Data.loanBalance.ToString("N0") + " owed.";
		}
	}
}
