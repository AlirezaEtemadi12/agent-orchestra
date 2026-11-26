---
name: pick-plan
description: List the open plans with their state, let the owner pick one, and continue that plan from where it stopped.
---

# Pick a plan

Triggers: "plans", «پلن‌ها», "pick a plan", "what's open".

1. **Read the plans.** Every `.orchestra/plans/*/plan.md` and every flat `.orchestra/plans/*.md` whose
   header Status is not `Done` and not `Dropped`. Skip `README.md` and `TEMPLATE.md`.
2. **Show one numbered table**, newest number first: number, title, Status, Repos (the header's
   `**Repos:**` line), and the run's status from `runs/<id>/task.json` when a run exists for that id.
3. **Wait for one number.** Then act by the run's state:

   | State | What to do |
   |---|---|
   | no run, plan `Draft` | `run.ps1 new -PlanFile <folder>/plan.md` |
   | `Planning` / `Reviewing` | `run.ps1 status <id>` and wait |
   | `NeedsInput` | show the question |
   | `AwaitingApproval` | go on as `skills/orchestrate/SKILL.md` steps 2-5 say |
   | `Approved` / `Implemented` | `implement <id> <next phase>` (the owner's pick is the go) |
   | `Implemented` with every phase done | `verify <id>` |
   | `VerifyFailed` | the fix round of `skills/orchestrate/SKILL.md` step 6 |
   | `Verified` | say "close the plan" |

4. **Go on, never close.** Once the owner picks, the run continues as `skills/orchestrate/SKILL.md` says. This
   skill never commits, merges or pushes. Every command it runs and every argument is in `run.ps1 help`.

## This repository

Plans 0001-0012 were flat files and live in git history only; plans from 0013 are folders
([ADR 0010](../../../.ai/decisions/0010-plan-is-a-folder.md)). `.orchestra/run.ps1` runs the published engine
at `enginePath` (`.orchestra/orchestrator.local.json`).
