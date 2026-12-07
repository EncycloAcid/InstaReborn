using System;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class EducationHandler : MonoBehaviour
{
	[Serializable]
	public struct degree
	{
		public string name;

		public string classification;
	}

	public static EducationHandler instance;

	public Text qualList;

	public Button quitSchool;

	public Button GoBackToUniversityButton;

	public bool uniFirstTime = true;

	public Dialog dialogBox;

	public Dialog degreeSelector;

	public bool graduatingEarly;

	public bool canCompleteEducationalDevelopment;

	public Dropdown degreeList;

	public TextAsset degreeData;

	public string[] dialogLines;

	public HouseHandler.House studentAccomadation;

	private string averageGrade;

	private string uniGrade;

	private int amountRecentQualifications;

	private int amountRecentCollegeQualifications;

	private int universityYear;

	public SocialHandler social;

	public VicesHandler vices;

	public Dialog howToPayDegree;

	public bool parentsPayingForUniversity;

	public bool universityGrant;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		LoadDegrees();
	}

	public void LoadDegrees()
	{
		if (degreeData != null)
		{
			dialogLines = degreeData.text.Split('\n');
		}
		for (int i = 0; i < 10; i++)
		{
			int num = UnityEngine.Random.Range(0, dialogLines.Length);
			degreeList.options.Add(new Dropdown.OptionData
			{
				text = dialogLines[num]
			});
		}
	}

	public void Educate()
	{
		canCompleteEducationalDevelopment = true;
		if (You.instance.inEducation)
		{
			GraduatingEarlyChecker();
		}
		if (You.instance.age == 6)
		{
			EventHandler.instance.GenericEvent("\nI started School.", false);
			You.instance.inEducation = true;
			You.instance.schoolLeavingAge = 16;
			You.instance.secondarySchool = true;
		}
		if (You.instance.inEducation && You.instance.age >= 12)
		{
			quitSchool.interactable = true;
			You.instance.socialMediaFollowers += UnityEngine.Random.Range(2, 5);
		}
		else
		{
			quitSchool.interactable = false;
		}
		if (You.instance.inEducation && !You.instance.dropout)
		{
			if (You.instance.age == You.instance.schoolLeavingAge && You.instance.intelligence <= 10)
			{
				GetGrade();
				quitSchool.interactable = false;
				EventHandler.instance.GenericEvent("\nI failed to graduate from secondary school.", false);
				You.instance.GCSEAmount = 0;
				You.instance.GCSEGrade = "U";
				You.instance.happiness -= 5;
				You.instance.inEducation = false;
				You.instance.unemployed = true;
				You.instance.secondarySchool = false;
				CVRank();
			}
			else if (You.instance.age == You.instance.schoolLeavingAge && graduatingEarly && !qualList.text.Contains("Secondary Diploma"))
			{
				GetGrade();
				quitSchool.interactable = false;
				EventHandler.instance.GenericEvent("\nI graduated from Secondary School, a year early, with " + amountRecentQualifications + " qualification(s) at grade " + averageGrade + ".", false);
				You.instance.GCSEAmount = amountRecentQualifications;
				You.instance.GCSEGrade = averageGrade;
				You.instance.happiness += amountRecentQualifications * 2;
				You.instance.secondarySchool = true;
				You.instance.inEducation = false;
				You.instance.unemployed = true;
				CVRank();
			}
			else if (You.instance.age == You.instance.schoolLeavingAge && !qualList.text.Contains("Secondary Diploma"))
			{
				GetGrade();
				quitSchool.interactable = false;
				EventHandler.instance.GenericEvent("\nI graduated from Secondary School with " + amountRecentQualifications + " qualification(s) at grade " + averageGrade + ".", false);
				You.instance.GCSEAmount = amountRecentQualifications;
				You.instance.GCSEGrade = averageGrade;
				You.instance.happiness += amountRecentQualifications * 2;
				You.instance.secondarySchool = true;
				You.instance.inEducation = false;
				You.instance.unemployed = true;
				CVRank();
			}
		}
		if (((You.instance.age == You.instance.schoolLeavingAge && You.instance.GCSEAmount >= 4 && !You.instance.inEducation) || (You.instance.age == You.instance.schoolLeavingAge - 1 && You.instance.intelligence >= 95 && !You.instance.inEducation)) && (You.instance.GCSEGrade == "C" || You.instance.GCSEGrade == "B" || You.instance.GCSEGrade == "A" || You.instance.GCSEGrade == "A*"))
		{
			Dialog dialog = dialogBox.Clone();
			string title = "Going Away To College";
			string message = "You have enough qualifications to go to higher education.\n\nWill you go?";
			DialogActions buttons = new DialogActions
			{
				{ "Yes", OffToCollege },
				{ "No", NoToCollege }
			};
			string focusButton = "Yes";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		if (You.instance.inEducation && !You.instance.dropout)
		{
			GetGrade();
			if (You.instance.age == You.instance.collegeLeavingAge && graduatingEarly && You.instance.college)
			{
				EventHandler.instance.GenericEvent("\nI graduated from Higher Education, a year early, with " + amountRecentCollegeQualifications + " qualification(s) at grade " + averageGrade + ".", false);
				You.instance.ALevelAmount = amountRecentCollegeQualifications;
				You.instance.ALevelGrade = averageGrade;
				You.instance.college = true;
				You.instance.happiness += amountRecentQualifications * 3;
				You.instance.inEducation = false;
				CVRank();
			}
			else if (You.instance.age == You.instance.collegeLeavingAge && You.instance.inEducation && You.instance.college)
			{
				EventHandler.instance.GenericEvent("\nI graduated from Higher Education with " + amountRecentCollegeQualifications + " qualification(s) at grade " + averageGrade + ".", false);
				You.instance.ALevelAmount = amountRecentCollegeQualifications;
				You.instance.ALevelGrade = averageGrade;
				You.instance.college = true;
				You.instance.happiness += amountRecentQualifications * 3;
				You.instance.inEducation = false;
				CVRank();
			}
		}
		if (((You.instance.age == 18 && You.instance.college && You.instance.ALevelAmount >= 2 && !You.instance.dropout && !You.instance.inEducation) || (You.instance.age == 17 && You.instance.intelligence >= 95 && !You.instance.inEducation)) && (You.instance.ALevelGrade == "C" || You.instance.ALevelGrade == "B" || You.instance.ALevelGrade == "A" || You.instance.ALevelGrade == "A*"))
		{
			You.instance.eligbleForUni = true;
			Dialog dialog2 = dialogBox.Clone();
			string focusButton = "Party Time";
			string message = "You have enough qualifications to go to University.\n\nWill you go?";
			DialogActions buttons = new DialogActions
			{
				{ "Yes", OffToUni },
				{ "No", NoToUni }
			};
			string title = "Yes";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog2.Show(focusButton, message, buttons, title, null, null, true, null, modalColor);
		}
		if ((You.instance.university && You.instance.age == 19 && !You.instance.dropout && universityYear == 0) || (You.instance.university && You.instance.age == 18 && You.instance.intelligence >= 95 && You.instance.degree == string.Empty && !You.instance.dropout && universityYear == 0))
		{
			Dialog degreeDialog = degreeSelector.Clone();
			Dialog dialog3 = degreeDialog;
			string title = "Degree Selector";
			string message = "Your University offers:";
			DialogActions buttons = new DialogActions { 
			{
				"Select",
				() => ValidateDegreeName(degreeDialog.GetComponent<DegreeSelectorHelper>())
			} };
			string focusButton = "Select";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog3.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		if (You.instance.intelligence >= 95 && uniFirstTime)
		{
			You.instance.uniLeavingAge = 20;
		}
		if (You.instance.university && You.instance.inEducation)
		{
			social.SocialChance();
			vices.AlwaysVice();
			You.instance.social += UnityEngine.Random.Range(0, 3);
			universityYear++;
			You.instance.socialMediaFollowers += UnityEngine.Random.Range(5, 15);
		}
		if (You.instance.age == You.instance.uniLeavingAge && You.instance.university && You.instance.inEducation)
		{
			getUniDegree();
			EventHandler.instance.GenericEvent("\nI graduated from University with a " + uniGrade + " in " + You.instance.degree + ".", false);
			You.instance.degreeClassification = uniGrade;
			You.instance.university = true;
			You.instance.inEducation = false;
			quitSchool.interactable = false;
			ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
			obituaryEvent.EventDescription = You.instance.GetFirstName() + " graduated from university with a degree in " + You.instance.degree;
			obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
			ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
			degree item = new degree
			{
				name = You.instance.degree,
				classification = uniGrade
			};
			You.instance.degreeList.Add(item);
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQBw", 100.0, (bool success) =>
				{
				});
			}
		}
	}

	private bool OffToCollege()
	{
		EventHandler.instance.GenericEvent("\nI started college.", false);
		You.instance.college = true;
		You.instance.inEducation = true;
		quitSchool.interactable = true;
		You.instance.collegeLeavingAge = You.instance.age + 2;
		quitSchool.GetComponentInChildren<Text>().text = "Dropout (College)";
		return true;
	}

	private bool NoToCollege()
	{
		EventHandler.instance.GenericEvent("\nI decided not to go to College.", false);
		You.instance.inEducation = false;
		You.instance.college = false;
		quitSchool.interactable = false;
		return true;
	}

	private bool OffToUni()
	{
		EventHandler.instance.GenericEvent("\nI started University.", false);
		You.instance.university = true;
		You.instance.inEducation = true;
		quitSchool.interactable = true;
		GoBackToUniversityButton.interactable = false;
		quitSchool.GetComponentInChildren<Text>().text = "Dropout (University)";
		if (uniFirstTime)
		{
			You.instance.uniLeavingAge = You.instance.age + 3;
		}
		return true;
	}

	private bool NoToUni()
	{
		EventHandler.instance.GenericEvent("\nI decided not to go to University.", false);
		You.instance.inEducation = false;
		You.instance.university = false;
		quitSchool.interactable = false;
		return true;
	}

	private bool ValidateDegreeName(DegreeSelectorHelper degreeSelector)
	{
		if (!degreeSelector.Validate())
		{
			return false;
		}
		SelectDegree();
		return true;
	}

	private bool SelectDegree()
	{
		EventHandler.instance.GenericEvent("\nI am studying " + You.instance.degree + ".", false);
		if (uniFirstTime)
		{
			You.instance.uniLeavingAge = You.instance.age + 2;
		}
		else if (!uniFirstTime)
		{
			You.instance.uniLeavingAge = You.instance.age + 3;
		}
		uniFirstTime = false;
		You.instance.inEducation = true;
		You.instance.university = true;
		You.instance.dropout = false;
		MenuHandler.instance.OpenEventsPage();
		GoBackToUniversityButton.interactable = false;
		HowToPayForUniversity();
		return true;
	}

	private void HowToPayForUniversity()
	{
		parentsPayingForUniversity = false;
		universityGrant = false;
		if (EducationPlus.OfferScholarship())
		{
			return; // full scholarship: nothing to pay
		}
		if (You.instance.wealthyFamily)
		{
			EventHandler.instance.GenericEvent("\nMy family is funding my university degree.", false);
			parentsPayingForUniversity = true;
			return;
		}
		Dialog dialog = howToPayDegree.Clone();
		string title = "Paying for the Degree";
		string message = "How are you going to pay for University?" + (EducationPlus.Data.scholarship > 0 ? "\n\nYour scholarship covers " + EducationPlus.Data.scholarship + "% of the fees." : "") + "\n\nA student loan is repaid from your salary once you earn over " + EducationPlus.LoanThreshold().ToString("N0") + ".";
		DialogActions buttons = new DialogActions
		{
			{
				"Myself",
				Dialog.Close
			},
			{ "Grant", GetUniversityGrant },
			{ "Parents", GetParentsToFundUniversity },
			{ "Loan", EducationPlus.TakeStudentLoan }
		};
		string focusButton = "Myself";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GetUniversityGrant()
	{
		int num = UnityEngine.Random.Range(0, 99);
		EventHandler.instance.GenericEvent("\nI applied for a grant to fund my university degree.", false);
		if (num <= 57)
		{
			EventHandler.instance.GenericEvent("\nMy application for a grant was accepted.", false);
			universityGrant = true;
		}
		else
		{
			EventHandler.instance.GenericEvent("\nMy application for a grant was declined.", false);
		}
		return true;
	}

	private bool GetParentsToFundUniversity()
	{
		int num = UnityEngine.Random.Range(0, 99);
		EventHandler.instance.GenericEvent("\nI asked my parents to fund my university degree.", false);
		if (num <= 13)
		{
			EventHandler.instance.GenericEvent("\nMy parents will fund my university degree.", false);
			parentsPayingForUniversity = true;
		}
		else
		{
			EventHandler.instance.GenericEvent("\nMy parents will not fund my university degree.", false);
		}
		return true;
	}

	private void GetGrade()
	{
		// Offline rebuild: grades come from the year-by-year report card (GPA), not just intelligence.
		int basis = EducationPlus.GradeBasis(You.instance.intelligence);
		amountRecentQualifications = Mathf.Clamp(basis / 10, 0, 10);
		amountRecentCollegeQualifications = Mathf.Clamp(basis / 25 + UnityEngine.Random.Range(0, 2), 1, 5);
		GradeFrom(basis);
	}

	private void GradeFrom(int basis)
	{
		if (basis <= 10)
		{
			averageGrade = "U";
		}
		else if (basis > 10 && basis <= 21)
		{
			averageGrade = "F";
		}
		else if (basis >= 22 && basis <= 32)
		{
			averageGrade = "E";
		}
		else if (basis >= 32 && basis <= 42)
		{
			averageGrade = "D";
		}
		else if (basis >= 42 && basis <= 65)
		{
			averageGrade = "C";
		}
		else if (basis >= 66 && basis <= 75)
		{
			averageGrade = "B";
		}
		else if (basis >= 76 && basis <= 87)
		{
			averageGrade = "A";
		}
		else if (basis >= 88)
		{
			averageGrade = "A*";
		}
	}

	private void getUniDegree()
	{
		int basis = EducationPlus.GradeBasis(You.instance.intelligence);
		if (basis <= 39)
		{
			uniGrade = "Fail";
		}
		else if (basis >= 40 && basis <= 49)
		{
			uniGrade = "Third";
		}
		else if (basis >= 50 && basis <= 59)
		{
			uniGrade = "2:2";
		}
		else if (basis >= 60 && basis <= 69)
		{
			uniGrade = "2:1";
		}
		else if (basis >= 70)
		{
			uniGrade = "First";
		}
		degreeStatBonuses();
		CVRank();
	}

	private void degreeStatBonuses()
	{
		int num = UnityEngine.Random.Range(5, 10);
		int num2 = UnityEngine.Random.Range(1, 5);
		if (You.instance.degree.Equals("Animal Studies") || You.instance.degree.Equals("Veterinary Medicine"))
		{
			You.instance._CVRank += "Veterinarian";
		}
		else if (You.instance.degree.Contains("Art"))
		{
			You.instance.painting += num;
		}
		else if (You.instance.degree.Contains("Busi"))
		{
			You.instance._CVRank += "Business";
		}
		else if (You.instance.degree.Contains("Compu") || You.instance.degree.Contains("Hardware") || You.instance.degree.Contains("Software"))
		{
			You.instance._CVRank += "Computer";
		}
		else if (You.instance.degree.Contains("Edu") || You.instance.degree.Contains("Teach"))
		{
			You.instance._CVRank += "Education";
		}
		else if (You.instance.degree.Contains("Health") || You.instance.degree.Contains("Medical") || You.instance.degree.Contains("Nursing"))
		{
			You.instance._CVRank += "Medical";
		}
		else if (You.instance.degree.Contains("Music"))
		{
			You.instance.musical += num;
		}
		else if (You.instance.degree.Contains("Physical") || You.instance.degree.Contains("Sport"))
		{
			You.instance.fitness += num;
		}
		else if (You.instance.degree.Contains("Science") || You.instance.degree.Contains("Bio") || You.instance.degree.Contains("Chemistry"))
		{
			You.instance._CVRank += "Science";
		}
		You.instance._CVRank += "Graduate";
		You.instance.intelligence += num2;
		You.instance.social += num2;
	}

	public void QuitSchool(bool abducted)
	{
		if (!abducted)
		{
			if (You.instance.age < You.instance.schoolLeavingAge)
			{
				EventHandler.instance.GenericEvent("\nI decided to quit school.", false);
			}
			else if (You.instance.age >= You.instance.schoolLeavingAge && You.instance.age < You.instance.collegeLeavingAge)
			{
				EventHandler.instance.GenericEvent("\nI decided to quit college.", false);
			}
			else if (You.instance.age >= You.instance.collegeLeavingAge && You.instance.age < You.instance.uniLeavingAge)
			{
				EventHandler.instance.GenericEvent("\nI decided to quit university.", false);
				You.instance.degree = string.Empty;
				You.instance.degreeClassification = string.Empty;
			}
			EventHandler.instance.GeneralAlert("Dropout", "You have left education.");
			You.instance.dropout = true;
			You.instance.inEducation = false;
			quitSchool.interactable = false;
			if (You.instance.partner != null && You.instance.netWorth < 1000000)
			{
				if (You.instance.partner.partnerPersonality == BasePerson.PartnerPersonalityType.Crazy)
				{
					RomanceHandler.instance.argument("I dropped out of education");
				}
				else if (UnityEngine.Random.Range(0, 100) <= 75)
				{
					RomanceHandler.instance.argument("I dropped out of education");
				}
			}
		}
		else if (abducted)
		{
			if (You.instance.age < You.instance.schoolLeavingAge)
			{
				EventHandler.instance.GenericEvent("\nI am no longer at school.", false);
			}
			else if (You.instance.age >= You.instance.schoolLeavingAge && You.instance.age < You.instance.collegeLeavingAge)
			{
				EventHandler.instance.GenericEvent("\nI am no longer at college.", false);
			}
			else if (You.instance.age >= You.instance.collegeLeavingAge && You.instance.age < You.instance.uniLeavingAge)
			{
				EventHandler.instance.GenericEvent("\nI am no longer at university.", false);
				You.instance.degree = string.Empty;
				You.instance.degreeClassification = string.Empty;
			}
			You.instance.dropout = true;
			You.instance.inEducation = false;
			quitSchool.interactable = false;
		}
	}

	public void CVRank()
	{
		if (You.instance.college && You.instance.university && You.instance.yearsOfExperience >= 10 && You.instance.degreeList.Count >= 5)
		{
			You.instance._CVRank += "Genius";
		}
		else if (You.instance.college && You.instance.university && You.instance.yearsOfExperience >= 10)
		{
			You.instance._CVRank += "High";
		}
		else if (You.instance.college && You.instance.university)
		{
			You.instance._CVRank += "Medium";
		}
		else if (You.instance.college)
		{
			You.instance._CVRank += "Low";
		}
		else if (You.instance.secondarySchool || You.instance.educationDevelopment)
		{
			You.instance._CVRank += "Low";
		}
		else if (!You.instance.secondarySchool && !You.instance.drivingLicense)
		{
		}
	}

	public void GoBackToUniversity()
	{
		Dialog degreeDialog = degreeSelector.Clone();
		Dialog dialog = degreeDialog;
		string title = "Degree Selector";
		string message = "Your University offers:";
		DialogActions buttons = new DialogActions
		{
			{
				"Select",
				() => ValidateDegreeName(degreeDialog.GetComponent<DegreeSelectorHelper>())
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		string focusButton = "Select";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void TitleCV()
	{
		string text = "CV";
		if (You.instance.surname.Trim().EndsWith("s"))
		{
			Text text2 = qualList;
			string text3 = text2.text;
			text2.text = text3 + "\n\n<size=60><b>" + You.instance.fullName + "' " + text + "</b></size>";
		}
		else
		{
			Text text4 = qualList;
			string text3 = text4.text;
			text4.text = text3 + "\n\n<size=60><b>" + You.instance.fullName + "'s " + text + "</b></size>";
		}
	}

	public void GetQualifications()
	{
		qualList.text = string.Empty;
		qualList.text = You.instance.qualificationText;
	}

	public void GraduatingEarlyChecker()
	{
		if (You.instance.intelligence >= 95 && !graduatingEarly)
		{
			if (You.instance.inEducation && You.instance.secondarySchool && You.instance.age != You.instance.schoolLeavingAge && You.instance.age != You.instance.schoolLeavingAge - 1)
			{
				You.instance.schoolLeavingAge--;
				graduatingEarly = true;
			}
			else if (You.instance.inEducation && You.instance.college)
			{
				You.instance.collegeLeavingAge--;
				graduatingEarly = true;
			}
		}
	}

	public void EducationalDevelopment()
	{
		EventHandler.instance.GenericEvent("\nI enrolled for educational development.", false);
		if (You.instance.intelligence * 2 >= UnityEngine.Random.Range(0, 100))
		{
			EducationalDevelopmentPass();
		}
		else
		{
			EducationalDevelopmentFail();
		}
	}

	private void EducationalDevelopmentPass()
	{
		EventHandler.instance.GenericEvent("\nI completed my educational development.", false);
		EventHandler.instance.GeneralAlert("Passed!", "You completed your educational development!");
		You.instance.educationDevelopment = true;
		CVRank();
		MenuHandler.instance.OpenEventsPage();
	}

	private void EducationalDevelopmentFail()
	{
		EventHandler.instance.GenericEvent("\nI failed my educational development.", false);
		EventHandler.instance.GeneralAlert("Bad Luck!", "You failed your educational development.");
		canCompleteEducationalDevelopment = false;
		EducationPage.instance.ButtonCheck();
	}
}
