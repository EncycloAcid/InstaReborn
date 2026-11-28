using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

[Serializable]
public class TimelineEntry
{
	public int age;
	public int year;
	public string text;
}

[Serializable]
public class LifeSnapshot
{
	public int age;
	public int year;
	public int happiness;
	public int health;
	public long netWorth;
}

// Records the life as it happens, for the Life Timeline page: every events-log line tagged with the
// age and year it happened, plus a yearly snapshot of happiness, health and net worth for the charts.
// Kept separately from the events log (which is stored as big text blocks) and saved with the game.
public static class LifeTimeline
{
	public static List<TimelineEntry> Entries = new List<TimelineEntry>();
	public static List<LifeSnapshot> Snapshots = new List<LifeSnapshot>();

	private static readonly Regex Tags = new Regex("<.*?>");

	// A new life (scene load).
	public static void Reset()
	{
		Entries = new List<TimelineEntry>();
		Snapshots = new List<LifeSnapshot>();
	}

	public static void Load(List<TimelineEntry> entries, List<LifeSnapshot> snapshots)
	{
		Entries = entries ?? new List<TimelineEntry>();
		Snapshots = snapshots ?? new List<LifeSnapshot>();
	}

	public static void Record(string message)
	{
		if (string.IsNullOrEmpty(message) || You.instance == null || YearHandler.instance == null)
		{
			return;
		}
		string text = Tags.Replace(message, string.Empty).Trim();
		if (text.Length == 0)
		{
			return;
		}
		Entries.Add(new TimelineEntry { age = You.instance.age, year = YearHandler.instance.currentYear, text = text });
	}

	public static void Snapshot()
	{
		You p = You.instance;
		if (p == null || YearHandler.instance == null)
		{
			return;
		}
		if (Snapshots.Count > 0 && Snapshots[Snapshots.Count - 1].age == p.age)
		{
			Snapshots.RemoveAt(Snapshots.Count - 1);
		}
		Snapshots.Add(new LifeSnapshot
		{
			age = p.age,
			year = YearHandler.instance.currentYear,
			happiness = p.happiness,
			health = p.health,
			netWorth = p.netWorth
		});
	}
}
