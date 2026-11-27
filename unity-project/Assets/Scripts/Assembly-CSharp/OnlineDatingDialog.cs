using UnityEngine;
using UnityEngine.UI;

public class OnlineDatingDialog : MonoBehaviour
{
	public Text yourSexualityText;

	public Text minAgeText;

	public Text maxAgeText;

	public int minAge = 18;

	public int maxAge = 99;

	public Slider minAgeSlider;

	public Slider maxAgeSlider;

	private void OnEnable()
	{
		yourSexualityText.text = "Your sexuality: " + You.instance.sexuality;
		if (PlayerPrefs.HasKey("onlineDatingMinAge"))
		{
			minAgeSlider.value = PlayerPrefs.GetInt("onlineDatingMinAge");
		}
		else
		{
			minAgeSlider.value = 18f;
			PlayerPrefs.SetInt("onlineDatingMinAge", (int)minAgeSlider.value);
		}
		if (PlayerPrefs.HasKey("onlineDatingMaxAge"))
		{
			maxAgeSlider.value = PlayerPrefs.GetInt("onlineDatingMaxAge");
			return;
		}
		maxAgeSlider.value = 99f;
		PlayerPrefs.SetInt("onlineDatingMaxAge", (int)maxAgeSlider.value);
	}

	private void Update()
	{
		minAgeText.text = "Min Age: " + minAge.ToString("N0");
		maxAgeText.text = "Max Age: " + maxAge.ToString("N0");
	}

	public void UpdateMinAge()
	{
		minAge = (int)minAgeSlider.value;
		PlayerPrefs.SetInt("onlineDatingMinAge", minAge);
	}

	public void UpdateMaxAge()
	{
		maxAge = (int)maxAgeSlider.value;
		PlayerPrefs.SetInt("onlineDatingMaxAge", maxAge);
	}

	public bool Validate()
	{
		bool result = minAgeSlider.value <= maxAgeSlider.value || maxAgeSlider.value >= minAgeSlider.value;
		if (minAgeSlider.value > maxAgeSlider.value)
		{
			minAgeSlider.Select();
		}
		else if (maxAgeSlider.value < minAgeSlider.value)
		{
			maxAgeSlider.Select();
		}
		return result;
	}
}
