> Historical record. Use README.md, the current design report and evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md for the latest submission/execution status. This dated record is retained for provenance.

# GameStats Manager final project audit

Audit date: 25 December 2026. Scope: existing CET2007 Scenario 1 solution, every source/configuration/document/data/diagram/test/evidence file, actual local Git history and available execution checks. The original assignment brief and later audit instructions were reconciled rather than treated as interchangeable requirements.

## Outcome and requirement counts

| Measure | Result |
|---|---:|
| Traceability checkpoints checked | 46 |
| Completed within the verified scope | 37 |
| Partially complete | 5 |
| Blocked / evidence unavailable | 4 |
| MSTest cases actually executed and passed | 97 |
| Failed / skipped MSTest cases | 0 / 0 |
| Process-level system checks passed | 19 |
| Measured production line coverage | 93.13% (420/451) |
| Measured branch coverage | 85.71% (228/266) |

Submission readiness: **NOT READY**. Application code and available verification pass. Required account, target-machine and recorded evidence is missing. No 100% completion or grade claim is made.

The 46 rows are traceability checkpoints, not 46 separately allocated marking items. Some checklist rows unpack overlapping rubric concepts. Added use-case/activity/CRUD requirements come from the later audit request; the original brief explicitly requires class and sequence diagrams and does not expressly require deletion. The matrix identifies its source and exact requirement wording for each row.

## Inspection and gap analysis

The 76-file delivered baseline was inventoried and read/parsed by artifact type, including ZIP members, source, projects, configuration, JSON/CSV/TXT files, Word/PDF content, diagram sources and exports, TRX data and Git bundle. Each C# declaration is listed in evidence/audit/source-members.csv. A final inventory validates the expanded deliverable.

| Finding | Basis | Implemented action |
|---|---|---|
| Empty --data-dir caused an unhandled exception | Actual before-fix process output | Moved path resolution inside the exception boundary; verified exit/help/usage cases |
| Duplicate JSON keys were accepted silently | Actual before-fix process output | Disabled duplicate and unmapped JSON properties; validated null collections/items |
| Delete workflows were absent | Full source inspection | Added confirmed deletes; restricted referenced parent deletion; recalculated statistics |
| CSV could be created before invalid rows failed | Code review | Validate rows first, write/flush a temporary file and publish without overwrite |
| Logs only contained IDs/counts | Source and log inspection | Added names, relation IDs, values and before/after correction details; escaped line breaks |
| Gameplay listing repeated linear lookups | Complexity review | Build player/game dictionaries once per listing |
| Coverage had not been measured | Existing evidence inspection | Added locked Coverlet collector and recorded real Cobertura results |
| Use-case and activity diagrams were missing | File inventory | Created and reviewed both |
| Diagrams/documentation needed final alignment | Cross-check against code | Updated method lists, deletion behavior, validation/failure branches and report sections |
| Verification script could re-encode copied CSV evidence | Script review | Preserve actual exported bytes and assert equality |
| Required execution/debugger screenshots and MP4 were absent | Evidence inventory | Recorded exact missing evidence and capture actions; did not fabricate substitutes |
| Hosted repository could not be inspected | No Git remote; gh not signed in | Kept account-dependent work pending at user's request |

## C# code and architecture verification

All declared classes, constructors, methods, properties and interfaces were inspected. The production solution remains two projects: a console application and a separate test project. Immutable models and copied read-only collections preserve encapsulation. Interfaces isolate JSON persistence and logging. ReportBase<T> and its two derived report types provide inheritance, Template Method and actual runtime polymorphism. Program remains the composition/entry point, while input, output, application behavior and infrastructure have separate responsibilities.

Clean Release build: PASS, zero warnings and zero errors. Source whitespace formatting/checks pass; raw transcripts intentionally retain actual console spacing. No unfinished methods, hidden runtime package requirements or fabricated authorship/history were added. The dependency audit reported no known vulnerable packages at inspection time. It is a current package-service result, not a security guarantee.

## UML verification

Class, use-case, activity and sequence diagrams are supplied as editable sources plus SVG/PNG exports. Selected class views show the domain, service/contracts, report hierarchy and presentation helpers. The source-member inventory provides complete signatures beyond diagram summaries. Associations are used for active snapshot membership; composition is not asserted incorrectly for immutable objects shared across snapshots. Interface realization uses dashed lines and hollow triangles; report inheritance uses generalization. Actor/use-case boundaries, include/extend direction, decision guards and save-before-publish ordering were reviewed.

