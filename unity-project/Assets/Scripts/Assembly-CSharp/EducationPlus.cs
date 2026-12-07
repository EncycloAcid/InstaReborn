using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;

// Education overhaul (offline rebuild): a report card every school year, a GPA that feeds the final
// qualifications and job interviews, exams you prepare for, scholarships, student loans, and trade
// schools / apprenticeships as an alternative to college and university.

[Serializable]
public class EduYear
{
	public int age;
	public int year;
	public string stage;   // School, College, University, Trade School
	public int score;      // 0..100
}

[Serializable]
public class EduRecord
{
	public List<EduYear> years = new List<EduYear>();
	public int examBonus;               // applied to next year's score (exam preparation)
	public string examStage = "";

	public int scholarship;             // % of university fees covered for the current degree
	public bool studentLoan;            // current degree's fees are paid by a student loan
	public long loanBalance;
	public int loanYears;               // years since the first repayment year (written off at 30)

	public string program = "";         // trade in training ("" = none)
	public string programType = "";     // "Trade School" or "Apprenticeship"
	public int programYearsLeft;
	public List<string> certificates = new List<string>();
}

public static class EducationPlus
{
	public const string TradeSchool = "Trade School";
	public const string Apprenticeship = "Apprenticeship";
	public const int MinTradeAge = 16;

	public sealed class Trade
	{
		public readonly string Name;        // certificate name, e.g. "Electrical"
		public readonly string Apprentice;  // apprentice job title
		public readonly string Qualified;   // job title once qualified
		public readonly int BaseWage;       // apprentice wage (2018 money)
		public readonly int QualifiedWage;  // starting wage once qualified (2018 money)
		public readonly int SchoolFee;      // trade school fee per year (2018 money)
		public readonly string[] JobWords;  // job titles this certificate qualifies for
		public readonly string Icon;

		public Trade(string name, string apprentice, string qualified, int wage, int qualifiedWage, int fee, string icon, params string[] jobWords)
		{
			Name = name;
			Apprentice = apprentice;
			Qualified = qualified;
			BaseWage = wage;
			QualifiedWage = qualifiedWage;
			SchoolFee = fee;
			Icon = icon;
			JobWords = jobWords;
		}
	}

	public static readonly Trade[] Trades =
	{
		new Trade("Electrical", "Apprentice Electrician", "Licensed Electrician", 13000, 32000, 4200, "", "Electrician"),
		new Trade("Plumbing", "Apprentice Plumber", "Licensed Plumber", 12500, 30000, 4000, "", "Plumber", "Gas Engineer"),
		new Trade("Carpentry", "Apprentice Carpenter", "Master Carpenter", 12000, 28000, 3800, "", "Carpenter", "Joiner"),
		new Trade("Automotive", "Apprentice Mechanic", "Auto Mechanic", 12000, 27000, 4500, "", "Mechanic", "EV Technician"),
		new Trade("Welding", "Apprentice Welder", "Certified Welder", 12500, 29000, 3900, "", "Welder"),
		new Trade("Culinary", "Apprentice Chef", "Sous Chef", 11000, 26000, 5200, "", "Chef"),
		new Trade("Hairdressing", "Apprentice Hairdresser", "Hair Stylist", 10500, 23000, 3500, "", "Hairdresser", "Hair Stylist", "Barber"),
	};

	public static EduRecord Data { get; private set; } = new EduRecord();

	public static void Reset()
	{
		Data = new EduRecord();
	}

	public static void Load(EduRecord saved)
	{
		Data = saved ?? new EduRecord();
		if (Data.years == null) Data.years = new List<EduYear>();
		if (Data.certificates == null) Data.certificates = new List<string>();
		if (Data.program == null) Data.program = "";
		if (Data.programType == null) Data.programType = "";
		if (Data.examStage == null) Data.examStage = "";
	}

	// ---- Grades ----

	public static string Letter(int score)
	{
		if (score >= 90) return "A*";
		if (score >= 80) return "A";
		if (score >= 70) return "B";
		if (score >= 58) return "C";
		if (score >= 45) return "D";
		if (score >= 33) return "E";
		return "F";
	}

