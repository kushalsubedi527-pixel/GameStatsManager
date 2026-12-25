"""Run real console-process checks in disposable directories; never touch live data."""
import csv
import datetime
import io
import json
import os
from pathlib import Path
import queue
import shutil
import subprocess
import tempfile
import threading

BASE = Path(__file__).resolve().parents[1]
DOTNET = os.environ.get("GAMESTATS_DOTNET") or shutil.which("dotnet")
APP = BASE / "src/GameStats.Console/bin/Release/net10.0/GameStats.Console.dll"
EVIDENCE = BASE / "evidence/audit"
if not DOTNET or not APP.exists():
    raise SystemExit("Install .NET 10 SDK and build the Release solution before running this check.")
EVIDENCE.mkdir(parents=True, exist_ok=True)
transcripts = []
results = []


def invoke(folder, lines=(), expected=0, arguments=None):
    args = [DOTNET, str(APP)] + (arguments if arguments is not None else ["--data-dir", str(folder)])
    process = subprocess.run(args, input="\n".join(lines) + ("\n" if lines else ""),
                             capture_output=True, text=True, timeout=25)
    output = process.stdout + process.stderr
    transcripts.append(output)
    assert process.returncode == expected, (args, process.returncode, output)
    return output


def case(name, check):
    check()
    results.append({"case": name, "status": "PASS"})
    print("PASS:", name, flush=True)


def loaded(folder):
    return json.loads((folder / "library.json").read_text())


def ready(process):
    lines = queue.Queue()
    threading.Thread(target=lambda: lines.put(process.stdout.readline()), daemon=True).start()
    first = lines.get(timeout=20)
    assert "GameStats Manager" in first, first
    return first


