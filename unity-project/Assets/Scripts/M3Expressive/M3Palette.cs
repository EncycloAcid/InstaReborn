using UnityEngine;

// Bold Material 3 Expressive design tokens: colour roles, semantic states, and typography helpers.
public sealed class M3Palette
{
	public const string AutoName = "M3 Expressive Auto";
	public const string DarkName = "M3 Expressive Dark";
	public const string LightName = "M3 Expressive Light";
	public const string AmoledName = "M3 Expressive AMOLED";
	public const string CoffeeName = "M3 Expressive Coffee";
	public const string SageName = "M3 Expressive Sage";
	public const string BerryName = "M3 Expressive Berry";

	public Color32 Primary, OnPrimary, PrimaryContainer, OnPrimaryContainer;
	public Color32 SecondaryContainer, OnSecondaryContainer;
	public Color32 Tertiary, TertiaryContainer, OnTertiaryContainer;
	public Color32 Surface, SurfaceContainerLowest, SurfaceContainerLow, SurfaceContainer, SurfaceContainerHigh, SurfaceContainerHighest;
	public Color32 OnSurface, OnSurfaceVariant, Outline, OutlineVariant;
	public Color32 Error, OnError, ErrorContainer, OnErrorContainer;
	public Color32 Success, OnSuccess;
	public Color32 Warning, OnWarning;
	public Color32 Scrim;

	private static Font regularFont;
	private static Font semiboldFont;
	private static Font boldFont;

