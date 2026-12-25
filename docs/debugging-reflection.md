# Genuine debugging reflection records

The following defects were observed during actual command-line verification. Visual Studio debugging is still required by the assignment and has not been claimed.

## Defect 1: empty data-directory argument

Reproduction: launch the original application with --data-dir followed by an empty string. Expected: a controlled input error. Actual before the fix: an unhandled ArgumentException from Path.GetFullPath with Linux exit code -6. The path was resolved before the try block.

Fix: resolve arguments and paths inside the existing exception boundary; add normal help handling. Actual regression: empty path returns a controlled error with exit 1, invalid argument shapes return usage with exit 2, and --help returns 0. The before-fix output is preserved in evidence/audit/before-fix-reproductions.json; subsequent checks are in system-results.json.

## Defect 2: ambiguous duplicate JSON keys

Reproduction: provide SchemaVersion twice, first 999 and then 1. Before the fix the application started with exit 0 because the default serializer accepted the last property value.

Fix: disallow duplicate JSON properties and unmapped fields, explicitly reject null collections/items, and retain original malformed files. The real startup regression now returns exit 1 and leaves the original bytes unchanged. Unit tests cover each malformed variant.

## Earlier encountered defect: malformed JSON escaped startup filter

An earlier actual run exposed an unhandled InvalidDataException on malformed JSON. The startup and operation filters were corrected explicitly. Current regressions preserve malformed data and return a controlled error.

## Visual Studio work still required

Use a disposable corrupt-data folder. In JsonLibraryRepository.Load, break at the InvalidDataException wrapping statement. Set startup arguments to --data-dir and that folder. Inspect ex.Message in Watch/Locals and the Call Stack through LibraryService construction to Program. Continue to the handler and confirm the file remains unchanged. For the CLI-path defect, inspect the path argument and Path.GetFullPath call inside the corrected try block. Capture one or two real debugger screenshots and write the observations actually made. No personal Visual Studio experience is invented here.
