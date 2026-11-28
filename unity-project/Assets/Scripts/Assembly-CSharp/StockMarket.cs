using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StockHolding
{
	public string company;   // company name (or "Bitcoin")
	public string ticker;
	public double shares;    // fractional shares / coins
	public double invested;  // money put in, for gain/loss
	public double lastPrice; // last known price, used if the company isn't in this session's list
	public bool crypto;
}

// The player's investments: shares in any public company in the game (real tickers for real
// companies) and Bitcoin once it exists. Each in-game year the market moves: real S&P 500 yearly
// returns for 1970-2025 (so 1974, 2008 and 2022 crash as they did), random but realistic years after,
// plus each company's own swing. Holdings pay a small yearly dividend, split with stock splits, and
// become worthless if the company goes under.
public static class StockMarket
{
	public const string BitcoinName = "Bitcoin";
	public const int MinAge = 18;
	private const double DividendYield = 0.015;

	public static List<StockHolding> Holdings = new List<StockHolding>();
	public static double BitcoinPrice;
	public static float LastMarketReturn;

	// S&P 500 price return per calendar year, 1970-2025.
	private static readonly float[] History =
	{
		0.001f, 0.108f, 0.156f, -0.174f, -0.297f, 0.315f, 0.191f, -0.115f, 0.011f, 0.123f, // 1970s
		0.258f, -0.097f, 0.148f, 0.173f, 0.014f, 0.263f, 0.146f, 0.020f, 0.124f, 0.273f,   // 1980s
		-0.066f, 0.263f, 0.045f, 0.071f, -0.015f, 0.341f, 0.203f, 0.310f, 0.267f, 0.195f,  // 1990s
		-0.101f, -0.130f, -0.234f, 0.264f, 0.090f, 0.030f, 0.136f, 0.035f, -0.385f, 0.235f, // 2000s
		0.128f, 0.000f, 0.134f, 0.296f, 0.114f, -0.007f, 0.095f, 0.194f, -0.062f, 0.289f,  // 2010s
		0.163f, 0.269f, -0.194f, 0.242f, 0.233f, 0.164f                                     // 2020-2025
	};
	private const int HistoryFirstYear = 1970;

	// Approximate Bitcoin price around the end of each year.
	private static readonly Dictionary<int, double> BitcoinHistory = new Dictionary<int, double>
	{
		{ 2009, 0.001 }, { 2010, 0.3 }, { 2011, 4.7 }, { 2012, 13.5 }, { 2013, 750 }, { 2014, 320 },
		{ 2015, 430 }, { 2016, 960 }, { 2017, 13800 }, { 2018, 3700 }, { 2019, 7200 }, { 2020, 29000 },
		{ 2021, 46000 }, { 2022, 16500 }, { 2023, 42000 }, { 2024, 93000 }, { 2025, 88000 }
	};

	public static bool CryptoAvailable
	{
		get { return YearHandler.instance != null && YearHandler.instance.IsUnlocked(YearHandler.Crypto); }
	}

	// New life: no investments, Bitcoin at this year's price.
	public static void Reset(int year)
	{
		Holdings = new List<StockHolding>();
		LastMarketReturn = 0f;
		BitcoinPrice = BitcoinFor(year, 0.001);
	}

	public static void Load(List<StockHolding> holdings, double bitcoinPrice, int year)
	{
		Holdings = holdings ?? new List<StockHolding>();
		BitcoinPrice = bitcoinPrice > 0 ? bitcoinPrice : BitcoinFor(year, 0.001);
	}

	// ---- Prices ----

	public static double PriceOf(StockHolding h)
	{
		if (h.crypto)
		{
			return BitcoinPrice;
		}
		JobsHandler.Company c;
		return TryFindCompany(h.company, out c) ? c.sharePrice : h.lastPrice;
	}

	public static double ValueOf(StockHolding h)
	{
		return h.shares * PriceOf(h);
	}

	public static double PortfolioValue()
	{
		double total = 0;
		foreach (StockHolding h in Holdings)
		{
			total += ValueOf(h);
		}
		return total;
	}

