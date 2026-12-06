# Setup and Conventions

## Base and Remotes (2026-12-05)
- On 2026-12-05, `agy/base` was checked out in `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`origin/sync/73-linux`).
- As of 2026-12-05, `origin/main` is `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d66d4f54285c4a4170502e4cf887481`. A detached read-only worktree was created at `/home/antigravity/wt-origin-main` for checking `ConditioningControlPanel/` WPF references.
- Remote `fork` points to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-05, `git ls-remote fork 'refs/heads/agy/s21-loc-chaos*'` returned empty (row not taken).

## Open PR Check (2026-12-05)
- On 2026-12-05, upstream open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching `CCP.Avalonia/Views/Chaos` were: #6320, #6294, #6285, #6272, #6225, #6223, #6215, #6154, #6141, #6137. None of them localize `CCP.Avalonia/Views/Chaos`.
- Reference localization PRs inspected on 2026-12-05: #6276 (`s21-loc-games-a`), #6286 (`s21-loc-games-b`), #6293 (`s21-loc-controls-a`), #6297 (`s21-loc-controls-b`).

## Localization and Test Conventions (2026-12-05)
- As of `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`, all ten language JSON files live in `CCP.Core/Localization/Languages/{de,en,es,fr,it,ja,ko,pt-BR,ru,zh-CN}.json`.
- Never change wording that WPF shows on `origin/main`. Where WPF has a `Loc` key for the same control, reuse that exact key. Only add a new key to all ten language files if WPF has none (dry, short, no em or en dashes, no exclamation marks in newly invented text; exact WPF English in `en.json`).
- Skip CB areas: Super, Brain Drain/Undertow, Readable Rows, Live Preview, presets door, pink comfort, PanelQuiet.
- Keep each pushed branch under 300 changed lines (insertions + deletions against its START ref, tests included). If more is needed, push `agy/s21-loc-chaos-a` first, then `agy/s21-loc-chaos-b` stacked on `-a`.
- Headless tests live in `Tests/CCP.Avalonia.Tests/ChaosLocTests.cs`, switch language to `de`, restore the previous language in `finally`, and avoid mutating shared `new SettingsService()` (use isolated temp settings if settings are touched).
- If emoji moves from `.cs`/`.axaml` to JSON, `IconGuardTests` checks `Tests/CCP.Avalonia.Tests/Baselines/icon-emoji.count`.
- Serialise all `dotnet build` and `dotnet test` commands on this 2-CPU / 8 GB RAM host with `flock -o /tmp/dotnet.lock` (learned on 2026-12-05 during `agy/s21-loc-chaos-a` `1bffe56700`: without `-o`, `VBCSCompiler` inherits the lock FD and stalls subsequent builds).
- Always run filtered tests: `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~ChaosLocTests"`.
- On 2026-12-05 (`1bffe56700`), `fx:IconLabel` inside a collapsed container did not subscribe to `LanguageChanged` when using `IconLabel.Key` because `OnAttachedToVisualTree` does not run while collapsed; prefer `Text="{loc:Str key}"` on `fx:IconLabel` so Avalonia binds immediately.
- On 2026-12-06 (reproduced on `1bffe56700`, pre-existing from `ChaosBackdropWindow.cs:226,237,272` on `be9ccf902a`), 4 existing tests that start a live Chaos run (`ChaosBackdropWindow` 30 fps `SKFilterQuality.High` software bicubic draw) and call `WindowExtensions.MouseDown()` livelock `Dispatcher.UIThread.RunJobs()` on this 2-CPU VM: `ChaosUnlockCardOverlayTests.Draft_lessons_wait_for_go_and_shower_waits_for_both_cards`, `ChaosUnlockCardOverlayTests.Lesson_pause_survives_queued_cards_and_cannot_be_lifted_by_manual_pause`, `ChaosRunHostTests.Bubble_right_click_casts_then_denies_at_scaled_click_and_stops_on_teardown`, and `ChaosRunHostTests.Toy_button_fires_on_click_counts_down_and_panic_closes_it`. Exclude those 4 tests when running `ChaosUnlockCardOverlayTests`/`ChaosRunHostTests` locally on this VM.