	public static float Points(int score)
	{
		// A*/A 4.0, B 3.0, C 2.0, D 1.0, E/F 0, with a little in between for smoother GPAs.
		if (score >= 80) return 4f;
		if (score >= 45) return Mathf.Clamp(1f + (score - 45) / 11.7f, 1f, 4f);
		return Mathf.Clamp((score - 33) / 12f, 0f, 1f);
	}

	public static bool HasRecord(string stage = null)
	{
		foreach (EduYear y in Data.years)
		{
			if (stage == null || y.stage == stage) return true;
		}
		return false;
	}

	// Grade point average over a stage (or everything when stage is null). Without any reports
	// (older saves) it's estimated from intelligence.
	public static float Gpa(string stage = null)
	{
		float sum = 0f;
		int n = 0;
		foreach (EduYear y in Data.years)
		{
			if (stage != null && y.stage != stage) continue;
			sum += Points(y.score);
			n++;
		}
		if (n == 0)
		{
			int iq = You.instance != null ? You.instance.intelligence : 50;
			return Points(Mathf.Clamp(iq, 0, 100));
		}
		return sum / n;
	}

	public static int AverageScore(string stage)
	{
		int sum = 0, n = 0;
		for (int i = 0; i < Data.years.Count; i++)
		{
			EduYear y = Data.years[i];
			if (y.stage != stage) continue;
			bool last = i == Data.years.Count - 1;
			sum += last ? y.score * 2 : y.score; // the exam year counts double
			n += last ? 2 : 1;
		}
		return n == 0 ? -1 : sum / n;
	}

	// What EducationHandler grades a finished school/college/degree on: the stage's report-card
	// average when there is one, otherwise intelligence like the original game.
	public static int GradeBasis(int intelligence)
	{
		You me = You.instance;
		string stage = me.university && me.inEducation ? "University" : (me.college && me.age >= me.schoolLeavingAge ? "College" : "School");
		int avg = AverageScore(stage);
		return avg < 0 ? intelligence : Mathf.RoundToInt(avg * 0.75f + intelligence * 0.25f);
	}

	public static string CurrentStage()
	{
		You me = You.instance;
		if (me == null) return null;
		if (Data.programType == TradeSchool && Data.program.Length > 0) return TradeSchool;
		if (!me.inEducation || me.dropout) return null;
		if (me.university) return "University";
		if (me.college && me.age >= me.schoolLeavingAge) return "College";
		if (me.age >= 6) return "School";
		return null;
	}

	// ---- Yearly update (called by AgeHandler before EducationHandler.Educate) ----

	public static void Yearly()
	{
		You me = You.instance;
		if (me == null || !me.alive)
		{
			return;
		}
		string stage = CurrentStage();
		if (stage != null)
		{
			ReportCard(me, stage);
		}
		ExamWarning(me);
		Programs(me);
		Loan(me);
	}

	private static void ReportCard(You me, string stage)
	{
		int score = Mathf.RoundToInt(me.intelligence * 0.72f + me.happiness * 0.1f + UnityEngine.Random.Range(-9, 10) + 12);
		if (Data.examStage == stage)
		{
			score += Data.examBonus;
		}
		Data.examBonus = 0;
		Data.examStage = "";
		score = Mathf.Clamp(score, 0, 100);
		Data.years.Add(new EduYear { age = me.age, year = YearHandler.instance.currentYear, stage = stage, score = score });
		string letter = Letter(score);
		string where = stage == "School" ? "School" : stage == "College" ? "College" : stage == "University" ? "University" : "Trade school";
		EventHandler.instance.GenericEvent("\n" + where + " report: " + letter + "  (GPA " + Gpa(stage).ToString("0.0") + ")", false);
		// Good years lift you a little, bad ones knock you.
		if (score >= 80) { me.happiness = Mathf.Min(100, me.happiness + 3); me.intelligence = Mathf.Min(100, me.intelligence + 1); }
		else if (score < 45) { me.happiness = Mathf.Max(0, me.happiness - 3); }
	}

