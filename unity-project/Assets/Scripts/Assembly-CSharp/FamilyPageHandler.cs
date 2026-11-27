using UnityEngine;

public class FamilyPageHandler : MonoBehaviour
{
	public GameObject partnerPage;

	public GameObject siblingsPage;

	public GameObject childrenPage;

	public GameObject grandchildrenPage;

	public GameObject noPartnerPanel;

	public void OpenPartnerPage()
	{
		partnerPage.SetActive(true);
	}

	public void ClosePartnerPage()
	{
		partnerPage.SetActive(false);
		noPartnerPanel.SetActive(false);
	}

	public void OpenSiblingsPage()
	{
		siblingsPage.SetActive(true);
	}

	public void CloseSiblingsPage()
	{
		siblingsPage.SetActive(false);
	}

	public void OpenChildrenPage()
	{
		childrenPage.SetActive(true);
	}

	public void CloseChildrenPage()
	{
		childrenPage.SetActive(false);
	}

	public void OpenGrandchildrenPage()
	{
		grandchildrenPage.SetActive(true);
	}

	public void CloseGrandchildrenPage()
	{
		grandchildrenPage.SetActive(false);
	}
}
