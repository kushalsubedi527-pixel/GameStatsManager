"""Rebuild the editable design report from current verified project records.

Optional documentation tool: requires Python 3, python-docx and Pillow. Export the result
from Word to PDF after inserting required genuine evidence and updating details.
"""
from pathlib import Path
import csv
import json
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
AUDIT = ROOT / "evidence/audit"
summary = json.loads((AUDIT / "audit-summary.json").read_text())
coverage = summary["coverage"]
doc = Document()
section = doc.sections[0]
section.page_width, section.page_height = Inches(8.5), Inches(11)
section.top_margin = section.bottom_margin = section.left_margin = section.right_margin = Inches(1)
for name in ["Normal", "Title", "Subtitle", "Heading 1", "Heading 2", "Caption", "Header", "Footer"]:
    style = doc.styles[name]
    style.font.name = "Times New Roman"
    style.font.size = Pt(12 if name == "Normal" else 18 if name == "Title" else 15 if name == "Heading 1" else 12)
    style.font.color.rgb = RGBColor(0, 0, 0)
    style.paragraph_format.line_spacing = 1.1
    style.paragraph_format.space_after = Pt(6)
    if name.startswith("Heading"):
        style.paragraph_format.keep_with_next = True
    fonts = style.element.get_or_add_rPr().find(qn("w:rFonts"))
    if fonts is not None:
        for key in list(fonts.attrib):
            if key.endswith("Theme"):
                del fonts.attrib[key]
        for key in ["ascii", "hAnsi", "eastAsia", "cs"]:
            fonts.set(qn("w:" + key), "Times New Roman")
for border in doc.styles["Title"].element.xpath("./w:pPr/w:pBdr/w:bottom"):
    border.set(qn("w:val"), "nil")
footer = section.footer.paragraphs[0]
footer.alignment = 1
field = OxmlElement("w:fldSimple")
field.set(qn("w:instr"), "PAGE")
footer._p.append(field)
doc.core_properties.title = "GameStats Manager: design and project audit"
doc.core_properties.author = ""
doc.core_properties.comments = ""
figure = 0


def text(value):
    return doc.add_paragraph(value)


def heading(value, page=False):
    paragraph = doc.add_heading(value, level=1)
    paragraph.paragraph_format.page_break_before = page


def sub(value):
    doc.add_heading(value, level=2)


def table(headers, rows, widths):
    t = doc.add_table(rows=1, cols=len(headers))
    t.style = "Table Grid"
    t.autofit = False
    for column, width in zip(t.columns, widths):
        column.width = Inches(width)
    for cell, value in zip(t.rows[0].cells, headers):
        cell.text = value
    repeat = OxmlElement("w:tblHeader")
    t.rows[0]._tr.get_or_add_trPr().append(repeat)
    for row in rows:
        cells = t.add_row().cells
        for cell, value in zip(cells, row):
            cell.text = str(value)
    for index, row in enumerate(t.rows):
        for column, cell in enumerate(row.cells):
            cell.width = Inches(widths[column])
            for p in cell.paragraphs:
                p.paragraph_format.space_after = Pt(4)
                for run in p.runs:
                    run.font.name = "Times New Roman"
                    run.font.size = Pt(10)
                    run.bold = index == 0
            if index == 0:
                shading = OxmlElement("w:shd")
                shading.set(qn("w:fill"), "E9EEF2")
                cell._tc.get_or_add_tcPr().append(shading)
    return t


def image(name, caption, max_height=6.6):
    global figure
    path = ROOT / "docs/diagrams" / name
    with Image.open(path) as im:
        width = min(6.4, max_height * im.width / im.height)
    doc.add_picture(str(path), width=Inches(width))
    figure += 1
    doc.add_paragraph(f"Figure {figure}. {caption}", style="Caption")


def reference(text_value):
    p = doc.add_paragraph(text_value)
    for run in p.runs:
        run.font.size = Pt(10)


