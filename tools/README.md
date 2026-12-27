# Verification tooling

## Real process-level verification

Build the solution in Release, then run:

```sh
python tools/verify_console.py
```

Requires Python 3 and a .NET 10 SDK on PATH. Set GAMESTATS_DOTNET to a specific dotnet executable only if necessary. The script creates disposable temporary directories; it never uses the application's normal live data location. It verifies 19 actual process-level checkpoints and writes raw/structured evidence under evidence/audit/.

