using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class PartnerPageHandler : MonoBehaviour
{
	public You player;

	public Text partnerHeader;

	public Text togetherForYearsText;

	public CanvasRenderer noPartnerPanel;

	public Progressbar relationshipStability;

	public Progressbar artisticProgress;

	public Progressbar appearanceProgress;

	public Progressbar fitnessProgress;

	public Progressbar intelligenceProgress;

	public Progressbar musicalProgress;

	public Progressbar socialProgress;

	public Image relationshipStabilityImage;

	public Button findLove;

	public Button leavePartner;

	public Button propose;

	public Button wedding;

	public Button sex;

	public Button adopt;

	public Button goForDate;

	public Button forceJob;

	public Button forceQuitJob;

	public Button assaultPartnerButton;

	public Dialog datingDialog;

	private void OnEnable()
	{
		if (player.partner != null)
		{
			noPartnerPanel.gameObject.SetActive(false);
			if (player.partner.fullName.Trim().EndsWith("s"))
			{
				partnerHeader.text = player.partner.fullName + "' Stats (" + player.partner.age + ")";
			}
			else
			{
				partnerHeader.text = player.partner.fullName + "'s Stats (" + player.partner.age + ")";
			}
			PartnerTenureUpdate();
			relationshipStability.Value = player.relationshipStability;
			artisticProgress.Value = player.partner.painting;
			appearanceProgress.Value = player.partner.appearance;
			fitnessProgress.Value = player.partner.fitness;
			intelligenceProgress.Value = player.partner.intelligence;
			musicalProgress.Value = player.partner.musical;
			socialProgress.Value = player.partner.social;
			ButtonCheck();
			StabilityChecker();
		}
		else if (player.partner == null)
		{
			noPartnerPanel.gameObject.SetActive(true);
			ButtonCheck();
		}
	}

	public void ButtonCheck()
	{
		if (player.age >= 21)
		{
			adopt.interactable = true;
		}
		if (player.relationshipStatus == BasePerson.RelationshipStatus.Single && player.age >= 12 && !player.prisoner)
		{
			partnerHeader.text = "Partner's Stats";
			findLove.interactable = true;
			leavePartner.interactable = false;
			propose.interactable = false;
			wedding.interactable = false;
			sex.interactable = false;
			goForDate.interactable = false;
			forceJob.interactable = false;
			forceQuitJob.interactable = false;
			assaultPartnerButton.interactable = false;
			if (You.instance.firstLove)
			{
				findLove.GetComponentInChildren<Text>().text = "Sexuality";
			}
			else
			{
				findLove.GetComponentInChildren<Text>().text = "Find Love";
			}
		}
		if (!(player.partner != null))
		{
			return;
		}
		if (player.relationshipStatus == BasePerson.RelationshipStatus.Taken)
		{
			findLove.interactable = false;
			leavePartner.interactable = true;
			leavePartner.GetComponentInChildren<Text>().text = "Leave Partner";
			sex.interactable = true;
			propose.interactable = true;
			wedding.interactable = false;
			goForDate.interactable = true;
			forceJob.interactable = true;
			assaultPartnerButton.interactable = true;
			if (!You.instance.partner.unemployed)
			{
				forceQuitJob.interactable = true;
			}
			return;
		}
		if (player.relationshipStatus == BasePerson.RelationshipStatus.Engaged)
		{
			findLove.interactable = false;
			leavePartner.interactable = true;
			leavePartner.GetComponentInChildren<Text>().text = "Leave Partner";
			sex.interactable = true;
			propose.interactable = false;
			wedding.interactable = true;
			goForDate.interactable = true;
			forceJob.interactable = true;
			assaultPartnerButton.interactable = true;
			if (!You.instance.partner.unemployed)
			{
				forceQuitJob.interactable = true;
			}
			return;
		}
		if (player.relationshipStatus == BasePerson.RelationshipStatus.Married)
		{
			findLove.interactable = false;
			leavePartner.interactable = true;
			leavePartner.GetComponentInChildren<Text>().text = "Divorce";
			sex.interactable = true;
			propose.interactable = false;
			wedding.interactable = false;
			goForDate.interactable = true;
			forceJob.interactable = true;
			assaultPartnerButton.interactable = true;
			if (!You.instance.partner.unemployed)
			{
				forceQuitJob.interactable = true;
			}
			return;
		}
		partnerHeader.text = "Partner's Stats";
		findLove.interactable = true;
		leavePartner.interactable = false;
		leavePartner.GetComponentInChildren<Text>().text = "Leave Partner";
		sex.interactable = true;
		propose.interactable = false;
		wedding.interactable = false;
		goForDate.interactable = true;
		forceJob.interactable = true;
		assaultPartnerButton.interactable = true;
		if (!You.instance.partner.unemployed)
		{
			forceQuitJob.interactable = true;
		}
	}

	public void GetPartner()
	{
		noPartnerPanel.gameObject.SetActive(false);
		if (player.partner.fullName.Trim().EndsWith("s"))
		{
			partnerHeader.text = player.partner.fullName + "' Stats (" + player.partner.age + ")";
		}
		else
		{
			partnerHeader.text = player.partner.fullName + "'s Stats (" + player.partner.age + ")";
		}
		PartnerTenureUpdate();
		findLove.interactable = false;
		leavePartner.interactable = true;
		leavePartner.GetComponentInChildren<Text>().text = "Leave Partner";
		propose.interactable = true;
		sex.interactable = true;
		wedding.interactable = false;
		goForDate.interactable = true;
		forceJob.interactable = true;
		assaultPartnerButton.interactable = true;
		if (!You.instance.partner.unemployed)
		{
			forceQuitJob.interactable = true;
		}
		player.relationshipStability = 50;
		relationshipStability.Value = player.relationshipStability;
		artisticProgress.Value = player.partner.painting;
		appearanceProgress.Value = player.partner.appearance;
		fitnessProgress.Value = player.partner.fitness;
		intelligenceProgress.Value = player.partner.intelligence;
		musicalProgress.Value = player.partner.musical;
		socialProgress.Value = player.partner.social;
		StabilityChecker();
	}

	public void LosePartner()
	{
		partnerHeader.text = "Partner's Stats";
		findLove.interactable = true;
		leavePartner.interactable = false;
		leavePartner.GetComponentInChildren<Text>().text = "Leave Partner";
		propose.interactable = false;
		wedding.interactable = false;
		sex.interactable = false;
		goForDate.interactable = false;
		forceJob.interactable = false;
		forceQuitJob.interactable = false;
		assaultPartnerButton.interactable = false;
		ButtonCheck();
	}

	private void StabilityChecker()
	{
		if (player.relationshipStability < 0)
		{
			player.relationshipStability = 0;
		}
		else if (player.relationshipStability > 100)
		{
			player.relationshipStability = 100;
		}
		if (player.relationshipStability >= 50)
		{
			relationshipStabilityImage.color = M3Palette.GoodBar(new Color32(0, byte.MaxValue, 0, byte.MaxValue));
		}
		else
		{
			relationshipStabilityImage.color = M3Palette.Bad(new Color32(byte.MaxValue, 0, 0, byte.MaxValue));
		}
	}

	public void ForcePartnerJob()
	{
		if (!You.instance.partner.alive)
		{
			EventHandler.instance.GeneralAlert("Try Again", You.instance.partner.GetFirstName() + " is not alive.");
			return;
		}
		if (You.instance.partner.age < 16)
		{
			EventHandler.instance.GeneralAlert("Try Again", You.instance.partner.GetFirstName() + " is too young to get a job.");
			return;
		}
		if (!You.instance.partner.unemployed)
		{
			EventHandler.instance.GeneralAlert("Try Again", You.instance.partner.GetFirstName() + " has a job.");
			return;
		}
		if (Random.Range(0, 2) == 0)
		{
			EventHandler.instance.GeneralAlert("Still Unemployed", You.instance.partner.GetFirstName() + " does not want to get a job.");
			return;
		}
		int index = Random.Range(0, JobsHandler.instance.jobs.Count);
		You.instance.partner.currentJob = JobsHandler.instance.jobs[index];
		You.instance.partner.currentJob.company = JobsHandler.instance.companies[Random.Range(0, JobsHandler.instance.companies.Count)];
		You.instance.partner.unemployed = false;
		EventHandler.instance.GeneralAlert("Employed", You.instance.partner.GetFirstName() + " got a new job as a " + You.instance.partner.currentJob.jobTitle + " at " + You.instance.partner.currentJob.company.name + ".");
		EventHandler.instance.GenericEvent("\n" + You.instance.partner.GetFirstName() + " got a new job as a " + You.instance.partner.currentJob.jobTitle + " at " + You.instance.partner.currentJob.company.name + ".", false);
		ButtonCheck();
	}

	public void OpenDateCreator()
	{
		Dialog datingD = datingDialog.Clone();
		Dialog dialog = datingD;
		string title = "Date Creator";
		DialogActions buttons = new DialogActions
		{
			{
				"Date",
				() => CreateDate(datingD.GetComponent<DateCreatorDialog>())
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Date", null, null, true, null, modalColor);
	}

	private bool CreateDate(DateCreatorDialog datingD)
	{
		string outingLocation = datingD.dateTypeDropdown.captionText.text.ToLower();
		SocialHandler.instance.CompanyOutingYes("with my partner", outingLocation);
		MenuHandler.instance.OpenEventsPage();
		You.instance.relationshipStability += Random.Range(5, 12);
		You.instance.bankBalance -= Random.Range(15, 75);
		return true;
	}

	public void ForcePartnerQuitJob()
	{
		if (!You.instance.partner.alive)
		{
			EventHandler.instance.GeneralAlert("Try Again", You.instance.partner.GetFirstName() + " is not alive.");
			return;
		}
		if (You.instance.partner.unemployed)
		{
			EventHandler.instance.GeneralAlert("Try Again", You.instance.partner.GetFirstName() + " does not have a job.");
			return;
		}
		if (Random.Range(0, 2) == 0)
		{
			EventHandler.instance.GeneralAlert(string.Empty, You.instance.partner.GetFirstName() + " does not want to quit their job.");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Unemployed", You.instance.partner.GetFirstName() + " left their job as a " + You.instance.partner.currentJob.jobTitle + " at " + You.instance.partner.currentJob.company.name + ".");
			EventHandler.instance.GenericEvent("\n" + You.instance.partner.GetFirstName() + " left their job as a " + You.instance.partner.currentJob.jobTitle + " at " + You.instance.partner.currentJob.company.name + ".", false);
			You.instance.partner.SetUnemployed(You.instance.partner);
			ButtonCheck();
		}
		if (You.instance.partner.unemployed)
		{
			You.instance.relationshipStability -= Random.Range(5, 15);
		}
		else
		{
			You.instance.relationshipStability -= You.instance.partner.currentJob.internalRank * 5;
		}
		relationshipStability.Value = player.relationshipStability;
	}

	private void PartnerTenureUpdate()
	{
		if (You.instance.yearsTogether > 0)
		{
			string empty = string.Empty;
			empty = ((You.instance.yearsTogether != 1) ? "years" : "year");
			togetherForYearsText.text = "Together for " + You.instance.yearsTogether.ToString("N0") + " " + empty;
		}
		else if (You.instance.yearsTogether == 0)
		{
			togetherForYearsText.text = "You've only just got together";
		}
	}
}
