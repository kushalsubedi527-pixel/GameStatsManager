# GitHub and Agile handoff

Local Git commits record actual work in this session with the neutral identity `Project Development <development@localhost>`. They do not claim to have been made by the student. No remote repository or public release was created.

The ZIP contains `development-history.bundle`, a portable copy of the actual local commit history. To preserve it, install Git, open a terminal beside the extracted folder and execute:

```sh
git clone GameStatsManager/development-history.bundle GameStatsManager-Git
```

Open the solution inside the cloned folder. Configure your own Git identity for future commits; do not rewrite earlier author information. Create an empty private GitHub repository named `cet2007-gamestats-manager` without a README or license. From the cloned folder, replace YOUR-USERNAME with the actual account:

```sh
git remote remove origin
```

```sh
git remote add origin https://github.com/YOUR-USERNAME/cet2007-gamestats-manager.git
```

```sh
git push -u origin main
```

The first command removes the local bundle path remote created by clone. Authenticate through GitHub's supported sign-in flow. Do not put credentials in project files.

On GitHub, open your profile > Projects > New project > Board. Use Todo, In Progress and Done. Create issues using `backlog.csv`, with acceptance criteria from that file. Use the true present state and capture actual changes. GitHub Projects is an optional hosted board; the brief also permits a simple similar board. The supplied local HTML/CSV board records actual current work. `backlog.csv` and `agile-board.html` are not proof of hosted activity. Screenshots of actual progress are still required.

For each subsequent change: make one coherent change, run relevant checks, update documentation/evidence, commit a meaningful description and move the matching issue only when its acceptance criteria are met. Capture repository commits, README and real board progress.

Definition of Done: implemented, relevant checks passed, documentation matches, evidence captured where required and meaningful commit recorded. Assessment-wide Done additionally requires the debugger evidence, MP4 and declaration.

Audit status: no remote is configured and gh is not signed in. The user explicitly deferred repository details. Local history and bundle were inspected; no remote file match or hosted screenshots are claimed.
