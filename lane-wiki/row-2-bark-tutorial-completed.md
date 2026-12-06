# Row 2: s16-bark-tutorial-completed (2026-12-06)

- **Status:** done, verified, pushed to `fork` as `agy/s16-bark-tutorial-completed`
- **Commit:** `c78b1312ffda96dbdd15f78a17b256cbdde12d53` (`port(companion): wire TutorialCompleted bark source in BarkHead`)
- **START ref:** `origin/avalonia-port/agy-s14-remote-bark-triggers` (`4e4439da962592d6ec9605fe71f19edbcde23a48`)
- **Diff stat vs START:** 3 files changed, 41 insertions(+), 1 deletion(-)
  - `CCP.Avalonia/Platform/BarkHead.cs` (+4)
  - `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs` (+36)
  - `docs/avalonia-parity.html` (+1/-1 on `feat-companion-barks` row only, status `wired`)
- **WPF reference checked on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Companion/BarkService.cs:939-941`
  - `ConditioningControlPanel/App.xaml.cs:553,2349,3002` (Tutorial constructed before `Bark?.Start()`, matching `CCP.Avalonia/App.axaml.cs:1522,1590`)
  - `ConditioningControlPanel/Services/TutorialService.cs:254,548-563`
  - `ConditioningControlPanel/Resources/sounds/companion_audio/mods/builtin-ccp-default/bark_rules.json:2034-2048`
- **Tests:** `CompanionBarkHeadTests`
  - Red before fix: 2 failed / 51 passed / 53 total (`TutorialCompletionReachesBarkAndStopDetaches` finish and skip cases)
  - Green after fix (worker and verifier): 53 passed / 0 failed / 53 total
- **Duplicate PR check:** Verified none of #6076, #6090, #5994, #5974, #6290, #6307, #6365, #4797, #6014 wired `TutorialCompleted` into `BarkHead`.
- **Merge note:** Touches `BarkHead.WireSources`, same method as Row 1 (`s16-bark-video-sources`); will rebase cleanly after Row 1 lands.