	// A year before each final year, choose how to prepare for the exams.
	private static void ExamWarning(You me)
	{
		string stage = null;
		if (me.inEducation && !me.dropout && !me.university && !me.college && me.secondarySchool && me.age == me.schoolLeavingAge - 1) stage = "School";
		else if (me.inEducation && !me.dropout && me.college && !me.university && me.age == me.collegeLeavingAge - 1) stage = "College";
		else if (me.inEducation && !me.dropout && me.university && me.age == me.uniLeavingAge - 1) stage = "University";
		if (stage == null)
		{
			return;
		}
		string exams = stage == "School" ? "final school exams" : stage == "College" ? "college finals" : "final university exams";
		Choice("Exams Coming Up", "Your " + exams + " are next year. How will you prepare?",
			new[] { "Study hard", "Normal", "Wing it", "Cheat" },
			new Func<bool>[]
			{
				() => Prepare(stage, 12, -6, "I studied hard for my exams."),
				() => Prepare(stage, 3, 0, "I prepared for my exams as normal."),
				() => Prepare(stage, -8, 4, "I decided to wing my exams."),
				() => Cheat(stage),
			});
	}

	private static bool Prepare(string stage, int bonus, int happiness, string evt)
	{
		Data.examStage = stage;
		Data.examBonus = bonus;
		You.instance.happiness = Mathf.Clamp(You.instance.happiness + happiness, 0, 100);
		EventHandler.instance.GenericEvent("\n" + evt, false);
		return true;
	}

	private static bool Cheat(string stage)
	{
		Data.examStage = stage;
		if (UnityEngine.Random.Range(0, 100) < 30)
		{
			Data.examBonus = -60;
			You.instance.happiness = Mathf.Max(0, You.instance.happiness - 10);
			EventHandler.instance.GenericEvent("\nI was caught cheating on my exams. My results were cancelled.", false);
			EventHandler.instance.GeneralAlert("Caught!", "You were caught cheating. Your exam results have been cancelled.");
		}
		else
		{
			Data.examBonus = 15;
			EventHandler.instance.GenericEvent("\nI cheated on my exams and got away with it.", false);
		}
		return true;
	}

	// ---- Scholarships and student loans ----

	public static long YearlyFees()
	{
		return (long)Economy.Price(750) * 12;
	}

	// Called when a degree is chosen, before the "how will you pay" question. Returns true when a
	// full scholarship covers everything (no question needed).
	public static bool OfferScholarship()
	{
		Data.studentLoan = false;
		Data.scholarship = 0;
		float gpa = HasRecord("College") ? Gpa("College") : Gpa("School");
		if (gpa >= 3.7f)
		{
			Data.scholarship = 100;
			EventHandler.instance.GenericEvent("\nMy grades won me a full scholarship (GPA " + gpa.ToString("0.0") + ").", false);
			EventHandler.instance.GeneralAlert("Full Scholarship!", "Your grades (GPA " + gpa.ToString("0.0") + ") won you a full scholarship. Your university fees are covered.");
			return true;
		}
		if (gpa >= 3.3f)
		{
			Data.scholarship = 50;
			EventHandler.instance.GenericEvent("\nMy grades won me a half scholarship (GPA " + gpa.ToString("0.0") + ").", false);
		}
		return false;
	}

	public static bool TakeStudentLoan()
	{
		Data.studentLoan = true;
		EventHandler.instance.GenericEvent("\nI took out a student loan to pay for my degree.", false);
		return true;
	}

	// Monthly university fees the player pays themselves (after scholarship; 0 with a loan).
	public static int MonthlyFees()
	{
		if (Data.studentLoan) return 0;
		return Economy.Price(750) * (100 - Data.scholarship) / 100;
	}

	public static long LoanThreshold()
	{
		return Economy.Price(27000);
	}

