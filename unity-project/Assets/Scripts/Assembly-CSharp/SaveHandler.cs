using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.UI;

// Saves: three slots of human-readable JSON (SaveJson), each with two automatic backups.
// Writing is crash-safe: serialise in memory, write a temp file, read it back to prove it loads,
// rotate the old save into the backups, then swap the new file in. Loading falls back to the newest
// readable backup. The old single binary save (InstLifeSave.dat) is moved into slot 1 once.
// Settings > Save Game / Load Game open the slot picker; autosave and Exit save to the current slot.
public class SaveHandler : MonoBehaviour
{
	public const int SlotCount = 3;
	private const string SlotPref = "SaveSlot";

	[SerializeField]
	private You player;

	[SerializeField]
	private string saveFilePath = "/InstLifeSave.dat"; // legacy single save, migrated to slot 1

	public Button SaveGameButton;

	public static SaveHandler instance;

	// Shown in the slot picker without reading the whole save.
	[Serializable]
	public class SlotMeta
	{
		public string name;
		public int age;
		public int year;
		public string country;
		public long savedUtcTicks;
		public string version;
	}

	// The slot this life saves to (autosave, Exit, death clears it).
	public static int CurrentSlot
	{
		get { return Mathf.Clamp(PlayerPrefs.GetInt(SlotPref, 1), 1, SlotCount); }
		set { PlayerPrefs.SetInt(SlotPref, Mathf.Clamp(value, 1, SlotCount)); }
	}

	private void Awake()
	{
		instance = this;
		MigrateLegacySave();
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (SettingsHandler.instance.autoSave.isOn && !hasFocus)
		{
			Save();
		}
	}

	// ---- Buttons ----

	// Settings > Save Game.
	public void SaveViaButton()
	{
		SaveSlotsPage.Show(true);
	}

	// Settings > Load Game.
	public void Load()
	{
		SaveSlotsPage.Show(false);
	}