doc.add_paragraph("GameStats Manager", style="Title")
doc.add_paragraph("Design, implementation, testing and project audit", style="Subtitle")
text("CET2007: Functional Application Design and Development\nScenario 1: Game Library & Player Stats Manager")
text("Student name: [Pending]\nStudent ID: [Pending]\nInstitution: [Pending]\nTutor: [Pending]\nExact Canvas deadline: [Pending]")
text("Report date: 25 December 2026")
text("Evidence-completion draft. The available application and automated checks pass. Required genuine screenshots, Visual Studio debugging evidence, hosted repository verification, the actual MP4 and personal submission details remain incomplete. This is not the submission-ready version.")
text("The audit checked 46 traceability checkpoints: 37 complete, 5 partial and 4 blocked. Current results are 97 passing test cases and 19 passing process-level checks. No grade or 100% completion is claimed.")
heading("Contents", page=True)
sections = [
    "1. Introduction, background and objectives", "2. Requirements and assessment coverage",
    "3. Architecture, classes and design patterns", "4. Domain class diagram", "5. Service class diagram",
    "6. Reports and presentation class diagrams", "7. Use-case diagram", "8. Activity diagram",
    "9. Sequence diagram", "10. Algorithms and implementation", "11. Persistence, logs and error handling",
    "12. Testing methodology and actual results", "13. Genuine debugging reflection",
    "14. GitHub, Agile and evidence", "15. Final audit and remaining actions",
    "16. Limitations and conclusion", "17. References"]
for item in sections:
    text(item)
text("The linked contents navigate to native section headings. Full signatures, requirement rows, raw test output and measured coverage are supplied in the accompanying files.")
heading(sections[0], page=True)
sub("Background and problem statement")
text("A small indie studio needs reliable records of players and gameplay. Manually combining player names, hours and scores makes duplicated identities, lost progress and incorrect rankings more likely. GameStats Manager addresses this through a console interface, validated records, deterministic statistics and local file persistence.")
sub("Objectives")
text("Register and manage players; associate sessions with games; record and correct hours and scores; search by ID or exact username; rank real data; export usable reports; retain data across sessions; and demonstrate object-oriented design, patterns, algorithms, testing and development records.")
sub("Scope")
text("The application manages players, a minimal game catalogue and gameplay sessions. The catalogue is a justified project choice because unrelated games use different scoring scales. Authentication, playable games, multiplayer, payment, cloud storage and external game APIs are excluded.")
text("The later audit request adds safe CRUD deletion, use-case and activity diagrams. These additions do not change what the original brief expressly mandates. Deletion is confirmed in the console and never cascades through referenced players/games. The original class/sequence, testing, evidence and video requirements remain applicable.")
text("Approximately 50 hours is the assignment workload estimate, not a recorded elapsed development duration or an invented deadline. Canvas remains authoritative for submission dates.")
heading(sections[1], page=True)
table(["Area", "Marks", "Project response"], [
    ("Design/documentation",20,"UML, README, traceability, local board and draft report; required captures still missing"),
    ("OOP/design patterns",20,"Immutable models, interfaces, report inheritance/polymorphism, Repository and Template Method"),
    ("Collections/persistence/I/O",20,"Typed collections, strict JSON, detailed TXT log and safe publication"),
    ("Algorithms/code quality",20,"Linear search, manual insertion sort, built-in comparison and exception boundaries"),
    ("Testing",10,"97 executed passing cases; measured coverage; Visual Studio evidence pending"),
    ("Screencast",10,"Timed script and dataset prepared; actual MP4 pending")], [1.65,.55,4.3])
sub("Functional requirements")
text("Add/list/rename/delete players and games; record/list/correct/delete gameplay; preserve immutable IDs; search players by ID or username; sort by hours or username; show most-active and per-game high-score rankings; save/reload JSON; append TXT activity logs; export CSV; cancel safely; and reject invalid inputs and file data.")
sub("Non-functional requirements")
text("Reliability: no published memory change before successful persistence. Integrity: unique IDs/names, nonnegative statistics and valid references. Maintainability: small components with explicit dependencies. Reproducibility: solution/project files, pinned packages and lock files. Portability: net10.0 console APIs, with the target Windows environment still to verify. Usability: numbered choices, readable tables and explicit error/cancellation messages.")
text("The 46-row requirements.csv gives exact requirement wording, source, component, acceptance criterion, verification method, evidence, status and remaining action. Rows unpack overlapping criteria and are not separate marking allocations.")
heading(sections[2], page=True)
text("The standard .sln contains one C# console project and one MSTest project. Program constructs dependencies and holds the data-directory lock. ConsoleApplication coordinates interaction. ConsoleInput parses input/selections, ConsoleView formats output, and LibraryService coordinates validated changes and statistics.")
table(["Class or type group", "Responsibility and review result"], [
    ("Player, Game, GameplayRecord","Immutable IDs/values; constructors enforce names, references and numeric rules"),
    ("LibraryState","Copies collections, exposes read-only lists, validates nulls, uniqueness and relationships"),
    ("LibraryService","CRUD, summaries, reload and save-before-publish transaction coordination"),
    ("ILibraryRepository; IActivityLogger","Small storage/logging contracts used by production code and test replacements"),
    ("JsonLibraryRepository and four nested DTO types","Strict schema mapping, complete-file saves and validated loads; DTOs stay separate from domain models"),
    ("TextActivityLogger","UTC action/ID/value details; embedded line breaks escaped"),
    ("PlayerSearch; PlayerSorter","Explicit linear search, deterministic comparators and manual insertion sort"),
    ("ReportBase<T>; MostActiveReport; GameHighScoresReport","Shared generation workflow and differing selection/formatting behavior"),
    ("ReportData; OperationResult; PlayerSummary","Transport report rows, save warning/ID and calculated summaries"),
    ("CsvReportWriter","Validate rows, quote/protect fields, flush complete export and publish without overwrite"),
    ("ConsoleApplication; ConsoleInput; ConsoleView","Menu, cancellation, numbered/full-ID selection, confirmation and bounded display"),
    ("Program","Argument/error boundary, dependency composition, lock lifetime and exit codes")], [2.0,4.5])
