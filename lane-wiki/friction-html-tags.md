# Recurring Problem: Pre-existing Malformed HTML Tags in Parity Rows (2026-12-05)

- Observed on `agy/s21-ledger-stale-b` (`9806a1f701` vs `be9ccf902a`, fixed in `f31b8139e4`): `docs/avalonia-parity.html:79` (`shell-browser`) already had a stray mid-note `</td>` at char 16780 (`...WebKitGTK 4.1 exists.</td> Remote video stop...`) and was missing the closing `</td>` before `</tr>`.
- Simply appending `</td>` at the end left 5 `<td>` and 6 `</td>` tags, causing `avalonia_docs.parse_row` to truncate cell 4 before the new `Rescouted 2026-12-05` sentence while `bad_lines` still passed.
- Prevention rule for all future workers and verifier passes: on every edited row, assert `line.count("<td>") == 5 and line.count("</td>") == 5` AND verify `avalonia_docs.parse_row(line)[1][4]` contains the full `Rescouted 2026-12-05` text before committing.
