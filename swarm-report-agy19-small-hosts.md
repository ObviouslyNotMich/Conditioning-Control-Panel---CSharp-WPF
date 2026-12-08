# Swarm Report: agy19-small-hosts

Date: 2026-12-08
Base commit (`agy/base`, `lp/candidate-1207`): `fc80458e67b2f28c710025826533ce9a6848c490`
Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Rows

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| N29 (`chaos-webview-host`) | `agy/1208-webview-post-queue` | `a0741950e50948598552dd79845a64213baa5664` | done | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs`, `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs`, `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs`, `Tests/CCP.Avalonia.Tests/GameWindowPostQueueTests.cs` (203 changed lines) | `GameWindowPostQueueTests` + `JustDropHostBridgeTests` + `GameWindowTests.EveryHostedGame_EarlyReadyBoots` (30 passed, 0 failed; worker regression 43 passed, 0 failed) | Queues wire posts until `IsReady`, flushes FIFO, clears on close/panic (`ccp.content` left out, `GameWindow.Race.cs` untouched); red-before-fix failed 3/3 including close and panic tests. |
| N13 (`shell-play-tab`) | `agy/1208-arcademy-bag` | `38a7237721918a340906ef2a6f38819d4f95c909` | done | `CCP.Avalonia/Views/Games/GameWindow.ArcademyBridge.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.ArcademyBridge.cs` (147 changed lines) | `GameWindowTests` ArcademyBridge filter (9 passed, 0 failed) | Projected all 6 missing init settings bag keys (`loomSpirals`, `remoteCatalog`, `subLibrary`, `remoteMediaEnabled`, `remoteConsent`, `mediaSource`) matching WPF with `remoteConsent` read-only; red-before-fix failed 2/2. |
| N2 (`win-launcher`) | `agy/1208-launcher-dot` | `71c6d1c39c9ef41ed17b130c7738ce6947ea3f4d` | done | `CCP.Avalonia/Views/Windows/LauncherWindow.BadgeMotion.cs`, `CCP.Avalonia/Views/Windows/LauncherWindow.Fx.cs`, `CCP.Avalonia/Views/Windows/LauncherWindow.axaml.cs`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`, `Tests/CCP.Avalonia.Tests/LauncherFxTests.cs` (219 changed lines) | `LauncherFxTests.RunningDot` + `PanicSurfacesTests` (18 passed, 0 failed) | Ported running-dot breath on shared badge-motion clock (Full motion while running only, settles to 1.0/0.35 otherwise, stops on close and `PanicSurfaces` panic); red-before-fix failed 3/4 including close and panic tests. |

## Safety Path Red-Before-Fix Proof

- N29 (`GameWindowPostQueueTests`, before fix): 3 failed, 0 passed (`PostsBeforeReady_AreHeldAndFlushedFifoOnceReady` at `:84`, `CloseBeforeReady_ClearsQueuedPosts_AndLateReadyDoesNotFlush` at `:105`, `PanicBeforeReady_ClearsQueuedPosts_AndLateReadyDoesNotFlush` at `:124`, each failing `Assert.Empty()` because posts were delivered immediately before ready/close/panic).
- N13 (`GameWindowTests.ArcademyBridge`, before fix): 2 failed, 0 passed (`Arcademy_InitSettingsBagCarriesAllSixMediaAndLoomKeys` at `:276` expected `JArray` got `null`; `Arcademy_InitSettingsBagRemoteConsentIsReadOnlyNeverGranted` at `:324` expected `False` got `True`).
- N2 (`LauncherFxTests.RunningDot`, before fix): 3 failed, 1 passed (`RunningDot_BreathesOnlyWhileRunningWithFullMotion_AndStaysStillOtherwise` at `:264` expected `0.55` got `0.35`; `RunningDot_ParksOnDeactivateAndHide_AndStopsOnClose` at `:320` expected `1` got `0.775`; `RunningDot_StopsImmediatelyOnPanic_AndQueuedStartCannotResumeIt` at `:368` expected `0.35` got `0.775`).

## Skipped Rows

None. All 3 assigned rows completed, passed verification, and were pushed to `fork`.

## Tests That Already Failed on `agy/base`

None observed in the filtered headless test suites executed for rows N29, N13, and N2. The unfiltered `CCP.Avalonia.Tests` suite was not run per lane resource rules.

## Lane Wiki and Retrospective

Included under `lane-wiki/` (`index.md`, `lane-plan.md`, `worker-rules.md`, `dotnet-flock-gotcha.md`, `row-n29-webview-post-queue.md`, `row-n13-arcademy-bag.md`, `row-n2-launcher-dot.md`, and `retro.md` covering `w-n29-webview`).