with tempfile.TemporaryDirectory(prefix="gamestats-system-") as temporary:
    root = Path(temporary)
    data = root / "primary"
    case("Empty library, invalid menu and EOF", lambda: (
        invoke(data, ["999", "0"]), invoke(data)))
    case("Create players and games", lambda: invoke(data, ["1", "Alice", "1", "Bobby", "4", "Space Race", "4", "Puzzle Quest", "0"]))
    state = loaded(data)
    alice, bobby = [x["Id"] for x in state["Players"]]
    race, puzzle = [x["Id"] for x in state["Games"]]
    case("Rename by numbered selection and immutable IDs", lambda: invoke(data, ["3", "1", "Alicia", "3", "1", "Alice", "6", "1", "Race", "6", "1", "Space Race", "0"]))
    assert loaded(data)["Players"][0]["Id"] == alice
    case("Repeated gameplay with full-ID selections", lambda: invoke(data, ["7", alice, race, "1.25", "100", "7", alice, race, "2.5", "50", "7", bobby, race, "3.75", "100", "7", alice, puzzle, "1", "999", "0"]))
    record = loaded(data)["Records"][0]["Id"]
    case("Correct a session and restart", lambda: invoke(data, ["9", record, ".5", "10", "0"]))
    assert loaded(data)["Records"][0]["Score"] == 10
    output = invoke(data, ["10", "ALICE", "10", alice, "10", "unknown", "11", "1", "11", "2", "12", "13", "1", "14", "1", "14", "2", "1", "15", "8", "0"])
    assert "agrees with built-in ordering: True" in output and "Player not found" in output
    assert "Saved data reloaded" in output
    results.append({"case": "Search, both sorting modes, rankings, export and reload", "status": "PASS"})
    reports = list((data / "reports").glob("*.csv"))
    exported = [list(csv.reader(io.StringIO(p.read_text()))) for p in reports]
    active = next(rows for rows in exported if rows[0] == ["Player ID", "Username", "Total hours"])
    scores = next(rows for rows in exported if "Best score" in rows[0])
    assert [row[1:] for row in active[1:]] == [["Alice", "4.00"], ["Bobby", "3.75"]]
    assert [row[1:] for row in scores[1:]] == [["Bobby", "100", "3.75"], ["Alice", "50", "3.00"]]
    results.append({"case": "Exact CSV ranking, hours, scores and IDs", "status": "PASS"})

    before = (data / "library.json").read_bytes()
    output = invoke(data, ["1", "ALICE", "4", "space race", "1", ":cancel", "7", "1", ":cancel", "7", "1", "1", "-1", "20", "7", "1", "1", "1", "-1", "7", "1", "1", "abc", "7", "1", "1", "1", "abc", "0"])
    assert (data / "library.json").read_bytes() == before and "Cancelled. No change made" in output
    results.append({"case": "Duplicates, invalid numbers, negative values and cancellation preserve state", "status": "PASS"})
    case("Confirmed deletion blocked for referenced parents", lambda: invoke(data, ["16", "1", "DELETE", "17", "1", "DELETE", "18", "1", "no", "0"]))
    assert (data / "library.json").read_bytes() == before

    deletion = root / "deletion"
    deletion.mkdir()
    shutil.copy(data / "library.json", deletion / "library.json")
    case("Delete best gameplay and recompute report", lambda: invoke(deletion, ["18", "2", "DELETE", "13", "1", "14", "2", "1", "0"]))
    delete_report = list(csv.reader(next((deletion / "reports").glob("*.csv")).open()))
    assert delete_report[2][1:] == ["Alice", "10", "0.50"]
    remaining = loaded(deletion)["Records"]
    commands = []
    for item in remaining:
        commands += ["18", item["Id"], "DELETE"]
    commands += ["16", alice, "DELETE", "17", race, "DELETE", "0"]
    case("Delete sessions, then unreferenced player/game; restart", lambda: invoke(deletion, commands))
    assert len(loaded(deletion)["Records"]) == 0 and len(loaded(deletion)["Players"]) == 1
    assert "GAMEPLAY_DELETED" in (deletion / "activity.txt").read_text()

    process = subprocess.Popen([DOTNET, str(APP), "--data-dir", str(data)], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True)
    try:
        first = ready(process)
        case("Second actual process is refused", lambda: invoke(data, ["0"], expected=1))
    finally:
        process.communicate("0\n", timeout=20)

    invalid_documents = ["{broken", "null", '{"SchemaVersion":2,"Players":[],"Games":[],"Records":[]}',
                         '{"SchemaVersion":99,"SchemaVersion":1,"Players":[],"Games":[],"Records":[]}',
                         '{"SchemaVersion":1,"Players":[null],"Games":[],"Records":[]}',
                         '{"SchemaVersion":1,"Players":[],"Games":[],"Records":[],"Unknown":true}']
    for index, document in enumerate(invalid_documents):
        folder = root / ("bad-" + str(index))
        folder.mkdir()
        path = folder / "library.json"
        path.write_text(document)
        invoke(folder, ["0"], expected=1)
        assert path.read_text() == document
    results.append({"case": "Malformed/null/unknown/duplicate JSON rejected and preserved", "status": "PASS"})
    case("CLI invalid arguments show usage", lambda: invoke(data, expected=2, arguments=["--unexpected"]))
    case("CLI empty data directory is controlled", lambda: invoke(data, expected=1, arguments=["--data-dir", ""]))
    case("CLI help exits successfully", lambda: invoke(data, arguments=["--help"]))

    failed = root / "failed-save"
    failed.mkdir()
    shutil.copy(data / "library.json", failed / "library.json")
    (failed / "library.json.bak").mkdir()
    output = invoke(failed, ["1", "Cindy", "2", "0"])
    assert "Operation failed" in output and (failed / "library.json").read_bytes() == before
    results.append({"case": "Actual failed file replacement preserves previous JSON", "status": "PASS"})

    process = subprocess.Popen([DOTNET, str(APP), "--data-dir", str(data)], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True)
    try:
        first = ready(process)
        (data / "library.json").write_text("{broken")
        output, errors = process.communicate("15\n2\n0\n", timeout=20)
        assert process.returncode == 0 and "Operation failed" in output and "Alice" in output
        assert (data / "library.json").read_text() == "{broken"
        transcripts.append(first + output + errors)
    finally:
        if process.poll() is None:
            process.kill()
            process.communicate()
        (data / "library.json").write_bytes(before)
    results.append({"case": "Failed live reload retains current memory and malformed file", "status": "PASS"})

    if os.name == "posix" and os.geteuid() != 0:
        denied = root / "denied"
        denied.mkdir()
        shutil.copy(data / "library.json", denied / "library.json")
        denied.chmod(0o500)
        try:
            invoke(denied, ["0"], expected=1)
            assert (denied / "library.json").read_bytes() == before
        finally:
            denied.chmod(0o700)
        results.append({"case": "Actual directory permission denial preserves data", "status": "PASS"})
    else:
        results.append({"case": "Actual directory permission denial", "status": "NOT RUN", "reason": "Requires non-root POSIX permissions"})

    copy = BASE / "evidence/e2e-output"
    copy.mkdir(exist_ok=True)
    for name in ["library.json", "activity.txt"]:
        shutil.copy(data / name, copy / name)
    for rows, name in [(active, "report-1.csv"), (scores, "report-2.csv")]:
        source = next(p for p in reports if list(csv.reader(io.StringIO(p.read_text()))) == rows)
        shutil.copyfile(source, copy / name)
        assert source.read_bytes() == (copy / name).read_bytes()

summary = {"verified_at_utc": datetime.datetime.now(datetime.timezone.utc).isoformat(),
           "checks": results, "passed": sum(x["status"] == "PASS" for x in results),
           "not_run": sum(x["status"] == "NOT RUN" for x in results)}
(EVIDENCE / "system-results.json").write_text(json.dumps(summary, indent=2))
(BASE / "evidence/console-transcript.txt").write_text("\n\n".join(transcripts))
(BASE / "evidence/e2e-results.txt").write_text(json.dumps(summary, indent=2))
print(f"Verified {summary['passed']} system checks; {summary['not_run']} not run.")
