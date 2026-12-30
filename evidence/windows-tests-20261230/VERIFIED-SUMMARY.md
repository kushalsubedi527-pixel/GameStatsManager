# Windows test run, 30 December 2026

Status: **PASSED** on the Windows 11 laptop. This is a current Windows MSTest run, separate from the archived Debian Linux results and the earlier 27 December block.

The device owner turned Smart App Control off on the laptop (policy state now 0). No production or test source was changed for this run.

| Check | Actual result |
| --- | --- |
| Command (Debug) | `dotnet test tests\GameStats.Tests\GameStats.Tests.csproj -m:1 --nologo` |
| Debug result | Failed 0, Passed 97, Skipped 0, Total 97 |
| Command (Release) | `dotnet test tests\GameStats.Tests\GameStats.Tests.csproj -c Release -m:1 --nologo` |
| Release result | Failed 0, Passed 97, Skipped 0, Total 97 |
| TRX counters | total 97, executed 97, passed 97, failed 0, not executed 0 |
| TRX file | `windows-tests-20261230.trx` |
| Raw console summaries | `debug-test-output.txt`, `release-test-output.txt` |
| Supplied passing-test screenshot | `passing-test-screenshot.png` (owner's PowerShell capture: total 97, failed 0, succeeded 97, skipped 0) |

The 27 December diagnostic in `evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md` remains a historical record of the Application Control block (0x800711C7, zero executed tests). For test execution it is superseded by this run. The archived Linux results (97 passing MSTest cases, 19 process checks, 93.13% line and 85.71% branch coverage) are retained separately and were not repeated here.

Not covered by this record: the screencast MP4, the official Canvas declaration and the Canvas upload remain outstanding.
