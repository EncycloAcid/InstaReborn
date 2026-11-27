# InstLife offline rebuild (private)

A personal 64-bit Android rebuild of **InstLife 1.2.3**, a discontinued Unity game, so it runs on
current 64-bit-only phones. The original shipped as a 32-bit-only (armeabi-v7a) Unity 2017.3 / Mono
build, which newer phones refuse to install.

> **Keep this repository private.** The game's code, art and text belong to its owner. This repo is a
> personal backup, not for redistribution. The signing key is deliberately *not* in this repo.

## Layout

| Path | What it is |
| --- | --- |
| `unity-project/` | The game as a Unity 6 (6000.5.6f1) project, reconstructed from the APK with AssetRipper 2.0.0 |
| `unity-project/Assets/Editor/InstLifeBuild.cs` | Command-line build entry points (`BuildAndroid`, `BuildWindows`) |
| `unity-project/Assets/Icons/` | Original icon plus adaptive-icon background/foreground layers |
| `build-android.ps1` | One-step build + sign of the Android APK |
| `tools/make_icons.ps1` | Regenerates the icon layers from the original icon |
| `original/instlife-1.2.3-original.apk` | The original APK everything was rebuilt from |

## Building the APK

Needs Unity 6000.5.6f1 with **Android Build Support**, an Android SDK with NDK `27.2.12479018`, JDK 17,
and the signing folder (`instlife-offline.keystore` + `keystore.properties`) kept **outside** this repo.

```powershell
.\build-android.ps1                                 # default signing folder: C:\Users\tyqua\S\instlife-mod\signing
.\build-android.ps1 -SigningDir 'E:\backup\signing' # or wherever the key is kept
```

Output: `builds\android\InstLife-1.2.3-offline.apk` (package `com.instlife.offline`, ARM64, Android 8.0+).
Updates must be signed with the **same key** to install over an existing copy without losing saves.

## What was changed from the original

- **64-bit:** IL2CPP ARM64 build in Unity 6, 16 KB page-size aligned.
- **Dead online services removed:** Google Play Games (32-bit-only native lib), AdMob and Tapjoy SDKs.
- **Ad rewards:** the Debt, Cinema and Music Studio rewarded-ad buttons grant their reward directly
  (`AdManager.cs`); the between-lives ad is skipped.
- **Play Games buttons:** Sign out / Leaderboards / Achievements show an "Offline Build" message.
- **Unity 6 fixes:** `WWW` → `UnityWebRequest.EscapeURL`, `GetInstanceID()` → `GetHashCode()` in UIWidgets,
  misplaced `[SerializeField]` attributes removed, several UIWidgets files re-decompiled cleanly with ILSpy.
- **Startup crash fixes:** stand-in `DataPrivacyButton` (`Assets/Scripts/OfflineStubs`) so the colour-scheme
  code doesn't hit a missing button; company stock tickers skip empty words (`JobsHandler.companyGoesPublic`).
- **Packages trimmed:** Unity Analytics, In-App Purchasing, Collaborate and Multiplayer Center removed.
- **Icon:** original InstLife icon, including an adaptive icon for modern launchers.
