using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class CurrentHouseChecker : MonoBehaviour
{
	public Text noHomeText;

	public ListView ownedHomeList;

	public Button invitePartner;

	public Button moveBackToParents;

	public Button viewDetails;

	public Button throwHouseParty;

	public Button sellHouse;

	public You player;

	private void OnEnable()
	{
		LoadHouses();
		PanelCheck();
	}

	public void PanelCheck()
	{
		if (player.houses.Count > 0)
		{
			HidePanel();
			viewDetails.interactable = true;
			sellHouse.interactable = true;
			if (You.instance.age >= 16)
			{
				throwHouseParty.interactable = true;
			}
			if (player.partner != null && !player.livingWithPartner)
			{
				invitePartner.interactable = true;
			}
			else if (player.partner != null && player.livingWithPartner)
			{
				invitePartner.interactable = false;
			}
			else if (player.partner == null)
			{
				invitePartner.interactable = false;
			}
			if (player.father.alive || player.mother.alive)
			{
				moveBackToParents.interactable = true;
			}
			else
			{
				moveBackToParents.interactable = false;
			}
		}
		else
		{
			ShowPanel();
		}
	}

	private void ShowPanel()
	{
		noHomeText.gameObject.SetActive(true);
		ownedHomeList.gameObject.SetActive(false);
		viewDetails.interactable = false;
		sellHouse.interactable = false;
		invitePartner.interactable = false;
		moveBackToParents.interactable = false;
	}

	private void HidePanel()
	{
		noHomeText.gameObject.SetActive(false);
		ownedHomeList.gameObject.SetActive(true);
	}

	private void LoadHouses()
	{
		ownedHomeList.Clear();
		for (int i = 0; i < player.houses.Count; i++)
		{
			ownedHomeList.Add(player.houses[i].name);
		}
	}
}
