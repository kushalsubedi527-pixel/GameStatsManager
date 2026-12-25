# Verification and documentation tools

## Real process-level verification

Build the solution in Release, then run:

```sh
python tools/verify_console.py
```

Requires Python 3 and a .NET 10 SDK on PATH. Set GAMESTATS_DOTNET to a specific dotnet executable only if necessary. The script creates disposable temporary directories; it never uses the application's normal live data location. It verifies 19 actual process-level checkpoints and writes raw/structured evidence under evidence/audit/.

## Editable report rebuild

Optional documentation tooling uses Python 3, python-docx and Pillow. These are not production application dependencies. Install them in your normal Python development environment if rebuilding the report:

```sh
python -m pip install python-docx Pillow
```

```sh
python tools/rebuild_documentation.py
```

The builder uses current audit-summary.json and the diagram exports. It leaves genuinely missing personal details/evidence visible. After editing the result in Word, update fields, inspect formatting and export the matching PDF. Do not rebuild over a manually completed report without retaining those authorised edits.
