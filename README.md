# GameStats Manager

CET2007 Scenario 1: Game Library & Player Stats Manager. This C# console application manages players, games and gameplay records; searches by stable ID or exact username; ranks activity and per-game scores; persists JSON, writes TXT activity logs and exports CSV reports.

## Submission links

- Selected submission repository: https://github.com/kushalsubedi527-pixel/GameStatsManager
- GitHub project board: https://github.com/users/kushalsubedi527-pixel/projects/2
- [Design report PDF](docs/GameStats-Design-Report.pdf) and [editable report](docs/GameStats-Design-Report.docx)
- [Editable draw.io UML and PNG/SVG exports](docs/diagrams/current-drawio)
- [Current Windows verification](evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md)
- [Windows test run, 30 December 2026: 97 passed](evidence/windows-tests-20261230/VERIFIED-SUMMARY.md)
- [Fresh GitHub captures, 30 December 2026](evidence/github-current-20261230/INDEX.md)
- [Remaining submission checklist](docs/submission-checklist.md)

The module clarification on 27 December permits either personal or college GitHub accounts and requires a public repository plus the project link at submission. This personal repository is selected because it retains the original development/integration history and existing board. The repository and project board were made public and both opened successfully in a signed-out browser on 27 December 2026. The college repository is a secondary copy, not the selected submission link.

## Verification status

On 27 December 2026 the supplied Windows build succeeded with **0 warnings and 0 errors**. Application Control then blocked test discovery for GameStats.Tests.dll (0x800711C7); that diagnostic remains a historical record in [Windows verification 27 December 2026](evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md).

**30 December 2026:** after the laptop owner turned Smart App Control off, both the Debug and Release Windows test runs passed: **97 passed, 0 failed, 0 skipped**. See [Windows test run 30 December 2026](evidence/windows-tests-20261230/VERIFIED-SUMMARY.md) for commands, raw console output and the TRX.

Archived Debian Linux evidence separately records **97 passing MSTest cases**, **19 process checks**, **93.13% line coverage** and **85.71% branch coverage**. Earlier Windows manual captures remain historical evidence.

## Open in Visual Studio 2026

1. Extract the ZIP to a normal writable folder. Do not open the solution inside the ZIP.
2. Open `GameStatsManager.sln`.
3. Install the .NET 10 SDK / .NET desktop development workload through Visual Studio Installer if prompted.
4. Allow NuGet package restore. The first restore needs internet access.
5. In Solution Explorer, right-click `GameStats.Console` and choose **Set as Startup Project**.
6. Press **Ctrl+F5** to run without debugging.
7. Open **Test > Test Explorer**, then choose **Run All Tests**.

The solution uses a standard `.sln`, a console project and a separate MSTest project. Production code has no external package dependency. Exact test package versions and transitive dependencies are locked in `packages.lock.json`.

## Quick Windows launch

After extraction, double-click `Run.cmd` for normal use, `Run-Demo.cmd` for isolated sample data, or `Test.cmd` to execute tests. These scripts require the .NET 10 SDK. The demo launcher creates a separate `.runtime/demo` folder and copies the sample library only if that folder has no library yet. It never replaces an existing library. The launchers have not been executed on Windows in this verification environment.

The menu groups player, game, gameplay and report actions. Listings show numbered choices, and successful selections confirm the chosen name. Full IDs remain available for exact search and CSV export. Long display text uses a visible `~` marker while complete stored values are preserved.

## Command line

Run these commands separately from the solution folder:

```sh
dotnet restore GameStatsManager.sln --locked-mode --disable-parallel -m:1
```

```sh
dotnet build GameStatsManager.sln --no-restore -m:1
```

```sh
dotnet test tests/GameStats.Tests/GameStats.Tests.csproj --no-restore -m:1 --logger "trx;LogFileName=results.trx"
```

```sh
dotnet run --project src/GameStats.Console -- --data-dir .runtime/demo
```

The single-worker switches make execution reproducible in constrained build environments. Visual Studio's regular build and Test Explorer are also supported by the project configuration but require verification on the target Windows machine.

## Data location and sample data

Without arguments, data is stored under the operating system's local application data folder in `GameStatsManager`. The application prints the exact location. Pass `--data-dir DIRECTORY` to select another directory.

Each data directory contains `library.json`, `library.json.bak` after a subsequent save, `activity.txt`, `session.lock` and a `reports` subdirectory after CSV export. `session.lock` may remain after exit; the operating-system file handle, not file existence, determines whether the directory is locked. Only one running instance may use a directory.

For an isolated demonstration, create `.runtime/demo`, copy `samples/library.json` into it, then use the command above. Never copy sample data over an existing live library. The files in `samples/` are demonstration material, not personal activity records.

Malformed, duplicate-property, unknown-property or null-record JSON and invalid relationships stop startup without resetting the original. Close the application, copy the affected file somewhere safe, inspect it, and restore a known valid backup manually. Unsupported schema versions are rejected. The application never silently discards malformed records.

## Menu and business rules

