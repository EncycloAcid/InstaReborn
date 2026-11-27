using UnityEngine;
using UnityEngine.UI;

public class SocialMediaDashboard : MonoBehaviour
{
	public static SocialMediaDashboard instance;

	public You player;

	[Header("UI")]
	public Image verifiedTickImage;

	public Text drunkPictures;

	public Text socialFollowers;

	public Text celebritySelfies;

	public Text verifiedHeader;

	public Button socialMediaJoinToggle;

	public Button postStatusButton;

	public Button onlineDatingButton;

	public Button viralVideoButton;

	public Button inventHashtagsButton;

	private void Awake()
	{
		instance = this;
	}

	private void OnEnable()
	{
		drunkPictures.text = "Drunk Pictures\n" + player.timesPicturesOfYouDrunk.ToString("N0");
		celebritySelfies.text = "Celebrity Selfies\n" + player.timesCelebritySelfies.ToString("N0");
		UpdateFollowerCount();
		if (player.CountryLivingIn.allowSocialMedia)
		{
			socialMediaJoinToggle.interactable = true;
			if (player.onSocialMedia)
			{
				socialMediaJoinToggle.GetComponentInChildren<Text>().text = "Leave Social Media";
				EnableAllUI();
			}
			else
			{
				socialMediaJoinToggle.GetComponentInChildren<Text>().text = "Join Social Media";
				DisableAllUI();
			}
		}
		else
		{
			socialMediaJoinToggle.GetComponentInChildren<Text>().text = "Social Media is banned";
			socialMediaJoinToggle.interactable = false;
			DisableAllUI();
		}
		if (You.instance.age >= 18)
		{
			onlineDatingButton.interactable = true;
		}
		else
		{
			onlineDatingButton.interactable = false;
		}
		if (SocialMediaHandler.instance.canPostViralVideo && player.onSocialMedia)
		{
			viralVideoButton.interactable = true;
		}
		else
		{
			viralVideoButton.interactable = false;
		}
	}

	public void SocialMediaJoin()
	{
		player.onSocialMedia = !player.onSocialMedia;
		if (player.onSocialMedia)
		{
			EventHandler.instance.GenericEvent("\nI joined social media.", false);
			socialMediaJoinToggle.GetComponentInChildren<Text>().text = "Leave Social Media";
			player.onSocialMedia = true;
			EnableAllUI();
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI left social media.", false);
			socialMediaJoinToggle.GetComponentInChildren<Text>().text = "Join Social Media";
			player.onSocialMedia = false;
			DisableAllUI();
		}
	}

	private void EnableAllUI()
	{
		socialFollowers.gameObject.SetActive(true);
		celebritySelfies.gameObject.SetActive(true);
		drunkPictures.gameObject.SetActive(true);
		verifiedHeader.gameObject.SetActive(true);
		postStatusButton.interactable = true;
		if (SocialMediaHandler.instance.canPostViralVideo && player.onSocialMedia)
		{
			viralVideoButton.interactable = true;
		}
		else
		{
			viralVideoButton.interactable = false;
		}
		inventHashtagsButton.interactable = true;
	}

	private void DisableAllUI()
	{
		socialFollowers.gameObject.SetActive(false);
		celebritySelfies.gameObject.SetActive(false);
		drunkPictures.gameObject.SetActive(false);
		verifiedHeader.gameObject.SetActive(false);
		postStatusButton.interactable = false;
		viralVideoButton.interactable = false;
		inventHashtagsButton.interactable = false;
	}

	public void UpdateFollowerCount()
	{
		socialFollowers.text = "Followers\n" + You.instance.socialMediaFollowers.ToString("N0");
	}
}
