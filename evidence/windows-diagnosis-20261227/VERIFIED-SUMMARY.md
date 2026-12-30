# Windows verification, 27 December 2026

> Historical record of the Application Control block on this date. For current Windows test execution see `evidence/windows-tests-20261230/VERIFIED-SUMMARY.md`.

Status (27 December 2026): **BLOCKED**. This is the earlier Windows evidence, separate from the archived Linux runs. The uploaded diagnostic archive was inspected independently; this repository update did not run commands on the laptop.

| Check | Recorded result |
| --- | --- |
| .NET SDK | 10.0.401, net10.0 projects |
| Solution build, 08:09 +05:45 | Succeeded, 0 warnings, 0 errors |
| Test discovery, 08:16 +05:45 | GameStats.Tests.dll rejected with 0x800711C7 |
| TRX counters | total 0, executed 0, passed 0, failed 0 |
| Test command exit | 0 despite discovery failure; this is NOT a passing test run |
| Disposable EXE startup, 08:40 +05:45 | GameStats.Console.exe blocked before application code; exit 1 |

## Directly established from the uploaded logs

Code Integrity event 3077 names **VerifiedAndReputableDesktop**, PolicyGUID **{0283ac0f-fff1-49ae-ada1-8a933130cad6}**, PolicyID **27555.1000.240208**, requested signing level 2, validated level 1 and status **0xc0e90002**. The DLL path and testhost process correlate with the test attempt at 08:16:29-30 +05:45. Events 3033, 3089 and 3118 support the same block; event 3089 records zero signatures and publisher Unknown. Authenticode inspection reports NotSigned.

Device Guard reports CodeIntegrityPolicyEnforcementStatus=2 and UsermodeCodeIntegrityPolicyEnforcementStatus=2. The code-integrity and Smart App Control event labels are evidence of the enforcement path; the identity of any administrator and a supported remediation procedure have not been established.

The alternate-stream export is truncated and omits an explicit Stream column. It does not independently establish the absence of Zone.Identifier. No downloaded-file unblocking is justified from that capture. No source-code defect is established by these load/start failures.

## Evidence boundaries

The full diagnostic ZIP remains a private working record. Only this summary and extracts with laptop-specific project paths replaced are published here. Build and test extracts are unchanged apart from that path substitution. The recorded EXE startup block is supported by terminal output; a follow-up Code Integrity query for that startup was canceled, so no matching EXE event record is claimed.

The diagnostic agent reported no source/security/live-data changes. The archive itself cannot independently prove every negative claim; Git was unavailable in its terminal. Baseline copies and logs remain in the uploaded archive. No fix, current Windows test pass or new application run is claimed by this publication.

The archived Linux records remain 97 passing MSTest cases and 19 process checks. Earlier successful Windows manual screenshots remain historical captures; they do not override the later blocked startup.

## Supported next step

Use the evidence with the device administrator or Microsoft Support to establish a supported developer/test environment. Alternatively, perform the required tests and screencast on an institution-approved machine where execution is permitted. Do not weaken security settings or evade enforcement. A future success requires actual execution output, counts and the environment used.
