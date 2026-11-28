using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class RobStoreOptions : MonoBehaviour
{
	public struct RobbingStores
	{
		public string storeName;

		public int securityLevel;

		public int holdableCash;
	}

	public struct stealableItems
	{
		public string itemName;

		public int minValue;

		public int maxValue;

		public int value;
	}

	[Header("Data")]
	public TextAsset storeTypesXML;

	public TextAsset storeStealableItemsXML;

	[Header("UI - Dialogs")]
	public Dialog entryDialog;

	public Dialog alarmDialog;

	public Dialog hardEntryDialog;

	public Dialog lookingAroundDialog;

	public Dialog whereToHideDialog;

	public Dialog hideConfirmationDialog;

	public Dialog holdUpDialog;

	public Dialog cashGrabDialog;

	[Header("UI")]
	public Dropdown storeTypeDropdown;

	public Dropdown styleTypeDropdown;

	public Image thiefIcon;

	[Header("Variables")]
	public List<stealableItems> storeStealableItems = new List<stealableItems>();

	public List<RobbingStores> _robbingStores = new List<RobbingStores>();

	private RobbingStores storeType;

	private string styleType;

	private bool easyWindowEntry;

	private bool easyDoorEntry;

	private bool alarmInstalled;

	private bool firstTimeEntrance;

	private string[] windowLocation = new string[3] { "front", "back", "side" };

	private string[] doorLocation = new string[3] { "front", "back", "side" };

	private string[] gettingInHardEmotion = new string[2] { "a struggle", "ease" };

	private string[] hidingPlaces = new string[6] { "In a Toilet", "In The Bathroom", "In a Box", "On The Roof", "Behind Them", "In The Staff Room" };

	private void Awake()
	{
		LoadStoreTypes();
		LoadStoreStealableItems();
	}

	private void LoadStoreTypes()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(storeTypesXML.text));
		string xpath = "//storeTypes/storeType";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			RobbingStores item = new RobbingStores
			{
				storeName = firstChild.InnerText,
				securityLevel = int.Parse(nextSibling.InnerText),
				holdableCash = int.Parse(nextSibling2.InnerText)
			};
			_robbingStores.Add(item);
		}
	}

	private void LoadStoreStealableItems()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(storeStealableItemsXML.text));
		string xpath = "//stealableItems/stealableItem";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			stealableItems item = new stealableItems
			{
				itemName = firstChild.InnerText,
				minValue = int.Parse(nextSibling.InnerText),
				maxValue = int.Parse(nextSibling2.InnerText)
			};
			storeStealableItems.Add(item);
		}
	}

	private void OnEnable()
	{
		if (You.instance.gender.Equals("Male"))
		{
			thiefIcon.sprite = You.instance.maleThiefIcon;
		}
		else
		{
			thiefIcon.sprite = You.instance.femaleThiefIcon;
		}
		LoadStoreDropdownOptions();
	}

	private void LoadStoreDropdownOptions()
	{
		storeTypeDropdown.options.Clear();
		for (int i = 0; i < _robbingStores.Count; i++)
		{
			storeTypeDropdown.options.Add(new Dropdown.OptionData
			{
				text = _robbingStores[i].storeName
			});
		}
		storeTypeDropdown.RefreshShownValue();
	}

	public void RobStore()
	{
		easyWindowEntry = false;
		easyDoorEntry = false;
		alarmInstalled = false;
		firstTimeEntrance = true;
		storeType = _robbingStores[storeTypeDropdown.value];
		styleType = styleTypeDropdown.captionText.text.ToLower();
		int num = Random.Range(0, 100);
		int num2 = Random.Range(0, 100);
		int num3 = Random.Range(0, 100);
		string text = string.Empty;
		if (num <= 10)
		{
			easyWindowEntry = true;
			text = text + " You notice the " + windowLocation[Random.Range(0, windowLocation.Length)] + " window is unlocked.";
		}
		if (num2 <= 10)
		{
			easyDoorEntry = true;
			text = text + " You notice the " + doorLocation[Random.Range(0, doorLocation.Length)] + " door is unlocked.";
		}
		if (storeType.securityLevel == 3)
		{
			if (num3 <= 75)
			{
				alarmInstalled = true;
				text = text + " The " + storeType.storeName.ToLower() + " has an alarm installed.";
			}
		}
		else if (num3 <= 30)
		{
			alarmInstalled = true;
			text = text + " The " + storeType.storeName.ToLower() + " has an alarm installed.";
		}
		Dialog dialog = entryDialog.Clone();
		string title = "Gaining Entry";
		string message = "You approach " + GrammarHandler.instance.AorAn(storeType.storeName) + storeType.storeName.ToLower() + "." + text + "\n\n How will you gain entry? ";
		DialogActions buttons = new DialogActions
		{
			{
				"Door",
				() => GainingEntry("door")
			},
			{
				"Window",
				() => GainingEntry("window")
			},
			{
				"Leave",
				Dialog.Close
			}
		};
		string focusButton = "Leave";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GainingEntry(string entrance)
	{
		EventHandler.instance.GenericEvent("\nI attempted to break into a " + storeType.storeName.ToLower() + ".", false);
		if (entrance.Equals("door"))
		{
			if (alarmInstalled)
			{
				if (Random.Range(0, 100) <= 50)
				{
					Alarm();
				}
				else
				{
					GettingInHard(false);
				}
			}
			else if (easyDoorEntry)
			{
				LookingAround();
			}
			else
			{
				GettingInHard(false);
			}
		}
		else if (entrance.Equals("window"))
		{
			if (alarmInstalled)
			{
				if (Random.Range(0, 100) <= 50)
				{
					Alarm();
				}
				else
				{
					GettingInHard(false);
				}
			}
			else if (easyWindowEntry)
			{
				LookingAround();
			}
			else
			{
				GettingInHard(false);
			}
		}
		return true;
	}

	private void Alarm()
	{
		Dialog dialog = alarmDialog.Clone();
		string title = "Gaining Entry";
		string message = "As you attempt to enter the " + storeType.storeName.ToLower() + ", the alarm starts going off.\n\n What will you do? ";
		DialogActions buttons = new DialogActions
		{
			{
				"Continue",
				() => GettingInHard(true)
			},
			{
				"Run",
				Dialog.Close
			}
		};
		string focusButton = "Run";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private void GettingInNotification()
	{
		if (firstTimeEntrance)
		{
			EventHandler.instance.GenericEvent("\nI managed to get into the " + storeType.storeName.ToLower() + ".", false);
			firstTimeEntrance = false;
		}
	}

	private bool GettingInHard(bool alarm)
	{
		if (Random.Range(0, 3) == 0 && alarm)
		{
			EventHandler.instance.GenericEvent("\nThe police have appeared in response to the " + storeType.storeName.ToLower() + " alarm.", false);
			PrisonHandler.instance.Arrested(You.instance, "burglary", "entering a " + storeType.storeName.ToLower());
			MenuHandler.instance.OpenEventsPage();
		}
		else
		{
			Dialog dialog = hardEntryDialog.Clone();
			string title = "Gaining Entry";
			string message = "You managed to enter the " + storeType.storeName.ToLower() + ", with " + gettingInHardEmotion[Random.Range(0, gettingInHardEmotion.Length)] + ".\n\n What will you do? ";
			DialogActions buttons = new DialogActions
			{
				{ "Look Around", LookingAround },
				{
					"Run",
					Dialog.Close
				}
			};
			string focusButton = "Run";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		return true;
	}

	private bool LookingAround()
	{
		GettingInNotification();
		if (Random.Range(0, 3) == 0)
		{
			SomeonesWorking();
		}
		else
		{
			stealableItems itemToSteal = storeStealableItems[Random.Range(0, storeStealableItems.Count)];
			itemToSteal.value = Random.Range(itemToSteal.minValue, itemToSteal.maxValue);
			Dialog dialog = lookingAroundDialog.Clone();
			string title = "Looking Around";
			string message = "You enter the " + storeType.storeName.ToLower() + ", you can see " + itemToSteal.itemName + " worth " + itemToSteal.value.ToString("N0") + ".\n\n What will you do? ";
			DialogActions buttons = new DialogActions
			{
				{
					"Take and Run!",
					() => TakeAndRun(itemToSteal.itemName, itemToSteal.value)
				},
				{ "Keep Looking", LookingAround }
			};
			string focusButton = "Take and Run!";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		return true;
	}

	private bool TakeAndRun(string itemName, int amount)
	{
		EventHandler.instance.GenericEvent("\nI escaped the " + storeType.storeName.ToLower() + " after stealing " + itemName + " (worth " + amount.ToString("N0") + ").", false);
		You.instance.bankBalance += amount;
		if (itemName.Contains("dustbin") && !CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQHw", 100.0, (bool success) =>
			{
			});
		}
		CriminalCareer.instance.CloseHouseRobberyPanel();
		CareerHandler.instance.CloseCriminalDashboard();
		MenuHandler.instance.OpenEventsPage();
		return true;
	}

	private bool SomeonesWorking()
	{
		int num = 0;
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Person>();
		Person _personInStore = gameObject.GetComponent<Person>();
		_personInStore.age = Random.Range(16, 85);
		_personInStore.CompleteGeneration();
		if (storeType.securityLevel == 1)
		{
			num = 5;
		}
		else if (storeType.securityLevel == 2)
		{
			num = 3;
		}
		else if (storeType.securityLevel == 3)
		{
			num = 2;
		}
		if (styleType.Equals("Quiet"))
		{
			num += 3;
		}
		else if (styleType.Equals("Normal"))
		{
			num += 2;
		}
		else if (styleType.Equals("Fast"))
		{
			num++;
		}
		if (Random.Range(0, num) == 0)
		{
			EventHandler.instance.GenericEvent("\nI found someone working in the store!", false);
			GameObject gameObject2 = new GameObject();
			gameObject2.AddComponent<Person>();
			Person _personAsking = gameObject2.GetComponent<Person>();
			_personAsking.age = Random.Range(16, 85);
			_personAsking.CompleteGeneration();
			Dialog dialog = SocialHandler.instance.assaultDialog.Clone();
			string title = "Employee Spotted";
			string message = "Someone is working at the " + storeType.storeName.ToLower() + "!\n\nWhat will do you do?";
			DialogActions buttons = new DialogActions
			{
				{ "Hold Up", HoldUpStore },
				{
					"Assault Them",
					() => SocialHandler.instance.AssaultThem(_personAsking, false)
				},
				{
					"Hide",
					() => HideFromPerson(_personInStore)
				},
				{
					"Run",
					Dialog.Close
				}
			};
			string focusButton = "Assault Them";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		else
		{
			LookingAround();
		}
		return true;
	}

	private bool HideFromPerson(Person _personInHouse)
	{
		EventHandler.instance.GenericEvent("\nI tried to hide.", false);
		string[] uniquePlaces = new string[6];
		for (int i = 0; i < 6; i++)
		{
			uniquePlaces[i] = hidingPlaces[Random.Range(0, hidingPlaces.Length)];
		}
		uniquePlaces.Distinct().ToArray();
		Dialog dialog = whereToHideDialog.Clone();
		string title = "Hide and Seek";
		string message = "You look for a place to hide.\n\n Where will you hide? ";
		DialogActions buttons = new DialogActions
		{
			{
				uniquePlaces[0],
				() => HidingOutcome(uniquePlaces[0].ToLower(), _personInHouse)
			},
			{
				uniquePlaces[1],
				() => HidingOutcome(uniquePlaces[1].ToLower(), _personInHouse)
			},
			{
				uniquePlaces[2],
				() => HidingOutcome(uniquePlaces[2].ToLower(), _personInHouse)
			}
		};
		string focusButton = "Run";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		return true;
	}

	private bool HidingOutcome(string hidingPlace, Person _personInHouse)
	{
		EventHandler.instance.GenericEvent("\nI decided to hide " + hidingPlace + ".", false);
		if (You.instance.fitness >= Random.Range(30, 60))
		{
			EventHandler.instance.GenericEvent("\nI managed to hide " + hidingPlace + ".", false);
			HidingDialogConfirmation(hidingPlace);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI was caught trying to hide " + hidingPlace + ".", false);
			switch (Random.Range(0, 2))
			{
			case 0:
				EventHandler.instance.GenericEvent("\nThe police have appeared in response to them being called.", false);
				PrisonHandler.instance.Arrested(You.instance, "burglary", "entering a property");
				MenuHandler.instance.OpenEventsPage();
				break;
			case 1:
				SocialHandler.instance.BeAssaulted(_personInHouse, false, false);
				break;
			default:
				SocialHandler.instance.BeAssaulted(_personInHouse, false, false);
				break;
			}
		}
		return true;
	}

	private bool HidingDialogConfirmation(string hidingLocation)
	{
		Dialog dialog = hideConfirmationDialog.Clone();
		string title = "Sneak 100";
		string message = "You managed to hide " + hidingLocation + ".\n\n What will you do? ";
		DialogActions buttons = new DialogActions
		{
			{ "Keep Looking", LookingAround },
			{
				"Run",
				Dialog.Close
			}
		};
		string focusButton = "Take and Run!";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		return true;
	}

	private bool HoldUpStore()
	{
		EventHandler.instance.GenericEvent("\nI held up the " + storeType.storeName.ToLower() + ".", false);
		if (Random.Range(0, 3) == 0)
		{
			EventHandler.instance.GenericEvent("\nThe police have appeared in response to the employees pressing the panic button.", false);
			PrisonHandler.instance.Arrested(You.instance, "burglary", "holding up a store");
		}
		else
		{
			Dialog dialog = holdUpDialog.Clone();
			string title = "This Is a Stick Up...";
			string message = "You held up the " + storeType.storeName.ToLower() + ".\n\n What will you do? ";
			DialogActions buttons = new DialogActions
			{
				{ "Grab Cash", HoldUpCashGrab },
				{
					"Run",
					Dialog.Close
				}
			};
			string focusButton = "Grab Cash";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		return true;
	}

	private bool HoldUpCashGrab()
	{
		if (Random.Range(0, 3) == 0)
		{
			EventHandler.instance.GenericEvent("\nThe police have appeared in response to the employees pressing the panic button.", false);
			PrisonHandler.instance.Arrested(You.instance, "burglary", "holding up a store");
		}
		else
		{
			int num = Random.Range(50, storeType.holdableCash);
			You.instance.bankBalance += num;
			Dialog dialog = cashGrabDialog.Clone();
			string title = "$$$";
			string message = "The employee gave you " + num + " from the the " + storeType.storeName.ToLower() + "'s safe.\n\n What will you do? ";
			DialogActions buttons = new DialogActions
			{
				{ "Look Around", LookingAround },
				{
					"Run",
					Dialog.Close
				}
			};
			string focusButton = "Grab Cash";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
		return true;
	}
}
