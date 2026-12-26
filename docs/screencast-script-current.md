# Current screencast guide

Target 9 minutes 30 seconds. No completed recording is supplied. Use your own narration and genuine current screen output. Use a disposable demo directory, never replace live data. Follow the original assignment's disclosure/declaration requirements.

| Time | Show | Suggested narration |
| --- | --- | --- |
| 0:00-0:30 | Solution, two projects and actual app menu | This C# console application manages players, games and gameplay records. JSON persists the library, TXT records activity and CSV exports statistics. |
| 0:30-1:30 | Add a disposable player/game, reject a duplicate, list and rename | IDs remain fixed while names change. Validation rejects invalid or duplicate input before saving. |
| 1:30-2:45 | Two sessions, correction, gameplay list and game ranking | Totals and best scores are recomputed from records. For a clean example, 1.25 hours/40 points plus 2.50/30 initially gives 3.75 hours and best 40. Correcting the first to 0.50/10 gives 3.00 hours and best 30. Read the actual displayed values. |
| 2:45-3:45 | Username and full-ID search, missing result, manual hours sort | Search uses a linear traversal. Insertion sort operates on a copy and the screen compares its result with built-in ordering. Show the actual agreement result. |
| 3:45-4:45 | Most-active and per-game reports, export and open CSV | High scores belong to a selected game. CSV and screen reports share the report data. |
| 4:45-5:45 | Exit, restart same disposable directory, JSON and TXT | The records persist across restart. The log includes UTC timestamps and correction details. |
| 5:45-6:30 | Disposable deletion/cancellation and invalid input | Cancelling or rejecting an invalid operation leaves the state unchanged. A referenced player/game cannot be deleted. Demonstrate only what you actually perform. |
| 6:30-7:30 | Actual Test Explorer limitation and archived result files | On this Windows laptop, Application Control blocks GameStats.Tests.dll with error 0x800711C7, so zero tests execute. The archive separately records 97 passing cases and 19 process checks on Debian Linux. These are archived results, not a successful current Windows run. |
| 7:30-8:30 | Repository/logger interfaces, immutable models, ReportBase and derived reports | Constructor dependencies separate storage from service logic. Reports use Template Method with actual overridden steps. Explain tradeoffs using the real source. |
| 8:30-9:30 | Genuine debugger captures and negative-test terminal, then restored startup | A deliberately malformed temporary JSON file caused a parsing error. Watch and Call Stack helped inspect the failure. The application reported a controlled startup failure and exit 1; the reopened test content stayed {broken. This verified an existing handler rather than fixing a newly discovered defect. Temporary debug arguments and breakpoints were removed and normal live-data startup was restored. |

If a supported policy resolution later permits Windows tests, replace the blocked segment only after executing them and use the actual count and environment. Do not impersonate another person's voice. Review the whole MP4 for readable text, clear sound and a duration under ten minutes before submission.
