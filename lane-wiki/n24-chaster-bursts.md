# Row N24: views-tab-chaster (FxBooked, FxLinking, FxLinked)

- On 2026-12-08, `w-n24` committed implementation at `3e1aa20854155fe6f34660f2f8f5d6b291680fc1` on `agy/1208-chaster-bursts` (5 files changed, 286 changed lines; `ChasterBurstEventsTests` 3/3 passed; combined 15/15 passed).
- Note on headless pointer-injection tests (2026-12-08): `w-n24` observed that existing tests injecting `w.MouseMove`/`w.MouseDown` (`StatRunPop_And_CapBloom_AnimateUnderFull_AndSkipUnderOff`, `PanicStopsAnActiveRowPop`, `LauncherPointerCometMovesAndParksOnLeaveRebuildAndDeactivation`) hang in headless mode on this VM (which triggered [dotnet-lock-hang.md](dotnet-lock-hang.md) during `w-n24`'s broader regression run).
- On 2026-12-08, `verifier` reviewed `3e1aa20854155fe6f34660f2f8f5d6b291680fc1` and returned `PASS` (board #12; 15/15 passed in 23s; 286/300 changed lines; `BubbleOverlay`, slider, `docs/avalonia-parity.html`, `ConditioningControlPanel/`, `.agents/` untouched).
- On 2026-12-08, coordinator pushed `3e1aa20854155fe6f34660f2f8f5d6b291680fc1` to `fork` as `refs/heads/agy/1208-chaster-bursts`.
