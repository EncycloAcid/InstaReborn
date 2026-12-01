using UnityEngine;

// Material 3 colour roles for the two M3 Expressive schemes (tonal palette from a navy/blue seed,
// matching InstLife's brand colour). The game's own colour_schemes.txt entries for these schemes
// map onto the same values; the roles here cover what that file has no slot for.
public sealed class M3Palette
{
	public const string DarkName = "M3 Expressive Dark";
	public const string LightName = "M3 Expressive Light";
	public const string AutoName = "M3 Expressive Auto";
	public const string AmoledName = "M3 Expressive AMOLED";
	public const string CoffeeName = "M3 Expressive Coffee";
	public const string SageName = "M3 Expressive Sage";
	public const string BerryName = "M3 Expressive Berry";

	public Color32 Primary, OnPrimary, PrimaryContainer, OnPrimaryContainer;
	public Color32 SecondaryContainer, OnSecondaryContainer;
	public Color32 Tertiary, TertiaryContainer, OnTertiaryContainer;
	public Color32 Surface, SurfaceContainerLow, SurfaceContainer, SurfaceContainerHigh, SurfaceContainerHighest;
	public Color32 OnSurface, OnSurfaceVariant, Outline, OutlineVariant;
	public Color32 Scrim;
	public Color32 Error, ErrorContainer, OnErrorContainer;
	public Color32 Success; // harmonised green for positive money values

	// The original game paints "good/bad" in pure green/red (0,255,0 / 255,0,0). Under the M3
	// schemes: bars use the accent (primary) or error; text values use the soft success green or error.
	public static Color32 GoodBar(Color32 classic)
	{
		return M3Skin.Active && M3Skin.Current != null ? M3Skin.Current.Primary : classic;
	}

	public static Color32 GoodText(Color32 classic)
	{
		return M3Skin.Active && M3Skin.Current != null ? M3Skin.Current.Success : classic;
	}

	public static Color32 Bad(Color32 classic)
	{
		return M3Skin.Active && M3Skin.Current != null ? M3Skin.Current.Error : classic;
	}

	public static bool IsM3(string schemeName)
	{
		return !string.IsNullOrEmpty(schemeName) && schemeName.StartsWith("M3 Expressive");
	}

	// "Auto" follows the phone's dark theme setting (Android uiMode night flag); defaults to dark.
	public static string ResolveAuto(string schemeName)
	{
		return schemeName == AutoName ? (SystemIsDark() ? DarkName : LightName) : schemeName;
	}

	public static bool SystemIsDark()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
			using (AndroidJavaObject resources = activity.Call<AndroidJavaObject>("getResources"))
			using (AndroidJavaObject config = resources.Call<AndroidJavaObject>("getConfiguration"))
			{
				const int UiModeNightMask = 0x30;
				const int UiModeNightYes = 0x20;
				return (config.Get<int>("uiMode") & UiModeNightMask) == UiModeNightYes;
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[M3] Could not read the system theme: " + ex.Message);
			return true;
		}
#else
		return true;
#endif
	}

	public static M3Palette For(string schemeName)
	{
		switch (ResolveAuto(schemeName))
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
			Surface = Hex(0x111318), SurfaceContainerLow = Hex(0x191C20), SurfaceContainer = Hex(0x1D2024),
			SurfaceContainerHigh = Hex(0x282A2F), SurfaceContainerHighest = Hex(0x33353A),
			OnSurface = Hex(0xE2E2E9), OnSurfaceVariant = Hex(0xC4C6D0),
			Outline = Hex(0x8E9099), OutlineVariant = Hex(0x44474E),
			Scrim = new Color32(0, 0, 0, 140),
			Error = Hex(0xFFB4AB), ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Success = Hex(0x9AD3A0),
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
			Surface = Hex(0xF9F9FF), SurfaceContainerLow = Hex(0xF3F3FA), SurfaceContainer = Hex(0xEDEDF4),
			SurfaceContainerHigh = Hex(0xE7E8EE), SurfaceContainerHighest = Hex(0xE2E2E9),
			OnSurface = Hex(0x191C20), OnSurfaceVariant = Hex(0x44474E),
			Outline = Hex(0x74777F), OutlineVariant = Hex(0xC4C6D0),
			Scrim = new Color32(0, 0, 0, 110),
			Error = Hex(0xBA1A1A), ErrorContainer = Hex(0xFFDAD6), OnErrorContainer = Hex(0x410002),
			Success = Hex(0x2E6B37),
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
			Surface = Hex(0x000000), SurfaceContainerLow = Hex(0x0C0E12), SurfaceContainer = Hex(0x12151B),
			SurfaceContainerHigh = Hex(0x1A1E26), SurfaceContainerHighest = Hex(0x252A34),
			OnSurface = Hex(0xECEEF5), OnSurfaceVariant = Hex(0xB8BDC9),
			Outline = Hex(0x7E838F), OutlineVariant = Hex(0x323742),
			Scrim = new Color32(0, 0, 0, 180),
			Error = Hex(0xFFB4AB), ErrorContainer = Hex(0x8C0009), OnErrorContainer = Hex(0xFFDAD6),
			Success = Hex(0x9AD3A0),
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
			Surface = Hex(0x17120F), SurfaceContainerLow = Hex(0x1F1916), SurfaceContainer = Hex(0x241E1A),
			SurfaceContainerHigh = Hex(0x2F2824), SurfaceContainerHighest = Hex(0x3B332E),
			OnSurface = Hex(0xEFE0D7), OnSurfaceVariant = Hex(0xD3C3B9),
			Outline = Hex(0x9B8D84), OutlineVariant = Hex(0x50443D),
			Scrim = new Color32(0, 0, 0, 155),
			Error = Hex(0xFFB4AB), ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Success = Hex(0xA6D49F),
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
			Surface = Hex(0x101512), SurfaceContainerLow = Hex(0x171D19), SurfaceContainer = Hex(0x1B211D),
			SurfaceContainerHigh = Hex(0x262C28), SurfaceContainerHighest = Hex(0x313732),
			OnSurface = Hex(0xDFE4DF), OnSurfaceVariant = Hex(0xBFC9C1),
			Outline = Hex(0x89938C), OutlineVariant = Hex(0x404943),
			Scrim = new Color32(0, 0, 0, 150),
			Error = Hex(0xFFB4AB), ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Success = Hex(0x9AD4B2),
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
			Surface = Hex(0x161115), SurfaceContainerLow = Hex(0x1E191D), SurfaceContainer = Hex(0x231D21),
			SurfaceContainerHigh = Hex(0x2E272C), SurfaceContainerHighest = Hex(0x393237),
			OnSurface = Hex(0xEAE0E5), OnSurfaceVariant = Hex(0xD2C2CB),
			Outline = Hex(0x9B8D95), OutlineVariant = Hex(0x4F434B),
			Scrim = new Color32(0, 0, 0, 155),
			Error = Hex(0xFFB4AB), ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
			Success = Hex(0x9AD3A0),
		};
	}
}