1 Add player; 2 list players; 3 rename player; 4 add game; 5 list games; 6 rename game; 7 record gameplay; 8 list gameplay; 9 correct gameplay; 10 search players; 11 sort players; 12 most active; 13 game high scores; 14 export CSV; 15 reload; 16 delete player; 17 delete game; 18 delete gameplay; 0 exit.

Enter `:cancel` at any data-entry prompt to return without committing an incomplete operation. End-of-input exits cleanly. For record selection, enter the row number shown in the current list, or paste a full nonempty GUID. Row numbers are temporary choices; persistent IDs remain unchanged. Search uses an exact, trimmed, case-insensitive username or a player ID.

Usernames contain 3-30 letters/digits/underscores/hyphens and are unique ignoring case. Game titles contain 1-100 non-control characters and are unique ignoring case. IDs are immutable. Hours use decimal precision, a decimal point and at most two fractional digits; each record accepts 0-24 hours. Scores are nonnegative 64-bit integers. The catalogue supports games in which a higher score is better.

Recording adds a session. Correction replaces one identified session while preserving its ID and player/game references. Totals and best scores are recalculated from current sessions. A recorded zero score is different from having no score. There is no global comparison of unrelated games' raw scores.

Deletion requires typing `DELETE` in the console. Players and games with gameplay records cannot be deleted; there is no cascading delete. Delete an unwanted session first. Deleting gameplay recalculates hours and scores from the remaining sessions. These CRUD additions follow the later audit request; the original scenario does not explicitly require deletion.

Most-active ranking uses descending total hours, then case-insensitive username, then ID. Game-score ranking uses descending best score, then username, then ID. Empty reports retain headers. Most-active reports include registered players with zero hours; game-score reports include only players with records for that game.

## Architecture and design choices

`Program.cs` constructs dependencies and holds the exclusive data-directory lock. `ConsoleApplication` owns interaction. `ConsoleInput` handles parsing, cancellation and numbered/full-ID selection. `ConsoleView` handles readable tables and colors, preserving plain redirected output. Validated immutable models prevent uncontrolled changes. `LibraryService` constructs a complete candidate state, saves it and only then publishes the in-memory change.

`ILibraryRepository` and `JsonLibraryRepository` implement a Repository boundary over the whole related dataset. `IActivityLogger` separates logging. A log-write failure after a successful save returns a warning and does not incorrectly claim the data was rolled back.

`ReportBase<T>.Generate()` implements Template Method: the shared workflow calls derived selection/ordering and formatting methods. `MostActiveReport` and `GameHighScoresReport` demonstrate inheritance and runtime polymorphism. Explicit constructor injection avoids a dependency-injection framework.

Linear search is O(n). Manual insertion sort is O(n²) worst case and O(n) best case, using an O(n) copied list so stored order is preserved. The console compares it with built-in ordering using the same tie-breaking comparator. Statistics use typed dictionaries for aggregation.

JSON schema version 1 uses PascalCase properties `SchemaVersion`, `Players`, `Games`, `Records`. Persistence DTOs are separate from validated domain classes. Saves flush a same-directory temporary file and publish it through file replacement, retaining the previous file as a backup. Hardware-level durability is not guaranteed. File access errors remain visible.

TXT log timestamps are UTC ISO 8601. Log entries include affected IDs, values and correction details; embedded line breaks are escaped. CSV fields are quoted, embedded quotes doubled, and formula-like text prefixed with an apostrophe. Exports are written completely to temporary files before publication; unique names and a no-overwrite move preserve existing reports.

## Audit verification

The archived audit covers 46 traceability checkpoints. The archived Linux automated results are 97 passing MSTest cases and 19 passing process-level system checks. The current Windows test runs on 30 December 2026 also passed all 97 MSTest cases in Debug and Release. Measured coverage is 93.13% of lines and 85.71% of branches in the production assembly. The entry point is tested by separate processes and has no in-process coverage hits. These figures are measurements, not proof that every environment or hardware failure is covered.

Read `evidence/audit/audit-summary.json`. Archived TRX, coverage XML and process-level results are under `evidence/audit/`.

To collect coverage:

```sh
dotnet test tests/GameStats.Tests/GameStats.Tests.csproj --no-restore -m:1 -c Release --collect:"XPlat Code Coverage" --results-directory evidence/local-tests
```

The separate process checks require a Release build and Python 3:

```sh
python tools/verify_console.py
```

Use `GAMESTATS_DOTNET` only when dotnet is not on PATH. The check creates disposable directories and preserves live application data. The class, use-case, activity and sequence diagrams are in `docs/diagrams/`; the latter two diagram types were added during the audit.

## Development history

The selected repository preserves its genuine development and integration commits. The downloadable submission package also includes the original local `development-history.bundle` as an archive. See `docs/github-and-agile.md` for history and repository guidance. Historical author and committer records are preserved. Future student-authored commits use the developer identity described in the handoff.

## Evidence and submission

See the current report, `docs/submission-checklist.md`, `docs/screencast-script-current.md`, `evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md` and `evidence/windows-tests-20261230/VERIFIED-SUMMARY.md`. Supplied student details, earlier evidence and public GitHub links are included. A script is not a completed recording. The actual MP4, official declaration and Canvas upload remain required. No Canvas submission is claimed.
