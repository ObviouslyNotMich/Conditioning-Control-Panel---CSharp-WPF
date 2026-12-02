# Recurring Problems and Lessons

## 2026-12-02: Native libvlc unavailable on Linux VM
- Observed during Row 3 (`s16-coreflash-disabled-recheck`) test run against `CC-Labs-it/Conditioning-Control-Panel@ad7690b55`: `FlashVoiceTests.Zero_gain_flash_reaches_the_real_backend_and_retains_its_duration` fails with `System.DllNotFoundException: Unable to load shared library 'libvlc'` because native `libvlc` is not installed on this VM.
- Action: Record this as a pre-existing VM environment failure in the final report; headless tests should use the existing audio/test seams rather than real LibVLC playback.

## 2026-12-02: Avoid duplicating WPF types already compiled with InternalsVisibleTo
- Observed in Row 3 (`CC-Labs-it/Conditioning-Control-Panel@a75923433`): `ConditioningControlPanel.csproj` references `CCP.Core` with `InternalsVisibleTo`, and already defines `ConditioningControlPanel.Services.FlashScheduleRule`. Keeping pure helpers on `CoreFlash` (or inside `CCP.Core` namespaces that do not collide) avoids duplicate-type conflicts on Windows builds.

## 2026-12-02: VBCSCompiler inherits `/tmp/dotnet.lock` under `flock`
- Observed during Row 2 (`s16-flash-window-fade-ramp`, `CC-Labs-it/Conditioning-Control-Panel@cee8715d3`): running `flock /tmp/dotnet.lock dotnet test ...` without disabling shared compilation spawns a long-lived `VBCSCompiler` daemon that inherits the lock file descriptor and holds `/tmp/dotnet.lock` for 10 minutes after `dotnet` exits.
- Action: Always pass `-p:UseSharedCompilation=false -nodeReuse:false` to `dotnet build` / `dotnet test` under `flock /tmp/dotnet.lock`, and run `dotnet build-server shutdown` if a stale compiler daemon holds the lock.

## 2026-12-02: Corrupted `~/.gitconfig` author from GitHub API rate limit at VM boot
- Observed by Row 3 Verifier on `a75923433`: VM setup had written a GitHub API rate-limit JSON snippet into `~/.gitconfig` `user.name` and `user.email`.
- Action: Set `git config --global user.name "Mich"` and `git config --global user.email "39614847+ObviouslyNotMich@users.noreply.github.com"` (matching existing `agy/*` commits), and always verify `git log -n 1 --format='%an <%ae>'` (amending our own commit if needed) before pushing to `fork`.

## 2026-12-02: `AppSettings.SuppressPerkNotifications = false` is a no-op
- Observed by Row 1 Verifier on `af58fe0be`: `AppSettings.SuppressPerkNotifications` delegates to `PerkEffectsRules.FromLegacySuppress`, where `true` raises `Full` to `NoCards` and `false` does nothing. Restoring `SuppressPerkNotifications` in test `finally` blocks leaks `PerkEffectsMode.NoCards` across the shared testhost.
- Action: Always save, set, and restore `CoreSettings.Current.PerkEffects` directly in tests.
