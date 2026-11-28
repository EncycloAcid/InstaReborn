using System.Collections.Generic;
using System.Linq;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class EventHandler : MonoBehaviour
{
	public Dialog dialogBox;

	public static EventHandler instance;

	public You player;

	public Text events;

	private ScrollRect eventsScroll;

	public EventsLogMonitor eventsMonitor;

	private SettingsHandler settingsH;

	private ColourSchemeManager cs;

	public string eventsTextColour;

	public List<string> eventLog = new List<string>();

	public List<GameObject> EventLogTextObjects = new List<GameObject>();

	private Vector2 storedEventVelocity;

	public GameObject textTemplate;

	public int section;

	public GameObject listPaddingObject;

	public void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		events = GameObject.FindGameObjectWithTag("EventsLog").GetComponent<Text>();
		eventsScroll = GameObject.Find("EventsLogScrollView2").GetComponent<ScrollRect>();
		cs = GameObject.Find("Handlers").GetComponent<ColourSchemeManager>();
		eventsTextColour = ColourSchemeManager.colorToHex(cs.colourSchemes.Find((ColourSchemeManager.ColourScheme x) => x.schemeName.Contains(M3Palette.ResolveAuto(PlayerPrefs.GetString("Colour Scheme"))))._text);
		settingsH = GameObject.Find("Handlers").GetComponent<SettingsHandler>();
		eventLog.Clear();
		MoveEventsLogPaddingToBottom();
	}

	private void OnEnable()
	{
		Canvas.ForceUpdateCanvases();
		eventsScroll.velocity += storedEventVelocity;
		Canvas.ForceUpdateCanvases();
	}

	public void AgeHeader(string eventMessage, string age)
	{
		GameObject gameObject = EventLogTextObjects.Where((GameObject obj) => obj.name == "Page " + section).SingleOrDefault();
		if (gameObject != null && gameObject.GetComponentInChildren<Text>().text.Length >= 2900)
		{
			section++;
		}
		GameObject gameObject2 = EventLogTextObjects.Where((GameObject obj) => obj.name == "Page " + section).SingleOrDefault();
		if (gameObject2 != null)
		{
			gameObject2.GetComponent<Text>().text += eventMessage;
		}
		else
		{
			GameObject gameObject3 = Object.Instantiate(textTemplate);
			gameObject3.name = "Page " + section;
			gameObject3.GetComponent<Text>().text = eventMessage;
			gameObject3.transform.SetParent(events.transform);
			gameObject3.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			EventLogTextObjects.Add(gameObject3);
			MoveEventsLogPaddingToBottom();
		}
		Canvas.ForceUpdateCanvases();
		eventsScroll.velocity += new Vector2(0f, settingsH.eventsLogSpeed.value);
		Canvas.ForceUpdateCanvases();
		M3EventsFeed.Changed(false);
	}

	public void GenericEvent(string eventMessage, bool birth)
	{
		LifeTimeline.Record(eventMessage);
		GameObject gameObject = EventLogTextObjects.Where((GameObject obj) => obj.name == "Page " + section).SingleOrDefault();
		if (gameObject != null && gameObject.GetComponentInChildren<Text>().text.Length >= 2900)
		{
			section++;
		}
		GameObject gameObject2 = EventLogTextObjects.Where((GameObject obj) => obj.name == "Page " + section).SingleOrDefault();
		if (gameObject2 != null)
		{
			Text component = gameObject2.GetComponent<Text>();
			string text = component.text;
			component.text = text + "\n<color=#" + eventsTextColour + ">" + eventMessage + "</color>";
		}
		else
		{
			GameObject gameObject3 = Object.Instantiate(textTemplate);
			gameObject3.name = "Page " + section;
			gameObject3.GetComponent<Text>().text = "\n<color=#" + eventsTextColour + ">" + eventMessage + "</color>";
			gameObject3.transform.SetParent(events.transform);
			gameObject3.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			EventLogTextObjects.Add(gameObject3);
			MoveEventsLogPaddingToBottom();
		}
		instance.AddEventToArray(eventMessage.TrimStart());
		M3EventsFeed.Changed(false);
		if (!birth)
		{
			if (eventsScroll.enabled)
			{
				Canvas.ForceUpdateCanvases();
				eventsScroll.velocity += new Vector2(0f, settingsH.eventsLogSpeed.value);
				Canvas.ForceUpdateCanvases();
			}
			else
			{
				storedEventVelocity += new Vector2(0f, settingsH.eventsLogSpeed.value);
			}
		}
	}

	private void MoveEventsLogPaddingToBottom()
	{
		listPaddingObject.transform.SetAsLastSibling();
	}

	public void GeneralAlert(string title, string msg)
	{
		Dialog dialog = dialogBox.Clone();
		DialogActions buttons = new DialogActions { 
		{
			"Okay",
			Dialog.Close
		} };
		string focusButton = "Okay";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, msg, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void AddEventToArray(string eventMessage)
	{
		eventLog.Add(eventMessage);
	}

	public void TweetAlert(string title, string msg, string twittermsg)
	{
		Dialog dialog = dialogBox.Clone();
		DialogActions buttons = new DialogActions
		{
			{
				"Okay",
				Dialog.Close
			},
			{
				"Share",
				() => sendTweet(twittermsg)
			}
		};
		string focusButton = "Okay";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, msg, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void ClearEventsLog()
	{
		for (int i = 0; i < EventLogTextObjects.Count; i++)
		{
			Object.Destroy(EventLogTextObjects[i]);
		}
		EventLogTextObjects.Clear();
		section = 0;
		events.gameObject.GetComponent<RectTransform>().offsetMax = new Vector2(events.gameObject.GetComponent<RectTransform>().offsetMax.x, 0f);
		M3EventsFeed.Changed(true);
		MenuHandler.instance.OpenEventsPage();
	}

	private bool sendTweet(string twittermsg)
	{
		PlatformHandler.Share("InstLife", twittermsg);
		return true;
	}

	public List<string> SaveEventLog()
	{
		List<string> list = new List<string>();
		foreach (GameObject eventLogTextObject in EventLogTextObjects)
		{
			list.Add(eventLogTextObject.GetComponent<Text>().text);
		}
		return list;
	}

	public void LoadEventLog(List<string> eventList)
	{
		for (int i = 0; i < EventLogTextObjects.Count; i++)
		{
			Object.Destroy(EventLogTextObjects[i]);
		}
		EventLogTextObjects.Clear();
		int num = 0;
		foreach (string @event in eventList)
		{
			GameObject gameObject = Object.Instantiate(textTemplate);
			gameObject.name = "Page " + num;
			gameObject.GetComponent<Text>().text = @event;
			gameObject.transform.SetParent(events.transform);
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			EventLogTextObjects.Add(gameObject);
			num++;
		}
		section = num - 1;
		M3EventsFeed.Changed(true);
	}
}
