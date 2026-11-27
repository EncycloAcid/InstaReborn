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
			You.instance.savedGameVersion = Application.version;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(Application.persistentDataPath + saveFilePath);
			SaveFormat saveFormat = new SaveFormat();
			saveFormat.youData = player.ToData();
			saveFormat.eventList = EventHandler.instance.SaveEventLog();
			saveFormat.obituaryEventList = ObituaryEventsHandler.instance.obituaryEvents;
			SaveFormat graph = saveFormat;
			binaryFormatter.Serialize(fileStream, graph);
			fileStream.Close();
			EventHandler.instance.GeneralAlert("Game Saved!", "Your game has been saved.");
			if (!CustomCharacterHandler.instance.disableAchievements)
			{
				Social.ReportProgress("CgkI_7LkieQEEAIQHg", 100.0, (bool success) =>
				{
				});
			}
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to save due to: " + ex.Message);
		}
	}

	public void Save()
	{
		try
		{
			You.instance.savedGameVersion = Application.version;
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(Application.persistentDataPath + saveFilePath);
			SaveFormat saveFormat = new SaveFormat();
			saveFormat.youData = player.ToData();
			saveFormat.eventList = EventHandler.instance.SaveEventLog();
			saveFormat.obituaryEventList = ObituaryEventsHandler.instance.obituaryEvents;
			SaveFormat graph = saveFormat;
			binaryFormatter.Serialize(fileStream, graph);
			fileStream.Close();
		}
		catch (Exception ex)
		{
			EventHandler.instance.GeneralAlert("Oh!", "Game failed to save due to: " + ex.Message);
		}
	}

	public void Load()
	{
		try
		{
			string path = Application.persistentDataPath + saveFilePath;
			if (File.Exists(path))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(path, FileMode.Open);
				SaveFormat saveFormat = (SaveFormat)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
				player.FromData(saveFormat.youData);
				EventHandler.instance.LoadEventLog(saveFormat.eventList);
				MenuHandler.instance.OpenEventsPage();
				ObituaryEventsHandler.instance.LoadObituaryEvents(saveFormat.obituaryEventList);
				YearHandler.instance.currentYear = You.instance.birthYear + You.instance.age;
				CustomCharacterHandler.instance.generationNumber = You.instance.generationNumber;
				YearHandler.instance.InitialUnlockCheck();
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
				if (!You.instance.savedGameVersion.Equals(Application.version))
				{
					EventHandler.instance.GeneralAlert("Disclaimer", "This save is from a different version of InstLife! \n\nWe don't expect this to cause any problems but it's always best to start a new life on a new version to make sure everything works the way it should!");
				}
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
		string path = Application.persistentDataPath + saveFilePath;
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		SaveGameButton.interactable = false;
	}

	public bool SaveExists()
	{
		return File.Exists(Application.persistentDataPath + saveFilePath);
	}
}