	public static Font RegularFont => regularFont != null ? regularFont : (regularFont = FindFont("Regular") ?? FindFont("") ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
	public static Font SemiboldFont => semiboldFont != null ? semiboldFont : (semiboldFont = FindFont("Semibold") ?? FindFont("Bold") ?? RegularFont);
	public static Font BoldFont => boldFont != null ? boldFont : (boldFont = FindFont("Bold") ?? SemiboldFont);

	public static Color32 GoodBar(Color32 classic) => M3Skin.Active && M3Skin.Current != null ? M3Skin.Current.Primary : classic;
	public static Color32 GoodText(Color32 classic) => M3Skin.Active && M3Skin.Current != null ? M3Skin.Current.Success : classic;
	public static Color32 Bad(Color32 classic) => M3Skin.Active && M3Skin.Current != null ? M3Skin.Current.Error : classic;

	public static bool IsM3(string schemeName)
	{
		return !string.IsNullOrEmpty(schemeName) && schemeName.StartsWith("M3 Expressive");
	}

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
		catch
		{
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

	private static Font FindFont(string weight)
	{
		foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
		{
			if (!f.name.Contains("OpenSans")) continue;
			if (string.IsNullOrEmpty(weight))
			{
				if (!f.name.Contains("Italic") && !f.name.Contains("Bold")) return f;
			}
			else if (f.name.Contains(weight) && !f.name.Contains("Italic"))
			{
				return f;
			}
		}
		return null;
	}

	private static Color32 Hex(uint rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

	public static M3Palette Dark() => new M3Palette
	{
		Primary = Hex(0xADC8FF), OnPrimary = Hex(0x002E69),
		PrimaryContainer = Hex(0x21457B), OnPrimaryContainer = Hex(0xD8E2FF),
		SecondaryContainer = Hex(0x3B465E), OnSecondaryContainer = Hex(0xDBE2F9),
		Tertiary = Hex(0xE6B8E8), TertiaryContainer = Hex(0x5E3963), OnTertiaryContainer = Hex(0xFFD6FE),
		Surface = Hex(0x10131A), SurfaceContainerLowest = Hex(0x0B0E14),
		SurfaceContainerLow = Hex(0x181B23), SurfaceContainer = Hex(0x1D212A),
		SurfaceContainerHigh = Hex(0x272B36), SurfaceContainerHighest = Hex(0x323744),
		OnSurface = Hex(0xE4E6F0), OnSurfaceVariant = Hex(0xBFC4D4),
		Outline = Hex(0x8A90A2), OutlineVariant = Hex(0x3F4554),
		Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
		ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
		Success = Hex(0x8ED8A3), OnSuccess = Hex(0x04391A),
		Warning = Hex(0xF8C56C), OnWarning = Hex(0x432C00),
		Scrim = new Color32(0, 0, 0, 165),
	};

	public static M3Palette Light() => new M3Palette
	{
		Primary = Hex(0x385BA9), OnPrimary = Hex(0xFFFFFF),
		PrimaryContainer = Hex(0xD8E2FF), OnPrimaryContainer = Hex(0x001A41),
		SecondaryContainer = Hex(0xDBE2F9), OnSecondaryContainer = Hex(0x141B2C),
		Tertiary = Hex(0x76507A), TertiaryContainer = Hex(0xFFD6FE), OnTertiaryContainer = Hex(0x2D0E33),
		Surface = Hex(0xF8F9FF), SurfaceContainerLowest = Hex(0xFFFFFF),
		SurfaceContainerLow = Hex(0xF1F3FC), SurfaceContainer = Hex(0xEBEEF8),
		SurfaceContainerHigh = Hex(0xE4E8F4), SurfaceContainerHighest = Hex(0xDDE2F0),
		OnSurface = Hex(0x181B23), OnSurfaceVariant = Hex(0x454A59),
		Outline = Hex(0x757A8A), OutlineVariant = Hex(0xC5C9D8),
		Error = Hex(0xBA1A1A), OnError = Hex(0xFFFFFF),
		ErrorContainer = Hex(0xFFDAD6), OnErrorContainer = Hex(0x410002),
		Success = Hex(0x1F6D39), OnSuccess = Hex(0xFFFFFF),
		Warning = Hex(0x9A6100), OnWarning = Hex(0xFFFFFF),
		Scrim = new Color32(0, 0, 0, 120),
	};

	public static M3Palette Amoled() => new M3Palette
	{
		Primary = Hex(0xADC8FF), OnPrimary = Hex(0x002454),
		PrimaryContainer = Hex(0x1B3A6B), OnPrimaryContainer = Hex(0xD8E2FF),
		SecondaryContainer = Hex(0x252E40), OnSecondaryContainer = Hex(0xDBE2F9),
		Tertiary = Hex(0xE6B8E8), TertiaryContainer = Hex(0x4B2E50), OnTertiaryContainer = Hex(0xFFD6FE),
		Surface = Hex(0x000000), SurfaceContainerLowest = Hex(0x000000),
		SurfaceContainerLow = Hex(0x0D1016), SurfaceContainer = Hex(0x131720),
		SurfaceContainerHigh = Hex(0x1C212C), SurfaceContainerHighest = Hex(0x262C3A),
		OnSurface = Hex(0xEEF0F8), OnSurfaceVariant = Hex(0xB6BCCB),
		Outline = Hex(0x7D8394), OutlineVariant = Hex(0x2F3544),
		Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
		ErrorContainer = Hex(0x8C0009), OnErrorContainer = Hex(0xFFDAD6),
		Success = Hex(0x8ED8A3), OnSuccess = Hex(0x04391A),
		Warning = Hex(0xF8C56C), OnWarning = Hex(0x432C00),
		Scrim = new Color32(0, 0, 0, 195),
	};

	public static M3Palette Coffee() => new M3Palette
	{
		Primary = Hex(0xF2BA8B), OnPrimary = Hex(0x4A2809),
		PrimaryContainer = Hex(0x663E1D), OnPrimaryContainer = Hex(0xFFDCBE),
		SecondaryContainer = Hex(0x524135), OnSecondaryContainer = Hex(0xF6E0D0),
		Tertiary = Hex(0xC9CE96), TertiaryContainer = Hex(0x484C21), OnTertiaryContainer = Hex(0xE5EAB0),
		Surface = Hex(0x16110E), SurfaceContainerLowest = Hex(0x100C0A),
		SurfaceContainerLow = Hex(0x1F1915), SurfaceContainer = Hex(0x251E1A),
		SurfaceContainerHigh = Hex(0x302823), SurfaceContainerHighest = Hex(0x3C332D),
		OnSurface = Hex(0xF1E2D8), OnSurfaceVariant = Hex(0xD4C3B8),
		Outline = Hex(0x9C8D83), OutlineVariant = Hex(0x51443C),
		Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
		ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
		Success = Hex(0xA4D69E), OnSuccess = Hex(0x103812),
		Warning = Hex(0xF8C56C), OnWarning = Hex(0x432C00),
		Scrim = new Color32(0, 0, 0, 165),
	};

	public static M3Palette Sage() => new M3Palette
	{
		Primary = Hex(0x98D6B2), OnPrimary = Hex(0x043821),
		PrimaryContainer = Hex(0x1B5137), OnPrimaryContainer = Hex(0xB4F3CD),
		SecondaryContainer = Hex(0x354B3E), OnSecondaryContainer = Hex(0xCFE9D7),
		Tertiary = Hex(0xA2CEE0), TertiaryContainer = Hex(0x224D5C), OnTertiaryContainer = Hex(0xBEEAFC),
		Surface = Hex(0x0F1512), SurfaceContainerLowest = Hex(0x0A100D),
		SurfaceContainerLow = Hex(0x171E1A), SurfaceContainer = Hex(0x1C231F),
		SurfaceContainerHigh = Hex(0x262E29), SurfaceContainerHighest = Hex(0x313934),
		OnSurface = Hex(0xE1E6E1), OnSurfaceVariant = Hex(0xBFCAC2),
		Outline = Hex(0x89948C), OutlineVariant = Hex(0x3F4A43),
		Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
		ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
		Success = Hex(0x98D6B2), OnSuccess = Hex(0x043821),
		Warning = Hex(0xF8C56C), OnWarning = Hex(0x432C00),
		Scrim = new Color32(0, 0, 0, 165),
	};

	public static M3Palette Berry() => new M3Palette
	{
		Primary = Hex(0xF6B1D9), OnPrimary = Hex(0x501A3C),
		PrimaryContainer = Hex(0x6A3154), OnPrimaryContainer = Hex(0xFFD8EE),
		SecondaryContainer = Hex(0x533E4C), OnSecondaryContainer = Hex(0xF4DAE9),
		Tertiary = Hex(0xF4BC98), TertiaryContainer = Hex(0x653E24), OnTertiaryContainer = Hex(0xFFDBC5),
		Surface = Hex(0x161115), SurfaceContainerLowest = Hex(0x100C0F),
		SurfaceContainerLow = Hex(0x1F191E), SurfaceContainer = Hex(0x251E23),
		SurfaceContainerHigh = Hex(0x30272E), SurfaceContainerHighest = Hex(0x3B3239),
		OnSurface = Hex(0xECE1E7), OnSurfaceVariant = Hex(0xD4C3CC),
		Outline = Hex(0x9C8D96), OutlineVariant = Hex(0x50434C),
		Error = Hex(0xFFB4AB), OnError = Hex(0x690005),
		ErrorContainer = Hex(0x93000A), OnErrorContainer = Hex(0xFFDAD6),
		Success = Hex(0x8ED8A3), OnSuccess = Hex(0x04391A),
		Warning = Hex(0xF8C56C), OnWarning = Hex(0x432C00),
		Scrim = new Color32(0, 0, 0, 165),
	};
}
