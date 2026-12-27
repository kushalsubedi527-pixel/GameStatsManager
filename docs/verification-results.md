> Historical record. Use README.md, the current design report and evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md for the latest submission/execution status. This dated record is retained for provenance.

# Final verification results

Date: 25 December 2026. Environment: Debian 13 Linux x64, .NET SDK 10.0.405, runtime 10.0.16. Test dependencies are pinned and locked. Production code has no external package dependency.

- Clean Release build: PASS, zero warnings and errors.
- MSTest: PASS, 97 actual executed cases, zero failures/skips.
- Process-level system checks: PASS, 19 checks, zero not run on this Linux environment.
- Coverage: 420/451 lines (93.13%); 228/266 branches (85.71%). Program is included in the production assembly denominator and has zero in-process hits; its command-line behavior is checked separately by actual processes.
- Real failed replacement and directory permission denial: PASS, existing JSON preserved.
- Duplicate/null/unknown/malformed JSON: PASS, original preserved and controlled error.
- CRUD, reference protection, correction/deletion aggregation, restart, search, both sorts, rankings, exact CSV values, TXT details and cancellation: PASS.
- NuGet known-vulnerability query: no vulnerable packages reported at audit time. This is not a guarantee of absence of defects.

Current raw results: evidence/audit/test-output.txt, test-results/audit-results.trx, coverage.cobertura.xml, coverage-summary.json, system-results.json, system-output.txt, before-fix-reproductions.json and dependency-audit.json. Earlier evidence outside audit/ records earlier runs.

The runner emitted an auxiliary user-private session-directory advisory. The explicitly requested TRX and coverage XML were present, parsed and verified. No test result was inferred from a build alone.

NOT RUN / pending: Windows Visual Studio execution and CMD scripts, genuine screenshots (including Visual Studio debugger evidence), hosted GitHub file comparison, MP4 recording/playback and official declaration/Canvas submission. The user explicitly deferred repository and personal/title/deadline details.

Fresh-extraction verification is recorded separately in package-verification.md. A working, tested application does not complete the remaining assessment evidence.
