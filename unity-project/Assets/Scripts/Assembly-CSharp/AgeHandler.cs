using UnityEngine;
using UnityEngine.UI;

public class AgeHandler : MonoBehaviour
{
	public static AgeHandler instance;

	[Header("Misc")]
	public Text events;

	public ScrollRect eventsScroll;

	public EventsLogMonitor eventsMonitor;

	public Button ageButton;

	public GameObject BiographyView;

	private string eventsHeaderTextColour;

	public Button askForRaise;

	[Header("Handlers")]
	public DrivingHandler driving;

	public JobsHandler jobs;

	public WorldHandler world;

	public IllnessHandler illnesses;

	public HolidayHandler holiday;

	public VicesHandler vice;

	public SocialHandler social;

	public DebtHandler debt;

	public PregnancyHandler preggers;

	public ColourSchemeManager cs;

	public BandHandler bandH;

	public LeisureHandler leisureH;

	public ArtistHandler artistH;

	public HouseEvents houseEvents;

	public FamilyManager familyManager;

	public DisasterHandler disasterHandler;

	public CarHandler carHandler;

	[Header("Nav Buttons")]
	public Button eduBut;

	public Button workBut;

	public Button romanceBut;

	public Button houseBut;

	public Button personalBut;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		eventsHeaderTextColour = ColourSchemeManager.colorToHex(cs.colourSchemes.Find((ColourSchemeManager.ColourScheme x) => x.schemeName.Contains(M3Palette.ResolveAuto(PlayerPrefs.GetString("Colour Scheme")))).eventLogHeader);
	}

	public void Age()
	{
		if (You.instance.alive && !You.instance.prisoner)
		{
			You.instance.age++;
			YearHandler.instance.currentYear++;
			if (You.instance.age == 100 && !CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQGw", 100.0, (bool success) =>
				{
				});
			}
			AgeHeader();
			LiveAYear();
		}
		else if (You.instance.alive && You.instance.prisoner)
		{
			You.instance.age++;
			YearHandler.instance.currentYear++;
			AgeHeader();
			YearHandler.instance.YearUnlocker();
			vice.ViceChance();
			illnesses.DurationChecker(You.instance);
			PrisonHandler.instance.InJail(You.instance);
			world.worldSim();
			preggers.BabyChanceCheck();
			MiscLifeStuff();
			familyManager.familyEvents();
			disasterHandler.disasterChance();
			WarHandler.instance.warChance();
		}
		if (You.instance.bands.Count > 0 && You.instance.alive)
		{
			bandH.MusicCareerLoopThrough();
		}
		if (You.instance.paintings.Count > 0)
		{
			artistH.ArtistCareerLoopThrough();
		}
	}

	private static string YearsOld
	{
		get { return You.instance.age == 1 ? " Year Old" : " Years Old"; }
	}

	public void AgeHeader()
	{
		if (SettingsHandler.instance.ageInHeader.isOn)
		{
			EventHandler.instance.AgeHeader("\n\n<b><color=#" + eventsHeaderTextColour + ">" + You.instance.age + YearsOld + "  - " + YearHandler.instance.currentYear + "</color></b>", You.instance.age + YearsOld);
			EventHandler.instance.AddEventToArray(You.instance.age + YearsOld + " - " + YearHandler.instance.currentYear);
		}
		else
		{
			EventHandler.instance.AgeHeader("\n\n<b><color=#" + eventsHeaderTextColour + ">" + You.instance.age + YearsOld + "</color></b>", You.instance.age + YearsOld);
			EventHandler.instance.AddEventToArray(You.instance.age + YearsOld);
		}
		eventsMonitor.updated = false;
		LifeTimeline.Snapshot();
		if (You.instance.age >= 7)
		{
			Canvas.ForceUpdateCanvases();
			eventsScroll.velocity += new Vector2(0f, 250f);
			Canvas.ForceUpdateCanvases();
		}
	}

	public void DialogCleanUp()
	{
		foreach (GameObject dialog in GarbageCollector.dialogs)
		{
			if (dialog != null && !dialog.activeSelf)
			{
				Object.Destroy(dialog);
				GarbageCollector.dialogs.Remove(dialog);
				break;
			}
		}
		foreach (GameObject modal in GarbageCollector.modals)
		{
			modal.SetActive(false);
		}
	}

	public void LiveAYear()
	{
		world.worldSim();
		YearHandler.instance.YearUnlocker();
		if (You.instance.alive)
		{
			EducationPlus.Yearly(); // report card, exams, trades, student loan (before graduation checks)
			EducationHandler.instance.Educate();
			HouseHandler.instance.UpdateHome();
			jobs.yearlyJobStuff();
			if (You.instance.age > 1)
			{
				jobs.GenerateJobs();
				HouseHandler.instance.HousesAvailable();
				carHandler.CarsAvailable();
				PetsManager.instance.GeneratePets();
			}
			RomanceHandler.instance.Romance();
			jobs.retirementConditions();
			illnesses.DurationChecker(You.instance);
			holiday.HolidayCheck();
			MiscLifeStuff();
			preggers.BabyChanceCheck();
			if (!You.instance.onMilitaryTour)
			{
				social.SocialChance();
				leisureH.LeisureActivityBoosts();
			}
			if (!You.instance.unemployed && !You.instance.retired)
			{
				JobEvents.instance.JobBasedEvents();
			}
			familyManager.familyEvents();
			disasterHandler.disasterChance();
			MilitaryHandler.instance.MilitaryYearlyTasks();
			WarHandler.instance.warChance();
			PetsManager.instance.PetsUnlocked();
			BusinessOwnerHandler.instance.YearlyPlayerBusinessUpdates();
		}
	}

	public void MiscLifeStuff()
	{
		if (You.instance.age == 1)
		{
			jobs.AssignParents();
			HouseHandler.instance.ParentHousesAvailable();
		}
		if (You.instance.age == You.instance.CountryLivingIn.drivingAge && !You.instance.prisoner && !You.instance.paralysed)
		{
			driving.DrivingTest();
		}
		if (!You.instance.unemployed)
		{
			askForRaise.interactable = true;
		}
		StatCheck();
		debt.CheckDebt();
		houseEvents.HouseEventPicker();
		SocialMediaHandler.instance.FluctuateFollowers();
		LotteryHandler.instance.playedThisYear = false;
		JobsHandler.instance.askedForRaiseThisYear = false;
		SocialMediaHandler.instance.canPostViralVideo = true;
		CountryHandler.instance.applyForCitizenship = true;
	}

	private void StatCheck()
	{
		if (You.instance.happiness > 100)
		{
			You.instance.happiness = 100;
		}
		else if (You.instance.happiness < 0)
		{
			You.instance.happiness = 0;
		}
		if (You.instance.intelligence > 100)
		{
			You.instance.intelligence = 100;
		}
		else if (You.instance.intelligence < 0)
		{
			You.instance.intelligence = 0;
		}
		if (You.instance.appearance > 100)
		{
			You.instance.appearance = 100;
		}
		else if (You.instance.appearance < 0)
		{
			You.instance.appearance = 0;
		}
		if (You.instance.fitness > 100)
		{
			You.instance.fitness = 100;
		}
		else if (You.instance.fitness < 0)
		{
			You.instance.fitness = 0;
		}
		if (You.instance.musical > 100)
		{
			You.instance.musical = 100;
		}
		else if (You.instance.musical < 0)
		{
			You.instance.musical = 0;
		}
		if (You.instance.painting > 100)
		{
			You.instance.painting = 100;
		}
		else if (You.instance.painting < 0)
		{
			You.instance.painting = 0;
		}
		if (You.instance.social > 100)
		{
			You.instance.social = 100;
		}
		else if (You.instance.social < 0)
		{
			You.instance.social = 0;
		}
		PerfectAchievementCheck();
	}

	private void PerfectAchievementCheck()
	{
		if (You.instance.happiness == 100 && You.instance.intelligence == 100 && You.instance.appearance == 100 && You.instance.fitness == 100 && You.instance.musical == 100 && You.instance.painting == 100 && You.instance.social == 100)
		{
			UnlockPerfectAchievement();
		}
	}

	private void UnlockPerfectAchievement()
	{
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQGQ", 100.0, (bool success) =>
			{
			});
		}
	}

	public void PrisonButtonDisable()
	{
		eduBut.interactable = false;
		romanceBut.interactable = false;
		houseBut.interactable = false;
		personalBut.interactable = false;
	}

	public void DeadButtonDisable()
	{
		eduBut.interactable = false;
		workBut.interactable = false;
		romanceBut.interactable = false;
		houseBut.interactable = false;
		personalBut.interactable = false;
		BiographyView.SetActive(true);
		ageButton.GetComponentInChildren<Text>().text = "Open Obituary";
		Image[] componentsInChildren = ageButton.GetComponentsInChildren<Image>();
		Image[] array = componentsInChildren;
		foreach (Image image in array)
		{
			if (image.transform.parent.gameObject.name == "Age Button")
			{
				image.GetComponentInChildren<Image>(true).gameObject.SetActive(false);
				break;
			}
		}
		ageButton.onClick.RemoveAllListeners();
		ageButton.onClick.AddListener(ShowObituary);
	}

	private void ShowObituary()
	{
		BiographyView.SetActive(true);
	}

	public void DeadButtonEnable()
	{
		eduBut.interactable = true;
		workBut.interactable = true;
		romanceBut.interactable = true;
		houseBut.interactable = true;
		personalBut.interactable = true;
	}
}