sub("OOP, SOLID and patterns")
text("Read-only models and candidate snapshots encapsulate state. Repository/logger interfaces isolate file details. Report subclasses share Generate but override selection/formatting, demonstrating inheritance and runtime polymorphism.")
text("Repository centralizes persistence (Hieatt and Mee, 2003). One snapshot keeps related data together but rewrites the library per change. Template Method shares report steps (Refactoring.Guru, n.d.), with a fixed workflow that limits dynamic composition. Constructor injection requires no container.")
heading(sections[3], page=True)
image("domain.png", "Domain classes, read-only members and active-snapshot multiplicities.")
text("Each session references exactly one player and game; either parent can have zero or more sessions. Associations model active-snapshot membership. Composition is not asserted because immutable objects can be shared across snapshots. Diagram notation follows the UML baseline (Object Management Group, 2017).")
heading(sections[4], page=True)
image("services.png", "Application service, repository/logger contracts and interface realization.")
text("Selected signatures are shown for readability. The complete source-member CSV lists declared fields, properties, constructors, methods and interfaces. Runtime dependencies match these relationships. Deletion enters the same validated persistence workflow as creation and correction.")
heading(sections[5], page=True)
image("reports.png", "Report generalization and Template Method participants.", max_height=3.0)
image("presentation.png", "Console interaction, input and display responsibilities.", max_height=4.3)
heading(sections[6], page=True)
image("use-case.png", "Studio operator, system boundary and supported use cases.")
text("Change-player and change-game cases cover add, rename and safe delete; change-gameplay covers record, correct and delete. Read-only listing is separate. Include links describe persistence/logging in a successful mutation. Export extends viewing a ranking when an export was requested. Failure alternatives are documented in the activity and sequence views.")
heading(sections[7], page=True)
image("activity.png", "Record-gameplay activity, guards, cancellation and save/log outcomes.")
text("The save failure branch retains the previous state. The logging-failure branch reports a warning after the data has already been saved. The final activity node returns control to the menu; EOF then exits the outer loop. This avoids incorrectly claiming a rollback after a successful save.")
heading(sections[8], page=True)
image("record-gameplay-sequence.png", "Actual record-gameplay messages and ordered failure alternatives.")
text("The service validates IDs/values, creates a candidate, calls Save, publishes State only on success and then attempts logging. Invalid input does not reach Save. A failed save leaves current memory unchanged; log failure returns an OperationResult warning. Editable PlantUML and matching exports are supplied.")
heading(sections[9], page=True)
table(["Operation", "Implementation", "Complexity/behavior"], [
    ("Search","Explicit linear traversal","O(n) time, O(1) extra space; exact ID or trimmed case-insensitive username"),
    ("Sort","Manual insertion sort on a copy","O(n²) worst, O(n) best; O(n) copied-list storage"),
    ("Ordering check","Built-in OrderBy with same comparator","Complete ordered sequences compared on actual summaries"),
    ("Statistics","Dictionary aggregation","Expected O(s+n) before ordering, for s sessions and n players"),
    ("Gameplay display","Build player/game dictionaries once","Expected O(p+g+s); avoids repeated linear lookups per session")], [1.0,1.8,3.7])
