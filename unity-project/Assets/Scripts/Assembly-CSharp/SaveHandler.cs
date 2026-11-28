using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.UI;

public class SaveHandler : MonoBehaviour
{
	[SerializeField]
	private You player;

	[SerializeField]
	private string saveFilePath = "/InstLifeSave.dat";

	public Button SaveGameButton;

	private void OnApplicationFocus(bool hasFocus)
	{
		if (SettingsHandler.instance.autoSave.isOn && !hasFocus)
		{
			Save();
		}
	}

	public void SaveViaButton()
	{
		try
		{
			WriteSave();
			EventHandler.instance.GeneralAlert("Game Saved!", "Your game has been saved.");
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

	public void Save()
	{
		try
		{
			WriteSave();
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to save due to: " + ex.Message + "\n\nYour previous save is untouched.");
		}
	}

	// Crash-safe save: serialise in memory, write a temp file, read it back to prove it loads, then
	// rotate the old save into the backups and swap the new one in. A failure at any step leaves the
	// existing save (or its backups) intact. The original wrote straight over the only save file.
	private void WriteSave()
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
		byte[] bytes;
		using (MemoryStream memory = new MemoryStream())
		{
			new BinaryFormatter().Serialize(memory, saveFormat);
			bytes = memory.ToArray();
		}
		string main = MainPath();
		string tmp = main + ".tmp";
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
		string[] slots = SlotPaths();
		for (int i = slots.Length - 1; i > 0; i--)
		{
			if (File.Exists(slots[i - 1]))
			{
				File.Copy(slots[i - 1], slots[i], true);
			}
		}
		if (File.Exists(main))
		{
			File.Delete(main);
		}
		File.Move(tmp, main);
	}

	// Main save first, then the backups, newest first.
	private string MainPath()
	{
		return Application.persistentDataPath + saveFilePath;
	}

	private string[] SlotPaths()
	{
		string main = MainPath();
		return new string[3] { main, main + ".bak1", main + ".bak2" };
	}

	private static SaveFormat ReadSave(string path)
	{
		try
		{
			if (!File.Exists(path) || new FileInfo(path).Length == 0)
			{
				return null;
			}
			using (FileStream fileStream = File.Open(path, FileMode.Open, FileAccess.Read))
			{
				SaveFormat saveFormat = new BinaryFormatter().Deserialize(fileStream) as SaveFormat;
				return saveFormat != null && saveFormat.youData != null ? saveFormat : null;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[Save] Could not read " + path + ": " + ex.Message);
			return null;
		}
	}

	public void Load()
	{
		try
		{
			SaveFormat saveFormat = null;
			int slot = -1;
			string[] slots = SlotPaths();
			for (int i = 0; i < slots.Length && saveFormat == null; i++)
			{
				saveFormat = ReadSave(slots[i]);
				slot = i;
			}
			if (saveFormat != null)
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
				if (slot > 0)
				{
					EventHandler.instance.GeneralAlert("Save Restored", "Your latest save was damaged, so the backup from " + File.GetLastWriteTime(slots[slot]).ToString("g") + " was loaded instead.");
				}
				else if (!You.instance.savedGameVersion.Equals(Application.version))
				{
					EventHandler.instance.GeneralAlert("Disclaimer", "This save is from a different version of InstLife! \n\nWe don't expect this to cause any problems but it's always best to start a new life on a new version to make sure everything works the way it should!");
				}
			}
			else if (SaveExists())
			{
				EventHandler.instance.GeneralAlert("Oh!", "Your save and its backups couldn't be read.");
			}
			else
			{
				EventHandler.instance.GeneralAlert("Oh!", "No saved game found!");
			}
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to load due to: " + ex.Message);
		}
	}

	public void DeleteSave()
	{
		foreach (string path in SlotPaths())
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		if (File.Exists(MainPath() + ".tmp"))
		{
			File.Delete(MainPath() + ".tmp");
		}
		SaveGameButton.interactable = false;
	}

	public bool SaveExists()
	{
		foreach (string path in SlotPaths())
		{
			if (File.Exists(path))
			{
				return true;
			}
		}
		return false;
	}
}
