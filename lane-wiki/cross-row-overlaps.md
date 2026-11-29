# Cross-Row Overlap & Deduplication Map — `agy3-scout3`

- **Date:** 2026-11-29
- **Refs:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`agy/base`) vs `3e548931e` (`origin/main`)

Several shared subsystems legitimately surfaced under two assigned rows in `agy3-scout3`. Every per-row section preserves its full context, while the master FREE table in `swarm-report-agy3-scout3.md` flags these overlaps explicitly so downstream coding lanes do not duplicate work:

| Shared Surface | Canonical Row | Secondary Row (Cross-Referenced) | Notes |
|---|---|---|---|
| **FYP main-window ownership + `SuspendMainWindowGlue` around ghost mode** | `chaos-webview-host` FREE #3 (remaining games + FYP) | `feat-fyp-host` FREE #3 (FYP-focused) | Keep FYP ghost suspend/resume with `feat-fyp-host` or land together with `chaos-webview-host` #3; coordinate with PR `#5749` (`dtrh`/`piecebypiece`). |
| **`AccountLookStore` + `LookWardrobe` + `LookRow`** | `feat-bubble-pop` FREE #5 & #6 (`LookWardrobe`/`LookRow` `Slot="bubble"`, `AccountLookStore`) | `game-prize-counter` FREE #3 & #13 (`PrizeCounterRelay.LooksProvider` + `Slot="word"`) | Land shared `AccountLookStore` + `LookWardrobe` + `LookRow` once; `game-prize-counter` adds `PrizeCounterRelay.LooksProvider`/`ProfileLoaded` + `SubliminalFeatureControl` `Slot="word"`. |
| **Prize Counter `CounterClosesBeforeHandOff` in legacy panic ladder** | `shell-main-window` FREE #2 (all games in `MainShellWindow.PanicKey.cs`) | `feat-fyp-host` FREE #7 (FYP-specific) | One ~55-line edit in `MainShellWindow.PanicKey.cs` covers Chaos descent (`IsDescending`), DtRH, Back Room/Breakout, and For You (PR `#5770` already covers Arcademy). |
| **Assets Nudge (Core `AssetsNudgePlan` + Avalonia `AssetsNudgeCard` + shell wiring)** | `shell-main-window` FREE #5 & #6 | `views-tab-assets` FREE #2 & #3 | Exact same 2-part feature; note PR `#5898` already takes `AppSettings.AssetsNudgeShown` and all 12 loc keys across 10 languages. |
| **External-row overlaps (outside `agy3-scout3`):** | | | |
| `ChaosHubWindow` Settings Readable Rows | `chaos-hub-window` FREE #3 | `s20-rows-companion` (external row) | Coordinate before implementing. |
| `LeashSelfCard` detail & `AvatarUrl` on `LeashSelfCard`/`LeashGateCard` | `views-tab-leash` FREE #2 & #7 | `feat-leash` (external row) | Coordinate with PR `#5975` (`agy-feat-leash`). |
| `WindowChromeHelper.RestoreOwnerOnClose` | `shell-windows-win32-gaps` FREE #1 | `views-deeper-editor-window` / `views-deeper-enhancement-player` (external rows) | Shared helper in `Win32Window.cs`. |
| `ShopTag` on `EmiOptionsWindow.DeskItems` | `game-prize-counter` FREE #8 | `win-emi-desk` (non-gap cross-ref) | Already consolidated under `game-prize-counter` FREE #8. |