	// Monthly repayment once working: 9% of salary above the threshold.
	public static int LoanMonthlyRepayment()
	{
		You me = You.instance;
		if (me == null || Data.loanBalance <= 0 || (me.university && me.inEducation) || me.unemployed)
		{
			return 0;
		}
		long over = me.currentJob.annualSalary - LoanThreshold();
		if (over <= 0)
		{
			return 0;
		}
		long monthly = over * 9 / 100 / 12;
		return (int)Math.Min(monthly, (Data.loanBalance + 11) / 12);
	}

	private static void Loan(You me)
	{
		if (me.university && me.inEducation && Data.studentLoan)
		{
			long fees = YearlyFees() * (100 - Data.scholarship) / 100;
			Data.loanBalance += fees;
			return;
		}
		if (Data.loanBalance <= 0)
		{
			return;
		}
		Data.loanBalance += Data.loanBalance * 3 / 100; // interest
		Data.loanBalance -= (long)LoanMonthlyRepayment() * 12;
		Data.loanYears++;
		if (Data.loanBalance <= 0)
		{
			Data.loanBalance = 0;
			EventHandler.instance.GenericEvent("\nI paid off my student loan.", false);
		}
		else if (Data.loanYears >= 30)
		{
			EventHandler.instance.GenericEvent("\nMy remaining student loan of " + Data.loanBalance.ToString("N0") + " was written off after 30 years.", false);
			Data.loanBalance = 0;
		}
	}

	public static bool PayOffLoan()
	{
		You me = You.instance;
		if (Data.loanBalance <= 0) return false;
		if (me.bankBalance < Data.loanBalance)
		{
			EventHandler.instance.GeneralAlert("Not Enough Money", "You need " + Data.loanBalance.ToString("N0") + " to pay off your student loan.");
			return false;
		}
		me.bankBalance -= Data.loanBalance;
		EventHandler.instance.GenericEvent("\nI paid off my student loan of " + Data.loanBalance.ToString("N0") + " in one go.", false);
		Data.loanBalance = 0;
		return true;
	}

	// ---- Trade school and apprenticeships ----

	public static Trade TradeNamed(string name)
	{
		foreach (Trade t in Trades) if (t.Name == name) return t;
		return null;
	}

	public static string CannotTrainReason()
	{
		You me = You.instance;
		if (me.age < MinTradeAge) return "You can start a trade from age " + MinTradeAge + ".";
		if (me.inEducation) return "Finish (or leave) school, college or university first.";
		if (Data.program.Length > 0) return "You're already training as a " + Data.program.ToLowerInvariant() + " " + (Data.programType == TradeSchool ? "student." : "apprentice.");
		if (me.enlistedMilitary) return "You can't train for a trade while you're in the military.";
		if (!me.fitToWork) return "You're not fit to train right now.";
		return null;
	}

	public static void EnrollTradeSchool(Trade t)
	{
		string reason = CannotTrainReason();
		if (reason != null) { EventHandler.instance.GeneralAlert("Trade School", reason); return; }
		long fee = Economy.Price(t.SchoolFee);
		if (You.instance.bankBalance < fee)
		{
			EventHandler.instance.GeneralAlert("Trade School", "The first year costs " + fee.ToString("N0") + ". You don't have enough money.");
			return;
		}
		You.instance.bankBalance -= fee;
		Data.program = t.Name;
		Data.programType = TradeSchool;
		Data.programYearsLeft = 2;
		EventHandler.instance.GenericEvent("\nI enrolled at trade school to study " + t.Name.ToLowerInvariant() + ".", false);
		EventHandler.instance.GeneralAlert("Enrolled", "You're studying " + t.Name.ToLowerInvariant() + " at trade school for 2 years (" + fee.ToString("N0") + " a year).");
	}

