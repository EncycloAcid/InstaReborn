using UnityEngine;

// Inflation. The game's built-in prices and salaries (jobs.txt, houses, cars, costs) are roughly
// 2018 money; Economy converts them to the current in-game year, so a salary or a house costs what
// it should in 1975 or 2090. Past years follow the real US consumer price index (annual averages);
// from 2025 on prices rise 2.5% a year. Apply it where a price or income is first created; anything
// derived from that (mortgages, raises, net worth) then follows on its own.
public static class Economy
{
	public const int BaseYear = 2018;
	private const float FutureInflation = 0.025f;

	// CPI-U annual averages (1982-84 = 100) from 1970 to 2025, one per year.
	private static readonly float[] Cpi =
	{
		38.8f, 40.5f, 41.8f, 44.4f, 49.3f, 53.8f, 56.9f, 60.6f, 65.2f, 72.6f,      // 1970-1979
		82.4f, 90.9f, 96.5f, 99.6f, 103.9f, 107.6f, 109.6f, 113.6f, 118.3f, 124.0f, // 1980-1989
		130.7f, 136.2f, 140.3f, 144.5f, 148.2f, 152.4f, 156.9f, 160.5f, 163.0f, 166.6f, // 1990-1999
		172.2f, 177.1f, 179.9f, 184.0f, 188.9f, 195.3f, 201.6f, 207.3f, 215.3f, 214.5f, // 2000-2009
		218.1f, 224.9f, 229.6f, 233.0f, 236.7f, 237.0f, 240.0f, 245.1f, 251.1f, 255.7f, // 2010-2019
		258.8f, 271.0f, 292.7f, 304.7f, 313.7f, 321.5f                                 // 2020-2025
	};
	private const int CpiFirstYear = 1970;

	private static int cachedYear = int.MinValue;
	private static float cachedFactor = 1f;

	// Price level of a year relative to the base year (2018 = 1).
	public static float Factor(int year)
	{
		if (year == cachedYear)
		{
			return cachedFactor;
		}
		float baseCpi = Cpi[BaseYear - CpiFirstYear];
		int last = CpiFirstYear + Cpi.Length - 1;
		float level;
		if (year < CpiFirstYear)
		{
			// Before 1970: about 4% a year.
			level = Cpi[0] * Mathf.Pow(1.04f, year - CpiFirstYear);
		}
		else if (year <= last)
		{
			level = Cpi[year - CpiFirstYear];
		}
		else
		{
			level = Cpi[Cpi.Length - 1] * Mathf.Pow(1f + FutureInflation, year - last);
		}
		cachedYear = year;
		cachedFactor = level / baseCpi;
		return cachedFactor;
	}

	public static float CurrentFactor
	{
		get { return Factor(YearHandler.instance != null ? YearHandler.instance.currentYear : BaseYear); }
	}

	// A base-year amount in this year's money.
	public static int Price(int baseAmount)
	{
		double v = (double)baseAmount * CurrentFactor;
		return v >= int.MaxValue ? int.MaxValue : v <= int.MinValue ? int.MinValue : (int)System.Math.Round(v);
	}

	public static long Price(long baseAmount)
	{
		return (long)System.Math.Round((double)baseAmount * CurrentFactor);
	}

	// Converts an amount quoted in another year's money (e.g. 2024 country data) to base-year money.
	public static int ToBase(int amount, int fromYear)
	{
		return Mathf.RoundToInt(amount / Factor(fromYear));
	}
}
