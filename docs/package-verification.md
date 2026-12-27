> Historical record. Use README.md, the current design report and evidence/windows-diagnosis-20261227/VERIFIED-SUMMARY.md for the latest submission/execution status. This dated record is retained for provenance.

# Fresh-extraction verification

Date: 25 December 2026 (Asia/Kathmandu).

A candidate source ZIP was extracted into a fresh disposable directory without bin/obj. The extracted solution and verification script were executed directly.

| Check | Actual result |
|---|---|
| Locked dependency restore | PASS; existing NuGet cache allowed |
| Release build | PASS; zero warnings and errors |
| MSTest | 97 passed; zero failed or skipped |
| Real console process checks | 19 passed |
| Application/test/project/verification source comparison | Byte-identical to the tested extraction |
| Word/PDF review | Matching 19-page report; all pages visually reviewed |
| ZIP validation | CRC and required-file checks passed |

Raw receipts are evidence/audit/fresh-restore-output.txt, fresh-build-output.txt, fresh-test-output.txt, fresh-system-output.txt, fresh-test-results/final-extraction.trx and fresh-extraction.json. Coverage was measured separately on the same source: 420/451 lines (93.13%) and 228/266 branches (85.71%).

Only documentation, audit receipts and Git history packaging were finalized after extraction. Source packages exclude .git, bin, obj, .vs and Python caches. A verified Git bundle preserves actual local history.

Windows CMD/Visual Studio execution, genuine required screenshots, actual MP4 recording/playback, hosted GitHub verification, official declaration and Canvas submission remain pending. The supplied Visual Studio start-screen image is context only. This is not yet a submission-ready assessment.
