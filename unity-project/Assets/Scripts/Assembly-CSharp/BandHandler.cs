using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class BandHandler : MonoBehaviour
{
	[Serializable]
	public class Artist
	{
		public string artistName;

		public string genre;

		public int members;

		public int amountOfFans;

		public int lostFansDueToBehaviour;

		public List<Record> records = new List<Record>();

		public int timesToured;

		public bool canTour;

		public bool active;
	}

	[Serializable]
	public class Record
	{
		public string recordName;

		public int productionTime;

		public int albumReleaseDate;

		public int amountOfTracks;

		public string recordType;

		public int numberOfRecordsSold;

		public string certification;

		public int chartPosition;
	}

	public static BandHandler instance;

	public You player;

	public Dialog BandCreator;

	public Button createBand;

	public Dialog RecordCreator_;

	public Dialog CompilationAppearance;

	public Dialog FestivalAppearance;

	public Dialog SongWritingAppearance;

	public MusicDashboardController MDC;

	public int maxRecordsPerYear = 2;

	private int recordsPerYearLimit = 4;

	private int currentRecordsPerYear;

	private bool numberOneSongFame;

	public Person tempSongwriter;

	private int monthsToured;

	public TextAsset genresText;

	public string[] genres;

	public TextAsset festivalNames1;

	public TextAsset festivalNames2;

	private string[] festivalText1;

	private string[] festivalText2;

	private EventHandler events;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		LoadGenres();
		events = GameObject.Find("EventSystem").GetComponent<EventHandler>();
	}

	public void LoadGenres()
	{
		if (genresText != null)
		{
			genres = genresText.text.Split('\n');
		}
		Array.Resize(ref genres, genres.Length);
	}

	public string GetFestivalName()
	{
		if (festivalNames1 != null)
		{
			festivalText1 = festivalNames1.text.Split('\n');
		}
		if (festivalNames2 != null)
		{
			festivalText2 = festivalNames2.text.Split('\n');
		}
		return festivalText1[UnityEngine.Random.Range(0, festivalText1.Length)] + " " + festivalText2[UnityEngine.Random.Range(0, festivalText2.Length)];
	}

	public void CreateArtistButton()
	{
		createAnArtist();
	}

	public void CreateRecordButton()
	{
		if (currentRecordsPerYear < maxRecordsPerYear)
		{
			createARecord();
		}
		else
		{
			events.GeneralAlert("Studio Time", "There is no more studio time available.");
		}
	}

	public void MusicCareerLoopThrough()
	{
		monthsToured = 0;
		MDC.GoOnTour.interactable = true;
		currentRecordsPerYear = 0;
		if (player.alive)
		{
			for (int i = 0; i < player.bands.Count; i++)
			{
				player.bands[i].canTour = true;
				for (int j = 0; j < player.bands[i].records.Count; j++)
				{
					if (player.bands[i].records[j].albumReleaseDate == player.age)
					{
						ReleaseAlbum(player.bands[i], player.bands[i].records[j]);
					}
				}
			}
		}
		int num = UnityEngine.Random.Range(0, 15);
		if (num == 1)
		{
			Artist artist = player.bands[UnityEngine.Random.Range(0, player.bands.Count)];
			int num2 = 0;
			for (int k = 0; k < artist.records.Count; k++)
			{
				num2 += artist.records[k].numberOfRecordsSold;
			}
			if (num2 >= 200000)
			{
				CompilationAppearanceEvent(artist);
			}
		}
		if (num == 2)
		{
			Artist artist2 = player.bands[UnityEngine.Random.Range(0, player.bands.Count)];
			if (artist2.amountOfFans >= 40000 && !player.prisoner && You.instance.age <= 85)
			{
				FestivalAppearanceEvent(artist2);
			}
		}
		if (num == 3)
		{
			Artist artist3 = player.bands[UnityEngine.Random.Range(0, player.bands.Count)];
			int num3 = 0;
			for (int l = 0; l < artist3.records.Count; l++)
			{
				num3 += artist3.records[l].numberOfRecordsSold;
			}
			if (num3 >= 2000000)
			{
				SongWritingEvent();
			}
		}
	}

	private bool createAnArtist()
	{
		Dialog createBandD = BandCreator.Clone();
		Dialog dialog = createBandD;
		DialogActions buttons = new DialogActions
		{
			{
				"Create",
				() => ValidateArtistName(createBandD.GetComponent<BandCreator>(), createBandD.GetComponent<BandCreator>().artistName, createBandD.GetComponent<BandCreator>().genre, createBandD.GetComponent<BandCreator>().amountOfMembers)
			},
			{
				"Back Out",
				Dialog.Close
			}
		};
		dialog.Show(null, null, buttons, "Create", null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
		return true;
	}

	private bool ValidateArtistName(BandCreator bandCreator, string name, string genre, int members)
	{
		if (!bandCreator.Validate())
		{
			return false;
		}
		CreateArtist(name, genre, members);
		return true;
	}

	private bool CreateArtist(string name, string genre, int members)
	{
		Artist artist = new Artist();
		artist.artistName = name;
		artist.genre = genre;
		artist.members = members;
		artist.amountOfFans = player.musical * 10;
		int num = 0;
		if (You.instance.bands.Count > 0)
		{
			foreach (Artist band in You.instance.bands)
			{
				if (band.records.Count > 0)
				{
					num += (int)((float)band.amountOfFans * 0.05f);
				}
			}
		}
		artist.amountOfFans += num;
		artist.amountOfFans += You.instance.baseMusicFans;
		artist.timesToured = 0;
		artist.active = true;
		player.bands.Add(artist);
		EventHandler.instance.GenericEvent("\nI created " + artist.artistName + ", it's " + artist.genre.ToLower() + " oriented.", false);
		MDC.RefreshBands();
		return true;
	}

	private bool createARecord()
	{
		Dialog createRecordD = RecordCreator_.Clone();
		Dialog dialog = createRecordD;
		DialogActions buttons = new DialogActions
		{
			{
				"Drop Fire",
				() => ValidateRecordName(createRecordD.GetComponent<RecordCreator>(), createRecordD.GetComponent<RecordCreator>().recordName, createRecordD.GetComponent<RecordCreator>().amountOfTracks, createRecordD.GetComponent<RecordCreator>().productionTime)
			},
			{
				"Back Out",
				Dialog.Close
			}
		};
		dialog.Show(null, null, buttons, "Drop Fire", null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
		return true;
	}

	private bool ValidateRecordName(RecordCreator recordCreator, string name, int tracks, int productTime)
	{
		if (!recordCreator.Validate())
		{
			return false;
		}
		CreateRecord(name, tracks, productTime);
		return true;
	}

	private bool CreateRecord(string name, int tracks, int productTime)
	{
		currentRecordsPerYear++;
		Record record = new Record();
		record.recordName = name;
		record.amountOfTracks = tracks;
		record.productionTime = productTime;
		record.albumReleaseDate = player.age + productTime;
		record.recordType = GetRecordType(tracks);
		Artist artist = player.bands[MDC.yourSelectedArtist.value];
		artist.records.Add(record);
		return true;
	}

	private string GetRecordType(int amountOfTracks)
	{
		string result = string.Empty;
		switch (amountOfTracks)
		{
		case 1:
			result = "single";
			break;
		case 2:
		case 3:
		case 4:
			result = "EP";
			break;
		default:
			if (amountOfTracks >= 4)
			{
				result = "album";
			}
			break;
		}
		return result;
	}

	public void ReleaseAlbum(Artist artist, Record record)
	{
		int num = UnityEngine.Random.Range(0, 100);
		Record record2 = record;
		Artist artist2 = artist;
		if (artist.artistName.Trim().EndsWith("s"))
		{
			EventHandler.instance.GenericEvent("\n" + artist.artistName + "' new " + record2.recordType + " has been released.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\n" + artist.artistName + "'s new " + record2.recordType + " has been released.", false);
		}
		if (num <= GetHitChance())
		{
			int num2 = 0;
			for (int i = 0; i < artist.records.Count; i++)
			{
				if (artist.records[i].certification != null)
				{
					num2++;
				}
			}
			if (num2 == 0)
			{
				record2.numberOfRecordsSold = GetRecordSales(artist.amountOfFans, true);
				if (record2.numberOfRecordsSold <= 5000)
				{
					EventHandler.instance.GenericEvent("\n" + record2.recordName + " was an underground hit! It sold " + record2.numberOfRecordsSold.ToString("N0") + " copies.", false);
				}
				else if (record2.numberOfRecordsSold >= 30000)
				{
					EventHandler.instance.GenericEvent("\n" + record2.recordName + " was a mainstream breakthrough! It sold " + record2.numberOfRecordsSold.ToString("N0") + " copies.", false);
				}
				else
				{
					EventHandler.instance.GenericEvent("\n" + record2.recordName + " has drawn people's attention! It sold " + record2.numberOfRecordsSold.ToString("N0") + " copies.", false);
				}
			}
			else
			{
				record2.numberOfRecordsSold = GetRecordSales(artist.amountOfFans, true);
				EventHandler.instance.GenericEvent("\n" + record2.recordName + " was a hit! It sold " + record2.numberOfRecordsSold.ToString("N0") + " copies.", false);
			}
		}
		else
		{
			record2.numberOfRecordsSold = GetRecordSales(artist.amountOfFans, false);
			EventHandler.instance.GenericEvent("\n" + record2.recordName + " sold " + record2.numberOfRecordsSold.ToString("N0") + " copies.", false);
		}
		if (record2.numberOfRecordsSold > 300000)
		{
			record2.certification = GetCertificate(record2.numberOfRecordsSold);
			EventHandler.instance.GenericEvent("\n" + record2.recordName + " has been certified " + record2.certification.ToLower() + ".", false);
			record2.chartPosition = GetChartPosition(GetCertificate(record2.numberOfRecordsSold));
			EventHandler.instance.GenericEvent("\n" + record2.recordName + " charted at number " + record2.chartPosition.ToString("N0") + ".", false);
			if (record2.chartPosition == 1 && !numberOneSongFame)
			{
				player.famous = true;
				player.famousReasons.Add("Having a #1 record");
				numberOneSongFame = true;
				EventHandler.instance.GenericEvent("\nI've become famous for a #1 record.", false);
			}
		}
		player.bankBalance += record2.numberOfRecordsSold / artist.members;
		artist2.amountOfFans += record2.numberOfRecordsSold / 10;
		player.socialMediaFollowers += record2.numberOfRecordsSold / 4 / 10;
		LocalAchievements.ReportScore(record2.numberOfRecordsSold, "CgkI_7LkieQEEAIQCg", (bool success) =>
		{
		});
		record = record2;
		artist = artist2;
	}

	private string GetCertificate(int amountSold)
	{
		string result = string.Empty;
		if (amountSold > 300000 && amountSold <= 499999)
		{
			result = "Silver";
		}
		else if (amountSold > 499999 && amountSold <= 999999)
		{
			result = "Gold";
		}
		else if (amountSold > 999999 && amountSold <= 1999999)
		{
			result = "Platinum";
		}
		else if (amountSold > 1999999 && amountSold <= 9999999)
		{
			result = "Multi-Platinum";
		}
		else if (amountSold > 9999999)
		{
			result = "Diamond";
		}
		return result;
	}

	private int GetChartPosition(string certType)
	{
		int result = 200;
		switch (certType)
		{
		case "Silver":
			result = UnityEngine.Random.Range(1, 30);
			break;
		case "Gold":
			result = UnityEngine.Random.Range(1, 20);
			break;
		case "Platinum":
			result = UnityEngine.Random.Range(1, 10);
			break;
		case "Multi-Platinum":
			result = 1;
			break;
		case "Diamond":
			result = 1;
			break;
		}
		return result;
	}

	public void quitBand()
	{
		Artist artist = player.bands[MDC.yourSelectedArtist.value];
		artist.active = false;
		player.bands[MDC.yourSelectedArtist.value] = artist;
		EventHandler.instance.GenericEvent("\nI disbanded " + artist.artistName + ".", false);
		MDC.RefreshBands();
	}

	public void reviveBand()
	{
		Artist artist = player.bands[MDC.yourSelectedArtist.value];
		artist.active = true;
		player.bands[MDC.yourSelectedArtist.value] = artist;
		EventHandler.instance.GenericEvent("\n" + artist.artistName + " has reformed.", false);
		MDC.RefreshBands();
	}

	public void GoOnTour()
	{
		Artist artist = player.bands[MDC.yourSelectedArtist.value];
		string venue = GetVenue(artist.amountOfFans);
		int crowd = GetCrowd(venue);
		int num = crowd / artist.members + 3;
		int num2 = 0;
		if (monthsToured == 0)
		{
			num2 = UnityEngine.Random.Range(1, 12);
			monthsToured += num2;
		}
		else if (monthsToured < 12)
		{
			num2 = 12 - monthsToured;
			monthsToured += num2;
		}
		if (monthsToured >= 12)
		{
			MDC.GoOnTour.interactable = false;
			artist.canTour = false;
		}
		events.GeneralAlert(string.Empty, artist.artistName + " started, and finished the " + venue + " tour after " + num2 + " month(s). \n\nThe average crowd size played to was " + crowd.ToString("N0") + " people. \n\nI made " + num.ToString("N0") + ".");
		artist.timesToured++;
		artist.amountOfFans += crowd / 2;
		player.bankBalance += num;
		player.bands[MDC.yourSelectedArtist.value] = artist;
		player.socialMediaFollowers += crowd / 3 / 10;
	}

	private string GetVenue(int bandFans)
	{
		string result = string.Empty;
		if (bandFans >= 0 && bandFans < 100)
		{
			result = "house";
		}
		else if (bandFans >= 100 && bandFans < 500)
		{
			result = "pub";
		}
		else if (bandFans >= 500 && bandFans < 10000)
		{
			result = "club";
		}
		else if (bandFans >= 10000 && bandFans < 500000)
		{
			result = "venue";
		}
		else if (bandFans >= 500000 && bandFans < 1000000)
		{
			result = "large venue";
		}
		else if (bandFans >= 1000000 && bandFans < 2000000)
		{
			result = "arena";
		}
		else if (bandFans >= 2000000)
		{
			result = "stadium";
		}
		return result;
	}

	private int GetCrowd(string venue)
	{
		int result = 0;
		switch (venue)
		{
		case "house":
			result = UnityEngine.Random.Range(0, 100);
			break;
		case "pub":
			result = UnityEngine.Random.Range(100, 300);
			break;
		case "club":
			result = UnityEngine.Random.Range(300, 1000);
			break;
		case "venue":
			result = UnityEngine.Random.Range(1000, 5000);
			break;
		case "large venue":
			result = UnityEngine.Random.Range(5000, 10000);
			break;
		case "arena":
			result = UnityEngine.Random.Range(10000, 20000);
			break;
		case "stadium":
			result = UnityEngine.Random.Range(20000, 90000);
			break;
		}
		return result;
	}

	private int GetRecordSales(int bandFans, bool hit)
	{
		int num = 0;
		if (bandFans >= 0 && bandFans < 100)
		{
			num = UnityEngine.Random.Range(0, 100);
		}
		else if (bandFans >= 100 && bandFans < 500)
		{
			num = UnityEngine.Random.Range(100, 500);
		}
		else if (bandFans >= 500 && bandFans < 10000)
		{
			num = UnityEngine.Random.Range(500, 10000);
		}
		else if (bandFans >= 10000 && bandFans < 50000)
		{
			num = UnityEngine.Random.Range(10000, 50000);
		}
		else if (bandFans >= 50000 && bandFans < 100000)
		{
			num = UnityEngine.Random.Range(50000, 100000);
		}
		else if (bandFans >= 100000 && bandFans < 250000)
		{
			num = UnityEngine.Random.Range(100000, 250000);
		}
		else if (bandFans >= 250000 && bandFans < 500000)
		{
			num = UnityEngine.Random.Range(250000, 500000);
		}
		else if (bandFans >= 500000 && bandFans < 750000)
		{
			num = UnityEngine.Random.Range(500000, 750000);
		}
		else if (bandFans >= 750000 && bandFans < 1000000)
		{
			num = UnityEngine.Random.Range(750000, 1000000);
		}
		else if (bandFans >= 1000000 && bandFans < 2000000)
		{
			num = UnityEngine.Random.Range(1000000, 2000000);
		}
		else if (bandFans >= 2000000)
		{
			num = UnityEngine.Random.Range(2000000, 10000000);
		}
		if (hit)
		{
			num = UnityEngine.Random.Range(num, num * 3);
		}
		return num;
	}

	public void ViewArtistDetails()
	{
		Artist artist = player.bands[MDC.yourSelectedArtist.value];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < artist.records.Count; i++)
		{
			num++;
			num2 += artist.records[i].numberOfRecordsSold;
			if (artist.records[i].certification != null)
			{
				num3++;
			}
		}
		events.GeneralAlert(artist.artistName, "\n<b>Fans:</b> " + artist.amountOfFans.ToString("N0") + "\n<b>Fans Lost Due to Behaviour:</b> " + artist.lostFansDueToBehaviour.ToString("N0") + "\n<b>Times Toured:</b> " + artist.timesToured.ToString("N0") + "\n<b>Total Records Written:</b> " + num.ToString("N0") + "\n<b>Total Records Sold:</b> " + num2.ToString("N0") + "\n<b>Total Records Certified:</b> " + num3.ToString("N0"));
	}

	private void CompilationAppearanceEvent(Artist artist)
	{
		string compName = CompilationNames(artist);
		Dialog dialog = CompilationAppearance.Clone();
		string title = "Compilation";
		string message = artist.artistName + " have been asked to appear on the Compilation Album '" + compName + "'\n\n Will you accept?";
		DialogActions buttons = new DialogActions
		{
			{
				"Accept",
				() => AcceptCompilation(compName, artist)
			},
			{
				"Decline",
				() => DeclineCompilation(compName)
			}
		};
		string focusButton = "Accept";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private string CompilationNames(Artist artist)
	{
		string result = string.Empty;
		switch (UnityEngine.Random.Range(0, 31))
		{
		case 0:
			result = artist.genre + "'s Finest";
			break;
		case 1:
			result = "The Guide To " + artist.genre;
			break;
		case 2:
			result = "The Top " + artist.members * 10 + " Tracks of " + artist.genre;
			break;
		case 3:
		{
			int num = 0;
			for (int i = 0; i < artist.records.Count; i++)
			{
				num += artist.records[i].numberOfRecordsSold;
			}
			result = num.ToString("N0") + " Sold and Still Going!";
			break;
		}
		case 4:
			result = "A Tribute To " + artist.genre;
			break;
		case 5:
			result = artist.genre + "'s Greatest Hits";
			break;
		case 6:
			result = "The Tour Of '" + UnityEngine.Random.Range(12, player.age) + " Live";
			break;
		case 7:
			result = "Now That's What I Call " + artist.genre + "!";
			break;
		case 8:
			result = "A Very " + artist.genre + " Christmas";
			break;
		case 9:
			result = "The Clubbers Guide to " + artist.genre;
			break;
		case 10:
			result = "Inst" + Regex.Replace(artist.genre, "\\s+", string.Empty);
			break;
		case 11:
			result = "Two Old Men and A " + artist.genre + " Record";
			break;
		case 12:
			result = artist.genre + " Sampler";
			break;
		case 13:
			result = artist.genre + "-O-Rama";
			break;
		case 14:
			result = artist.genre + " Nation";
			break;
		case 15:
			result = artist.genre + " Against " + player.countryOfBirth.surnames[UnityEngine.Random.Range(0, player.countryOfBirth.surnames.Count)];
			break;
		case 16:
			result = artist.genre + "'s Most Hated";
			break;
		case 17:
			result = "Essential " + artist.genre;
			break;
		case 18:
			result = "Simply " + artist.genre;
			break;
		case 19:
			result = "It's All About " + artist.genre;
			break;
		case 20:
			result = "Legends Of " + artist.genre;
			break;
		case 21:
			result = "The " + artist.artistName + " Collection";
			break;
		case 22:
			result = artist.genre + " Anthems";
			break;
		case 23:
			result = "The " + player.age + "s";
			break;
		case 24:
			result = artist.genre + " Party";
			break;
		case 25:
			result = artist.genre + "'s Not Dead";
			break;
		case 26:
			result = player.CountryLivingIn.nationality + " Classics";
			break;
		case 27:
			result = artist.genre + "zilla";
			break;
		case 28:
			result = player.CountryLivingIn.nationality + " Trash";
			break;
		case 29:
			result = "The Decline Of " + artist.artistName;
			break;
		case 30:
			result = "Bippity-Bop, it's " + artist.genre;
			break;
		}
		return result;
	}

	private bool AcceptCompilation(string compName, Artist artist)
	{
		int num = UnityEngine.Random.Range(0, 5000);
		EventHandler.instance.GenericEvent("\nAppeared on the compilation " + compName + ".", false);
		EventHandler.instance.GenericEvent("\nMade " + num.ToString("N0") + ".", false);
		artist.amountOfFans += num;
		player.bankBalance += num / artist.members;
		return true;
	}

	private bool DeclineCompilation(string compName)
	{
		EventHandler.instance.GenericEvent("\nDecided not to appear on " + compName + ".", false);
		return true;
	}

	private void FestivalAppearanceEvent(Artist artist)
	{
		string festivalName = GetFestivalName();
		Dialog dialog = FestivalAppearance.Clone();
		string title = "Festival Season";
		string message = artist.artistName + " have been asked to play " + festivalName + "\n\n Will you accept?";
		DialogActions buttons = new DialogActions
		{
			{
				"Accept",
				() => AcceptFestival(festivalName, artist)
			},
			{
				"Decline",
				() => DeclineFestival(festivalName)
			}
		};
		string focusButton = "Accept";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool AcceptFestival(string festivalName, Artist artist)
	{
		int num = UnityEngine.Random.Range(20000, 100000);
		int num2 = UnityEngine.Random.Range(0, num);
		EventHandler.instance.GenericEvent("\nPlayed at " + festivalName + ".", false);
		EventHandler.instance.GenericEvent("\nIt had a crowd of " + num.ToString("N0") + " people, and I made " + num2.ToString("N0") + ".", false);
		artist.amountOfFans += num;
		player.bankBalance += num2 / artist.members;
		return true;
	}

	private bool DeclineFestival(string festivalName)
	{
		EventHandler.instance.GenericEvent("\nDecided not to play " + festivalName + ".", false);
		return true;
	}

	private void SongWritingEvent()
	{
		Person songwriter = new Person();
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		songwriter = gameObject.GetComponent<Person>();
		songwriter.age = UnityEngine.Random.Range(18, 50);
		songwriter.CompleteGeneration();
		Dialog dialog = SongWritingAppearance.Clone();
		string title = "Collab";
		string message = "You have been invited to write a song with " + songwriter.fullName + "\n\n Will you accept?";
		DialogActions buttons = new DialogActions
		{
			{
				"Accept",
				() => AcceptSongWriting(songwriter.fullName)
			},
			{
				"Decline",
				() => DeclineSongWriting(songwriter.fullName)
			}
		};
		string focusButton = "Accept";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool AcceptSongWriting(string writerFullname)
	{
		int num = UnityEngine.Random.Range(0, player.musical * 20000);
		int num2 = UnityEngine.Random.Range(0, num / 3);
		EventHandler.instance.GenericEvent("\nI wrote a song with " + writerFullname + ".", false);
		EventHandler.instance.GenericEvent("\nIt sold " + num.ToString("N0") + " copies, and I made " + num2.ToString("N0") + ".", false);
		player.bankBalance += num2;
		return true;
	}

	private bool DeclineSongWriting(string writerFullname)
	{
		EventHandler.instance.GenericEvent("\nDecided not to collaborate with " + writerFullname + ".", false);
		return true;
	}

	private int GetHitChance()
	{
		int num = 0;
		return (int)((float)You.instance.musical * 0.2f);
	}

	private void TouringEvents()
	{
		switch (UnityEngine.Random.Range(0, 2))
		{
		case 0:
			EventHandler.instance.GenericEvent("\n.", false);
			break;
		}
	}
}
