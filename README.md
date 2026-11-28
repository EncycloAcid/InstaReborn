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

## Achievements, world milestones and modern jobs

- **Achievements on the phone:** every former Play Games call now goes to `LocalAchievements`
  (`Assets/Scripts/LocalAchievements/`), which stores unlocks and personal bests in PlayerPrefs. Settings >
  View Achievements / View Leaderboards opens a trophy page (27 achievements + 5 personal records, the old
  leaderboards); an "Achievement unlocked" snackbar pops up on new unlocks.
- **World milestones:** `YearHandler` keeps the original four (electric cars now 2010-13, social media 2004-06,
  space tourism 2030-45, flying cars unchanged) and adds smartphones, Bitcoin, live streaming, esports, app-based
  delivery, remote work, AI assistants, self-driving cars and home robots, each in a random year from a range.
- **Modern jobs:** 13 new listings in `jobs.txt` (software developer, AI engineer, data scientist, streamer,
  content creator, esports player, delivery/rideshare driver, ...). The optional `<unlockedBy>` tag hides a job
  until its milestone has happened (Bitcoin Miner now waits for Bitcoin). `ModernCareers` gives them promotion
  ladders, and creator jobs get swinging income, follower growth and the odd viral hit.

- **Real companies:** 82 real companies (Apple, Google, Tesco, Toyota, McDonald's, HSBC, Pfizer, ...) in
  `Assets/Resources/RealCompanies/real_companies.txt`, mixed 22 per life into the generated company list by
  `RealCompanies`. Era-correct: founded year, IPO year (real ticker after it), renames (Facebook to Meta, Twitter
  to X) and closures (Lehman Brothers 2008, Blockbuster 2010, Toys R Us 2018) happen as the years pass and show
  in the events log. Working for a company that closes costs you the job. CEOs stay fictional.

## Safer saves

`SaveHandler` serialises in memory, writes `InstLifeSave.dat.tmp`, reads it back to verify, then rotates the
previous save into `.bak1`/`.bak2` and swaps the new file in. Loading falls back to the newest readable backup
(with a "Save Restored" message). The original wrote straight over its only save file, so a crash or error
mid-save could lose the life. Dying still deletes the save and its backups. The format is still BinaryFormatter.

## M3 Expressive UI (work in progress)

A visual-only Material 3 Expressive skin in `Assets/Scripts/M3Expressive/`; game logic is untouched.

- **Schemes:** "M3 Expressive Dark" (new default) and "M3 Expressive Light" added to `colour_schemes.txt`;
  the classic schemes still work and keep the classic look.
- **Shapes:** pill buttons/tabs/progress bars, 28dp cards and dialogs, 16dp fields, rounded list rows.
  Laid-out elements get their shape on a layout-ignored child layer (`M3Surface`) so layouts never change.
- **Motion:** spring press squish + pill→rounded shape morph, spring pop-in for dialogs and pages,
  animated nav-bar pill indicator (`M3Motion`, `M3NavIndicator`).
- **Icons:** the blurry 16px Fugue sprites are replaced by Material Icons Round glyphs
  (`M3IconMap`, font in `Assets/Resources/M3`, Apache-2.0 licence in `Assets/ThirdParty/MaterialIcons`).
- **Screen fit:** the scene's canvas is World Space at a fixed 1080x1920, so on phones taller than 16:9 the
  camera cropped the sides (oversized UI, cards and the Age! button cut off). `M3ScreenFit` resizes the canvas
  to the screen's aspect at the 1080px design width, refits the camera, re-anchors full-height pages so extra
  height goes to content, spreads the nav bar evenly, pads the events log, and renders text at screen density.
  PlayerPrefs `M3UiScale` (>1 = smaller UI) tunes the size.
- **Theme:** "M3 Expressive Auto" (new default) follows the phone's dark/light setting; Dark and Light can
  still be picked. Earlier builds' forced Dark default is moved to Auto once.
- **Interface Size:** Settings > UI slider (75-100%), applied live when the finger lifts.
- **Age! button:** M3 primary size (~50dp tall), aligned to the events card; events log has more line height.
- **Dev tool:** `Assets/Scripts/DevTools/UITour.cs` (Windows builds only): `InstLife.exe -uitour <dir>
  [-scheme "M3 Expressive Light"]` screenshots every tab.

Still in progress: tab colouring fix and clean page backgrounds were written but not yet verified on screen.
