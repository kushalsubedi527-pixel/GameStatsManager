> Current status: the Windows test block is resolved. On 30 December 2026 the laptop owner turned Smart App Control off and the unchanged Windows suite passed 97 of 97 cases in Debug and Release. This guide is not evidence of a completed MP4.

# Screencast recording guide, target 9 minutes 30 seconds

This is a preparation guide, not a recorded demonstration. Narrate only what is actually visible. The final MP4 must be no longer than ten minutes. Practise once before recording. Increase console font size and keep microphone audio clear. Do not expose passwords, codes, unrelated messages or personal files.

## Before recording

1. Extract the package to a new writable folder. Open GameStatsManager.sln in Visual Studio. Restore/build before recording so the video does not wait on downloads.
2. Have the solution, source files, current UML, the actual 30 December 2026 Windows test output/TRX and archived Linux result files ready in separate windows/tabs.
3. Start Run-Recording-Demo.cmd. Each launch creates an EMPTY, unique .runtime/recording-* folder. It does not seed samples and never selects your normal live data.
4. Note the exact folder printed in the console. The path is also stored in %TEMP%/GameStats-Last-Recording-Directory.txt. For a restart demonstration, use that same path with the command below. Starting Run-Recording-Demo.cmd again creates a different empty folder.
5. Start your screen recorder with microphone capture. Verify a short test recording before the full take.

## Numbered demonstration sequence

| Time | Exact actions | What to explain in your own words |
| --- | --- | --- |
| 0:00-0:25 | Show solution, app project and test project, then menu. | GameStats Manager records players, games and gameplay; it persists JSON, writes TXT activity and exports CSV. |
| 0:25-1:15 | Menu 1: Alice. Menu 1: Bobby. Menu 1: alice to reject duplicate. Menu 3: select Bobby and rename to bobby. Menu 4: Space Race. | Usernames are case-insensitively unique; immutable GUID identity survives rename. Confirm the actual listing order. |
| 1:15-2:25 | Menu 7: Alice, Space Race, 1.25 hours, score 40. Repeat menu 7: Alice, Space Race, 2.50 hours, score 30. Menu 13: Space Race. Menu 9: select first gameplay, change to 0.50 hours and 10 points. Show menu 8 and menu 13 again. | Before correction Alice has 3.75 hours and best 40. After correction she has 3.00 hours and best 30. Totals and best are recomputed from current records. Read the actual screen; do not substitute expected output if it differs. |
| 2:25-3:20 | Menu 10: alice. Copy full Alice ID from menu 2 and repeat menu 10 using it. Search missing-user. Menu 11: mode 1. | Linear search finds exact ID or case-insensitive exact username. Insertion sort works on actual summaries and reports comparison with built-in ordering. |
| 3:20-4:05 | Menu 12. Menu 13: Space Race. Menu 14: type 2 and select Space Race. Open the exact exported CSV path shown. | Hours ranking and per-game high scores answer different questions. The exported CSV contains full player IDs and report data. |
| 4:05-5:00 | Show recording directory's library.json and activity.txt, then menu 0. Restart with the SAME data directory using the command below. Show menu 2 and menu 8. | Restart restores persisted records; the activity log records successful changes. Do not accidentally restart into a new empty folder. |
| 5:00-5:35 | Menu 16: Alice, type DELETE. The referenced-player deletion must be rejected. Start another input and use :cancel. | Relationships protect existing gameplay; rejected/cancelled operations must not publish an invalid snapshot. |
| 5:35-6:35 | Run `dotnet test tests\GameStats.Tests\GameStats.Tests.csproj` (or show the 30 December 2026 output/TRX) and show archived audit-results.trx and final-extraction.trx counters separately. | The 30 December 2026 Windows run passed all 97 MSTest cases in Debug and Release (0 failed, 0 skipped). The archived Linux run separately records 97 passing cases and 19 process checks. The 27 December block (0x800711C7) is history. |
| 6:35-8:00 | Open Application/Contracts.cs, LibraryService.cs, Infrastructure/JsonLibraryRepository.cs and Reports/Reports.cs. | Repository separates storage, dependencies enable fault injection, immutable state preserves invariants, save occurs before publishing state, and report subclasses share Template Method. Explain these real relationships with the UML. |
| 8:00-9:05 | Show genuine debugger captures W07-W14 and relevant archived failure/fix evidence. | Watch and Call Stack show the normal and deliberately malformed-data paths. The malformed fixture verified an existing handler; it was not a newly fixed bug. Explain a documented actual fix from Chapter 5 and its regression evidence. |
| 9:05-9:30 | Show restored normal state and conclude. | Describe the achieved functionality and acknowledge the backup-recovery/logging limitations. |

## Restart the exact recording directory

From PowerShell in the solution folder:

```powershell
$recordingDir = (Get-Content "$env:TEMP\GameStats-Last-Recording-Directory.txt" -Raw).Trim()
dotnet run --project src/GameStats.Console/GameStats.Console.csproj --configuration Release -- --data-dir $recordingDir
```

The startup banner must show the same recording directory. Do not use your normal AppData library for disposable examples.

## After recording

1. Play the whole MP4. Check microphone, readable text, actual outcomes, duration under ten minutes and no unrelated sensitive content.
2. Save it as GameStats-Screencast.mp4. Do not submit this guide as a substitute for the video.
3. Keep the recording data directory as the actual output of that demonstration. Existing samples/ are supplied sample artefacts, not a claim of the new recording's results.
4. Add only evidence you genuinely produced. The 30 December 2026 Windows run passed 97/97 cases in Debug and Release; state the actual environment and counts shown on screen when recording.