	public static List<JobsHandler.Company> ListedCompanies()
	{
		List<JobsHandler.Company> list = new List<JobsHandler.Company>();
		if (JobsHandler.instance == null)
		{
			return list;
		}
		HashSet<string> seen = new HashSet<string>();
		foreach (JobsHandler.Company c in JobsHandler.instance.companies)
		{
			if (c.publicIPO && !c.playerOwnedBusiness && c.sharePrice > 0f && !string.IsNullOrEmpty(c.name) && seen.Add(c.name))
			{
				list.Add(c);
			}
		}
		list.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
		return list;
	}

	public static bool TryFindCompany(string name, out JobsHandler.Company company)
	{
		company = default(JobsHandler.Company);
		if (JobsHandler.instance == null)
		{
			return false;
		}
		int i = JobsHandler.instance.companies.FindIndex((JobsHandler.Company c) => c.name == name && c.publicIPO);
		if (i < 0)
		{
			return false;
		}
		company = JobsHandler.instance.companies[i];
		return true;
	}

	// ---- Trading ----

	public static string CannotTradeReason()
	{
		You p = You.instance;
		if (p == null || !p.alive) return "You can't trade right now.";
		if (p.age < MinAge) return "You need to be " + MinAge + " to invest.";
		if (p.prisoner) return "You can't trade from prison.";
		return null;
	}

	public static bool BuyStock(JobsHandler.Company company, long amount)
	{
		if (amount <= 0 || company.sharePrice <= 0f || You.instance.bankBalance < amount)
		{
			return false;
		}
		StockHolding h = Holdings.Find((StockHolding x) => !x.crypto && x.company == company.name);
		if (h == null)
		{
			h = new StockHolding { company = company.name, ticker = company.stockTicker };
			Holdings.Add(h);
		}
		h.shares += amount / (double)company.sharePrice;
		h.invested += amount;
		h.lastPrice = company.sharePrice;
		You.instance.bankBalance -= amount;
		EventHandler.instance.GenericEvent("\nI invested " + amount.ToString("N0") + " in " + company.name + " (" + company.stockTicker + ") shares.", false);
		return true;
	}

	public static bool BuyBitcoin(long amount)
	{
		if (amount <= 0 || BitcoinPrice <= 0 || You.instance.bankBalance < amount || !CryptoAvailable)
		{
			return false;
		}
		StockHolding h = Holdings.Find((StockHolding x) => x.crypto);
		if (h == null)
		{
			h = new StockHolding { company = BitcoinName, ticker = "BTC", crypto = true };
			Holdings.Add(h);
		}
		h.shares += amount / BitcoinPrice;
		h.invested += amount;
		h.lastPrice = BitcoinPrice;
		You.instance.bankBalance -= amount;
		EventHandler.instance.GenericEvent("\nI bought " + amount.ToString("N0") + " worth of Bitcoin.", false);
		return true;
	}

	public static void Sell(StockHolding h, double fraction)
	{
		fraction = Math.Max(0, Math.Min(1, fraction));
		long proceeds = (long)Math.Round(ValueOf(h) * fraction);
		h.shares *= 1 - fraction;
		h.invested *= 1 - fraction;
		You.instance.bankBalance += proceeds;
		string what = h.crypto ? "Bitcoin" : h.company + " shares";
		EventHandler.instance.GenericEvent("\nI sold " + (fraction >= 0.999 ? "all my " : "some of my ") + what + " for " + proceeds.ToString("N0") + ".", false);
		if (fraction >= 0.999 || h.shares <= 1e-9)
		{
			Holdings.Remove(h);
		}
	}

	// ---- Yearly market ----

