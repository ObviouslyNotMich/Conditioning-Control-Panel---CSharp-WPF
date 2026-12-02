# Lane Wiki Index (`agy6-deeper-editor-n2`)

## Lane Operations
- [setup.md](setup.md) - Environment, git refs, remote setup, open PR check, and WPF-vs-PR-base divergence noted on 2026-12-01.
- [port-rules.md](port-rules.md) - Binding port rules, test serialization, ledger hygiene, and diff budget for all workers and verifiers.
- [dotnet-lock.md](dotnet-lock.md) - Deadlock incident on 2026-12-01 and required `flock -o` + `--blame-hang-timeout` invocation.

## Rows & Findings
- [rows-log.md](rows-log.md) - Dated log of verified commits, test results, and per-row engineering findings.
- [avalonia-closing-order.md](avalonia-closing-order.md) - Avalonia 11 `OwnerWindowClosing` firing before owner `OnClosing` vs WPF, discovered on 2026-12-01 in Row 1 verification.
- [retro.md](retro.md) - Post-lane retrospective on worst worker session (`s14-deeper-force-close` + `dotnet.lock` deadlock) dated 2026-12-01.
