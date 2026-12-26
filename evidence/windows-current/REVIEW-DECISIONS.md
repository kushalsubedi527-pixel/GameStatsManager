# Review decisions and current document selection

Review date: 26 December 2026

## What the four supplied files are

| File | Purpose | Decision |
| --- | --- | --- |
| GameStats-Design-Report-revised.docx | Editable revised academic report, 31 pages in its supplied PDF counterpart | Use selected verified corrections; retain the current Windows evidence and status in the combined report. |
| GameStats-Design-Report-revised.pdf | Readable export of that revised report | Reference copy, not the current submission report. It still says the app and Visual Studio investigation are blocked. |
| GameStats-Audit-and-Checklist.md | Internal audit findings, proposed patches and pending-work list | Useful review input. Its historical Windows status and blanket defect labels require qualification. It is not the design report. |
| GameStats-corrected-UML.zip | Three corrected diagrams in DOT, SVG and PNG, plus a composite preview | Adopt services, reports and use-case assets after comparison to the implementation. The composite c.png is a preview and is omitted from the final project. |

## Accepted corrections

- Figures 2 and 3: service return types and protected report Title/Headers overrides correspond to the inspected C#.
- Figure 5: Export CSV includes View rankings. The actual Export method calls Generate and Show before CsvReportWriter.Write, so the viewing step is part of the export behavior.
- Test counts: 83 methods include four parameterized methods with 18 rows, yielding 97 cases. The archived TRX confirms 34 LibraryTests, 34 AuditRegressionTests, 21 PresentationTests and 8 FileTests.
- Complexity: per-game generation includes linear game lookup, so its bound includes g. Gameplay display remains expected O(p+g+r), with dictionary name lookups.
- Backup-only startup: missing library.json is currently treated as empty even if .bak exists. After a first new save, a subsequent File.Replace can replace the old backup. This is a source-supported risk; no new executable reproduction or fix is claimed here.
- Logging: successful mutations are recorded; export, reload and caught failures are not. The brief requires important actions, but does not explicitly require logging every read-only query. Broader event coverage is a documented improvement.
- ReportsRunPolymorphically checks header counts only. It should not be described as asserting complete ranking row values.
- Unnecessary author-facing editing instructions were removed from the academic report. Required declarations remain pending and must be truthful.

## Corrections not copied blindly

- The supplied revised report still says Windows application execution and Visual Studio investigation have not succeeded. Current genuine screenshots supersede those statements. Windows automated tests remain blocked separately.
- Its Table 7 applies O(g+r+p+k²) to Display gameplay while leaving the per-game ranking bound unchanged. Source inspection puts the g lookup in per-game report generation; the display loop does not sort k rows. The merged table corrects the appropriate row.
- The extra Ubuntu build/process rerun and old-commit reproductions are reported in the supplied prose, but no corresponding raw run logs accompany these four files. They are not adopted as newly verified runs. Existing archived Debian TRX/process records remain separate from the actual Windows screenshots.
- A recorded contributor identity is historical provenance, not a runtime code defect. The original Git bundle/transcript is retained. No identities, dates or commits are fabricated or reassigned.
- The internal audit says the brief was not available. This comparison did inspect the supplied CET2007 scenario, tasks and marking text. Canvas remains authoritative for current deadline and declaration requirements.

## Verification and limits

The current editor used a separate Linux workspace. No native Windows laptop control or new Windows execution was performed. The workspace has no dotnet executable, so production changes and new tests were not introduced in this documentation-only merge. Proposed backup/logging patches are still pending implementation and regression verification.

The updated package replaces nine diagram assets and adds the current report/evidence. It preserves all production/test source bytes and existing Git history. Screenshots remain genuine crops, not reconstructed output. An actual MP4, completed cover/declaration and hosted repository/Agile evidence are still outstanding.

## Sources checked

- Supplied CET2007 assignment text: Scenario 1, Tasks 1-4 and marking scheme.
- Current C# production/test source and archived TRX files.
- development-history.bundle, inspected through an isolated clone without rewriting it.
- Microsoft File.Replace documentation: https://learn.microsoft.com/en-us/dotnet/api/system.io.file.replace?view=net-10.0
- Repository pattern summary and attribution: https://martinfowler.com/eaaCatalog/repository.html

Use docs/GameStats-Design-Report.pdf as the current report. Do not submit multiple competing design-report drafts.
