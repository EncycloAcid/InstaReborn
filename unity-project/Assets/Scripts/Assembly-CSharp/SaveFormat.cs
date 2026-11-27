using System;
using System.Collections.Generic;

[Serializable]
internal class SaveFormat
{
	public YouData youData;

	public List<string> eventList;

	public List<ObituaryEventsHandler.ObituaryEvent> obituaryEventList;
}
