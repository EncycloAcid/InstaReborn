using UnityEngine;

// Career progression for the modern jobs in jobs.txt. Listed ("normal") jobs never get the game's
// corporate promotions, so these jobs climb their own ladders instead: after a couple of years in a
// role there's a yearly chance to move up, helped by the stat that suits the work. Creator-type jobs
// also have income that swings year to year and can go viral.
public static class ModernCareers
{
	private sealed class Ladder
	{
		public readonly string[] Titles;
		public readonly float Raise;       // salary multiplier per step
		public readonly bool Creator;      // income swings, followers, going viral
		public readonly int Stat;          // 0 intelligence, 1 social

		public Ladder(float raise, bool creator, int stat, params string[] titles)
		{
			Titles = titles;
			Raise = raise;
			Creator = creator;
			Stat = stat;
		}
	}

	private const int Intelligence = 0;
	private const int Social = 1;

	private static readonly Ladder[] Ladders =
	{
		new Ladder(1.3f, false, Intelligence, "Software Developer", "Senior Software Developer", "Lead Software Developer", "Principal Engineer"),
		new Ladder(1.3f, false, Intelligence, "AI Engineer", "Senior AI Engineer", "AI Research Lead"),
		new Ladder(1.25f, false, Intelligence, "Data Scientist", "Senior Data Scientist", "Head of Data"),
		new Ladder(1.25f, false, Intelligence, "Cybersecurity Analyst", "Senior Security Analyst", "Head of Security"),
		new Ladder(1.25f, false, Intelligence, "Blockchain Developer", "Senior Blockchain Developer"),
		new Ladder(1.25f, false, Social, "UX Designer", "Senior UX Designer", "Design Lead"),
		new Ladder(1.25f, false, Social, "Social Media Manager", "Head of Social Media"),
		new Ladder(1.2f, false, Intelligence, "EV Technician", "Senior EV Technician"),
		new Ladder(2f, true, Social, "Streamer", "Partnered Streamer", "Top Streamer"),
		new Ladder(1.8f, true, Social, "Content Creator", "Full-Time Creator", "Influencer"),
		new Ladder(2f, true, Intelligence, "Esports Player", "Pro Esports Player", "Esports Champion"),
	};

	public static void YearlyCheck(You player)
	{
		if (player == null || player.unemployed || player.currentJob.jobTitle == null)
		{
			return;
		}
		int step;
		Ladder ladder = Find(player.currentJob.jobTitle, out step);
		if (ladder == null)
		{
			return;
		}
		if (ladder.Creator)
		{
			CreatorYear(player);
		}
		if (step >= ladder.Titles.Length - 1 || player.currentJob.timeInRole < 2)
		{
			return;
		}
		int stat = ladder.Stat == Social ? player.social : player.intelligence;
		int chance = 12 + Mathf.Clamp(stat, 0, 100) / 5; // 12-32% a year
		if (Random.Range(0, 100) >= chance)
		{
			return;
		}
		int raisePercent = Mathf.RoundToInt((ladder.Raise - 1f) * 100f);
		player.currentJob.jobTitle = ladder.Titles[step + 1];
		player.currentJob.annualSalary = Mathf.RoundToInt(player.currentJob.annualSalary * ladder.Raise);
		player.currentJob.timeInRole = 0;
		player.happiness = Mathf.Min(100, player.happiness + 10);
		EventHandler.instance.GeneralAlert("Nice One", "You are now " + GrammarHandler.instance.AorAn(player.currentJob.jobTitle) + player.currentJob.jobTitle + "!");
		EventHandler.instance.GenericEvent("\nI have been promoted to " + player.currentJob.jobTitle + ", with a payrise of " + raisePercent + "%.", false);
	}

	private static void CreatorYear(You player)
	{
		// Audience grows every year; income follows it up and down.
		long growth = Random.Range(50, 500) * (1 + player.social / 20);
		player.socialMediaFollowers += growth;
		float swing = Random.Range(0.85f, 1.25f);
		player.currentJob.annualSalary = Mathf.Max(1000, Mathf.RoundToInt(player.currentJob.annualSalary * swing));
		if (Random.Range(0, 100) < 5)
		{
			long viral = Random.Range(10000, 250000);
			player.socialMediaFollowers += viral;
			player.currentJob.annualSalary += Mathf.RoundToInt(player.currentJob.annualSalary * 0.5f);
			player.happiness = Mathf.Min(100, player.happiness + 15);
			EventHandler.instance.GenericEvent("\nOne of my videos went viral, bringing me " + viral.ToString("N0") + " new followers.", false);
		}
	}

	private static Ladder Find(string title, out int step)
	{
		foreach (Ladder ladder in Ladders)
		{
			for (int i = 0; i < ladder.Titles.Length; i++)
			{
				if (ladder.Titles[i] == title)
				{
					step = i;
					return ladder;
				}
			}
		}
		step = -1;
		return null;
	}
}
