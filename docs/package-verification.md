# Fresh-extraction verification

Date: 25 December 2026 (Asia/Kathmandu).

The source package was extracted into a fresh directory, without bin/obj or an existing build. The extracted solution was used for these checks:

1. Locked dependency restore: PASS.
2. Release solution build: PASS, zero warnings and errors.
3. MSTest discovery/execution: PASS, 63 passed, zero failed or skipped.
4. Actual console workflows: PASS, including process restart and exports.
5. Malformed-data regression and concurrent-instance lock: PASS.
6. TXT and CSV inspection: PASS. Exported names, ranking, hours and scores match the demonstration fixtures.
7. Report DOCX rendered to a matching PDF: 16 pages, visually reviewed. Required screenshots remain clearly marked as pending.
8. ZIP structure and CRC: PASS; solution, source, tests and supporting files present. bin, obj, .vs, credentials and temporary build files excluded.

Raw fresh-folder restore/build/test output is in evidence/clean-*-output.txt, with clean-results.trx. Normal NuGet cache reuse was allowed; this was not an offline or empty-cache installation test.

Only verification receipts and Git history packaging were updated after this improved package was checked. Delivered application, test source and console verification script are byte-identical to the versions checked after extraction. Numbered-selection integration checks and exact CSV values passed. Windows CMD launchers are included but were not executed on Windows.

Not run: Windows Visual Studio execution/debugger screenshots, hosted GitHub/Agile evidence, actual MP4 recording/playback, official declaration and Canvas submission. The package is ready to open and continue working; the assessment is not yet submission-ready.