## Testing verification

97 MSTest cases pass, including original domain tests, temporary-file integration checks, presentation interactions and audit regressions. The separate process script passes 19 system/functional/negative/boundary/regression checkpoints on disposable data. It exercises create/read/update/delete, both search forms, both sorting choices, rankings, exact CSV values, TXT details, cancellation, EOF, restart, concurrent instances, malformed data, failed file replacement, failed reload and actual directory permission denial.

Coverage is 420/451 lines and 228/266 branches in the production assembly. Program is included in the denominator but runs in separately launched processes, so it has no in-process hits. The auxiliary runner session-directory advisory did not remove the explicitly requested TRX or coverage XML; both were parsed and verified. Windows and Visual Studio execution are NOT RUN.

## Documentation and GitHub verification

The existing Word/PDF design report now covers introduction/background/problem, objectives, scope, functional/non-functional requirements, architecture/class descriptions, all requested UML types, OOP/patterns, algorithms, persistence, tests, genuine debugging records, evidence status, limitations, conclusion and Harvard references. Visible placeholders identify missing personal details and screenshots. Bibliography sources were inspected; raw HTTP restrictions on two sites are recorded separately from successful source-content retrieval.

The local repository and portable Git bundle contain genuine sequential commits. No remote is configured and gh is not authenticated. The user explicitly deferred repository/title/deadline details, so hosted files, commit screenshots and remote/source equality cannot be verified. The local Agile board was updated with actual work; its existence does not supply the missing screenshot evidence or hosted history.

## Remaining issues and exact actions

| IDs | Missing item | Required action |
|---|---|---|
| R18, R46 | Hosted repository and comparison | Supply repository URL/access, push actual history, compare source/README/diagrams/tests, capture real commits/README |
| R20 | Agile screenshots | Capture genuine current and subsequent board states; insert them. Hosting is optional under the brief |
| R22, R23 | Visual Studio debugger evidence | Reproduce a real documented defect using breakpoints, Watch/Locals and Call Stack; capture 1-2 actual screenshots and complete the reflection |
| R24 | Actual MP4 | Record the real application, tests and pattern explanation, play it fully and verify <=10 minutes |
| R25 | Submission document details/evidence | Provide student/title/deadline details, insert required captures, refresh contents and export final PDF |
| R27 | Official declaration and Canvas work | Complete the official form truthfully, verify deadline, upload personally and retain a duplicate |
| R45 | Required real screenshots | Capture the exact list in evidence-checklist.md. Current runtime transcripts and diagrams are not screenshot substitutes |

The supplied Visual Studio start-screen image is preserved as environment context only; it does not demonstrate the application, tests or debugger. The environment had no usable local browser binary; the browser download was unavailable, and the cloud browser could not access the local project server. No screenshot or MP4 capture is claimed. No security protection was disabled to bypass this limitation. All remaining non-account/non-target-machine implementation and verification work has been completed within the documented scope.

## Contributor and project metadata follow-up

A complete delivered-file scan covered source/comments, README/documentation, project/configuration and dependency locks, generated reports/diagrams, evidence and portable history. DOCX core/XML properties and PDF text/metadata were inspected. No unnecessary provider or bot references were found in current application code, comments, README or report content. Technical build/test/rendering dependencies and genuine execution evidence were retained. No local workflow files or package Author/Company overrides were present.

Local Git configuration now uses Kushal Subedi <kushalsubedi527@gmail.com> for future genuine student-authored commits. No new commit was made under that identity. Original author/committer records, dates, messages, commit hashes and branches in the existing repository remain unchanged. The previously relabelled portable transcript/bundle were brought back into agreement with the original repository; historical tool attribution remains where it is a legitimate record.

GitHub Contributors, email/profile association and hosted automated contributions could not be verified: no remote is configured and gh is not authenticated. Git controls commit author/committer fields; GitHub controls account association and contributor displays. See github-and-agile.md for the official sources and exact configuration commands. Application/project/test file hashes are unchanged, so this metadata-only follow-up did not rerun the previously passing 97 unit cases and 19 process checks.

## Complete Git authorship investigation

All six reachable commits across two local branches were inspected as underlying Git objects, including parent hashes, separate author/committer identities and timestamps, messages and changed paths. All reflogs and references were inspected. There are no tags, merge commits, author/committer mismatches or additional correction commits in the current repository. Strict full Git fsck passes without reported missing/corrupt or dangling objects.