	public static void ApplyApprenticeship(Trade t)
	{
		string reason = CannotTrainReason();
		if (reason != null) { EventHandler.instance.GeneralAlert("Apprenticeship", reason); return; }
		You me = You.instance;
		if (LastRejected == YearHandler.instance.currentYear)
		{
			EventHandler.instance.GeneralAlert("Apprenticeship", "You were turned down this year. Try again next year.");
			return;
		}
		if (!me.unemployed && !me.retired)
		{
			EventHandler.instance.GeneralAlert("Apprenticeship", "An apprenticeship is a full-time job. Quit your current job first.");
			return;
		}
		if (me.playerOwnedBusinesses.Count > 0)
		{
			EventHandler.instance.GeneralAlert("Apprenticeship", "You can't take an apprenticeship while running your own business.");
			return;
		}
		// Grades help, but trades care about attitude too.
		int chance = 45 + Mathf.RoundToInt(Gpa("School") * 10f) + (me.GCSEAmount > 0 ? 5 : 0);
		if (UnityEngine.Random.Range(0, 100) >= chance)
		{
			EventHandler.instance.GenericEvent("\nI applied to be an " + t.Apprentice.ToLowerInvariant() + " but wasn't taken on.", false);
			EventHandler.instance.GeneralAlert("Not This Time", "The employer took on someone else. You can try again next year.");
			Data.programType = "";
			LastRejected = YearHandler.instance.currentYear;
			return;
		}
		JobsHandler.Job job = default(JobsHandler.Job);
		job.jobTitle = t.Apprentice;
		job.annualSalary = Economy.Price(t.BaseWage);
		job.company.name = "a local " + t.Name.ToLowerInvariant() + " firm";
		job.requirements = JobsHandler.Job.jobRequirements.None;
		job.role = JobsHandler.Job.Role.Non_Specific;
		job.normalJob = true;
		JobsHandler.instance.jobSuccess(job);
		Data.program = t.Name;
		Data.programType = Apprenticeship;
		Data.programYearsLeft = 3;
	}

	public static int LastRejected = -1;

	private static void Programs(You me)
	{
		if (Data.program.Length == 0)
		{
			return;
		}
		Trade t = TradeNamed(Data.program);
		if (t == null)
		{
			Data.program = "";
			return;
		}
		if (Data.programType == Apprenticeship && (me.unemployed || me.currentJob.jobTitle != t.Apprentice))
		{
			EventHandler.instance.GenericEvent("\nMy " + t.Name.ToLowerInvariant() + " apprenticeship ended before I qualified.", false);
			Data.program = "";
			Data.programType = "";
			return;
		}
		if (Data.programType == TradeSchool && Data.programYearsLeft > 1)
		{
			long fee = Economy.Price(t.SchoolFee);
			if (me.bankBalance < fee)
			{
				EventHandler.instance.GenericEvent("\nI couldn't afford my trade school fees and had to leave.", false);
				Data.program = "";
				Data.programType = "";
				return;
			}
			me.bankBalance -= fee;
		}
		Data.programYearsLeft--;
		if (Data.programYearsLeft > 0)
		{
			return;
		}
		if (Data.programType == TradeSchool)
		{
			int avg = AverageScore(TradeSchool);
			if (avg >= 0 && avg < 45)
			{
				EventHandler.instance.GenericEvent("\nI failed my " + t.Name.ToLowerInvariant() + " course at trade school.", false);
				EventHandler.instance.GeneralAlert("Course Failed", "You didn't pass your " + t.Name.ToLowerInvariant() + " course. You can enrol again.");
				Data.program = "";
				Data.programType = "";
				return;
			}
		}
		Certify(me, t);
	}

	private static void Certify(You me, Trade t)
	{
		if (!Data.certificates.Contains(t.Name))
		{
			Data.certificates.Add(t.Name);
		}
		if (!me._CVRank.Contains("Trade"))
		{
			me._CVRank += "Trade";
		}
		bool apprentice = Data.programType == Apprenticeship;
		Data.program = "";
		Data.programType = "";
		EventHandler.instance.GenericEvent("\nI qualified as a " + t.Qualified.ToLowerInvariant() + ".", false);
		if (apprentice && !me.unemployed && me.currentJob.jobTitle == t.Apprentice)
		{
			// The firm keeps you on, fully qualified.
			me.currentJob.jobTitle = t.Qualified;
			me.currentJob.annualSalary = Math.Max(me.currentJob.annualSalary, Economy.Price(t.QualifiedWage));
			me.currentJob.requirements = JobsHandler.Job.jobRequirements.Trade;
			EventHandler.instance.GeneralAlert("Qualified!", "You're now a " + t.Qualified.ToLowerInvariant() + ". Your firm kept you on with a pay rise.");
		}
		else
		{
			EventHandler.instance.GeneralAlert("Qualified!", "You're now a qualified " + t.Name.ToLowerInvariant() + " tradesperson. Trade jobs will consider you.");
		}
		me.happiness = Mathf.Min(100, me.happiness + 8);
	}

