# Debugging record: malformed JSON escaped the startup handler

Status: genuine defect reproduced and corrected during command-line verification on 25 December 2026. Visual Studio debugger evidence is still required. This record does not claim that Visual Studio was used.

## Reproduction

1. Create an isolated data directory.
2. Write `{broken` to `library.json`.
3. Launch the application with `--data-dir` pointing to that directory.

Expected: a concise startup error, nonzero exit code and unchanged original JSON.

Observed before the fix: an unhandled `System.IO.InvalidDataException`, a stack trace and process exit code -6 on Linux. `JsonLibraryRepository.Load()` correctly wrapped malformed JSON, but the top-level exception filter did not include that exception type.

## Cause and correction

The filter covered `IOException`, `UnauthorizedAccessException` and `ArgumentException`. It incorrectly relied on the IOException branch to cover InvalidDataException. The actual observed exception was not caught by that filter. Add InvalidDataException explicitly to startup and console-operation exception filters.

After rebuilding, the same reproduction returned exit code 1 with a controlled startup message. The original `{broken` file was preserved. The automated end-to-end script now asserts this behavior and is retained as a regression check. Repository-level malformed-file tests also remain in the MSTest project.

## Visual Studio verification still to perform

Use an isolated test folder, never live data. Put a breakpoint on the `throw new InvalidDataException(...)` line in `JsonLibraryRepository.Load()`. Configure the console startup arguments as `--data-dir` followed by the isolated folder. Start debugging, inspect `ex.Message` in Watch or Locals, and inspect the Call Stack from repository load through the service constructor to Program. Capture one or two real screenshots. Step/continue to the startup handler and confirm the controlled exit and unchanged file. Record what was actually observed here.

Evidence pending: `E17-debugger.png`, `E18-debugger-detail.png`. Do not submit this section as a completed Visual Studio reflection before that verification.
