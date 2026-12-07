using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Command-line builds for the offline InstLife rebuild.
//   Unity.exe -batchmode -quit -projectPath <proj> -executeMethod InstLifeBuild.BuildWindows
//   Unity.exe -batchmode -quit -projectPath <proj> -executeMethod InstLifeBuild.BuildAndroid
public static class InstLifeBuild
{
	public const string AndroidPackageName = "com.instlife.offline";
	public const string VersionName = "1.2.3-offline";
	public const int VersionCode = 111;

	private static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
	private static string OutputRoot => Path.GetFullPath(Path.Combine(ProjectRoot, "..", "builds"));

	private static string[] Scenes =>
		EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

	public static void BuildWindows()
	{
		PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
		PlayerSettings.defaultScreenWidth = 540;
		PlayerSettings.defaultScreenHeight = 960;
		PlayerSettings.resizableWindow = true;
		PlayerSettings.runInBackground = true; // test build keeps running when the window loses focus
		string path = Path.Combine(OutputRoot, "windows", "InstLife.exe");
		Run(new BuildPlayerOptions
		{
			scenes = Scenes,
			locationPathName = path,
			target = BuildTarget.StandaloneWindows64,
			targetGroup = BuildTargetGroup.Standalone,
			options = BuildOptions.None,
		});
	}

	// Desktop Linux build used by the cloud "UI screenshots" workflow (runs the -uitour dev tool).
	public static void BuildLinux()
	{
		PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
		PlayerSettings.defaultScreenWidth = 1080;
		PlayerSettings.defaultScreenHeight = 2400;
		PlayerSettings.resizableWindow = true;
		PlayerSettings.runInBackground = true;
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
		string path = Path.Combine(OutputRoot, "linux", "InstLife.x86_64");
		Run(new BuildPlayerOptions
		{
			scenes = Scenes,
			locationPathName = path,
			target = BuildTarget.StandaloneLinux64,
			targetGroup = BuildTargetGroup.Standalone,
			options = BuildOptions.None,
		});
	}

	public static void BuildAndroid()
	{
		string versionName = VersionName;
		int versionCode = VersionCode;
		int buildNum = ReadBuildNumber();
		if (buildNum > 0)
		{
			versionName = "1.2.3-b" + buildNum;
			versionCode = VersionCode + buildNum;
		}

		NamedBuildTarget android = NamedBuildTarget.Android;
		PlayerSettings.SetApplicationIdentifier(android, AndroidPackageName);
		PlayerSettings.bundleVersion = versionName;
		PlayerSettings.Android.bundleVersionCode = versionCode;
		Debug.Log("[InstLifeBuild] Android versionName=" + versionName + " versionCode=" + versionCode);
		PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
		// ARM64 only: the target phone is 64-bit-only. Set INSTLIFE_ARMV7=1 to also include 32-bit ARM.
		AndroidArchitecture arch = AndroidArchitecture.ARM64;
		if (Environment.GetEnvironmentVariable("INSTLIFE_ARMV7") == "1")
		{
			arch |= AndroidArchitecture.ARMv7;
		}
		PlayerSettings.Android.targetArchitectures = arch;
		PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
		EditorUserBuildSettings.buildAppBundle = false;

		ApplyExternalToolsFromEnvironment();
		ApplyKeystoreFromEnvironment();
		ApplyIcons();

		string path = Path.Combine(OutputRoot, "android", "InstLife-" + versionName + ".apk");
		Run(new BuildPlayerOptions
		{
			scenes = Scenes,
			locationPathName = path,
			target = BuildTarget.Android,
			targetGroup = BuildTargetGroup.Android,
			options = BuildOptions.None,
		});
	}

	private static int ReadBuildNumber()
	{
		string[] args = Environment.GetCommandLineArgs();
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (args[i] == "-instlifeBuildNumber" && int.TryParse(args[i + 1], out int cliNum) && cliNum > 0)
			{
				return cliNum;
			}
		}
		string envNum = Environment.GetEnvironmentVariable("INSTLIFE_BUILD_NUMBER")
			?? Environment.GetEnvironmentVariable("GITHUB_RUN_NUMBER");
		if (!string.IsNullOrEmpty(envNum) && int.TryParse(envNum, out int n) && n > 0)
		{
			return n;
		}
		return 0;
	}

	// Original InstLife icon (Assets/Icons): square version for legacy/round/default,
	// navy background + white foreground layers for Android adaptive icons.
	private static void ApplyIcons()
	{
		Texture2D full = LoadIcon("Assets/Icons/app_icon.png");
		Texture2D background = LoadIcon("Assets/Icons/app_icon_background.png");
		Texture2D foreground = LoadIcon("Assets/Icons/app_icon_foreground.png");
		if (full == null || background == null || foreground == null)
		{
			Debug.LogWarning("[InstLifeBuild] Icon textures missing in Assets/Icons; keeping current icons.");
			return;
		}
		PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { full }, IconKind.Any);