| Original hash (unchanged) | Author and committer | Finding |
|---|---|---|
| `81db80b1ff39af64af43e498f872765d5ed863b6` | Recorded historical contributor (see verified Git evidence) | Retain: this session records the assistant creating and committing these audit/documentation changes; no evidence of student-authored misattribution. |
| `b938fb716d7903a80403cae7f73d654b3f39b8f6` | Project Development &lt;development@localhost&gt; | Retain: assistant implemented and committed these robustness fixes and regression tests in this session. |
| `9cf381c42705e459afd25797f7abab63a10d385e` | Project Development &lt;development@localhost&gt; | Retain: original development identity recorded. Repository objects/reflogs do not independently establish personal authorship by Kushal Subedi; no verified correction. |
| `7b7378243eafd6fbc4cd6d213fc5eaa988baad16` | Project Development &lt;development@localhost&gt; | Retain: original development identity recorded. Repository objects/reflogs do not independently establish personal authorship by Kushal Subedi; no verified correction. |
| `0ebdfe02d10f05539e8eff644d0a9a35b81d622d` | Project Development &lt;development@localhost&gt; | Retain: original development identity recorded. Repository objects/reflogs do not independently establish personal authorship by Kushal Subedi; no verified correction. |
| `cce358f6c99d8dc9117f8e7344683a4adecb1d67` | Project Development &lt;development@localhost&gt; | Retain: original development identity recorded. Repository objects/reflogs do not independently establish personal authorship by Kushal Subedi; no verified correction. |

Total investigated: 6. Commits attributed to the tool-specific identity: 1. Verified incorrect attributions: 0. Corrected commits: 0. Old-to-new hash mapping is identity for every commit; no history rewrite or force push occurred. Both original development commits and later correction commits were included, not excluded by age. Responsibility for a project and Git author/committer identity are distinct; the available records do not establish student authorship for the uncertain older commits.

The commit-history transcript already equals actual `git log --date=iso-strict --format=fuller`, so it was not changed in this investigation. The existing portable bundle's refs match local branches and HEAD. Both bundle verification and pack unbundling into the same repository passed; full strict fsck passed afterward. No branch/tag ref moved. The existing development-history.bundle preserves original reachable Git history. No separate full workspace backup was needed because no history mutation was performed; the bundle does not back up uncommitted files.

The earlier temporary portable-export label changes were not commits in this repository. Their original-author reconciliation is already documented above. No extra repository was created in this investigation. Full per-commit metadata, changed paths, unchanged hashes and findings are stored in evidence/audit/metadata-file-inspection.json.

Local Git name/email remain Kushal Subedi <kushalsubedi527@gmail.com>; global configuration was not modified. No new student-attributed commit was created. GitHub Contributors/profile email association remain unverified because no repository remote or signed-in GitHub session is available. Application/project/test hashes remain unchanged. This records an audit, not a fresh application test run; the earlier 97/19 test results were not rerun for these documentation-only changes.

## Final project-wide identity standardization

The latest delivered ZIP was checked against the existing workspace before edits. All ZIP entries, including Word/PDF, images, configuration, evidence and history artifacts, were inspected. The exact per-file findings, original/final hashes and reopen checks are in identity-correction-report.csv. Every file from the input ZIP is included; generated audit receipts are additionally validated at packaging.

One unnecessary repetition of the provider-specific historical author name/email in this report was replaced with a cross-reference to the verified Git evidence. The historical attribution itself was retained in commit-history.txt, metadata-file-inspection.json and the unchanged Git bundle. No student-authored misattribution was verified. All six original/corrected commit hashes therefore remain identical. Source, tests, build configuration and scripts are byte-identical to the input ZIP. Word and PDF files are byte-identical; their XML/core properties and 19 PDF pages opened successfully, with PDF pages rendered for readability checks. No layout changes were made.

The bundle was not modified, so a new backup before rewriting was not necessary. Original reachable history is preserved by the existing verified bundle; prior delivered ZIP revisions remain saved. No remote rewrite, new commits or global Git configuration changes occurred. Local future developer identity remains verified. Hosted GitHub contributor/profile-email verification still requires repository/account access. No action can legitimately convert genuine automated or uncertain historical contributions into personally authored student commits without supporting evidence.
