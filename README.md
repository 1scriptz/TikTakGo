# TikTakGo

An **Ultimate Tic-Tac-Toe** game built in Unity, originally developed in 2018–2019 and revived for **Unity 6 (`6000.7.0f1`)**.

## What It Does

TikTakGo is a stylized Ultimate Tic-Tac-Toe game played on a 3×3 meta-grid of 3×3 local Tic-Tac-Toe boards (81 total slots).

- **Meta-Board Rules:** Winning a local 3×3 mini-game claims that cell on the larger 3×3 board. Where you place your mark inside a mini-game determines which mini-game your opponent must play in next. Win three mini-games in a row (horizontally, vertically, or diagonally) to win the match.
- **Single-Player AI & Local Play:** Includes an AI opponent powered by **Monte Carlo Tree Search (MCTS)** with **UCT** (Upper Confidence Bound applied to Trees) and configurable iteration counts per difficulty level.
- **Themes & Visuals:** Multiple selectable themed backgrounds (Forest, Desert, Space, Christmas, Fireworks), animated mark/line draws, particle effects (confetti & rockets), audio feedback, and custom camera/chromatic aberration effects.

## How It Works

### Project Structure

- **Main Scene:** `Assets/Scenes/SampleScene.unity` (core gameplay, UI, and managers).
- **Core Gameplay (`Assets/Scripts/GameBoard/`):**
  - `GameBoard.cs` — Spawns and lays out the 9×9 slot grid (`LocalGame` / `Slot`), manages turn state, win-line animations, and aspect-ratio scaling.
  - `LocalGame.cs`, `Slot.cs`, `Mark.cs`, `Line.cs` — Represent individual 3×3 boards, playable cells, X/O marks, and animated win lines.
- **AI Engine (`Assets/Scripts/AI/`):**
  - `MonteCarloTreeSearch.cs`, `UCT.cs`, `Node.cs`, `Tree.cs`, `State.cs`, `MCTSBoard.cs`, `Board.cs` — Asynchronous coroutine-based MCTS solver that simulates rollouts and selects the optimal next move without freezing the UI.
- **State, Events & UI (`Assets/Scripts/GameStateManager.cs`, `Assets/Scripts/Common/`, `Assets/Scripts/UI/`):**
  - `GameStateManager` tracks flow across `EntryScreen`, `MainMenu`, `LevelSelect`, `Options`, and `GameScreen`.
  - `EventManager`, `GameSettings`, `SoundManager`, and `ParticleSystemManager` coordinate decoupled game events, difficulty settings, SFX, and VFX.
  - `UI*` scripts drive animated panel transitions and menus using uGUI and TextMesh Pro.
- **Monetization & Analytics Stubs (`Assets/Scripts/Advertising/`, `Assets/Scripts/InAppPurchase/`, `Assets/Scripts/Analytics/`):**
  - `AdsManager`, `PurchaseManager`, `IAPCoreGame`, `AdjustManager`, and `TenjinManager` are kept as clean no-op stubs so all scene and UI references remain intact without external SDK dependencies.

## Getting Started

1. Open the project in **Unity `6000.7.0f1`** (or compatible Unity 6 release).
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press **Play** in the Unity Editor.

## Unity 6 Revival & Patch Notes

This project was originally built on Unity 2018–2019 and brought back to a clean, zero-error state in Unity `6000.7.0f1`.

### Fixes & Cleanup Applied
- **Resolved Unity IAP Assembly Collisions (`CS0433`):** Removed the legacy 2018 `Assets/Plugins/UnityPurchasing/`, `Assets/Plugins/UDP/`, and `Assets/Plugins/UnityChannel/` binaries that conflicted with Unity 6's `com.unity.purchasing` package, and removed `com.unity.purchasing` and `com.unity.ads` from `Packages/manifest.json`.
- **Removed Obsolete 2018 Mobile SDKs & Native Binaries:**
  - Removed `Assets/GoogleMobileAds/`, `Assets/PlayServicesResolver/` (broken version-suffixed DLLs), `Assets/Tenjin/`, `Assets/Editor/AdjustEditor.cs` (deprecated Xcode/Android post-build script), `Assets/Plugins/Android/` (pre-AndroidX Support Library v26 AARs & Tenjin JAR), `Assets/Plugins/iOS/`, and root `libTenjinSDK.a`.
- **Stubbed Ads, IAP & Analytics:** Replaced legacy AdMob, Unity IAP v2, Adjust, and Tenjin calls in `AdsManager.cs`, `IAPCoreGame.cs`, `PurchaseManager.cs`, `AdjustManager.cs`, and `TenjinManager.cs` with clean stubs while preserving serialized component fields and UI callbacks (zero missing scripts in `SampleScene.unity`).
- **Migrated Deprecated `WWW` API:** Updated `NetworkCheck.cs` and `UIEntryScreen.cs` from the removed `WWW` class to `UnityEngine.Networking.UnityWebRequest` with safe timeout/error handling.
- **Cleaned Legacy Branding & Dead URLs:** Removed legacy publisher company/organization identifiers, bundle IDs, and dead web URLs from `ProjectSettings.asset`, `SampleScene.unity`, `UIEntryScreen.cs`, `IAPProductCatalog.json`, and `subscription.asset`.
- **Tooling & Repo Hygiene:** Installed `com.unity.pipeline` (`1.1.0`) for Unity CLI/Editor integration and updated `.gitignore` for modern Unity 6 projects (ignoring `Library/`, `Logs/`, `Temp/`, `UserSettings/`, `.DS_Store`, `*.slnx`, and `.vscode/`).
