# Screencast plan and speaking script

Target 9 minutes 20 seconds, including the deletion segment below. Maximum 10 minutes. This file is a recording aid; no completed MP4 is included.

Prepare Visual Studio, Test Explorer, the solution, samples and a text editor. Use an isolated demo data directory. Copy `samples/library.json` into it only if it does not contain live data. Options 2, 5 and 8 show row numbers. Use the displayed number to select a record; full player/game IDs remain accepted. Use the actual player ID for the ID-search demonstration. Set startup command-line arguments to `--data-dir` followed by the full demo-folder path. Make a short trial recording to confirm readable text.

## 0:00-0:30 Purpose and menu

Action: launch the application and show its printed storage location and complete menu.

Speech: “This is GameStats Manager, a C# console application for managing players, games and gameplay statistics. It supports recording and correcting sessions, searching, sorting, reports, JSON persistence and TXT logging. The application and its MSTest project are in one Visual Studio solution.”

## 0:30-1:30 Player and game management

Actions: option 1, enter `DemoPlayer`; option 1 again, enter `demoplayer` to show duplicate rejection; option 2 to list players; option 4, add `Demo Arena`; option 5 to list games. If these names already exist, use different valid names.

Speech: “Player IDs remain fixed. Usernames are trimmed and must be unique without regard to case. Validation rejects this duplicate before saving a change. A small catalogue associates each score with a particular game.”

## 1:30-2:40 Sessions and correction

Actions: option 7; enter the listed player and game numbers; enter `1.25` and `100`. Repeat with `2.50` and `50`. Option 8 shows gameplay record numbers. Option 9 corrects the 100-point session to `0.50` hours and `10` points. Option 13 shows the selected game's ranking.

Speech: “Recording adds a separate session. The initial total is 3.75 hours with a best score of 100. After correcting the first session, total time is 3 hours and the best score becomes 50. Statistics are recomputed from current records, so correcting an earlier high score cannot leave an obsolete maximum.”

After showing correction, demonstrate option 18 with a disposable session: select it, type a different confirmation to cancel, then repeat and type DELETE. Show that deleting a linked player/game is refused until their sessions are removed. Keep this segment to 20 seconds by shortening the introductory player-management narration.

## 2:40-3:30 Search and validation

Actions: option 10, search `DEMOPLAYER`; repeat with the player's full ID from option 2 and then an unknown username. Start option 1 and enter `:cancel`. If time allows, demonstrate negative hours with option 7.

Speech: “Search is an explicit linear traversal, with O(n) time and constant extra space. Both ID and exact username search are available. Invalid values and cancelled input leave the saved data unchanged.”

## 3:30-4:20 Manual sorting

Actions: option 11, choose 1 for hours; repeat with 2 for username. Show the manual/built-in agreement message.

Speech: “This is a manually implemented insertion sort on actual player summaries. It uses deterministic tie-breaking and preserves stored order by sorting a copy. Worst-case time is O(n squared). A built-in ordering operation provides an independent comparison with the same ordering rule.”

## 4:20-5:20 Reports and CSV

Actions: option 12; option 13 with the selected game number; option 14, choose 1; repeat option 14 with 2 and the selected game number. Open one generated CSV.

Speech: “Most-active players are ranked by total hours. High scores are ranked within the selected game, avoiding comparisons between unrelated games. Screen and CSV output use the same report data. CSV values are quoted and formula-like text is protected.”

## 5:20-6:20 Persistence and logs

Actions: option 0 to exit; restart with the same data folder; option 2 and 8; open `library.json` and `activity.txt` from the printed directory.

Speech: “Each successful mutation is saved automatically. Startup validates schema version, values, unique IDs and relationships. The JSON file survived a process restart. Updates use a temporary file and replacement; the prior file becomes a backup. TXT logs use UTC timestamps. A failed log write is reported separately from a successful data save.”

## 6:20-7:35 Actual unit tests

Actions: switch to Test Explorer and run all tests. Show actual discovered/passed counts. Open aggregation, failed-save and malformed-file tests.

Speech: “The test project checks domain validation, duplicate records, aggregation, corrections, search, sorting, repository round trips, malformed data, logging and CSV behavior. The results visible here are from this actual execution. Controlled failure tests verify that a failed save does not publish a new in-memory state.”

Do not read a predetermined count if the actual suite has changed.

## 7:35-8:45 OOP and patterns

Actions: show `ILibraryRepository`, `JsonLibraryRepository`, `LibraryService`, `ReportBase<T>` and its two derived classes.

Speech: “The Repository boundary separates application behavior from JSON storage. Services depend on an interface, allowing controlled test replacements. Validated immutable models provide encapsulation. The report base class uses Template Method: Generate defines the shared workflow while derived classes provide selection and formatting. Calling through ReportBase demonstrates runtime polymorphism. The tradeoff is a fixed report workflow, which is sufficient for these two reports.”

## 8:45-9:20 Error handling and close

Actions: show the genuine debugger evidence and the controlled malformed-file result if already captured. Return to the solution.

Speech: “Actual malformed-file and CLI-path defects were found and corrected. JSON also rejects duplicate and unknown properties. The regression check verifies a controlled error and preservation of the original file. The remaining limitations are single-directory single-writer operation, local file storage and games where higher scores are better.”

Record with OBS or another available screen recorder. Use clear English narration, 1080p where practical and a readable console font. Record the real application and tests, not reconstructed output. Play the MP4 fully, verify its duration and include it only after checking readability and sound.
