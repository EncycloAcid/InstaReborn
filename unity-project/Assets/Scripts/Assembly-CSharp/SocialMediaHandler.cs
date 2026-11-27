using System.Collections.Generic;
using UIWidgets;
using UnityEngine;

public class SocialMediaHandler : MonoBehaviour
{
	public static SocialMediaHandler instance;

	public You player;

	[Header("Gameplay - Advertising")]
	public bool advertisedThisYear;

	public bool advertisingAdded;

	[Header("Gameplay - Events")]
	private List<string> advertisingType = new List<string> { "TV", "radio", "online" };

	[Header("Gameplay - Fame")]
	public bool verified;

	private bool over1mFollowers;

	[Header("Gameplay - Viral Videos")]
	public TextAsset viralVideoSubjectData;

	public TextAsset viralVideoActionData;

	public TextAsset viralVideoMiscDetailData;

	public bool canPostViralVideo;

	public List<string> viralVideoSubject = new List<string>();

	public List<string> viralVideoAction = new List<string>();

	public List<string> viralVideoMiscDetail = new List<string>();

	[Header("Gameplay - InventHashtag")]
	public Dialog inventHashtagDialog;

	[Header("UI")]
	public GameObject socialMediaDashboard;

	public Dialog onlineDatingD;

	public Dialog onlineDatingProfileFoundD;

	public Dialog postStatusDialog;

	public Dialog companyWantsYouToAdvertise;

	private Person tempPartner;

