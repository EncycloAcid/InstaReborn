using System;
using System.Collections.Generic;
using UnityEngine;

public class ObituaryEventsHandler : MonoBehaviour
{
	[Serializable]
	public class ObituaryEvent
	{
		public string EventDescription;

		public int yearOccurance;
	}

	public static ObituaryEventsHandler instance;

	[SerializeField]
	public List<ObituaryEvent> obituaryEvents = new List<ObituaryEvent>();

	private void Awake()
	{
		instance = this;
	}

	public void LoadObituaryEvents(List<ObituaryEvent> _obituaryEvents)
	{
		obituaryEvents.Clear();
		obituaryEvents = _obituaryEvents;
	}
}
