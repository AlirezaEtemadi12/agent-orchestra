---
name: orchestrate
description: Run a plan through review, read-back, approval, implementation and verify with run.ps1 - judging every finding and going on without asking wherever no decision is needed.
---

# Orchestrate a plan

The engine is `run.ps1`; this skill is the executor's procedure around it. The engine is the only thing that
changes a run - never edit `runs/<id>/task.json`. The plan file is yours to fix (step 2); a new version goes
in through `run.ps1 revise <id> -PlanFile <plan.md>`.

## The owner's go

The owner approved the preview and the plan's understanding. That is the go for the whole run: you approve,
implement every phase and verify without asking again. You stop only where this skill says so. Committing,
merging, pushing and deleting a branch stay the owner's word ("close the plan", `skills/close-plan/SKILL.md`).

## Steps

1. **Start.** `run.ps1 new -PlanFile .orchestra/plans/NNNN-<slug>/plan.md -NoReadBack`. The plan folder name
   is the run id.
2. **Judge every finding.** The reviewer and the read-back only suggest; you decide, one finding at a time:
   - **wrong** (the plan already says it, the code says otherwise, or it asks for something out of scope):
     reject it in one line and keep that line for the report;
   - **right, and fixing it needs no choice** (a path, a name, a missing step, a contradiction with one
     correct side, a line number): fix the plan yourself;
   - **right, and fixing it is a choice** (behaviour, text the owner sees, data, scope): stop and ask the
     owner one short question with the options. Apply the answer.
3. **Another round only when it matters.** You fixed a blocker or a should: `run.ps1 revise <id> -PlanFile
   <plan.md> -NoReadBack` (review again). Only nits: no new round; they go into the approve notes. Three
   revise rounds without a PASS: stop and bring the disagreement to the owner.
4. **Read-back after a PASS.** `run.ps1 readback <id>`, and judge its findings as in step 2. A fixed blocker
   or should: `run.ps1 revise <id> -PlanFile <plan.md>` (review and read-back again).
5. **Approve.** Review PASS and a read-back with no blocker and no should: `run.ps1 approve <id> "<the nits>"`
   (the notes are frozen into the approved plan as amendments that override it, so a rejected finding never goes
   there - those stay in the report). Do not ask.
6. **Every phase, then one verify.** `implement <id> 1`, 2, 3 … to the last phase with no stop between them,
   then one `verify <id>`. Show each phase's summary line, not the transcript.
   - **The implementer asks (`NEED_INPUT`).** Never stop for it. Answer from the plan, the code and the
     docs; where it is a choice, take the option closest to the plan's decisions. Rerun the phase with the
     answer: `implement <id> <phase> "<answer>"`. Keep every such answer for the report.
   - **`BLOCKED`, or a red gate in a phase.** Judge it like a finding: fix the plan's mistake or the code by
     hand, then `implement <id> <phase> -Force`. A `Violation` or a file outside the plan: stop and report.
   - **Verify fails.** One fix round: `implement <id> <last phase>` (it carries the failed gates and the
     verifier's report to the implementer), then `verify <id>`. A failure outside the code (a missing tool, a
     test that passes on rerun): only `verify <id>` again. Still failing: stop and report.
7. **Report.** Per phase: verdict and changed files; verify: verdict and gates; then "Decided during
   implementation" (every answer from step 6) and "Rejected findings" (step 2); then the usage block.

## Rules that bite

- Never commit, merge, push or delete a branch unless the owner just asked for it.
- Never answer a `manual` hop with your own words: say `run.ps1 queue` and let the human paste the answer.
- One repo after another: a plan's repos run in the order of its `**Repos:**` line, never at once.
- A version of the plan you wrote names you on its `**Planned by:**` line, so the next review stays with
  another model family.

## This repository

- **One repo, one branch.** `api/`, `ui/`, `engine/` and `scripts/` are one repository and one branch
  (`alireza/<topic>`), so a plan of this repo names no repos and carries no `**Repos:**` list
  ([ADR 0001](../../../.ai/decisions/0001-one-repo-dotnet-nextjs-sqlite.md)).
- **Plan files:** plans are folders, `.orchestra/plans/NNNN-<topic>/plan.md`
  ([ADR 0010](../../../.ai/decisions/0010-plan-is-a-folder.md)); plans 0001-0012 were flat files and live in
  git history only.
- **Which engine runs.** `.orchestra/run.ps1` runs the engine at `enginePath` in
  `.orchestra/orchestrator.local.json` - the published copy under `dist/`. To run this checkout's own engine:
  `powershell -NoProfile -File engine/run.ps1 -Config .orchestra/orchestrator.json <command>`.
