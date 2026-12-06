# Row 1: s16-bark-video-sources (2026-12-06)

- **Status:** done, verified, pushed to `fork` as `agy/s16-bark-video-sources`
- **Commit:** `dc3cd35c0d6034464f93d6649cb37f52cc52b74b` (`port(companion): wire CoreEngine.Video lifecycle events into BarkHead`)
- **START ref:** `origin/avalonia-port/agy-s14-remote-bark-triggers` (`4e4439da962592d6ec9605fe71f19edbcde23a48`)
- **Diff stat vs START:** 3 files changed, 87 insertions(+), 1 deletion(-)
  - `CCP.Avalonia/Platform/BarkHead.cs` (+7)
  - `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs` (+79)
  - `docs/avalonia-parity.html` (+1/-1 on `feat-companion-barks` row only, status `wired`)
- **WPF reference checked on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Companion/BarkService.cs:690-699`
  - `ConditioningControlPanel/App.xaml.cs:2170,3002` (Video constructed before `Bark?.Start()`, matching `CCP.Avalonia/App.axaml.cs:1205,1590`)
- **Tests:** `CompanionBarkHeadTests`
  - Red before fix: 1 failed / 51 passed / 52 total (`VideoEventsReachBarkAndEmiAndStopDetaches` failed at line 276)
  - Green after fix (worker and verifier): 52 passed / 0 failed / 52 total
- **Duplicate PR check:** Verified none of #6076, #6090, #5994, #5974, #5978, #6290, #6307, #6365 wired `CoreEngine.Video` into `BarkHead.WireSources`.
- **Friction discovered:** VBCSCompiler inherited `flock /tmp/dotnet.lock` fd; mitigated for all subsequent workers by adding `--disable-build-servers` in [lane-setup.md](lane-setup.md).