table(["Rule", "Decision"], [
    ("Names and IDs","Immutable nonempty GUIDs. Unique trimmed usernames (3-30 letters/digits/_/-) and game titles (1-100 non-control characters)"),
    ("Hours/scores","decimal hours 0-24 per session, at most two fractional digits; nonnegative long score"),
    ("Statistics","Sum current sessions; maximum current score within one game; zero score differs from no record"),
    ("Ties","Descending hours/score, then ordinal case-insensitive username, then ID"),
    ("Correction/deletion","Correction retains session ID; deletion removes one session and recomputes statistics; referenced parents cannot be deleted"),
    ("Selection/cancellation","Current row number or full ID; exact DELETE confirmation; :cancel/EOF never commits partial input")], [1.2,5.3])
text("Most-active ranking includes registered players with no sessions; per-game score ranking excludes players with no score in that game. Scores across unrelated games are not combined. Numeric values use invariant persistence/report formatting. Empty reports retain headers.")
heading(sections[10], page=True)
text("System.Text.Json is built into the shared framework (Microsoft, 2026c). Schema version 1 requires SchemaVersion, Players, Games and Records, using separate DTOs. Unknown schemas, malformed/null entries, duplicate IDs/names and invalid relationships are rejected. Duplicate properties are explicitly disallowed (Microsoft, n.d.), and unmapped fields are rejected rather than ignored (Microsoft, 2025). Valid previous schema-1 files remain compatible.")
text("For each mutation the service builds a validated candidate, writes/flushed JSON through a same-directory temporary file, publishes it with replacement/backup or first-file move, then changes in-memory State. Cleanup does not mask an earlier I/O failure. First-run missing files give an empty library; a directory at the file path is not treated as an empty file. Malformed originals remain untouched. Concurrent application instances cannot hold the same storage lock.")
text("The TXT log includes UTC ISO 8601 time, action, record ID, relevant names/relations and values. Corrections identify before/after values. Escaped line breaks keep one physical log line per action. Logging failure after a data save produces a warning while retaining the successful change.")
text("CSV rows are validated before writing. Fields are quoted and embedded quotes doubled; formula-like prefixes are protected. A complete temporary export is flushed before a no-overwrite move publishes the report. Existing files are not replaced. Exported bytes are copied unchanged into test evidence, and exact values/ranking are independently checked.")
text("Safeguards cover ordinary filesystem and input failures, not every hardware/power-loss scenario. Only one generation of backup is kept. Do not edit active library files externally; the lock coordinates application instances, not arbitrary external editors.")
heading(sections[11], page=True)
text("The verified environment is Debian 13 Linux x64, .NET SDK 10.0.405/runtime 10.0.16. net10.0 is supported under .NET 10 LTS (Microsoft, 2026d); Windows requires a compatible Visual Studio/SDK combination (Microsoft, 2026a). Exact package dependencies are locked. MSTest uses explicit adapter/framework and test-host packages (Microsoft, 2026b), with Coverlet for actual coverage measurement (Microsoft, 2026e).")
table(["Verification", "Observed result"], [
    ("Clean Release solution build","PASS, zero warnings and zero errors"),
    ("MSTest","97 cases executed, 97 passed, zero failed/skipped"),
    ("Process-level system checks","19 passed, zero not run on this Linux environment"),
    ("Production line coverage",f"{coverage['lines-covered']}/{coverage['lines-valid']} = {coverage['line_percent']}%"),
    ("Production branch coverage",f"{coverage['branches-covered']}/{coverage['branches-valid']} = {coverage['branch_percent']}%"),
    ("Known-vulnerable dependency query","No vulnerable packages reported at audit time"),
    ("Target Windows / Visual Studio","NOT RUN"),
    ("Screenshot / MP4 execution evidence","NOT CAPTURED / NOT RECORDED")], [2.0,4.5])
