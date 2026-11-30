# Template changes

Setup reads this file. A project's `orchestrator.json` records the last change it took as `templateVersion`;
setup hands the owner the entries after it as one prompt for an agent working in that project. Each entry is
written to that agent. The files the template owns (skills, prompts, `run.ps1`) are updated by setup itself and
are not listed here.

## 1 - the executor goes on (Orchestra plan 0016, 2026-11-26)

Bring this project's `.orchestra/workflow.md` and `.orchestra/plans/TEMPLATE.md` in line with the updated
`.orchestra/skills/orchestrate/SKILL.md`. Keep everything specific to this project; change only what follows.

1. In `workflow.md`, gate 2 no longer asks the owner before implementing. Replace its text so it says: the
   plan is reviewed by a different model family, then read back by the implementer's model; the owner's
   approval of the preview and the understanding is the go for the whole run; the executor judges the
   findings, fixes what needs no decision, approves and implements without asking again, and asks only for a
   decision, as `skills/orchestrate/SKILL.md` says; questions belong to plan writing, at the latest to review.
   Work done by hand outside the orchestrator still asks before implementing. If the gates table names gate 2
   "Approval", rename it "Review".
2. In `workflow.md`, where it says which uncommitted files do not make a tree dirty, say: plans, previews,
   ideas, research and session logs (`.orchestra/plans/`, `.orchestra/ideas/`, `.orchestra/research/`,
   `.ai/context/`); the engine ignores them at gate 3 and in a phase's changed files.
3. In `plans/TEMPLATE.md`, where the header says to stop and ask when reality contradicts the plan, say
   instead: a line number or a name that moved - follow the plan's intent and say so in the phase report; a
   real contradiction - answer BLOCKED with the reason. Where it says the implementer creates the branch, say
   the orchestrator creates it at the first phase. A "Stop and ask" section becomes "Blocked": what makes a
   phase BLOCKED; nothing in it waits for the owner. In §0 rule 1, `branch before the first edit;` becomes `the
   orchestrator creates and checks out the branch - create, switch or delete none;`.
4. Remove any other sentence in these two files that tells the executor to wait for the owner before
   approving or implementing, or to stop on an implementer's question.

Show the diff; do not commit.

## 2 - finished plans move to plans/done/ (Orchestra plan 0018, 2026-11-26)

1. In `.orchestra/plans/README.md`, replace what it says about a plan staying where it is (no `done/` folder) with:
   an open plan lives in `NNNN-<topic>/`; a Done or Dropped one in `done/NNNN-<topic>/`, moved there by
   `run.ps1 plans file NNNN` when it is closed, and the engine fixes every link to and from it; `run.ps1 plans`
   lists the open ones with their state from git.
2. Run `.orchestra/run.ps1 plans`. If it prints "this project keeps its plans under each repo's name or has no plansDir",
   list the plans as before (`.orchestra/plans/*/plan.md`) and skip the rest of this step. For every line `done, not filed`, run `.orchestra/run.ps1 plans file NNNN`. If one
   reports a broken link, fix that link by hand and run it again.
3. Show the diff and the moves; do not commit.

## 3 - a plan done by hand closes as DoneByHand (Orchestra plan 0019, 2026-11-27)

1. In `.orchestra/workflow.md`, under the bullet that says work done by hand outside the orchestrator still asks
   before implementing, add: "It is closed like any plan - [`skills/close-plan`](skills/close-plan/SKILL.md) step 3
   says how."
2. Show the diff; do not commit.

## 4 - lighter review and a manual route (Orchestra plan 0020, 2026-11-30)

1. In `.orchestra/workflow.md`, replace gate 2 with the text of gate 2 in Orchestra's template `workflow.md`
   (the plan is reviewed by another family; the planner asks "is the plan approved?" and "orchestrator or by
   hand?"; "review the plan" is review only; "run the orchestrator" runs to verify; the manual route; findings
   blocker/should/nit and VERDICT PASS/FINDINGS; a new round only after a fixed blocker or should). Keep the
   project's Persian approval words as they are.
2. In any project doc that still uses them, replace must-fix / should-fix / minor and blockers /
   important / minor with blocker / should / nit (the plans TEMPLATE has no old words).
3. Where a project doc says a file outside the manifest always blocks, add: a test or style file beside a listed
   file may change and is named in the report.

Show the diff; do not commit.
