# Swarm Report: agy15-flash

- Date: 2026-12-02
- Base branch `agy/base`: `61d197269321d31153ecb6a8687c34af303f666b` (`origin/avalonia-port/agy-r3-5724-flash-announce`)
- WPF reference `origin/main`: `5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a`
- Target fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- Lane wiki: `lane-wiki/index.md` (including `lane-wiki/retro.md` from Row 1 Worker retrospective)

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s16-flash-remix-burst` | `agy/s16-flash-remix-burst` | `1e79e2540cd9141c3a98ecb792f0d2cf843a7098` | done | `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs`, `Tests/CCP.Avalonia.Tests/FlashFadeAndUnduckTests.cs`, `Tests/CCP.Avalonia.Tests/JackpotRemixFlowTests.cs`, `docs/avalonia-parity.html` (+243/-9) | `FlashFadeAndUnduckTests` + `JackpotRemixFlowTests`: 12 pass / 0 fail | Fast-forward of PR #5997 (`61d197269`); wires Remix to `VoiceAfterLead`/`BurstLifetime`, decay haptic, solid click gate, perk visuals gate, remote feed; WPF `FlashService.cs:1089-1111,1537-1568,1782,1903-1905,2150-2151`. |
| `s16-flash-window-fade-ramp` | `agy/s16-flash-window-fade-ramp` | `be0ba3694fd5d9a4d0716f1768ba3524ed0ed729` | done | `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.Deck.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashExitTests.cs`, `docs/avalonia-parity.html` (+277/-19) | `FlashExitTests`: 5 pass / 0 fail; `Sync7bGentleTests`: 12 pass / 0 fail | Fast-forward of PR #6006 (`ad7690b55`); single 16 ms `_fadeTimer` with `ShouldWriteAlpha`, live opacity/fade/GentleVisuals sync, and clean mid-fade-in `Expire()` reversal; WPF `FlashService.cs:3496-3502,3555-3647`. |
| `s16-coreflash-disabled-recheck` | `agy/s16-coreflash-disabled-recheck` | `3b91a4e3adddba16ec863bee9999989c4af5dde3` | done | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Core/CoreFlash.cs`, `CCP.Core/Services/Content/PackMediaPool.cs`, `Tests/CCP.Avalonia.Tests/FlashPickTests.cs`, `Tests/CCP.Core.Tests/CoreFlashScheduleTests.cs`, `docs/avalonia-parity.html` (+230/-16) | `CoreFlashScheduleTests`: 17 pass / 0 fail; `FlashPickTests`: 4 pass / 0 fail; `core-guards.sh`: pass | Fast-forward of PR #6006 (`ad7690b55`); ports #1377 5 s disabled recheck on `CoreFlash` and resets `VoiceQueue`, `DiskBag`, and `PackImages` in `ReloadAssets()`; WPF `FlashScheduleRule.cs:13-34`, `FlashService.cs:525-531,884-896,915-946`. |
| `s16-flash-emi-moments` | `agy/s16-flash-emi-moments` | `0587c7d83a44657be60b00d4a192c46fffcb471a` | done | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Core/CoreFlash.cs`, `Tests/CCP.Avalonia.Tests/FlashCuesTests.cs`, `docs/avalonia-parity.html` (+164/-1) | `FlashCuesTests`: 10 pass / 0 fail; `CoreFlashScheduleTests`: 14 pass / 0 fail | Fast-forward of PR #6006 (`ad7690b55`); emits `flashesStarted`, `flashesStopped` (whole minutes), and `firstFlashEver` once at `TotalFlashImages == 1`; WPF `FlashService.cs:509-521,533,553,588-589,2218-2223`. |
| `s16-flash-raiseall-shared` | `agy/s16-flash-raiseall-shared` | `34c556662aee2a84c2ba65dc8cbfd0dd90a9dc00` | done | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Avalonia.Tests/FlashSharedStageTests.cs`, `docs/avalonia-parity.html` (+148/-13) | `FlashSharedStageTests`: 13 pass / 0 fail; related stage regressions: 42 pass / 0 fail | Fast-forward of PR #6006 (`ad7690b55`); `HostedFlash` tracks live stage/unified/fading state, `RaiseAll` lifts visible non-fading hosted stages (skipping unified during mandatory video), solid-mode ZIndex 1000, `SharedOverlayHost.cs` untouched; WPF `FlashService.cs:342-375,2100`. |

## Safety Path TDD Red Failures (Before Fix)

### Row 1 (`s16-flash-remix-burst`, audio ducking-release safety path)
Test: `CCP.Avalonia.Tests.FlashFadeAndUnduckTests.Remix_burst_ducks_for_voice_and_releases_unduck_even_after_stop`
```text
  Failed CCP.Avalonia.Tests.FlashFadeAndUnduckTests.Remix_burst_ducks_for_voice_and_releases_unduck_even_after_stop [1 s]
  Error Message:
   Assert.Equal() Failure: Values differ
Expected: 1
Actual:   0
  Stack Trace:
     at CCP.Avalonia.Tests.FlashFadeAndUnduckTests.<>c.<<Remix_burst_ducks_for_voice_and_releases_unduck_even_after_stop>b__3_0>d.MoveNext() in .../Tests/CCP.Avalonia.Tests/FlashFadeAndUnduckTests.cs:line 70
```

### Row 2 (`s16-flash-window-fade-ramp`, close during fade-in safety path)
Test: `CCP.Avalonia.Tests.FlashExitTests.Expire_during_fade_in_reverses_from_current_alpha_without_brightening_and_closes`
```text
  Failed CCP.Avalonia.Tests.FlashExitTests.Expire_during_fade_in_reverses_from_current_alpha_without_brightening_and_closes [4 s]
  Error Message:
   alpha brightened after Expire: 0.246 -> 0.277 (peak 0.246)
  Stack Trace:
     at CCP.Avalonia.Tests.FlashExitTests.<>c.<<Expire_during_fade_in_reverses_from_current_alpha_without_brightening_and_closes>b__2_0>d.MoveNext() in .../Tests/CCP.Avalonia.Tests/FlashExitTests.cs:line 82
```

## Skipped Rows
- None. All 5 assigned rows were checked against open PRs and fork refs, implemented, verified, and pushed.

## Tests That Already Failed on `agy/base` (VM Environment)
- `CCP.Avalonia.Tests.FlashVoiceTests.Zero_gain_flash_reaches_the_real_backend_and_retains_its_duration`: fails with `System.DllNotFoundException: Unable to load shared library 'libvlc'` because native `libvlc` (`libvlc-dev` / `vlc-plugin-base`) is not installed on this Linux VM (observed on both `61d197269` and `ad7690b55`).
- `CCP.Avalonia.Tests.FlashClipPlayerTests.NativePlayerDecodesIntoTheWindow`: skipped for the same missing native `libvlc` dependency.