text("Unit tests exercise models, duplication, boundaries, statistics, corrections, deletes, search/sort, report behavior and state preservation. Temporary-file integration tests exercise malformed/ambiguous JSON, backup/replacement failures, CSV publication and logs. Presentation checks run actual menu logic with controlled input. The process script launches the compiled application against disposable directories and checks restart, permissions, locks, CLI behavior and exports.")
text("Program is included in the production assembly coverage denominator but is exercised by separately launched process checks, so it has no in-process hits. Coverage is not proof of correctness. The runner emitted an auxiliary private-session-directory advisory; the explicitly requested TRX and coverage XML existed and were parsed. No success was inferred from a zero-test run or a build alone.")
text("Primary evidence: evidence/audit/test-output.txt, test-results/audit-results.trx, coverage.cobertura.xml, coverage-summary.json, system-results.json and dependency-audit.json. Earlier evidence outside audit/ records earlier development runs. [Insert actual test screenshot E16-tests.png.]")
heading(sections[12], page=True)
text("A real before-fix process reproduced an empty --data-dir argument crash: Path.GetFullPath was called before the exception boundary, giving an unhandled ArgumentException and Linux exit -6. Path resolution is now inside the try block; the process regression returns a controlled exit 1. Bad argument shapes return usage/exit 2 and --help returns 0.")
text("A second reproduction supplied SchemaVersion twice, first 999 then 1. The baseline started successfully because duplicate properties were accepted. Strict JSON settings now reject that input with controlled exit 1 and unchanged original bytes. Additional regressions cover null collections/items and unknown fields. The before-fix output is retained in before-fix-reproductions.json.")
text("An earlier actual malformed-file bug also required explicit InvalidDataException handling at startup and operation boundaries. Current regressions preserve the original corrupt file. All these records describe actual command-line observations, not an invented Visual Studio session.")
sub("Required Visual Studio verification")
text("Use a disposable corrupt-data folder. Break at JsonLibraryRepository.Load's exception-wrapping statement, inspect ex.Message in Watch/Locals and follow the Call Stack through LibraryService construction to Program. Continue to the controlled handler and confirm unchanged data. Inspect the path variable inside the corrected try block for the CLI case. Capture one or two real screenshots and record the observations actually made.")
text("[Pending: E17-debugger.png and E18-debugger-detail.png. The assignment's Visual Studio debugging evidence remains incomplete.]")
heading(sections[13], page=True)
text("Actual local commits and a verified portable Git bundle preserve development changes. Commit identity has not been rewritten as student activity. Commits record changes and history (GitHub, n.d.-b). No remote is configured, gh is not authenticated and the user deferred repository details; hosted contents, screenshots and source equality therefore remain unverified.")
text("The CSV/HTML board records current work and was updated during the audit. A simple similar board is permitted by the brief; hosting is optional. GitHub Projects is one available hosted choice (GitHub, n.d.-a). A real local board does not supply missing screenshot history. No earlier board state is reconstructed.")
table(["Available", "Still missing"], [
    ("Solution/source/tests, README, all diagram sources/exports","Actual hosted repository/commit/README evidence"),
    ("TRX, measured coverage, real console transcript and data","Real console/test screenshots"),
    ("Current backlog, board and audit progress record","Genuine board screenshots"),
    ("Documented actual defects, fixes and regressions","Visual Studio debugger screenshots and observations"),
    ("Timed 9:20 script and isolated demo dataset","Actual readable MP4, playback and <=10-minute check")], [3.2,3.3])
text("The current environment had no usable local browser binary, its browser download was unavailable, and the cloud browser could not access the local server. No screenshot or screen recording is claimed. The evidence checklist gives exact filenames and required captures. [Insert E01-E18 only after actually capturing them.]")
heading(sections[14], page=True)
table(["Checkpoint status", "Count", "Interpretation"], [
    ("PASS",37,"Verified in available code/execution/document scope"),
    ("PARTIAL",5,"Local implementation exists but required account/evidence component is missing"),
    ("BLOCKED",4,"Target-machine/account/declaration evidence unavailable"),
    ("Total",46,"Traceability checkpoints, not independent marks")], [1.5,.6,4.4])
text("Implemented improvements: controlled CLI paths/help, strict ambiguous/null JSON handling, safe confirmed CRUD, detailed one-line logs, complete CSV publication, indexed display lookups, measured coverage, 34 additional executed test cases, expanded process checks, missing use-case/activity diagrams, corrected class/sequence exports and expanded documentation/member inventories.")
table(["Remaining IDs", "Exact action"], [
    ("R18, R46","Supply repository URL/access, push real history, compare hosted files and capture commit/README evidence"),
    ("R20","Capture genuine board states and insert them; hosting is optional"),
    ("R22, R23","Perform actual Visual Studio debugging and capture 1-2 screenshots"),
    ("R24","Record/play the real application/tests/pattern explanation MP4 and verify <=10 minutes"),
    ("R25","Fill verified title/deadline details, insert all required screenshots and export final matching PDF"),
    ("R27","Complete the official declaration and Canvas upload personally; retain a duplicate"),
    ("R45","Capture the required screenshots; transcripts/diagrams are not substitutes")], [1.15,5.35])
