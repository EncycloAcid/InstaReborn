using System;
using System.Collections.Generic;
using UnityEngine;

// On-device achievements and personal records. Google Play Games was removed in the offline build,
// so every Social.ReportProgress / Social.ReportScore call in the game now comes here instead
// (same signatures). Unlocks and best scores are kept in PlayerPrefs, so they survive new lives,
// app restarts and updates signed with the same key.
public static class LocalAchievements
{
	public sealed class Def
	{
		public readonly string Id;
		public readonly string Title;
		public readonly string Description;

		public Def(string id, string title, string description)
		{
			Id = id;
			Title = title;
			Description = description;
		}
	}

	public enum RecordFormat { Number, Years }

	public sealed class RecordDef
	{
		public readonly string Id;
		public readonly string Title;
		public readonly RecordFormat Format;

		public RecordDef(string id, string title, RecordFormat format)
		{
			Id = id;
			Title = title;
			Format = format;
		}
	}

	// IDs are the original Play Games ones (GPGSIds), so the game's call sites work unchanged.
	public static readonly Def[] Achievements =
	{
		new Def(GPGSIds.achievement_job_seeker, "Job Seeker", "Get your first job."),
		new Def(GPGSIds.achievement_first_love, "First Love", "Start a relationship."),
		new Def(GPGSIds.achievement_happily_ever_after, "Happily Ever After", "Get married."),
		new Def(GPGSIds.achievement_say_goodbye_to_sleep, "Say Goodbye to Sleep", "Have a baby."),
		new Def(GPGSIds.achievement_know_it_all, "Know It All", "Graduate with a degree."),
		new Def(GPGSIds.achievement_fresh_ride, "Fresh Ride", "Buy a car."),
		new Def(GPGSIds.achievement_property_ladder, "Property Ladder", "Buy your first home."),
		new Def(GPGSIds.achievement_slumlord, "Slumlord", "Own 5 properties at once."),
		new Def(GPGSIds.achievement_every_little_helps, "Every Little Helps", "Get a pay rise at work."),
		new Def(GPGSIds.achievement_instcoffee, "InstCoffee", "Get a job at InstCoffee."),
		new Def(GPGSIds.achievement_big_dog, "Big Dog", "Become a CEO."),
		new Def(GPGSIds.achievement_a_small_loan, "A Small Loan", "Become a millionaire."),
		new Def(GPGSIds.achievement_never_work_again, "Never Work Again", "Win the lottery."),
		new Def(GPGSIds.achievement_popcorn, "Popcorn", "See a film at the cinema."),
		new Def(GPGSIds.achievement_titanic, "Titanic", "Be on a cruise ship that sinks."),
		new Def(GPGSIds.achievement_perfect, "Perfect", "Max out every stat at the same time."),
		new Def(GPGSIds.achievement_100, "100", "Live to 100."),
		new Def(GPGSIds.achievement_the_grind, "The Grind", "Live a whole life."),
		new Def(GPGSIds.achievement_childrent, "Outlived Them All", "Outlive all of your children."),
		new Def(GPGSIds.achievement_fight_club, "Fight Club", "Get into 5 fights."),
		new Def(GPGSIds.achievement_stand_your_ground, "Stand Your Ground", "Overpower a burglar."),
		new Def(GPGSIds.achievement_narco, "Narco", "Take drugs."),
		new Def(GPGSIds.achievement_antisherlock, "AntiSherlock", "Tamper with a crime scene."),
		new Def(GPGSIds.achievement_taking_out_the_trash, "Taking Out the Trash", "Steal a dustbin."),
		new Def(GPGSIds.achievement_doing_the_time, "Doing the Time", "Serve a full prison sentence."),
		new Def(GPGSIds.achievement_independence_day, "Independence Day", "Get vaporised in a UFO attack."),
		new Def(GPGSIds.achievement_not_so_inst, "Not So Inst", "Save your game."),
	};

	// The old leaderboards, now personal bests.
	public static readonly RecordDef[] Records =
	{
		new RecordDef(GPGSIds.leaderboard_oldest_age, "Oldest age reached", RecordFormat.Years),
		new RecordDef(GPGSIds.leaderboard_wealthiest_person, "Highest net worth", RecordFormat.Number),
		new RecordDef(GPGSIds.leaderboard_biggest_lottery_win, "Biggest lottery win", RecordFormat.Number),
		new RecordDef(GPGSIds.leaderboard_most_records_sold_for_1_release, "Most records sold (one release)", RecordFormat.Number),
		new RecordDef(GPGSIds.leaderboard_longest_prison_sentence, "Longest prison sentence", RecordFormat.Years),
	};

	private const string UnlockKey = "LocalAch.";
	private const string RecordKey = "LocalRec.";

	private static Dictionary<string, Def> byId;

	public static void ReportProgress(string achievementId, double progress, Action<bool> callback)
	{
		bool ok = !string.IsNullOrEmpty(achievementId);
		if (ok && progress >= 100.0 && !IsUnlocked(achievementId))
		{
			PlayerPrefs.SetString(UnlockKey + achievementId, DateTime.UtcNow.Ticks.ToString());
			PlayerPrefs.Save();
			Def def = Find(achievementId);
			if (def != null)
			{
				AchievementsPage.Toast(def.Title);
			}
		}
		if (callback != null)
		{
			callback(ok);
		}
	}

	public static void ReportScore(long score, string board, Action<bool> callback)
	{
		bool ok = !string.IsNullOrEmpty(board);
		long best;
		if (ok && (!TryGetRecord(board, out best) || score > best))
		{
			PlayerPrefs.SetString(RecordKey + board, score.ToString());
			PlayerPrefs.Save();
		}
		if (callback != null)
		{
			callback(ok);
		}
	}

	public static Def Find(string id)
	{
		if (byId == null)
		{
			byId = new Dictionary<string, Def>();
			foreach (Def d in Achievements)
			{
				byId[d.Id] = d;
			}
		}
		Def def;
		return byId.TryGetValue(id, out def) ? def : null;
	}

	public static bool IsUnlocked(string id)
	{
		return PlayerPrefs.HasKey(UnlockKey + id);
	}

	public static bool TryGetUnlockTime(string id, out DateTime local)
	{
		long ticks;
		if (long.TryParse(PlayerPrefs.GetString(UnlockKey + id, ""), out ticks) && ticks > 0)
		{
			local = new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
			return true;
		}
		local = default(DateTime);
		return false;
	}

	public static bool TryGetRecord(string id, out long value)
	{
		return long.TryParse(PlayerPrefs.GetString(RecordKey + id, ""), out value);
	}

	public static int UnlockedCount()
	{
		int n = 0;
		foreach (Def d in Achievements)
		{
			if (IsUnlocked(d.Id)) n++;
		}
		return n;
	}

	public static string FormatRecord(RecordDef record, long value)
	{
		return record.Format == RecordFormat.Years ? value + (value == 1 ? " year" : " years") : value.ToString("N0");
	}
}
