using UnityEngine;
using UnityEngine.UI;

public class RealEstateDashboard : MonoBehaviour
{
	[Header("Variables")]
	public int amountOfHouses;

	public long totalAmountSpent;

	public long totalRealEstateWorth;

	[Header("Text UI")]
	public Text amountOfHousesText;

	public Text totalAmountSpentText;

	public Text totalAmountSpentEverText;

	public Text totalAmountMadeEverText;

	public Text totalRealEstateWorthText;

	public Text housingCrisisAlertText;

	private void OnEnable()
	{
		amountOfHouses = You.instance.houses.Count;
		totalAmountSpent = 0L;
		totalRealEstateWorth = 0L;
		for (int i = 0; i < You.instance.houses.Count; i++)
		{
			totalAmountSpent += You.instance.houses[i].boughtForPrice;
			totalRealEstateWorth += You.instance.houses[i].value;
		}
		amountOfHousesText.text = "<b>Owned Properties</b> \n" + amountOfHouses.ToString("N0");
		totalAmountSpentText.text = "<b>Total Spent on Current Properties</b> \n" + totalAmountSpent.ToString("N0");
		totalAmountSpentEverText.text = "<b>Total Spent on All Properties (This life)</b> \n" + You.instance.totalMoneySpentOnProperty.ToString("N0");
		totalAmountMadeEverText.text = "<b>Total Made on All Properties (This life)</b> \n" + You.instance.totalMoneyMadeOnProperty.ToString("N0");
		ValueTextColour();
		if (HouseEvents.instance.housingCrisis)
		{
			housingCrisisAlertText.text = "<b>Warning!</b>\nProperty prices have greatly reduced due to " + HouseEvents.instance.crisisReason + ".";
			housingCrisisAlertText.gameObject.SetActive(true);
			housingCrisisAlertText.color = new Color(255f, 223f, 100f, 255f);
		}
		else
		{
			housingCrisisAlertText.gameObject.SetActive(false);
		}
	}

	private void ValueTextColour()
	{
		totalRealEstateWorthText.text = "<b>Total Real Estate Worth</b> \n" + totalRealEstateWorth.ToString("N0");
		if (totalRealEstateWorth >= totalAmountSpent)
		{
			totalRealEstateWorthText.color = M3Palette.GoodText(new Color32(0, byte.MaxValue, 0, byte.MaxValue));
		}
		else if (totalRealEstateWorth < totalAmountSpent)
		{
			totalRealEstateWorthText.color = M3Palette.Bad(new Color32(byte.MaxValue, 0, 0, byte.MaxValue));
		}
	}
}