text("The full final audit report is AUDIT-REPORT.md; exact requirements, acceptance checks and evidence are in requirements.csv. The package verification receipt documents fresh extraction. Remaining account/personal details were explicitly deferred by the user.")
heading(sections[15], page=True)
text("The implementation meets the available functional/code verification scope: validated management, stable statistics, real algorithms, safe local persistence, logs and exports. Manual insertion sort is appropriate to the small assignment dataset and demonstrates algorithmic understanding, but quadratic worst-case behavior limits scale. Storage is local and single-writer; score direction is fixed to higher-is-better. Backup rotation, session dates and richer filters are possible future work rather than required scope expansion.")
text("Reliability risks include filesystem access, invalid stored data, mismatched toolchains, missing evidence and packaging/recording errors. Prevention, detection and recovery are documented in risk-register.csv. The roadmap totals approximately 50 planned hours, with tests/documentation/evidence integrated throughout; it is not a fabricated time log.")
text("Conclusion: the application, current automated checks and available documentation have been audited and improved. Submission readiness remains NOT READY until the stated genuine evidence, target-machine checks and official submission details are completed. No code-only success is presented as completion of the entire assessment.")
heading(sections[16], page=True)
refs = [
    "GitHub (n.d.-a) Creating a project. Available at: https://docs.github.com/en/issues/planning-and-tracking-with-projects/creating-projects/creating-a-project (Accessed: 25 December 2026).",
    "GitHub (n.d.-b) Commits. Available at: https://docs.github.com/en/pull-requests/reference/commits (Accessed: 25 December 2026).",
    "Hieatt, E. and Mee, R. (2003) Repository, 5 March. Available at: https://martinfowler.com/eaaCatalog/repository.html (Accessed: 25 December 2026).",
    "Microsoft (2025) Handle unmapped members during deserialization, updated 31 January. Available at: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members (Accessed: 25 December 2026).",
    "Microsoft (2026a) .NET SDK, MSBuild, and Visual Studio versioning, updated 19 November. Available at: https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs (Accessed: 25 December 2026).",
    "Microsoft (2026b) Get started with MSTest, updated 1 October. Available at: https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-getting-started (Accessed: 25 December 2026).",
    "Microsoft (2026c) JSON serialization and deserialization in .NET - overview, updated 2 December. Available at: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview (Accessed: 25 December 2026).",
    "Microsoft (2026d) The official .NET support policy, updated 8 December. Available at: https://dotnet.microsoft.com/en-us/platform/support/policy (Accessed: 25 December 2026).",
    "Microsoft (2026e) Use code coverage for unit testing, updated 6 November. Available at: https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-code-coverage (Accessed: 25 December 2026).",
    "Microsoft (n.d.) JsonSerializerOptions.AllowDuplicateProperties. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.allowduplicateproperties?view=net-10.0 (Accessed: 25 December 2026).",
    "Object Management Group (2017) Unified Modeling Language specification, version 2.5.1. Available at: https://www.omg.org/spec/UML/2.5.1 (Accessed: 25 December 2026).",
    "Refactoring.Guru (n.d.) Template Method. Available at: https://refactoring.guru/design-patterns/template-method (Accessed: 25 December 2026)."]
text("All sources were inspected. Source dates and supported decisions are recorded in source-register.csv. Raw reference checks preserve two direct-client HTTP restrictions alongside successful source-content retrieval; they are not represented as HTTP 200 responses.")
for value in refs:
    reference(value)
# Build working contents anchors without relying on stale page-number fields.
anchors = {}
for index, p in enumerate(doc.paragraphs):
    if p.style.name == "Heading 1" and p.text != "Contents":
        name = "section_" + str(index)
        anchors[p.text] = name
        start, end = OxmlElement("w:bookmarkStart"), OxmlElement("w:bookmarkEnd")
        start.set(qn("w:id"), str(index))
        start.set(qn("w:name"), name)
        end.set(qn("w:id"), str(index))
        p._p.insert(0, start)
        p._p.append(end)
inside = False
for p in doc.paragraphs:
    if p.text == "Contents":
        inside = True
        continue
    if inside and p.style.name == "Heading 1":
        break
    if inside and p.text in anchors:
        label = p.text
        for child in list(p._p):
            if child.tag != qn("w:pPr"):
                p._p.remove(child)
        link, run, value = OxmlElement("w:hyperlink"), OxmlElement("w:r"), OxmlElement("w:t")
        link.set(qn("w:anchor"), anchors[label])
        value.text = label
        run.append(value)
        link.append(run)
        p._p.append(link)
doc.save(ROOT / "docs/GameStats-Design-Document.docx")
print("Updated editable design and audit report.")
