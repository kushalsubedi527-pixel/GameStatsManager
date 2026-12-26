# Update the existing GitHub checkout

This package is not an initialized Git checkout. Preserve the existing laptop checkout and its .git directory. Do not replace that directory, create a new unrelated history, or force-push.

Repository: https://github.com/kushalsubedi527-pixel/GameStatsManager
Board: https://github.com/users/kushalsubedi527-pixel/projects/2

1. In the existing checkout, inspect `git status --short`. Finish or safely preserve any unrelated work first. Use your previously configured `$git` executable if Git is not on PATH.
2. Copy the current package's report PDF/DOCX, GameStats-UML-Diagrams.zip, docs/diagrams/current-drawio, evidence/github-current, updated current status, README, START-CURRENT-HANDOFF.txt, docs/submission-checklist.md, docs/screencast-script-current.md, this guide and Run-Recording-Demo.cmd into the matching existing checkout paths. Source/test files are unchanged; do not copy an unrelated .git folder.
3. Review the diff and ensure no live library, credentials, MP4 or generated build directories are staged.
4. Stage only the intended documentation/recording-preparation files. For example, from the existing checkout in PowerShell:

```powershell
& $git status --short
& $git add -- README.md START-CURRENT-HANDOFF.txt Run-Recording-Demo.cmd GameStats-UML-Diagrams.zip docs/GameStats-Design-Report.docx docs/GameStats-Design-Report.pdf docs/diagrams/current-drawio docs/submission-checklist.md docs/screencast-script-current.md docs/GITHUB-UPDATE-STEPS.md evidence/github-current evidence/windows-current/CURRENT-STATUS.md
& $git --no-pager diff --cached --stat
& $git commit -m "Finalize report, editable UML and submission preparation"
& $git push origin main
```

If the push is rejected because the remote changed, inspect and reconcile it; do not force-push. If there are no changes, no new commit is needed.

5. Verify the actual new commit and report on GitHub. Capture the true outcome, not a simulated screenshot.
6. Issue #1 can be completed when its report checklist is actually satisfied. Keep screencast/package tasks open until their own actions are complete. A final upload checklist does not become complete merely because a ZIP exists.
7. The repository and project board are private. Confirm the institution's assessor account/team and grant that required access through GitHub settings. Do not make the repository public unless the assignment explicitly requires it. The assessor identity was not supplied, so this package cannot establish their access.
