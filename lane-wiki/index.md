# Lane Wiki: agy6-misc-core-n2

Date: 2026-12-01

## Index

### Process and Conventions
- [lane-rules.md](lane-rules.md): Port rules, build serialization, WPF citation rules, and push procedure for agy6-misc-core-n2.
- [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md): Why `VBCSCompiler` holds `/tmp/dotnet.lock` and how `--disable-build-servers` fixes it.

### Rows
- [row1-session-resume-fix.md](row1-session-resume-fix.md): Done (`8f41bb69`). Fixed `SessionRunner.ResumeAfterEngineStart` Mind Wipe restart, deferred video/bubble-count holdback, and panic-during-resume safety.
- [row2-profile-spiral-offer.md](row2-profile-spiral-offer.md): Done (`3db4f8e1`). Wired held live migration offer into `MainShellWindow.ProfileSpiral` withhold gate (passed on second verification after concurrency fixes).
- [row3-glassroad-clips.md](row3-glassroad-clips.md): Done (`52948efd`). Added Scrolller video clips support (`clips = true`, `GoonOnlineMedia.ForGame`, `GlassroadPictures.Feed`) on non-Linux hosts while omitting `mediaOrigin`.
- [row4-lobby-tierlock-hold.md](row4-lobby-tierlock-hold.md): Done (`63079217`). Ported 30-minute `TierLockHold` race tier-refusal cache and aligned `WatchBadge` lock/state parity on top of PR #6018.

### Retrospectives
- [retro.md](retro.md): End-of-lane retrospective on Worker Row 2 (`6151a820f2c7355304192c3baa60fe7c`), covering `VBCSCompiler` lock inheritance, `SyncPush` background-thread concurrency checks, warning noise, mechanical guardrails, and stale PR scope.
