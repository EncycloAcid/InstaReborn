using UnityEngine;

// Material 3 colour roles for the two M3 Expressive schemes (tonal palette from a navy/blue seed,
// matching InstLife's brand colour). The game's own colour_schemes.txt entries for these schemes
// map onto the same values; the roles here cover what that file has no slot for.
public sealed class M3Palette
{
	public const string DarkName = "M3 Expressive Dark";
	public const string LightName = "M3 Expressive Light";
	public const string AutoName = "M3 Expressive Auto";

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
		return schemeName == LightName ? Light() : Dark();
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
}
