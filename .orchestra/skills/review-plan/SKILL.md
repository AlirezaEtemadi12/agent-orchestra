---
name: review-plan
description: Review a plan and report - read-only; never runs the orchestrator or implements. For "review the plan".
---

# Review a plan

Triggers: "review the plan", «پلن را مرور کن», «مرور کن».

1. Find the plan by its number or path. Read it whole, then the files and docs it names.
2. Review it as `.orchestra/prompts/check-plan.md` says: FINDING lines, what you verified, and the last line
   `VERDICT: PASS` or `VERDICT: FINDINGS`.
3. Stop. Do not fix the plan unless you wrote it and the owner asks; do not run `run.ps1`; do not implement.
   If your model is the plan's own family (its **Planned by:** line), say so first: gate 2 needs another family.
