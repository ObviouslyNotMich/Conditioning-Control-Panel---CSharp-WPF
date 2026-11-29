# WPF origin/main vs sync/73-linux Line Offset (2026-11-29)

As of `ab1886865d` (`sync/73-linux`) vs `3e548931e` (`origin/main`), `ConditioningControlPanel/Services/Flash/FlashService.cs` on `sync/73-linux` has 6 extra lines (at L1052-1057 and L1680) relative to `origin/main`.

Port rule 10 requires citing WPF as `file:line` on `origin/main`, checked. Workers must inspect `git show origin/main:ConditioningControlPanel/Services/Flash/FlashService.cs` when writing WPF line citations in comments, tests, and `docs/avalonia-parity.html`.

Related: [row-plan.md](row-plan.md).
