using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class RobPropertyOptions : MonoBehaviour
{
	public struct RobbingProperties
	{
		public string propertyName;

		public int securityLevel;
	}

	public struct stealableItems
	{
		public string itemName;

		public int minValue;

		public int maxValue;

		public int value;
	}

	public static RobPropertyOptions instance;

	[Header("Data")]
	public TextAsset propertyTypesXML;

	public TextAsset propertyStealableItemsXML;

	[Header("UI - Dialogs")]
	public Dialog entryDialog;

	public Dialog alarmDialog;

	public Dialog hardEntryDialog;

	public Dialog lookingAroundDialog;

	public Dialog whereToHideDialog;

	public Dialog hideConfirmationDialog;

	public Dialog carStealDialog;

	[Header("UI")]
	public Dropdown propertyTypeDropdown;

	public Dropdown styleTypeDropdown;

	public Image thiefIcon;

	[Header("Variables")]
	public List<stealableItems> propertyStealableItems = new List<stealableItems>();

	public List<RobbingProperties> _robbingProperties = new List<RobbingProperties>();

	private RobbingProperties propertyType;

	private string styleType;

	private string[] windowLocation = new string[5] { "front", "back", "side", "kitchen", "upstairs" };

	private string[] doorLocation = new string[3] { "front", "back", "side" };

	private string[] gettingInHardEmotion = new string[2] { "a struggle", "ease" };

	private string[] hidingPlaces = new string[15]
	{
		"Under The Bed", "In a Garage", "In a Cupboard", "Under The Rug", "Behind The Couch", "In a Toilet", "In The Bathroom", "In a Box", "In The Bedroom", "In The Fridge",
		"On The Roof", "Under The Table", "Behind a Curtain", "Behind Them", "Under The Carpet"
	};

	private bool easyWindowEntry;

	private bool easyDoorEntry;

	private bool easyOnHoliday;

	private bool alarmInstalled;

	private bool firstTimeEntrance;

	private void Awake()
	{
		instance = this;
		LoadPropertyTypes();
		LoadPropertyStealableItems();
	}

	private void LoadPropertyTypes()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(propertyTypesXML.text));
		string xpath = "//propertyTypes/propertyType";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			RobbingProperties item = new RobbingProperties
			{
				propertyName = firstChild.InnerText,
				securityLevel = int.Parse(nextSibling.InnerText)
			};
			_robbingProperties.Add(item);
		}
	}

	private void LoadPropertyStealableItems()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(propertyStealableItemsXML.text));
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
			propertyStealableItems.Add(item);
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
		LoadPropertyDropdownOptions();
	}

	private void LoadPropertyDropdownOptions()
	{
		propertyTypeDropdown.options.Clear();
		for (int i = 0; i < _robbingProperties.Count; i++)
		{
			propertyTypeDropdown.options.Add(new Dropdown.OptionData
			{
				text = _robbingProperties[i].propertyName
			});
		}
		propertyTypeDropdown.RefreshShownValue();
	}

	public void RobProperty()
	{
		if (Random.Range(0, 3) == 0)
		{
			SeeStolenCar();
		}
		else
		{
			GettingEntry();
		}
	}

	private bool ReenterProperty()
	{
		GettingEntry();
		return true;
	}

	private void GettingEntry()
	{
		easyWindowEntry = false;
		easyDoorEntry = false;
		easyOnHoliday = false;
		alarmInstalled = false;
		firstTimeEntrance = true;
		propertyType = _robbingProperties[propertyTypeDropdown.value];
		styleType = styleTypeDropdown.captionText.text.ToLower();
		int num = Random.Range(0, 100);
		int num2 = Random.Range(0, 100);
		int num3 = Random.Range(0, 100);
		int num4 = Random.Range(0, 100);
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
		if (num3 <= 5)
		{
			easyOnHoliday = true;
			text += " The owners appear to be on holiday.";
		}
		if (propertyType.propertyName.Equals("mansion"))
		{
			if (num4 <= 75)
			{
				alarmInstalled = true;
				text += " The property has an alarm installed.";
			}
		}
		else if (num4 <= 30)
		{
			alarmInstalled = true;
			text += " The property has an alarm installed.";
		}
		Dialog dialog = entryDialog.Clone();
		string title = "Gaining Entry";
		string message = "You approach " + GrammarHandler.instance.AorAn(propertyType.propertyName) + propertyType.propertyName.ToLower() + "." + text + "\n\n How will you gain entry? ";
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
		EventHandler.instance.GenericEvent("\nI attempted to break into a property.", false);
		if (entrance.Equals("door"))
		{
			if (alarmInstalled)
			{
				if (Random.Range(0, 100) <= 25)
				{
					Alarm();
				}
				else
				{
					GettingInHard(false);
				}
			}
			else if (easyOnHoliday)
			{
				LookingAround();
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
				if (Random.Range(0, 100) <= 25)
				{
					Alarm();
				}
				else
				{
					GettingInHard(false);
				}
			}
			else if (easyOnHoliday)
			{
				LookingAround();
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
		string message = "As you attempt to enter the " + propertyType.propertyName.ToLower() + ", the alarm starts going off.\n\n What will you do? ";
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
			EventHandler.instance.GenericEvent("\nI managed to get into the " + propertyType.propertyName.ToLower() + ".", false);
			firstTimeEntrance = false;
		}
	}

	private bool GettingInHard(bool alarm)
	{
		if (Random.Range(0, 3) == 0 && alarm)
		{
			EventHandler.instance.GenericEvent("\nThe police have appeared in response to the property alarm.", false);
			PrisonHandler.instance.Arrested(You.instance, "burglary", "entering a property");
			MenuHandler.instance.OpenEventsPage();
		}
		else
		{
			Dialog dialog = hardEntryDialog.Clone();
			string title = "Gaining Entry";
			string message = "You managed to enter the property, with " + gettingInHardEmotion[Random.Range(0, gettingInHardEmotion.Length)] + ".\n\n What will you do? ";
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
			SomeonesHome();
		}
		else
		{
			stealableItems itemToSteal = propertyStealableItems[Random.Range(0, propertyStealableItems.Count)];
			itemToSteal.value = Random.Range(itemToSteal.minValue, itemToSteal.maxValue);
			Dialog dialog = lookingAroundDialog.Clone();
			string title = "Looking Around";
			string message = "You enter the property, you can see " + itemToSteal.itemName + " worth " + itemToSteal.value.ToString("N0") + ".\n\n What will you do? ";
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
		EventHandler.instance.GenericEvent("\nI escaped the property after stealing " + itemName + " (worth " + amount.ToString("N0") + ").", false);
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

	private bool SomeonesHome()
	{
		int num = 0;
		if (propertyType.securityLevel == 1)
		{
			num = 5;
		}
		else if (propertyType.securityLevel == 2)
		{
			num = 3;
		}
		else if (propertyType.securityLevel == 3)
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
		if (!easyOnHoliday)
		{
			if (Random.Range(0, num) == 0)
			{
				EventHandler.instance.GenericEvent("\nI found someone in the property!", false);
				GameObject gameObject = new GameObject();
				gameObject.AddComponent<Person>();
				Person _personInHouse = gameObject.GetComponent<Person>();
				_personInHouse.age = Random.Range(16, 85);
				_personInHouse.CompleteGeneration();
				Dialog dialog = SocialHandler.instance.assaultDialog.Clone();
				string title = "They're Home";
				string message = "Someone is home!\n\nWhat will do you do?";
				DialogActions buttons = new DialogActions
				{
					{
						"Assault Them",
						() => SocialHandler.instance.AssaultThem(_personInHouse, false)
					},
					{
						"Hide",
						() => HideFromPerson(_personInHouse)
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
		}
		else
		{
			LookingAround();
		}
		return true;
	}

	private bool HideFromPerson(Person _personInHouse)
	{
		EventHandler.instance.GenericEvent("\nI decided to hide.", false);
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
		EventHandler.instance.GenericEvent("\nI tried to hide " + hidingPlace + ".", false);
		if (You.instance.fitness >= Random.Range(30, 60))
		{
			EventHandler.instance.GenericEvent("\nI managed to hide " + hidingPlace + ".", false);
			HidingDialogConfirmation(hidingPlace);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI was caught trying to hide " + hidingPlace + ".", false);
			int num = Random.Range(0, 3);
			if (num == 0)
			{
				EventHandler.instance.GenericEvent("\nThe police have appeared in response to them being called.", false);
				PrisonHandler.instance.Arrested(You.instance, "burglary", "entering a property");
				MenuHandler.instance.OpenEventsPage();
			}
			else if (num == 1)
			{
				SocialHandler.instance.BeAssaulted(_personInHouse, false, false);
			}
			else if (num == 2 && You.instance.houses.Count > 0)
			{
				SocialHandler.instance.Burglary();
			}
			else
			{
				SocialHandler.instance.BeAssaulted(_personInHouse, false, false);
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

	private bool SeeStolenCar()
	{
		CarHandler.Car propertyCar = new CarHandler.Car();
		propertyCar = CarHandler.instance.cars[Random.Range(0, CarHandler.instance.cars.Count)];
		propertyCar.stolen = true;
		Dialog dialog = carStealDialog.Clone();
		string title = "Nice Whip";
		string message = "You see a " + propertyCar.name + " parked outside the " + propertyType.propertyName + ".\n\n What will you do? ";
		DialogActions buttons = new DialogActions
		{
			{
				"Steal",
				() => StealCar(propertyCar)
			},
			{ "Go Inside", ReenterProperty },
			{
				"Run",
				Dialog.Close
			}
		};
		string focusButton = "Steal";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		return true;
	}

	private bool StealCar(CarHandler.Car propertyCar)
	{
		if (Random.Range(0, 3) == 0)
		{
			EventHandler.instance.GenericEvent("\nThe police pulled me over whilst driving the stolen " + propertyCar.name + ".", false);
			PrisonHandler.instance.Arrested(You.instance, "car theft", "driving a stolen vehicle");
			MenuHandler.instance.OpenEventsPage();
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI managed to steal the " + propertyCar.name + ".", false);
			You.instance.cars.Add(propertyCar);
			MenuHandler.instance.OpenEventsPage();
		}
		return true;
	}
}