	private int promisedAttraction;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		AddAdditionalViralVideoActions();
	}

	private void AddAdditionalViralVideoActions()
	{
		string[] array = new string[0];
		string[] array2 = new string[0];
		string[] array3 = new string[0];
		if (viralVideoSubjectData != null)
		{
			array = viralVideoSubjectData.text.Split('\n');
			string[] array4 = array;
			foreach (string item in array4)
			{
				viralVideoSubject.Add(item);
			}
		}
		if (viralVideoActionData != null)
		{
			array2 = viralVideoActionData.text.Split('\n');
			string[] array5 = array2;
			foreach (string item2 in array5)
			{
				viralVideoAction.Add(item2);
			}
		}
		for (int k = 0; k < SocialHandler.instance.moneyItems.Count; k++)
		{
			viralVideoAction.Add("stealing a " + SocialHandler.instance.moneyItems[k].name);
		}
		if (viralVideoMiscDetailData != null)
		{
			array3 = viralVideoMiscDetailData.text.Split('\n');
			string[] array6 = array3;
			foreach (string item3 in array6)
			{
				viralVideoMiscDetail.Add(item3);
			}
		}
	}

	public void OpenSocialDashboard()
	{
		socialMediaDashboard.SetActive(true);
	}

	public void CloseSocialDashboard()
	{
		socialMediaDashboard.SetActive(false);
	}

	public void FluctuateFollowers()
	{
		advertisedThisYear = false;
		canPostViralVideo = true;
		if (!player.onSocialMedia || player.age < 18)
		{
			return;
		}
		if (player.socialMediaFollowers >= 1000000)
		{
			if (Random.Range(0, 2) == 1)
			{
				player.socialMediaFollowers -= (int)((double)player.socialMediaFollowers * 0.02);
			}
			else
			{
				player.socialMediaFollowers += (int)((double)player.socialMediaFollowers * 0.005);
			}
			if (!over1mFollowers)
			{
				player.famous = true;
				player.famousReasons.Add("Having over a million followers on social media");
				over1mFollowers = true;
				BecomeVerified();
				EventHandler.instance.GenericEvent("\nI've become famous for having over a million followers on social media.", false);
			}
		}
		else if (Random.Range(0, 3) != 0)
		{
			player.socialMediaFollowers -= (int)((double)player.socialMediaFollowers * 0.05);
		}
		else
		{
			player.socialMediaFollowers += Random.Range(0, 25);
		}
		if (player.socialMediaFollowers >= 100000000)
		{
			player.socialMediaFollowers = Random.Range(99000000, 100000000);
		}
		if (player.socialMediaFollowers < 0)
		{
			player.socialMediaFollowers = 0L;
		}
		SocialMediaEvents();
	}

	private void SocialMediaEvents()
	{
		if (Random.Range(0, 50) == 0 && You.instance.socialMediaFollowers >= 1000000)
		{
			CompanyApproachesForAdvert();
		}
	}

	private void CompanyApproachesForAdvert()
	{
		JobsHandler.Company selectCompany = JobsHandler.instance.companies[Random.Range(0, JobsHandler.instance.companies.Count)];
		int paymentAmount = Random.Range(2500, 10000);
		string advertType = advertisingType[Random.Range(0, advertisingType.Count)];
		Dialog dialog = companyWantsYouToAdvertise.Clone();
		string title = "Advert";
		string message = selectCompany.name + " have approached you to do a " + advertType + " advert, they will pay you " + paymentAmount.ToString("N0") + ".\n\n Will you do it?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => DoAdvertForCompany(selectCompany, paymentAmount, advertType)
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

	private bool DoAdvertForCompany(JobsHandler.Company selectedCompany, int paymentAmount, string advertType)
	{
		EventHandler.instance.GenericEvent("\nI did " + GrammarHandler.instance.AorAn(advertType) + advertType + " advert for " + selectedCompany.name + ".", false);
		You.instance.bankBalance += paymentAmount;
		return true;
	}

	public void OpenOnlineDating()
	{
		if (You.instance.firstLove)
		{
			if (CustomCharacterHandler.instance.automaticallyAssignSexuality)
			{
				RomanceHandler.instance.AssignRandomSexuality();
			}
			else
			{
				RomanceHandler.instance.getSexuality();
			}
			return;
		}
		Dialog onlineDating = onlineDatingD.Clone();
		Dialog dialog = onlineDating;
		string title = "Online Dating";
		DialogActions buttons = new DialogActions
		{
			{
				"Search",
				() => ValidateOnlineDatingSearch(onlineDating.GetComponent<OnlineDatingDialog>(), onlineDating.GetComponent<OnlineDatingDialog>().minAge, onlineDating.GetComponent<OnlineDatingDialog>().maxAge)
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Search", null, null, true, null, modalColor);
	}

	private bool ValidateOnlineDatingSearch(OnlineDatingDialog onlineDating, int minAge, int maxAge)
	{
		if (!onlineDating.Validate())
		{
			return false;
		}
		OnlineDatingPartnerGenerate(minAge, maxAge);
		OnlineDatingSearch();
		return true;
	}

	private void OnlineDatingSearch()
	{
		promisedAttraction = Random.Range(0, 100);
		Dialog dialog = onlineDatingProfileFoundD.Clone();
		string title = "Online Love <3";
		string message = "You have found a " + tempPartner.gender.ToLower() + " called " + tempPartner.fullName + ".\n\nAge: " + tempPartner.age + ".\nNationality: " + tempPartner.nationality + ".\n\nAppearance: " + promisedAttraction + ".";
		DialogActions buttons = new DialogActions
		{
			{ "Go For A Date", YesToRelationship },
			{
				"Leave It",
				Dialog.Close
			}
		};
		string focusButton = "Go For A Date";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void OnlineDatingPartnerGenerate(int minAge, int maxAge)
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		tempPartner = gameObject.GetComponent<Person>();
		if (Random.Range(0, 100) < 90)
		{
			tempPartner.countryOfBirth = player.CountryLivingIn;
		}
		else
		{
			int index = Random.Range(0, CountryHandler.instance.country.Count);
			tempPartner.countryOfBirth = CountryHandler.instance.country[index];
		}
		tempPartner.nationality = tempPartner.countryOfBirth.nationality;
		if (player.sexuality == BasePerson._sexuality.heterosexual)
		{
			if (player.gender == "Male")
			{
				tempPartner.gender = "Female";
			}
			else if (player.gender == "Female")
			{
				tempPartner.gender = "Male";
			}
		}
		else if (player.sexuality == BasePerson._sexuality.bisexual)
		{
			switch (Random.Range(0, 2))
			{
			case 0:
				tempPartner.gender = "Male";
				break;
			case 1:
				tempPartner.gender = "Female";
				break;
			}
		}
		else if (player.sexuality == BasePerson._sexuality.homosexual)
		{
			if (player.gender == "Male")
			{
				tempPartner.gender = "Male";
			}
			else if (player.gender == "Female")
			{
				tempPartner.gender = "Female";
			}
		}
		if (Random.value > 0.95f && tempPartner.countryOfBirth.doubleBarrel)
		{
			tempPartner.firstName = tempPartner.GetName(tempPartner.gender) + " " + tempPartner.GetName(tempPartner.gender);
		}
		else
		{
			tempPartner.firstName = tempPartner.GetName(tempPartner.gender);
		}
		if (Random.value > 0.95f && tempPartner.countryOfBirth.doubleBarrel)
		{
			tempPartner.surname = tempPartner.GetSurname() + "-" + tempPartner.GetSurname();
		}
		else
		{
			tempPartner.surname = tempPartner.GetSurname();
		}
		if (!tempPartner.countryOfBirth.reversedName)
		{
			tempPartner.firstName = tempPartner.GetName(tempPartner.gender);
			tempPartner.surname = tempPartner.GetSurname();
			tempPartner.fullName = tempPartner.firstName + " " + tempPartner.surname;
		}
		else
		{
			tempPartner.firstName = tempPartner.GetSurname();
			tempPartner.surname = tempPartner.GetName(tempPartner.gender);
			tempPartner.fullName = tempPartner.firstName + " " + tempPartner.surname;
		}
		gameObject.name = tempPartner.fullName;
		tempPartner.age = Random.Range(minAge, maxAge);
		tempPartner.happiness = Random.Range(15, 100);
		tempPartner.CountryLivingIn = player.CountryLivingIn;
		tempPartner.health = 100 - tempPartner.age;
		tempPartner.unemployed = true;
		tempPartner.appearance = Random.Range(0, 100);
		if (Random.Range(0, 100) <= 90)
		{
			player.partnerPersonality = BasePerson.PartnerPersonalityType.Normal;
		}
		else
		{
			player.partnerPersonality = BasePerson.PartnerPersonalityType.Crazy;
		}
	}

	private bool YesToRelationship()
	{
		if (You.instance.partner != null)
		{
			RomanceHandler.instance.youLeave();
		}
		RomanceHandler.instance.tempPartner = tempPartner;
		RomanceHandler.instance.promisedAttraction = promisedAttraction;
		RomanceHandler.instance.YesToRelationship();
		return true;
	}

	public void OpenPostStatus()
	{
		Dialog postStatusD = postStatusDialog.Clone();
		Dialog dialog = postStatusD;
		string title = "Post Status";
		DialogActions buttons = new DialogActions
		{
			{
				"Post",
				() => ValidatePostStatus(postStatusD.GetComponent<PostStatusDialog>(), postStatusD.GetComponent<PostStatusDialog>().intent, postStatusD.GetComponent<PostStatusDialog>().status, postStatusD.GetComponent<PostStatusDialog>().company)
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Post", null, null, true, null, modalColor);
	}

	private bool ValidatePostStatus(PostStatusDialog postStatusDialog, string intent, string status, string company)
	{
		if (!postStatusDialog.Validate())
		{
			return false;
		}
		PostStatus(intent, status, company);
		return true;
	}

	private void PostStatus(string intent, string status, string company)
	{
		float num = Random.Range(0.01f, 0.05f);
		int num2 = (int)((float)You.instance.socialMediaFollowers * num);
		int num3 = (int)((float)num2 * Random.Range(0.1f, 0.3f));
		bool flag = false;
		if (You.instance.socialMediaFollowers <= 500)
		{
			num = Random.Range(0.1f, 0.5f);
			num2 = (int)((float)You.instance.socialMediaFollowers * num);
			num3 = Random.Range(1, num2);
		}
		if (Random.Range(1, 100) <= 10)
		{
			EventHandler.instance.GeneralAlert("Viral", "Your status went viral.");
			num2 *= 10;
			num3 *= 10;
			flag = true;
		}
		num3 = amountOfFollowersCheck(num3);
		EventHandler.instance.GenericEvent("\nI posted " + GrammarHandler.instance.AorAn(intent) + intent.ToLower() + " status on social media.", false);
		num2 = amountOfLikesCheck(num2);
		if (intent.Equals("Advertising"))
		{
			int num4 = amountOfMoneyCheck(Random.Range(1, 4) * num3);
			EventHandler.instance.GeneralAlert("Advertising", "\"" + status + "\"\n\nThe advertisement for " + company + " received " + num2.ToString("N0") + " likes, and made " + num4.ToString("N0") + ", but I lost " + num3.ToString("N0") + " followers.");
			You.instance.bankBalance += num4;
			You.instance.socialMediaFollowers -= num3;
			SocialMediaDashboard.instance.UpdateFollowerCount();
			advertisedThisYear = true;
			return;
		}
		if (!flag)
		{
			EventHandler.instance.GeneralAlert("Engagement", "\"" + status + "\"\n\nYour status received " + num2.ToString("N0") + " likes, and you gained " + num3.ToString("N0") + " followers.");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Engagement", "\"" + status + "\"\n\nYour viral status received " + num2.ToString("N0") + " likes, and you gained " + num3.ToString("N0") + " followers.");
		}
		You.instance.socialMediaFollowers += num3;
		SocialMediaDashboard.instance.UpdateFollowerCount();
		if (intent.Equals("Bad"))
		{
			BadStatusReaction();
		}
	}

	private int amountOfLikesCheck(int amountOfLikes)
	{
		int num = 0;
		if (amountOfLikes >= 4600000)
		{
			return Random.Range(2000000, 4600000);
		}
		return amountOfLikes;
	}

	private int amountOfMoneyCheck(int amountOfMoney)
	{
		int num = 0;
		if (amountOfMoney >= 1000000)
		{
			return Random.Range(25000, 1000000);
		}
		return amountOfMoney;
	}

	private int amountOfFollowersCheck(int amountOfFollowers)
	{
		int num = 0;
		if (amountOfFollowers >= 20000)
		{
			return Random.Range(5000, 20000);
		}
		if (amountOfFollowers < 0)
		{
			return 0;
		}
		return amountOfFollowers;
	}

	private void BecomeVerified()
	{
		verified = true;
		SocialMediaDashboard.instance.verifiedTickImage.gameObject.SetActive(true);
	}

	private void BadStatusReaction()
	{
		int num = Random.Range(1, 10);
		int num2 = Random.Range(1, 4);
		if (num < 5 || num >= 7)
		{
			return;
		}
		EventHandler.instance.GenericEvent("\nMy status has drawn attention.", false);
		if (num2 == 1 && !You.instance.unemployed)
		{
			JobsHandler.instance.ReceiveJobWarning("they found my online status offensive");
			return;
		}
		switch (num2)
		{
		case 2:
			PrisonHandler.instance.PoliceWarning(You.instance, "online speech crime", null);
			break;
		case 3:
			if (You.instance.partner != null)
			{
				RomanceHandler.instance.argument("I posted a bad online status");
			}
			break;
		}
	}

	public void ViralVideo()
	{
		int num = 0;
		string empty = string.Empty;
		string text = viralVideoSubject[Random.Range(0, viralVideoSubject.Count)];
		string text2 = viralVideoAction[Random.Range(0, viralVideoAction.Count)];
		string text3 = viralVideoMiscDetail[Random.Range(0, viralVideoMiscDetail.Count)];
		empty = ((Random.Range(0, 3) != 0) ? (GrammarHandler.instance.AorAn(text) + text + " " + text2) : (GrammarHandler.instance.AorAn(text) + text + " " + text2 + " whilst " + text3));
		if (Random.Range(0, 100) <= You.instance.social)
		{
			num = Random.Range(500, 75000);
			EventHandler.instance.GeneralAlert("Viral Video", "Your video of " + empty + " went viral!\n\nYou gained " + num.ToString("N0") + " followers.");
			EventHandler.instance.GenericEvent("\nI made a viral video.", false);
		}
		else
		{
			num = Random.Range(5, 150);
			EventHandler.instance.GeneralAlert("Viral Video", "Your video of " + empty + " failed to go viral but you gained " + num.ToString("N0") + " followers.");
		}
		You.instance.socialMediaFollowers += num;
		canPostViralVideo = false;
		SocialMediaDashboard.instance.UpdateFollowerCount();
		SocialMediaDashboard.instance.viralVideoButton.interactable = false;
	}

	public void OpenInventHashtag()
	{
		Dialog inventHashtagD = inventHashtagDialog.Clone();
		Dialog dialog = inventHashtagD;
		string title = "Invent a Hashtag!";
		DialogActions buttons = new DialogActions
		{
			{
				"Post",
				() => InventHashtag(inventHashtagD.GetComponent<InventHashtagDialog>(), inventHashtagD.GetComponent<InventHashtagDialog>().hashtag)
			},
			{
				"Cancel",
				Dialog.Close
			}
		};
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, null, buttons, "Post", null, null, true, null, modalColor);
	}

	private bool InventHashtag(InventHashtagDialog inventHashtagDialog, string hashtag)
	{
		int num = 0;
		hashtag = hashtag.Replace(" ", string.Empty);
		if (Random.Range(0, 100) <= You.instance.social)
		{
			num = Random.Range(250, 25000);
			EventHandler.instance.GeneralAlert("#Hashtag", "Your hashtag " + hashtag + " went viral!\n\nYou gained " + num.ToString("N0") + " followers.");
		}
		else
		{
			num = Random.Range(5, 100);
			EventHandler.instance.GeneralAlert("#Hashtag", "Your hashtag " + hashtag + " failed to go viral but you gained " + num.ToString("N0") + " followers.");
		}
		You.instance.socialMediaFollowers += num;
		SocialMediaDashboard.instance.UpdateFollowerCount();
		return true;
	}
}
