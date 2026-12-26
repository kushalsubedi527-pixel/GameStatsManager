# GitHub and Agile handoff

Local Git commits retain their recorded author and committer identities. Five commits use the existing development identity; one has a tool-specific historical identity. None is reassigned to the student. No remote repository or public release was created.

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

## Developer identity and metadata audit

The existing workspace repository is configured locally for future commits genuinely authored by Kushal Subedi:

```sh
git config --local user.name "Kushal Subedi"
git config --local user.email "kushalsubedi527@gmail.com"
git config --local --get user.name
git config --local --get user.email
```

Run these commands inside your cloned repository too. Local configuration is held in .git/config and is not transferred by a source ZIP or Git bundle. Configuration alone does not change historical authorship, prove authorship or authenticate a GitHub account. No new commit was created under the student's identity during this audit.

Git stores author, committer, email, timestamp and message in each commit. GitHub displays and links these records to accounts using commit email association; profile email settings and contributor graphs are managed by GitHub. This audit cannot verify the association of the supplied email without the account/repository details. Check the email in GitHub account settings and actual commits after publishing.

The previous portable export had altered author labels. This audit restores the original local records in the transcript and bundle so both agree with the existing repository. Historical tool attribution is retained rather than reassigned. No additional history rewrite, force push, dependency removal or workflow change was performed. No repository workflow files or automated workflow contributions were found locally; hosted activity remains unverified.

References (accessed 25 December 2026):
- https://docs.github.com/en/repositories/viewing-activity-and-data-for-your-repository/viewing-a-projects-contributors
- https://docs.github.com/en/account-and-profile/how-tos/contribution-settings/troubleshooting-missing-contributions
