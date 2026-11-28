using UnityEngine;
using UnityEngine.UI;

public class HouseDetails : MonoBehaviour
{
	public string houseName;

	public int boughtForPrice;

	public int value;

	public string taxBand;

	public int annualTax;

	public int bedrooms;

	public int bathrooms;

	public bool garden;

	public bool parking;

	public Text valueText;

	public Text boughtForPriceText;

	public Text taxBandText;

	public Text annualTaxText;

	public Text bedroomText;

	public Text bathroomText;

	public Text gardenText;

	public Text parkingText;

	private void Update()
	{
		boughtForPriceText.text = "Bought For: " + boughtForPrice.ToString("N0");
		ValueTextColour();
		taxBandText.text = "Tax Band: " + taxBand;
		annualTaxText.text = "Annual House Tax: " + annualTax.ToString("N0");
		bedroomText.text = "Amount of Bedrooms: " + bedrooms;
		bathroomText.text = "Amount of Bathrooms: " + bathrooms;
		gardenText.text = "Garden: " + garden;
		parkingText.text = "Parking: " + parking;
	}

	private void ValueTextColour()
	{
		valueText.text = "Value: " + value.ToString("N0");
		if (value >= boughtForPrice)
		{
			valueText.color = M3Palette.GoodText(new Color32(0, byte.MaxValue, 0, byte.MaxValue));
		}
		else if (value < boughtForPrice)
		{
			valueText.color = M3Palette.Bad(new Color32(byte.MaxValue, 0, 0, byte.MaxValue));
		}
	}
}