	public void SaveToSlot(int slot)
	{
		try
		{
			WriteSave(slot);
			CurrentSlot = slot;
			EventHandler.instance.GeneralAlert("Game Saved!", "Your game has been saved to slot " + slot + ".");
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQHg", 100.0, (bool success) =>
				{
				});
			}
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to save due to: " + ex.Message + "\n\nYour previous save is untouched.");
		}
	}

	// Autosave / Exit: the current slot.
	public void Save()
	{
		try
		{
			WriteSave(CurrentSlot);
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to save due to: " + ex.Message + "\n\nYour previous save is untouched.");
		}
	}

	public void LoadSlot(int slot)
	{
		try
		{
			string[] paths = SlotPaths(slot);
			SaveFormat saveFormat = null;
			int used = -1;
			for (int i = 0; i < paths.Length && saveFormat == null; i++)
			{
				saveFormat = ReadSave(paths[i]);
				used = i;
			}
			if (saveFormat == null)
			{
				EventHandler.instance.GeneralAlert("Oh!", SlotExists(slot) ? "This save and its backups couldn't be read." : "No saved game in this slot.");
				return;
			}
			CurrentSlot = slot;
			Apply(saveFormat);
			if (used > 0)
			{
				EventHandler.instance.GeneralAlert("Save Restored", "Your latest save was damaged, so the backup from " + File.GetLastWriteTime(paths[used]).ToString("g") + " was loaded instead.");
			}
			else if (You.instance.savedGameVersion != null && !You.instance.savedGameVersion.Equals(Application.version))
			{
				EventHandler.instance.GeneralAlert("Disclaimer", "This save is from a different version of InstLife! \n\nWe don't expect this to cause any problems but it's always best to start a new life on a new version to make sure everything works the way it should!");
			}
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to load due to: " + ex.Message);
		}
	}

	private void Apply(SaveFormat saveFormat)
	{
		player.FromData(saveFormat.youData);
		EventHandler.instance.LoadEventLog(saveFormat.eventList);
		MenuHandler.instance.OpenEventsPage();
		ObituaryEventsHandler.instance.LoadObituaryEvents(saveFormat.obituaryEventList);
		YearHandler.instance.currentYear = You.instance.birthYear + You.instance.age;
		CustomCharacterHandler.instance.generationNumber = You.instance.generationNumber;
		YearHandler.instance.InitialUnlockCheck();
		RealCompanies.FillForYear(JobsHandler.instance, YearHandler.instance.currentYear);
		StockMarket.Load(saveFormat.holdings, saveFormat.bitcoinPrice, YearHandler.instance.currentYear);
		LifeTimeline.Load(saveFormat.timeline, saveFormat.lifeSnapshots);
		EducationPlus.Load(saveFormat.education);
		You.instance.SetIcon();
		EducationHandler.instance.GetQualifications();
		RomanceHandler.instance.PPH.ButtonCheck();
		JobsHandler.instance.GenerateJobs();
		JobsHandler.instance.companies.Add(You.instance.currentJob.company);
		JobsHandler.instance.GameLoadCEOCheck(You.instance);
		ArtistHandler.instance.LoadPaintings();
		CarHandler.instance.CarsAvailable();
		HouseHandler.instance.HousesAvailable();
		PregnancyHandler.instance.AssignCorrectMotherToPregnancies();
		if (player.prisoner)
		{
			AgeHandler.instance.PrisonButtonDisable();
		}
	}

	// Death ends the life: its slot (and backups) are cleared, as the original did with its save.
	public void DeleteSave()
	{
		int slot = CurrentSlot;
		foreach (string path in SlotPaths(slot))
		{
			DeleteIfExists(path);
		}
		DeleteIfExists(SlotPaths(slot)[0] + ".tmp");
		DeleteIfExists(MetaPath(slot));
		SaveGameButton.interactable = false;
	}

	public bool SaveExists()
	{
		for (int s = 1; s <= SlotCount; s++)
		{
			if (SlotExists(s))
			{
				return true;
			}
		}
		return false;
	}

	public bool SlotExists(int slot)
	{
		foreach (string path in SlotPaths(slot))
		{
			if (File.Exists(path))
			{
				return true;
			}
		}
		return false;
	}

	public SlotMeta ReadMeta(int slot)
	{
		try
		{
			string path = MetaPath(slot);
			return File.Exists(path) ? JsonUtility.FromJson<SlotMeta>(File.ReadAllText(path)) : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	// ---- Writing ----

	private SaveFormat Capture()
	{
		You.instance.savedGameVersion = Application.version;
		SaveFormat saveFormat = new SaveFormat();
		saveFormat.youData = player.ToData();
		saveFormat.eventList = EventHandler.instance.SaveEventLog();
		saveFormat.obituaryEventList = ObituaryEventsHandler.instance.obituaryEvents;
		saveFormat.holdings = StockMarket.Holdings;
		saveFormat.bitcoinPrice = StockMarket.BitcoinPrice;
		saveFormat.timeline = LifeTimeline.Entries;
		saveFormat.lifeSnapshots = LifeTimeline.Snapshots;
		saveFormat.education = EducationPlus.Data;
		return saveFormat;
	}

	private void WriteSave(int slot)
	{
		string json = SaveJson.Serialize(Capture());
		WriteVerified(SlotPaths(slot), json);
		SlotMeta meta = new SlotMeta
		{
			name = You.instance.fullName,
			age = You.instance.age,
			year = YearHandler.instance != null ? YearHandler.instance.currentYear : 0,
			country = You.instance.CountryLivingIn.countryName,
			savedUtcTicks = DateTime.UtcNow.Ticks,
			version = Application.version
		};
		File.WriteAllText(MetaPath(slot), JsonUtility.ToJson(meta));
	}

	private static void WriteVerified(string[] paths, string json)
	{
		string main = paths[0];
		string tmp = main + ".tmp";
		Directory.CreateDirectory(Path.GetDirectoryName(main));
		byte[] bytes = new System.Text.UTF8Encoding(false).GetBytes(json);
		using (FileStream fileStream = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush(true);
		}
		if (ReadSave(tmp) == null)
		{
			File.Delete(tmp);
			throw new IOException("the new save could not be verified");
		}
		for (int i = paths.Length - 1; i > 0; i--)
		{
			if (File.Exists(paths[i - 1]))
			{
				File.Copy(paths[i - 1], paths[i], true);
			}
		}
		DeleteIfExists(main);
		File.Move(tmp, main);
	}

	// ---- Reading ----

	// JSON (slots) or the legacy binary format (InstLifeSave.dat), detected from the first byte.
	private static SaveFormat ReadSave(string path)
	{
		try
		{
			if (!File.Exists(path) || new FileInfo(path).Length == 0)
			{
				return null;
			}
			SaveFormat saveFormat;
			byte[] bytes = File.ReadAllBytes(path);
			if (bytes[0] == (byte)'{')
			{
				saveFormat = SaveJson.Deserialize<SaveFormat>(new System.Text.UTF8Encoding(false).GetString(bytes));
			}
			else
			{
				using (MemoryStream memory = new MemoryStream(bytes))
				{
					saveFormat = new BinaryFormatter().Deserialize(memory) as SaveFormat;
				}
			}
			return saveFormat != null && saveFormat.youData != null ? saveFormat : null;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[Save] Could not read " + path + ": " + ex.Message);
			return null;
		}
	}

	// ---- Files ----

	private static string SlotDir()
	{
		return Path.Combine(Application.persistentDataPath, "saves");
	}

	private static string[] SlotPaths(int slot)
	{
		string main = Path.Combine(SlotDir(), "slot" + slot + ".json");
		return new string[3] { main, main + ".bak1", main + ".bak2" };
	}

	private static string MetaPath(int slot)
	{
		return Path.Combine(SlotDir(), "slot" + slot + ".meta.json");
	}

	private static void DeleteIfExists(string path)
	{
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	// The pre-slots binary save (and its backups) becomes slot 1, converted to JSON. The old files are
	// kept, renamed *.migrated, in case anything goes wrong.
	private void MigrateLegacySave()
	{
		try
		{
			string legacy = Application.persistentDataPath + saveFilePath;
			string[] legacyPaths = { legacy, legacy + ".bak1", legacy + ".bak2" };
			bool any = false;
			foreach (string p in legacyPaths)
			{
				any |= File.Exists(p);
			}
			if (!any || SlotExists(1))
			{
				return;
			}
			SaveFormat saveFormat = null;
			foreach (string p in legacyPaths)
			{
				saveFormat = saveFormat ?? ReadSave(p);
			}
			if (saveFormat == null)
			{
				return;
			}
			WriteVerified(SlotPaths(1), SaveJson.Serialize(saveFormat));
			YouData you = saveFormat.youData;
			SlotMeta meta = new SlotMeta
			{
				name = you.fullName,
				age = you.age,
				year = you.birthYear + you.age,
				country = you.CountryLivingIn.countryName,
				savedUtcTicks = File.GetLastWriteTimeUtc(legacy).Ticks,
				version = you.savedGameVersion
			};
			File.WriteAllText(MetaPath(1), JsonUtility.ToJson(meta));
			foreach (string p in legacyPaths)
			{
				if (File.Exists(p))
				{
					File.Move(p, p + ".migrated");
				}
			}
			CurrentSlot = 1;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[Save] Legacy save migration failed: " + ex.Message);
		}
	}
}
