# Verification results

Verification date: 25 December 2026 (Asia/Kathmandu).

Environment: Debian 13 Linux x64; .NET SDK 10.0.405; runtime 10.0.16; MSBuild 18.9.25. MSTest framework/adapter 3.10.4; Microsoft.NET.Test.Sdk 18.13.0. SDK selection allows a stable .NET 10 feature band through global.json.

## Observed results

- Release solution build: PASS, zero warnings, zero errors.
- MSTest: PASS, 63 executed, 63 passed, zero failed, zero skipped. The total includes parameterized cases.
- Numbered selections, full-ID selection, cancellation, empty-list selection and whitespace/EOF exits: PASS. Unicode display truncation is checked without splitting text elements.
- Actual console workflows: PASS. Creation, repeated gameplay, correction, ID/username searches, manual/built-in sort comparison, rankings, two CSV exports, reload, process restart, duplicate/negative/malformed input, cancellation and EOF were exercised.
- Concurrent instance: PASS. The second process was refused while the first held the data-directory lock.
- Malformed startup file: PASS after a confirmed defect was fixed. Exit code 1, explanatory message, original file unchanged.
- JSON backup and repository round-trip: PASS in integration tests.
- Failed-save preservation: PASS using a controlled repository failure. This does not simulate every operating-system or hardware failure.
- TXT and CSV: PASS in tests and actual console checks. Raw output and generated demonstration files are included.

Actual test runner output includes an environment advisory about VSTEST_ARTIFACTS_DIRECTORY despite the updated test SDK. It did not prevent discovery or execution. No coverage percentage is claimed.

## Commands

SDK executable in the verification environment: `/tmp/gamestats-dotnet/dotnet`. On a configured computer use `dotnet` instead.

```sh
dotnet restore GameStatsManager.sln --locked-mode --disable-parallel -m:1
```

```sh
dotnet build GameStatsManager.sln --no-restore -m:1 -p:UseSharedCompilation=false -c Release
```

```sh
dotnet test tests/GameStats.Tests/GameStats.Tests.csproj --no-build --no-restore -m:1 -c Release --logger "trx;LogFileName=results.trx" --results-directory evidence/test-results
```

```sh
python tools/verify_console.py
```

The Python check requires a Release build and Python 3. It uses an isolated temporary data directory. Set GAMESTATS_DOTNET only if the SDK is not on PATH.

## Not run / outstanding

- Execution on the student's Windows computer and Visual Studio Test Explorer.
- Visual Studio breakpoint, Watch/Locals and Call Stack evidence.
- Comprehensive coverage instrumentation and all-platform power-loss behavior.
- GitHub remote, hosted Agile board and associated screenshots.
- Screencast recording, MP4 playback and duration check.
- Student details, academic declaration and Canvas upload.

See `package-verification.md` for the final fresh-extraction check. A passing build and tests do not make the whole assessment submission-ready while required evidence is missing.