#if UNITY_ANDROID
		NamedBuildTarget android = NamedBuildTarget.Android;
		SetSingleLayerIcons(android, UnityEditor.Android.AndroidPlatformIconKind.Legacy, full);
		SetSingleLayerIcons(android, UnityEditor.Android.AndroidPlatformIconKind.Round, full);
		PlatformIcon[] adaptive = PlayerSettings.GetPlatformIcons(android, UnityEditor.Android.AndroidPlatformIconKind.Adaptive);
		foreach (PlatformIcon icon in adaptive)
		{
			icon.SetTextures(background, foreground); // layer 0 = background, layer 1 = foreground
		}
		PlayerSettings.SetPlatformIcons(android, UnityEditor.Android.AndroidPlatformIconKind.Adaptive, adaptive);
		Debug.Log("[InstLifeBuild] Icons set: " + adaptive.Length + " adaptive sizes.");
#endif
	}

	private static void SetSingleLayerIcons(NamedBuildTarget target, PlatformIconKind kind, Texture2D texture)
	{
		PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(target, kind);
		foreach (PlatformIcon icon in icons)
		{
			icon.SetTexture(texture);
		}
		PlayerSettings.SetPlatformIcons(target, kind, icons);
	}

	private static Texture2D LoadIcon(string path)
	{
		if (AssetImporter.GetAtPath(path) is TextureImporter importer)
		{
			bool changed = false;
			if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
			if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
			if (importer.npotScale != TextureImporterNPOTScale.None) { importer.npotScale = TextureImporterNPOTScale.None; changed = true; }
			if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; }
			if (changed) importer.SaveAndReimport();
		}
		return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
	}

	// Use an existing Android SDK / NDK / JDK instead of the copies Unity Hub installs inside the editor.
	private static void ApplyExternalToolsFromEnvironment()
	{
#if UNITY_ANDROID
		string sdk = Environment.GetEnvironmentVariable("INSTLIFE_ANDROID_SDK");
		string ndk = Environment.GetEnvironmentVariable("INSTLIFE_ANDROID_NDK");
		string jdk = Environment.GetEnvironmentVariable("INSTLIFE_JDK");
		if (!string.IsNullOrEmpty(sdk)) UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = sdk;
		if (!string.IsNullOrEmpty(ndk)) UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath = ndk;
		if (!string.IsNullOrEmpty(jdk)) UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath = jdk;
		Debug.Log("[InstLifeBuild] SDK=" + UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath +
			" NDK=" + UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath +
			" JDK=" + UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath);
#endif
	}

	// Signing key is passed in via environment variables so no password lives in project settings.
	// Without them, <repo>/signing/keystore.properties is used if present (the cloud build writes it
	// from GitHub secrets for the duration of the build; it's git-ignored and never committed).
	private static void ApplyKeystoreFromEnvironment()
	{
		string keystore = Environment.GetEnvironmentVariable("INSTLIFE_KEYSTORE");
		string alias = Environment.GetEnvironmentVariable("INSTLIFE_KEY_ALIAS");
		string pass = Environment.GetEnvironmentVariable("INSTLIFE_KEYSTORE_PASS");
		string propsPath = Path.Combine(ProjectRoot, "..", "signing", "keystore.properties");
		if (string.IsNullOrEmpty(keystore) && File.Exists(propsPath))
		{
			foreach (string line in File.ReadAllLines(propsPath))
			{
				int eq = line.IndexOf('=');
				if (eq <= 0) continue;
				string key = line.Substring(0, eq).Trim();
				string value = line.Substring(eq + 1).Trim();
				if (key == "keystore") keystore = Path.IsPathRooted(value) ? value : Path.GetFullPath(Path.Combine(Path.GetDirectoryName(propsPath), value));
				else if (key == "alias") alias = value;
				else if (key == "password") pass = value;
			}
			Debug.Log("[InstLifeBuild] Signing details from signing/keystore.properties.");
		}
		if (string.IsNullOrEmpty(keystore))
		{
			Debug.Log("[InstLifeBuild] No INSTLIFE_KEYSTORE set; Unity will sign with its debug key.");
			PlayerSettings.Android.useCustomKeystore = false;
			return;
		}
		PlayerSettings.Android.useCustomKeystore = true;
		PlayerSettings.Android.keystoreName = keystore;
		PlayerSettings.Android.keystorePass = pass;
		PlayerSettings.Android.keyaliasName = alias;
		PlayerSettings.Android.keyaliasPass = pass;
	}

	private static void Run(BuildPlayerOptions options)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(options.locationPathName));
		BuildReport report = BuildPipeline.BuildPlayer(options);
		BuildSummary summary = report.summary;
		Debug.Log("[InstLifeBuild] " + summary.result + " -> " + options.locationPathName +
			" (" + summary.totalErrors + " errors, " + summary.totalWarnings + " warnings, " + summary.totalSize / (1024 * 1024) + " MB)");
		if (summary.result != BuildResult.Succeeded)
		{
			EditorApplication.Exit(1);
		}
	}
}
