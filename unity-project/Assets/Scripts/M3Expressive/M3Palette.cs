using UnityEngine;

// Material 3 colour roles for the two M3 Expressive schemes (tonal palette from a navy/blue seed,
// matching InstLife's brand colour). The game's own colour_schemes.txt entries for these schemes
// map onto the same values; the roles here cover what that file has no slot for.
public sealed class M3Palette
{
	public const string DarkName = "M3 Expressive Dark";
	public const string LightName = "M3 Expressive Light";
	public const string AmoledName = "M3 Expressive AMOLED";
	public const string CoffeeName = "M3 Expressive Coffee";
	public const string SageName = "M3 Expressive Sage";
	public const string BerryName = "M3 Expressive Berry";

	public Color32 Primary, OnPrimary, PrimaryContainer, OnPrimaryContainer;
	public Color32 SecondaryContainer, OnSecondaryContainer;
	public Color32 Tertiary, TertiaryContainer, OnTertiaryContainer;
	public Color32 Error, OnError, ErrorContainer, OnErrorContainer;
	public Color32 Warning, OnWarning;
	public Color32 Surface, SurfaceContainerLow, SurfaceContainer, SurfaceContainerHigh, SurfaceContainerHighest;
	public Color32 OnSurface, OnSurfaceVariant, Outline, OutlineVariant;
	public Color32 Scrim;

	public static bool IsM3(string schemeName)
	{
		return !string.IsNullOrEmpty(schemeName) && schemeName.StartsWith("M3 Expressive");
	}

	public static M3Palette For(string schemeName)
	{
		switch (schemeName)
		{
			case LightName: return Light();
			case AmoledName: return Amoled();
			case CoffeeName: return Coffee();
			case SageName: return Sage();
			case BerryName: return Berry();
			default: return Dark();
		}
	}

	private static Color32 Hex(uint rgb)
	{
		return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
	}

	public static M3Palette Dark()
	{
		return new M3Palette
		{
			Primary = Hex(0xAAC7FF), OnPrimary = Hex(0x0A305F),
			PrimaryContainer = Hex(0x284777), OnPrimaryContainer = Hex(0xD6E3FF),
			SecondaryContainer = Hex(0x3E4759), OnSecondaryContainer = Hex(0xDAE2F9),
			Tertiary = Hex(0xDDBCE0), TertiaryContainer = Hex(0x573E5C), OnTertiaryContainer = Hex(0xFAD8FD),
			Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
			ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Warning = Hex(0xF6C46D), OnWarning = Hex(0x422C00),
			Surface = Hex(0x111318), SurfaceContainerLow = Hex(0x191C20), SurfaceContainer = Hex(0x1D2024),
			SurfaceContainerHigh = Hex(0x282A2F), SurfaceContainerHighest = Hex(0x33353A),
			OnSurface = Hex(0xE2E2E9), OnSurfaceVariant = Hex(0xC4C6D0),
			Outline = Hex(0x8E9099), OutlineVariant = Hex(0x44474E),
			Scrim = new Color32(0, 0, 0, 150),
		};
	}

	public static M3Palette Light()
	{
		return new M3Palette
		{
			Primary = Hex(0x415F91), OnPrimary = Hex(0xFFFFFF),
			PrimaryContainer = Hex(0xD6E3FF), OnPrimaryContainer = Hex(0x284777),
			SecondaryContainer = Hex(0xDAE2F9), OnSecondaryContainer = Hex(0x3E4759),
			Tertiary = Hex(0x705575), TertiaryContainer = Hex(0xFAD8FD), OnTertiaryContainer = Hex(0x573E5C),
			Error = Hex(0xBA1A1A), OnError = Hex(0xFFFFFF),
			ErrorContainer = Hex(0xFFDAD6), OnErrorContainer = Hex(0x410002),
			Warning = Hex(0x9A6200), OnWarning = Hex(0xFFFFFF),
			Surface = Hex(0xF9F9FF), SurfaceContainerLow = Hex(0xF3F3FA), SurfaceContainer = Hex(0xEDEDF4),
			SurfaceContainerHigh = Hex(0xE7E8EE), SurfaceContainerHighest = Hex(0xE2E2E9),
			OnSurface = Hex(0x191C20), OnSurfaceVariant = Hex(0x44474E),
			Outline = Hex(0x74777F), OutlineVariant = Hex(0xC4C6D0),
			Scrim = new Color32(0, 0, 0, 115),
		};
	}

