---
name: close-plan
description: Close a finished plan - commit, merge and delete its branch in every repo of the plan, ask nothing.
---

# Close a plan

Read `.orchestra/orchestrator.json` for the repo names, their verify commands and the base branch. Then do
this in order. **Ask nothing**: "close the plan" is already the owner's yes to all of it.

1. **Find the plan.** By its number or slug. Without one, the only run whose status is `Verified`.
2. **Read its state.** `run.ps1 plans`. `merged, not closed`: skip steps 3 and 4. If `run.ps1 plans` prints "this project
   keeps its plans under each repo's name or has no plansDir", skip the move in step 5.
3. **Check the run.** Read `runs/<id>/task.json`. `Verified`: go on. `Implemented`, `VerifyFailed` or
   `Violation`: see below. Any other status (`Planning`, `NeedsInput`, `Reviewing`, `AwaitingApproval`,
   `Approved`, …): the plan was implemented by hand - go on; the owner's check is the verify, and step 7
   records the run as `DoneByHand`. For `Implemented`, `VerifyFailed` or `Violation`, run `run.ps1 verify <id>`
   once; if it is still not `Verified`, stop and report - that is a report, not a question. No run at all
   (`runs/<id>/` does not exist and `run.ps1 plans` shows none): the plan was done by hand - skip the run check
   here and skip step 7; the Status line in step 5 says `Done <date> - by hand, merged as <hash per repo> (not
   pushed)`.
4. **Commit, then merge, per repo of `repoState`, in plan order.** Stage the exact paths. Where `plan.md` sits
   inside that repo (a single-repo project), stage it too, with the `Approved`/`Running` Status the engine wrote.
   Commit with: run id, the verdicts, the gate counts from the logs. Then `git switch <baseBranch>` and
   `git merge --no-ff <branch>`. On a conflict: `git merge --abort`, stop, and report which repos merged. For a
   plan with no run, the repos are its `**Repos:**` line and the branch is its `**Branch:**` line (there is no
   `repoState` and no run branch).
5. **Mark the plan Done and file it.** On the base branch: set the Status line to
   `Done <date> - run <id>, merged as <hash per repo> (not pushed)`, update its row in the plans README, then
   `run.ps1 plans file <NNNN>` (it moves the folder into `plans/done/` and fixes every link). If it reports a broken
   link, fix that link by hand and run it again. Commit it in the repo that holds `.orchestra/`.
6. **Delete branches.** `git branch -d <branch>` per repo. Also delete any other branch `--merged` lists
   whose plan is Done. Never `-D`, never a remote branch, never the current or base branch, never a stash.
7. **Close the run.** `run.ps1 close <id>`.
8. **Report.** One table per repo: commit, merge, close hash, branches deleted, foreign files left
   unstaged. Then the ledger usage. Then one line: nothing was pushed; say "push" to push.

**Never push. Never force. Never stash.**

## This repository

- **One repo.** `api/`, `ui/`, `engine/` and `scripts/` share one branch, so step 4 runs once.
  The base branch is `main`; the branch prefix is `alireza/`.
- **The plan file sits in this repo**, so step 4 stages it with its `Approved`/`Running` Status, and step 5
  writes `Done` on `main` after the merge and files it with `.orchestra/run.ps1 plans file NNNN`.
- **Gates**, from `.ai/ci.md`: `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`;
  `cd ui; npm run typecheck; npm run lint; npm run test; npm run build`;
  `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.
- **Nothing is pushed.** This repository is published by hand.
