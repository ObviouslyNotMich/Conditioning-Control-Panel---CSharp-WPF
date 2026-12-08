# Swarm Report: agy19-chaster-promo

Base branch `agy/base`: `fc80458e67b2f28c710025826533ce9a6848c490` (`lp/candidate-1207`).

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| N24 | `agy/1208-chaster-bursts` | `3e1aa20854155fe6f34660f2f8f5d6b291680fc1` | done | 5 files (272+, 14-, 286 lines): `CCP.Avalonia/Views/Tabs/ChasterTabView.Fx.cs`, `ChasterTabView.axaml.cs`, `ChasterTabView.CalendarFx.cs`, `ChasterTabView.Comet.cs`, `Tests/CCP.Avalonia.Tests/ChasterBurstEventsTests.cs` | `ChasterBurstEventsTests` (3 passed, 0 failed); combined Chaster regression filter (15 passed, 0 failed) | Ported `FxBooked`, `FxLinking`, `FxLinked` and panic/close stop beating queued starts; `BubbleOverlay` and slider untouched. |
| N37 | `agy/1208-year-one-card` | `4b2746ae1463f56e1463f7c6d04f479f24ac274a` | done | 8 files (295+, 4-, 299 lines): `CCP.Avalonia/Views/Windows/PromoCardWindow.YearOne.cs`, `PromoCardWindow.Holiday.cs`, `PromoCardWindow.Art.cs`, `MainShellWindow.axaml.cs`, `MainShellWindow.ProfileCosmetics.cs`, `CCP.Avalonia/Platform/HolidayCardHead.cs`, `Tests/CCP.Avalonia.Tests/TestUserDataProfile.cs`, `YearOneCardTests.cs` | `YearOneCardTests|HolidayCardTests|WinterGiftHeadTests` (17 passed, 0 failed) | Ported Year One promo card and ladder/panic-to-Inbox wiring (Wear-them band skipped); all 17 `year_one_card_*` keys already present in all 10 language JSON files; EMI 0.58 scale wrapped in `LayoutTransformControl`. |

## Safety Path Red Test Failures (Before Fix)

### N24 (`ChasterBurstEventsTests.PanicAndClose_StopActiveBurstsAndComet_AndBeatQueuedStarts`)
```
Failed CCP.Avalonia.Tests.ChasterBurstEventsTests.PanicAndClose_StopActiveBurstsAndComet_AndBeatQueuedStarts [8 s]
Error Message:
 Assert.Null() Failure: Value is not null
Expected: null
Actual:   PerimeterCometAdorner { ActualThemeVariant = Dark, BackdropEffect = null, ... }
Stack Trace:
 at CCP.Avalonia.Tests.ChasterBurstEventsTests.<>c.<<PanicAndClose_StopActiveBurstsAndComet_AndBeatQueuedStarts>b__13_0>d.MoveNext() in .../Tests/CCP.Avalonia.Tests/ChasterBurstEventsTests.cs:line 220
Failed: 3, Passed: 0, Skipped: 0, Total: 3
```

### N37 (`YearOneCardTests.PanicFilesPendingYearOneOfferToInboxWithoutOpeningCard`)
```
Failed CCP.Avalonia.Tests.YearOneCardTests.PanicFilesPendingYearOneOfferToInboxWithoutOpeningCard [482 ms]
Error Message:
 Assert.Single() Failure: The collection did not contain any matching items
Expected:   (predicate expression)
Collection: []
Stack Trace:
 at CCP.Avalonia.Tests.YearOneCardTests.<>c.<<PanicFilesPendingYearOneOfferToInboxWithoutOpeningCard>b__6_0>d.MoveNext() in .../Tests/CCP.Avalonia.Tests/YearOneCardTests.cs:line 137
Failed: 2, Passed: 0, Skipped: 0, Total: 2
```

## Skipped Rows

None. Both assigned rows (N24 and N37) completed, passed verifier review, and pushed cleanly to `fork`.

## Tests That Already Failed on `agy/base` (`fc80458e67`)

- `CCP.Avalonia.Tests.ChasterMenuTests.PanicStopsAnActiveRowPop`: reproduced hang on unmodified `agy/base` (`fc80458e67`) under `dotnet test ... --blame-hang-timeout 20s` (testhost aborted after 20 s of inactivity on headless pointer injection).
- Worker `w-n24` also observed the same headless pointer-injection hang pattern (`w.MouseMove`/`w.MouseDown`) in two additional pre-existing tests untouched by N24: `CCP.Avalonia.Tests.PerimeterCometHostTests.LauncherPointerCometMovesAndParksOnLeaveRebuildAndDeactivation` (tests `LauncherWindow`) and `CCP.Avalonia.Tests.ChasterHoverAndClockFxTests.StatRunPop_And_CapBloom_AnimateUnderFull_AndSkipUnderOff`.