	public static void YearlyUpdate(int year)
	{
		JobsHandler jobs = JobsHandler.instance;
		double before = PortfolioValue();
		float market = MarketReturn(year);
		LastMarketReturn = market;
		if (jobs != null)
		{
			for (int i = 0; i < jobs.companies.Count; i++)
			{
				JobsHandler.Company c = jobs.companies[i];
				if (!c.publicIPO || c.playerOwnedBusiness || c.sharePrice <= 0f)
				{
					continue;
				}
				float r = market + Normal() * CompanyVolatility(c.amountOfEmployees);
				c.sharePrice = Mathf.Max(0.5f, c.sharePrice * (1f + Mathf.Clamp(r, -0.8f, 1.5f)));
				c.value = (long)c.sharesOutstanding * (long)c.sharePrice;
				jobs.companies[i] = c;
			}
		}
		BitcoinPrice = BitcoinFor(year, BitcoinPrice);
		long dividends = 0;
		foreach (StockHolding h in Holdings)
		{
			JobsHandler.Company c;
			if (h.crypto)
			{
				h.lastPrice = BitcoinPrice;
			}
			else if (TryFindCompany(h.company, out c))
			{
				h.lastPrice = c.sharePrice;
			}
			else
			{
				// Not in this session's company list (e.g. after loading): track the market.
				h.lastPrice = Math.Max(0.5, h.lastPrice * (1 + market + Normal() * 0.2f));
			}
			if (!h.crypto)
			{
				dividends += (long)Math.Round(ValueOf(h) * DividendYield);
			}
		}
		if (Holdings.Count == 0 || You.instance == null)
		{
			return;
		}
		double after = PortfolioValue();
		if (dividends > 0)
		{
			You.instance.bankBalance += dividends;
		}
		if (before > 0)
		{
			int change = (int)Math.Round((after - before) / before * 100);
			string line = "\nMy investments " + (change >= 0 ? "rose " + change : "fell " + (-change)) + "% this year and are now worth " + ((long)after).ToString("N0") + ".";
			if (dividends > 0)
			{
				line += " I received " + dividends.ToString("N0") + " in dividends.";
			}
			EventHandler.instance.GenericEvent(line, false);
		}
	}

	public static float MarketReturn(int year)
	{
		int i = year - HistoryFirstYear;
		if (i >= 0 && i < History.Length)
		{
			return History[i];
		}
		// Long-run average: ~7% a year, with bad years.
		return Mathf.Clamp(0.07f + Normal() * 0.16f, -0.45f, 0.6f);
	}

	private static double BitcoinFor(int year, double previous)
	{
		double known;
		if (BitcoinHistory.TryGetValue(year, out known))
		{
			return known;
		}
		if (year < 2009)
		{
			return 0.001;
		}
		double r = Math.Max(-0.75, Math.Min(2.0, 0.08 + Normal() * 0.6));
		return Math.Max(1.0, previous * (1 + r));
	}

	private static float CompanyVolatility(int employees)
	{
		if (employees >= 35000) return 0.12f;
		if (employees >= 15000) return 0.18f;
		if (employees >= 3000) return 0.28f;
		return 0.38f;
	}

	private static float Normal()
	{
		float u1 = Mathf.Max(1e-6f, UnityEngine.Random.value);
		float u2 = UnityEngine.Random.value;
		return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
	}

	// ---- Company events ----

	public static void OnSplit(string company, float factor)
	{
		foreach (StockHolding h in Holdings)
		{
			if (!h.crypto && h.company == company && factor > 0f)
			{
				h.shares *= factor;
				h.lastPrice /= factor;
			}
		}
	}

	public static void OnCompanyClosed(string company)
	{
		StockHolding h = Holdings.Find((StockHolding x) => !x.crypto && x.company == company);
		if (h != null)
		{
			Holdings.Remove(h);
			EventHandler.instance.GenericEvent("\nMy shares in " + company + " are now worthless.", false);
		}
	}

	public static void OnCompanyRenamed(string oldName, string newName)
	{
		foreach (StockHolding h in Holdings)
		{
			if (!h.crypto && h.company == oldName)
			{
				h.company = newName;
			}
		}
	}

	// At death the investments are cashed in so they count towards the estate.
	public static void Liquidate()
	{
		if (You.instance == null)
		{
			return;
		}
		long total = (long)Math.Round(PortfolioValue());
		You.instance.bankBalance += total;
		Holdings.Clear();
	}
}