	public static M3Palette Amoled()
	{
		return new M3Palette
		{
			Primary = Hex(0xAAC7FF), OnPrimary = Hex(0x06244C),
			PrimaryContainer = Hex(0x1F3B68), OnPrimaryContainer = Hex(0xD6E3FF),
			SecondaryContainer = Hex(0x273042), OnSecondaryContainer = Hex(0xDAE2F9),
			Tertiary = Hex(0xDDBCE0), TertiaryContainer = Hex(0x48314D), OnTertiaryContainer = Hex(0xFAD8FD),
			Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
			ErrorContainer = Hex(0x8C0009), OnErrorContainer = Hex(0xFFDAD6),
			Warning = Hex(0xF6C46D), OnWarning = Hex(0x422C00),
			Surface = Hex(0x000000), SurfaceContainerLow = Hex(0x0C0E12), SurfaceContainer = Hex(0x12151B),
			SurfaceContainerHigh = Hex(0x1A1E26), SurfaceContainerHighest = Hex(0x252A34),
			OnSurface = Hex(0xECEEF5), OnSurfaceVariant = Hex(0xB8BDC9),
			Outline = Hex(0x7E838F), OutlineVariant = Hex(0x323742),
			Scrim = new Color32(0, 0, 0, 180),
		};
	}

	public static M3Palette Coffee()
	{
		return new M3Palette
		{
			Primary = Hex(0xF0B98C), OnPrimary = Hex(0x4A280A),
			PrimaryContainer = Hex(0x653E1E), OnPrimaryContainer = Hex(0xFFDCBE),
			SecondaryContainer = Hex(0x524136), OnSecondaryContainer = Hex(0xF5DFD0),
			Tertiary = Hex(0xC8CC96), TertiaryContainer = Hex(0x474B21), OnTertiaryContainer = Hex(0xE4E8B0),
			Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
			ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Warning = Hex(0xF6C46D), OnWarning = Hex(0x422C00),
			Surface = Hex(0x17120F), SurfaceContainerLow = Hex(0x1F1916), SurfaceContainer = Hex(0x241E1A),
			SurfaceContainerHigh = Hex(0x2F2824), SurfaceContainerHighest = Hex(0x3B332E),
			OnSurface = Hex(0xEFE0D7), OnSurfaceVariant = Hex(0xD3C3B9),
			Outline = Hex(0x9B8D84), OutlineVariant = Hex(0x50443D),
			Scrim = new Color32(0, 0, 0, 155),
		};
	}

	public static M3Palette Sage()
	{
		return new M3Palette
		{
			Primary = Hex(0x9AD4B2), OnPrimary = Hex(0x063822),
			PrimaryContainer = Hex(0x1E5037), OnPrimaryContainer = Hex(0xB6F1CE),
			SecondaryContainer = Hex(0x374B3F), OnSecondaryContainer = Hex(0xD0E8D7),
			Tertiary = Hex(0xA4CDDE), TertiaryContainer = Hex(0x244C5A), OnTertiaryContainer = Hex(0xC0E9FA),
			Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
			ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Warning = Hex(0xF6C46D), OnWarning = Hex(0x422C00),
			Surface = Hex(0x101512), SurfaceContainerLow = Hex(0x171D19), SurfaceContainer = Hex(0x1B211D),
			SurfaceContainerHigh = Hex(0x262C28), SurfaceContainerHighest = Hex(0x313732),
			OnSurface = Hex(0xDFE4DF), OnSurfaceVariant = Hex(0xBFC9C1),
			Outline = Hex(0x89938C), OutlineVariant = Hex(0x404943),
			Scrim = new Color32(0, 0, 0, 150),
		};
	}

	public static M3Palette Berry()
	{
		return new M3Palette
		{
			Primary = Hex(0xF4B2D8), OnPrimary = Hex(0x4E1B3B),
			PrimaryContainer = Hex(0x683252), OnPrimaryContainer = Hex(0xFFD8EC),
			SecondaryContainer = Hex(0x523E4B), OnSecondaryContainer = Hex(0xF2DAE8),
			Tertiary = Hex(0xF2BC99), TertiaryContainer = Hex(0x643E25), OnTertiaryContainer = Hex(0xFFDBC5),
			Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
			ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Warning = Hex(0xF6C46D), OnWarning = Hex(0x422C00),
			Surface = Hex(0x161115), SurfaceContainerLow = Hex(0x1E191D), SurfaceContainer = Hex(0x231D21),
			SurfaceContainerHigh = Hex(0x2E272C), SurfaceContainerHighest = Hex(0x393237),
			OnSurface = Hex(0xEAE0E5), OnSurfaceVariant = Hex(0xD2C2CB),
			Outline = Hex(0x9B8D95), OutlineVariant = Hex(0x4F434B),
			Scrim = new Color32(0, 0, 0, 155),
		};
	}
}