	// ---- Jobs ----

	public static bool HasTradeFor(string jobTitle)
	{
		foreach (Trade t in Trades)
		{
			if (!Data.certificates.Contains(t.Name)) continue;
			foreach (string w in t.JobWords)
			{
				if (jobTitle.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) return true;
			}
		}
		return false;
	}

	public static string TradeForJob(string jobTitle)
	{
		foreach (Trade t in Trades)
		{
			foreach (string w in t.JobWords)
			{
				if (jobTitle.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) return t.Name;
			}
		}
		return null;
	}

	public static bool Qualifies(BasePerson p, JobsHandler.Job job)
	{
		if (job.requirements == JobsHandler.Job.jobRequirements.Trade)
		{
			return HasTradeFor(job.jobTitle);
		}
		return p._CVRank.Contains(job.requirements.ToString());
	}

	private static bool Academic(JobsHandler.Job.jobRequirements r)
	{
		switch (r)
		{
			case JobsHandler.Job.jobRequirements.Medium:
			case JobsHandler.Job.jobRequirements.High:
			case JobsHandler.Job.jobRequirements.Graduate:
			case JobsHandler.Job.jobRequirements.Education:
			case JobsHandler.Job.jobRequirements.Science:
			case JobsHandler.Job.jobRequirements.Computer:
			case JobsHandler.Job.jobRequirements.Medical:
			case JobsHandler.Job.jobRequirements.Veterinarian:
				return true;
		}
		return false;
	}

	// Minimum GPA a job asks for (0 = none).
	public static float MinGpa(JobsHandler.Job job)
	{
		switch (job.requirements)
		{
			case JobsHandler.Job.jobRequirements.High:
			case JobsHandler.Job.jobRequirements.Medical:
			case JobsHandler.Job.jobRequirements.Veterinarian:
				return 2.5f;
			case JobsHandler.Job.jobRequirements.Graduate:
			case JobsHandler.Job.jobRequirements.Science:
			case JobsHandler.Job.jobRequirements.Computer:
			case JobsHandler.Job.jobRequirements.Education:
				return 2.0f;
		}
		return 0f;
	}

	// The random roll (0..99) has to reach this to get an interview. The original game used 25 for
	// everything; for academic jobs a better GPA lowers the bar, a poor one raises it.
	public static int InterviewBar(JobsHandler.Job job)
	{
		if (!Academic(job.requirements) || !HasRecord())
		{
			return 25;
		}
		float gpa = Gpa();
		return Mathf.Clamp(Mathf.RoundToInt(25f - (gpa - 2.5f) * 14f), 8, 60);
	}

	// Null when the GPA is fine, otherwise the reason for turning the application down.
	public static string GpaRejection(JobsHandler.Job job)
	{
		float min = MinGpa(job);
		if (min <= 0f || !HasRecord())
		{
			return null;
		}
		float gpa = Gpa();
		return gpa + 0.001f < min ? "This role asks for a GPA of " + min.ToString("0.0") + " or higher. Yours is " + gpa.ToString("0.0") + "." : null;
	}

	// ---- Helpers ----

	public static void Choice(string title, string message, string[] labels, Func<bool>[] actions)
	{
		Dialog template = EventHandler.instance.dialogBox;
		if (template == null)
		{
			return;
		}
		Dialog dialog = template.Clone();
		DialogActions buttons = new DialogActions();
		for (int i = 0; i < labels.Length; i++)
		{
			buttons.Add(labels[i], actions[i]);
		}
		dialog.Show(title, message, buttons, labels[0], null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
	}
}
