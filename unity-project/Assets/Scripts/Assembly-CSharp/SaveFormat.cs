using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

[Serializable]
internal class SaveFormat
{
	public YouData youData;

	public List<string> eventList;

	public List<ObituaryEventsHandler.ObituaryEvent> obituaryEventList;

	// Added in the offline rebuild; optional so older saves still load.
	[OptionalField]
	public List<StockHolding> holdings;

	[OptionalField]
	public double bitcoinPrice;

	[OptionalField]
	public List<TimelineEntry> timeline;

	[OptionalField]
	public List<LifeSnapshot> lifeSnapshots;

	[OptionalField]
	public EduRecord education;
}
