# Port Rules (`agy6-deeper-editor-n2`)

These rules win over any skill.

## Git & Worktree
1. Start from `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0fa52c86251ef369948d6e1860bac7aa5`) in a dedicated worktree under `/home/antigravity/wt/<row-id>`. Never rebase or squash commits already on PR #5892.
2. Never commit `.agents/` or scratch files into the branch.
3. Commit with standalone messages: `fix(<area>): ...` or `port(<area>): ...`.
4. Keep the row's own diff against START (`git diff --shortstat origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1..HEAD`) under 300 changed lines (insertions + deletions, tests included). If a row needs more, land the first self-contained part, mark it `partial`, and list what remains.
5. Do not push from the worker; the coordinator pushes after verifier PASS.

## WPF Parity & Safety
6. Read the WPF reference on `origin/main` (`git show origin/main:<path>`), plus PR #5892's own changes (`git diff $(git merge-base origin/port/7.2 HEAD) HEAD`).
7. Check WPF runtime behaviour, not only XAML: search `origin/main:ConditioningControlPanel/App.xaml.cs` and relevant services for class handlers, Loaded hooks, code-behind styles, and input/key routing (`Handled`).
8. Reuse trunk seams (one lock, one hook, one cancel path); never add a second.
9. Safety paths (panic, Lockdown, safeword, close, webcam, audio duck): use trunk's existing safe start/stop calls; stop must win over queued start. Include a test that fails without the fix and record the failure output.

## Tests & Build Serialization
10. Follow TDD: write the failing headless test FIRST, run it to prove it fails (red), implement the minimal fix, run it again to prove it passes (green).
11. Serialize ALL `dotnet` invocations with `flock -o /tmp/dotnet.lock` (see `dotnet-lock.md`):
    `flock -o /tmp/dotnet.lock timeout -k 10s 360s dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers -p:UseSharedCompilation=false --blame-hang-timeout 45s --filter "FullyQualifiedName~<YourTestClass>"`
12. NEVER run the full `CCP.Avalonia.Tests` suite (it hangs/OOMs on 2 CPU / 8 GB RAM). Always close windows (`ForceClose()`) in `finally` blocks so the test host exits cleanly.

## Docs, Ledger, Strings & Punctuation
13. Update ONLY PR #5892's own ledger row (`views-deeper-editor-window`) in `docs/avalonia-parity.html` so it stays true to the code. Touch no other rows. Never set status to `verified` (keep `stub`).
14. Every new user-facing string goes into all 10 files under `CCP.Core/Localization/Languages/*.json`.
15. Plain punctuation in all text you write (docs, comments, commit messages, strings): NO em dashes, NO en dashes, NO exclamation marks.
16. Cite WPF as `file:line` verified on `origin/main`, never from memory.
