using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class StatsPageHandler : MonoBehaviour
{
	public static StatsPageHandler instance;

	public You player;

	public Text yourNameAndAgeText;

	public Progressbar happinessProgress;

	public Progressbar artisticProgress;

	public Progressbar appearanceProgress;

	public Progressbar fitnessProgress;

	public Progressbar intelligenceProgress;

	public Progressbar musicalProgress;

	public Progressbar socialProgress;

	public Image happinessImage;

	public Button leisureTimeButton;

	public Button nameChangeButton;

	private void Awake()
	{
		instance = this;
	}

	private void OnEnable()
	{
		UpdateStats();
		ButtonCheck();
	}

	private void ButtonCheck()
	{
		if (You.instance.age >= 6)
		{
			leisureTimeButton.interactable = true;
		}
		if (You.instance.age >= 18)
		{
			nameChangeButton.interactable = true;
		}
	}

	public void UpdateStats()
	{
		yourNameAndAgeText.text = "You are " + You.instance.fullName + ", age " + You.instance.age.ToString("N0");
		if (player.happiness > 100)
		{
			player.happiness = 100;
		}
		else if (player.happiness < 0)
		{
			player.happiness = 0;
		}
		if (player.happiness >= 25)
		{
			happinessImage.color = M3Palette.GoodBar(new Color32(0, byte.MaxValue, 0, byte.MaxValue));
		}
		else
		{
			happinessImage.color = M3Palette.Bad(new Color32(byte.MaxValue, 0, 0, byte.MaxValue));
		}
		happinessProgress.Value = player.happiness;
		artisticProgress.Value = player.painting;
		appearanceProgress.Value = player.appearance;
		fitnessProgress.Value = player.fitness;
		intelligenceProgress.Value = player.intelligence;
		musicalProgress.Value = player.musical;
		socialProgress.Value = player.social;
	}
}
