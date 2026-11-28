using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class BiographyGenerator : MonoBehaviour
{
	public Text biographyText;

	public GameObject obituary;

	public Button continueAsChildButton;

	public TextAsset rememberingHeaderData;

	public string[] rememberingHeader;

	private List<string> statExceptions = new List<string>();

	private bool statsGenerate;

	private int kidsStillAlive;

	[Header("Social Media Hashtags")]
	public TextAsset trendingHashtagsData;

	public TextAsset publicTweetsData;

	public List<string> deathTrendingHashtags = new List<string>();

	public List<string> deathTweets = new List<string>();

	private void Start()
	{
		LoadObituaryHeaders();
		LoadDeathHashtagsData();
	}

	private void OnEnable()
	{
		if (You.instance != null)
		{
			if (!statsGenerate)
			{
				ObituaryEventsStats();
			}
			GenerateBiography();
		}
		else
		{
			EmergencyBiography();
		}
	}

	private void LoadObituaryHeaders()
	{
		if (rememberingHeaderData != null)
		{
			rememberingHeader = rememberingHeaderData.text.Split('\n');
		}
	}

	private void LoadDeathHashtagsData()
	{
		string[] array = new string[0];
		string[] array2 = new string[0];
		string empty = string.Empty;
		if (!(trendingHashtagsData != null))
		{
			return;
		}
		array = trendingHashtagsData.text.Split('\n');
		string[] array3 = array;
		foreach (string text in array3)
		{
			empty = text;
			if (text.Contains("<firstName>"))
			{
				empty = text.Replace("<firstName>", You.instance.firstName);
			}
			if (text.Contains("<fullName>"))
			{
				empty = text.Replace("<fullName>", You.instance.fullName);
			}
			empty = empty.Replace(" ", string.Empty);
			deathTrendingHashtags.Add(empty);
		}
		if (You.instance.enlistedMilitary)
		{
			deathTrendingHashtags.Add("#Goodnight" + MilitaryHandler.instance.ranks[You.instance.currentMilitaryRank].rankName + You.instance.surname);
		}
	}

	private void CloseDialogs()
	{
		Dialog[] array = UnityEngine.Object.FindObjectsOfType(typeof(Dialog)) as Dialog[];
		Dialog[] array2 = array;
		foreach (Dialog dialog in array2)
		{
			dialog.gameObject.SetActive(false);
		}
		ModalHelper[] array3 = UnityEngine.Object.FindObjectsOfType(typeof(ModalHelper)) as ModalHelper[];
		ModalHelper[] array4 = array3;
		foreach (ModalHelper modalHelper in array4)
		{
			modalHelper.gameObject.SetActive(false);
		}
	}

	private void GenerateBiography()
	{
		CloseDialogs();
		string text = "\n\n<size=50><b>" + rememberingHeader[UnityEngine.Random.Range(0, rememberingHeader.Length)] + "</b></size>\n\n";
		text = text + "<size=40><b>" + You.instance.fullName + "</b></size>\n";
		text = text + "<size=40><b>" + You.instance.birthYear + " - " + YearHandler.instance.currentYear + "</b></size>\n";
		text = text + "<size=30><b>Generation " + CustomCharacterHandler.instance.generationNumber + "</b></size>\n\n";
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = string.Empty;
		if (You.instance.gender == "Male")
		{
			text2 = "His";
			text3 = "He";
			text4 = "Father";
			text5 = "Grandfather";
			text6 = "Son";
			text7 = "Brother";
		}
		else if (You.instance.gender == "Female")
		{
			text2 = "Her";
			text3 = "She";
			text4 = "Mother";
			text5 = "Grandmother";
			text6 = "Daughter";
			text7 = "Sister";
		}
		text = ((!You.instance.enlistedMilitary || !You.instance.onMilitaryTour) ? (text + You.instance.fullName + " died at the age of " + You.instance.age + " from " + You.instance.causeOfDeath + " in " + You.instance.CountryLivingIn.countryName + ", " + text2.ToLower() + " funeral was attended by:\n") : (text + You.instance.fullName + " died at the age of " + You.instance.age + " from " + You.instance.causeOfDeath + " in " + MilitaryHandler.instance.touringCountry.countryName + ", " + text2.ToLower() + " funeral was attended by:\n"));
		bool flag = false;
		if (You.instance.mother != null && You.instance.mother.alive && You.instance.father != null && You.instance.father.alive)
		{
			text = text + text2 + " parents\n";
			flag = true;
		}
		if (You.instance.partner != null)
		{
			text = text + text2 + " partner\n";
			flag = true;
		}
		if (You.instance.siblings.Count >= 0)
		{
			if (You.instance.siblings.Count == 1 && You.instance.siblings[0].alive)
			{
				text = text + text2 + " sibling\n";
				flag = true;
			}
			else
			{
				int num = 0;
				for (int i = 0; i < You.instance.siblings.Count; i++)
				{
					if (You.instance.siblings[i].alive)
					{
						num++;
					}
				}
				if (num >= 2)
				{
					text = text + text2 + " siblings\n";
					flag = true;
				}
			}
		}
		if (You.instance.children.Count >= 0)
		{
			if (You.instance.children.Count == 1 && You.instance.children[0].alive)
			{
				text = text + text2 + " child\n";
				flag = true;
			}
			else
			{
				int num2 = 0;
				for (int j = 0; j < You.instance.children.Count; j++)
				{
					if (You.instance.children[j].alive)
					{
						num2++;
					}
				}
				if (num2 >= 2)
				{
					text = text + text2 + " children\n";
					flag = true;
				}
			}
		}
		if (You.instance.grandchildren.Count >= 0)
		{
			if (You.instance.grandchildren.Count == 1 && You.instance.grandchildren[0].alive)
			{
				text = text + text2 + " grandchild\n";
				flag = true;
			}
			else
			{
				int num3 = 0;
				for (int k = 0; k < You.instance.grandchildren.Count; k++)
				{
					if (You.instance.grandchildren[k].alive)
					{
						num3++;
					}
				}
				if (num3 >= 2)
				{
					text = text + text2 + " grandchildren\n";
					flag = true;
				}
			}
		}
		if (You.instance.bands.Count > 0)
		{
			int num4 = 0;
			for (int l = 0; l < You.instance.bands.Count; l++)
			{
				num4 += You.instance.bands[l].amountOfFans;
			}
			if (num4 >= 1000000)
			{
				text = text + "Fans of " + text2.ToLower() + " music held candlelit vigils\n";
				flag = true;
			}
			else if (UnityEngine.Random.Range(0, 2) == 0)
			{
				text = text + "\nFans of " + text2.ToLower() + " music held candlelit vigils\n";
				flag = true;
			}
		}
		if (You.instance.socialMediaFollowers >= 1000000)
		{
			text = text + "\n" + text2 + " social media followers started trending " + deathTrendingHashtags[UnityEngine.Random.Range(0, deathTrendingHashtags.Count)] + " in " + text2.ToLower() + " memory\n";
			flag = true;
		}
		if (!flag)
		{
			text += "no-one\n";
		}
		text += "\n";
		string text8 = new DateTime(You.instance.birthYear, You.instance.birthMonth, You.instance.birthDay).ToString("MMM");
		text = (You.instance.wealthyFamily ? ((!(You.instance.father != null) || !(You.instance.mother != null)) ? (text + You.instance.GetFirstName() + " was born " + text8 + " " + You.instance.birthDay + ", " + You.instance.birthYear + ", in " + You.instance.countryOfBirth.countryName + ", to a wealthy family.") : (text + You.instance.GetFirstName() + " was born " + text8 + " " + You.instance.birthDay + ", " + You.instance.birthYear + ", in " + You.instance.countryOfBirth.countryName + ", to a wealthy family, and was the " + text6.ToLower() + " of " + You.instance.father.GetFirstName() + ", and " + You.instance.mother.GetFirstName() + You.instance.father.GetObituarySurname() + ".")) : ((!(You.instance.father != null) || !(You.instance.mother != null)) ? (text + You.instance.GetFirstName() + " was born " + text8 + " " + You.instance.birthDay + ", " + You.instance.birthYear + ", in " + You.instance.countryOfBirth.countryName + ".") : (text + You.instance.GetFirstName() + " was born " + text8 + " " + You.instance.birthDay + ", " + You.instance.birthYear + ", in " + You.instance.countryOfBirth.countryName + " and was the " + text6.ToLower() + " of " + You.instance.father.GetFirstName() + ", and " + You.instance.mother.GetFirstName() + You.instance.father.GetObituarySurname() + ".")));
		if (statExceptions.Count >= 2)
		{
			for (int m = 0; m < statExceptions.Count; m++)
			{
				if (m >= 2 && m < statExceptions.Count - 1)
				{
					text += ",";
				}
				else if (m == statExceptions.Count - 1 && statExceptions.Count > 2)
				{
					text += ", and";
				}
				text += statExceptions[m];
				if (m == statExceptions.Count - 1)
				{
					text += ".";
				}
			}
		}
		foreach (ObituaryEventsHandler.ObituaryEvent obituaryEvent in ObituaryEventsHandler.instance.obituaryEvents)
		{
			text = text + " In " + obituaryEvent.yearOccurance + " " + obituaryEvent.EventDescription + ".";
		}
		text += "\n\n";
		string empty = string.Empty;
		if (You.instance.famous)
		{
			text = text + You.instance.GetFirstName() + " was famous for:\n";
			foreach (string famousReason in You.instance.famousReasons)
			{
				text = text + famousReason + "\n";
			}
			text += "\n";
		}
		if (You.instance.enlistedMilitary || You.instance.veteran)
		{
			text = text + You.instance.GetFirstName() + " served in the " + You.instance.countryOfBirth.nationality + " Army for " + You.instance.yearsOfMilitaryExperience.ToString("N0") + " years, holding the rank of " + MilitaryHandler.instance.ranks[You.instance.currentMilitaryRank].rankName + " for the last " + You.instance.yearsInCurrentMilitaryRank.ToString("N0") + " year(s).\n\n";
		}
		if (You.instance.bands.Count > 0)
		{
			text = text + You.instance.GetFirstName() + " was ";
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			for (int n = 0; n < You.instance.bands.Count; n++)
			{
				for (int num10 = 0; num10 < You.instance.bands[n].records.Count; num10++)
				{
					num5 += You.instance.bands[n].records[num10].numberOfRecordsSold;
					if (You.instance.bands[n].records[num10].recordType == "single")
					{
						num8++;
					}
					else if (You.instance.bands[n].records[num10].recordType == "EP")
					{
						num7++;
					}
					else if (You.instance.bands[n].records[num10].recordType == "album")
					{
						num6++;
					}
					if (You.instance.bands[n].records[num10].certification != null)
					{
						num9++;
					}
				}
			}
			text = text + "a musician, selling over " + num5.ToString("N0") + " records.\n\n";
			string empty2 = string.Empty;
			empty2 = ((!You.instance.GetFirstName().Trim().EndsWith("s")) ? (You.instance.GetFirstName() + "'s") : (You.instance.GetFirstName() + "'"));
			text = text + empty2 + " discography contained " + num8.ToString("N0") + " single(s), " + num7.ToString("N0") + " EP(s), and " + num6.ToString("N0") + " album(s).\n\n";
		}
		if (You.instance.totalPaintingsPainted > 0)
		{
			text = text + You.instance.GetFirstName() + " was an artist who painted " + You.instance.totalPaintingsPainted.ToString("N0") + " paintings, of which " + You.instance.totalPaintingsSold.ToString("N0") + " were sold for a combined value of " + You.instance.totalPaintingsSoldValue.ToString("N0") + ".\n\n";
		}
		text = text + You.instance.GetFirstName() + " was ";
		if (You.instance.age < 6)
		{
			text += "still a child.\n\n";
		}
		else if (!You.instance.unemployed && !You.instance.retired)
		{
			text = ((You.instance.currentJob.timeInRole != 0) ? (text + GrammarHandler.instance.AorAn(You.instance.currentJob.jobTitle) + You.instance.currentJob.jobTitle + ", " + You.instance.GetFirstName() + " had worked in this role for " + You.instance.currentJob.timeInRole.ToString("N0") + " year(s).\n\n") : (text + GrammarHandler.instance.AorAn(You.instance.currentJob.jobTitle) + You.instance.currentJob.jobTitle + ", " + You.instance.GetFirstName() + " had only just got the job.\n\n"));
		}
		else if (You.instance.inEducation)
		{
			text += "a student.\n\n";
		}
		else if (You.instance.retired)
		{
			text = ((!(You.instance.previousJob != string.Empty)) ? (text + "not interested in working a day job before they retired.\n\n") : (text + GrammarHandler.instance.AorAn(You.instance.previousJob) + You.instance.previousJob + ", before " + text3.ToLower() + " retired.\n\n"));
		}
		else if (You.instance.unemployed && You.instance.previousJob != string.Empty)
		{
			text = text + GrammarHandler.instance.AorAn(You.instance.previousJob) + You.instance.previousJob + ", before " + text3.ToLower() + " stopped working.\n\n";
		}
		else if (You.instance.unemployed && You.instance.yearsOfMilitaryExperience == 0)
		{
			text += "not interested in working a day job.\n\n";
		}
		else if (You.instance.enlistedMilitary || You.instance.veteran)
		{
			text += "in the military.\n\n";
		}
		if (You.instance.crimes.Count > 0)
		{
			float num11 = (float)You.instance.yearsInPrison / (float)You.instance.age * 100f;
			int count = You.instance.crimes.Count;
			text = text + You.instance.GetFirstName() + " had spent " + You.instance.yearsInPrison.ToString("N0") + " year(s) in prison (" + num11.ToString("0.00") + "% of " + text2.ToLower() + " life) for committing " + count.ToString("N0") + " crime(s).\n\n";
		}
		if (LotteryHandler.instance.timesWon > 0)
		{
			text = text + You.instance.GetFirstName() + " had won the lottery " + LotteryHandler.instance.timesWon.ToString("N0") + " time(s), amounting to " + LotteryHandler.instance.totalWinnings.ToString("N0") + ".\n\n";
		}
		text = text + You.instance.GetFirstName() + " had a net worth of " + You.instance.netWorth.ToString("N0") + ".\n\n";
		if (You.instance.siblings.Count > 0)
		{
			string empty3 = string.Empty;
			empty3 = ((You.instance.siblings.Count != 1) ? "siblings" : "sibling");
			text = text + You.instance.GetFirstName() + " was a " + text7.ToLower() + " to " + You.instance.siblings.Count.ToString("N0") + " " + empty3 + ":\n";
			for (int num12 = 0; num12 < You.instance.siblings.Count; num12++)
			{
				string empty4 = string.Empty;
				empty4 = ((!(You.instance.siblings[num12].gender == "Male")) ? "Sister" : "Brother");
				string empty5 = string.Empty;
				empty5 = ((!You.instance.siblings[num12].alive) ? "dead" : "alive");
				text = ((!You.instance.siblings[num12].alive) ? (text + You.instance.siblings[num12].GetFirstName() + You.instance.siblings[num12].GetObituarySurname() + ", died at age " + You.instance.siblings[num12].age + ", (" + empty4 + ")\n") : (text + You.instance.siblings[num12].GetFirstName() + You.instance.siblings[num12].GetObituarySurname() + ", " + You.instance.siblings[num12].age + ", " + empty5 + ", (" + empty4 + ")\n"));
			}
		}
		text += "\n";
		if (You.instance.children.Count > 0)
		{
			string empty6 = string.Empty;
			empty6 = ((You.instance.children.Count != 1) ? "children" : "child");
			text = text + You.instance.GetFirstName() + " was a " + text4.ToLower() + " to " + You.instance.children.Count.ToString("N0") + " " + empty6 + ":\n";
			for (int num13 = 0; num13 < You.instance.children.Count; num13++)
			{
				string empty7 = string.Empty;
				empty7 = ((!(You.instance.children[num13].gender == "Male")) ? "Daughter" : "Son");
				string empty8 = string.Empty;
				if (You.instance.children[num13].alive)
				{
					empty8 = "alive";
					kidsStillAlive++;
				}
				else
				{
					empty8 = "dead";
				}
				text = ((!You.instance.children[num13].alive) ? (text + You.instance.children[num13].GetFirstName() + You.instance.children[num13].GetObituarySurname() + ", died at age " + You.instance.children[num13].age + ", (" + empty7 + ")\n") : (text + You.instance.children[num13].GetFirstName() + You.instance.children[num13].GetObituarySurname() + ", " + You.instance.children[num13].age + ", " + empty8 + ", (" + empty7 + ")\n"));
			}
			OutliveChildrenCriteria();
		}
		GenerationModeCriteria();
		text += "\n";
		if (You.instance.grandchildren.Count > 0)
		{
			string empty9 = string.Empty;
			empty9 = ((You.instance.grandchildren.Count != 1) ? "grandchildren" : "grandchild");
			text = text + You.instance.GetFirstName() + " was a " + text5.ToLower() + " to " + You.instance.grandchildren.Count.ToString("N0") + " " + empty9 + ":\n";
			for (int num14 = 0; num14 < You.instance.grandchildren.Count; num14++)
			{
				string empty10 = string.Empty;
				empty10 = ((!(You.instance.grandchildren[num14].gender == "Male")) ? "Granddaughter" : "Grandson");
				string empty11 = string.Empty;
				empty11 = ((!You.instance.grandchildren[num14].alive) ? "dead" : "alive");
				text = ((!You.instance.grandchildren[num14].alive) ? (text + You.instance.grandchildren[num14].GetFirstName() + You.instance.grandchildren[num14].GetObituarySurname() + ", died at age " + You.instance.grandchildren[num14].age + ", (" + empty10 + ")\n") : (text + You.instance.grandchildren[num14].GetFirstName() + You.instance.grandchildren[num14].GetObituarySurname() + ", " + You.instance.grandchildren[num14].age + ", " + empty11 + ", (" + empty10 + ")\n"));
			}
		}
		biographyText.text = text;
	}

	private void EmergencyBiography()
	{
		string text = "\n\n<size=50><b>R.I.P.</b></size>\n\n";
		text += "Your character was a nobody.\n\nOr... The game messed up... Sorry!\nTry opening and closing the obituary.";
		biographyText.text = text;
	}

	public void CloseObituary()
	{
		MenuHandler.instance.OpenEventsPage();
		obituary.SetActive(false);
	}

	private void ObituaryEventsStats()
	{
		statExceptions.Add(" " + You.instance.GetFirstName() + " was");
		if (You.instance.intelligence >= 95)
		{
			statExceptions.Add(" exceptionally smart");
		}
		if (You.instance.appearance >= 95)
		{
			statExceptions.Add(" beautiful");
		}
		if (You.instance.fitness >= 95)
		{
			statExceptions.Add(" extremely fit");
		}
		if (You.instance.musical >= 95)
		{
			statExceptions.Add(" a virtuoso");
		}
		if (You.instance.painting >= 95)
		{
			statExceptions.Add(" skilled with a paintbrush");
		}
		if (You.instance.social >= 95)
		{
			statExceptions.Add(" a social God");
		}
		statsGenerate = true;
	}

	private void OutliveChildrenCriteria()
	{
		if (You.instance.children.Count >= 1 && kidsStillAlive == 0 && !CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQIA", 100.0, (bool success) =>
			{
			});
		}
	}

	private void GenerationModeCriteria()
	{
		if (You.instance.children.Count > 0 && kidsStillAlive > 0)
		{
			continueAsChildButton.gameObject.SetActive(true);
		}
		else
		{
			continueAsChildButton.gameObject.SetActive(false);
		}
	}
}
