---
name: pick-plan
description: List the open plans with their state, let the owner pick one, and continue that plan from where it stopped.
---

# Pick a plan

Triggers: "plans", «پلن‌ها», "pick a plan", "what's open".

1. **Read the plans.** `run.ps1 plans` - the open plans, each with its state from git and its run. If it prints "this
   project keeps its plans under each repo's name or has no plansDir", list the plans as before (`.orchestra/plans/*/plan.md`).
2. **Show its table** as it prints it, and the `merged, not closed` and `done, not filed` lines first, each with
   "say: close the plan NNNN".
3. **Wait for one number.** Then act by the run's state:

   | State | What to do |
   |---|---|
   | no run, plan `Draft` | ask "Is the plan approved? Orchestrator or by hand?" and wait. Orchestrator → `skills/orchestrate/SKILL.md` step 1. By hand → give the line from [`../../prompts/review-plan.md`](../../prompts/review-plan.md) to paste into another model, and stop |
   | no run, plan `Approved` (done by hand) | ask "Record the review and run the orchestrator, or implement by hand?"; the first → `skills/orchestrate/SKILL.md` step 1(b); the second → the line from [`../../prompts/implement-by-hand.md`](../../prompts/implement-by-hand.md) |
   | `Planning` / `Reviewing` | `run.ps1 status <id>` and wait |
   | `NeedsInput` | show the question |
   | `AwaitingApproval` | go on as `skills/orchestrate/SKILL.md` steps 2-5 say |
   | `Approved` / `Implemented` | `implement <id> <next phase>` (the owner's pick is the go) |
   | `Implemented` with every phase done | `verify <id>` |
   | `VerifyFailed` | the fix round of `skills/orchestrate/SKILL.md` step 6 |
   | `Verified` | say "close the plan" |
   | `merged, not closed` | say "close the plan NNNN" (close-plan skips the merge) |

4. **Go on, never close.** Once the owner picks, the run continues as `skills/orchestrate/SKILL.md` says (after
   the two questions above, for a plan without a run). This
   skill never commits, merges or pushes. Every command it runs and every argument is in `run.ps1 help`.

## This repository

Plans 0001-0012 were flat files and live in git history only; open plans are folders in plans/, finished ones in plans/done/
([ADR 0010](../../../.ai/decisions/0010-plan-is-a-folder.md)). `.orchestra/run.ps1` runs the published engine
at `enginePath` (`.orchestra/orchestrator.local.json`).
