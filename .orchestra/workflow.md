# Workflow — the four gates

> **AUTHORITATIVE** for how a session moves from a request to a reviewable diff in this repo. Adapted
> from Project B (`Ui/.ai/agents/workflow.md`); where they differ, this file is right for this repo.
> In phase 2 these steps become a **profile** setting a project can override; until then this file is
> the default, and the owner may add or drop a step for one request by saying so (the plan header
> records it).

A walk-through with both flows drawn: [GUIDE.md](GUIDE.md).

| # | Gate | In one line |
|---|---|---|
| 1 | **Plan** | Understanding → preview → plan, before touching a file |
| 2 | **Review** | Another model family reviews; the owner approves the plan and picks orchestrator or by hand |
| 3 | **Branch** | New branch first, *then* edit |
| 4 | **Hand over** | Leave it uncommitted for the owner to review |

## Gate 1 — Plan first, always

| The work | What comes first |
|---|---|
| One file, obvious shape | 2–6 lines in the chat: what changes, where, what stays untouched. No preview |
| Anything larger, or spanning sessions | the three steps below, then a plan file |

1. **Understanding («فهم من از درخواست»).** In the chat, in the planner's own words — never a copy of
   the owner's message. Name every sentence that could mean two things and the reading chosen, and
   what the owner may have meant that this work will **not** do. The owner corrects it; repeat until
   it is right.
2. **Preview.** An HTML page at `plans/NNNN-<topic>/preview.html`: the decisions as a schematic,
   the flow of work, and mock-ups of any screen - whichever the work has. The number is reserved by
   creating that folder (the highest number in [`plans/`](plans/) and `plans/done/`, plus one). Open questions
   are asked here, one at a time.
3. **Plan.** Only after the owner approves the preview: copy [`plans/TEMPLATE.md`](plans/TEMPLATE.md)
   to `plans/NNNN-<topic>/plan.md`.

A plan decides everything; an implementer decides nothing. The header names its author on a
**`Planned by:`** line (the orchestrator reads the author's model family from it).

## Gate 2 — Review, then the owner's word

The plan is reviewed by a **different model family** than the planner's. When the plan is written, the planner
asks two questions and waits: **is the plan approved?** and **orchestrator or by hand?** Starting a review counts
as approving the plan.

- **"Review the plan"** means review only: [`prompts/review-plan.md`](prompts/review-plan.md) (the
  `review-plan` skill), report, stop. Nothing is run or implemented.
- **"Run the orchestrator"** means the whole run to verify, without asking again except for a decision -
  [`skills/orchestrate/SKILL.md`](skills/orchestrate/SKILL.md) owns the review loop.
- **By hand:** the owner relays reviews between a reviewer and the planner until no blocker and no should is
  left, then either records the review (`run.ps1 new … -ReviewedBy … -ReviewFile …`) and runs the orchestrator,
  or implements with [`prompts/implement-by-hand.md`](prompts/implement-by-hand.md) and verifies with
  [`prompts/verify-by-hand.md`](prompts/verify-by-hand.md). Implementing by hand still waits for the owner's
  word («بزن بریم», «پیاده‌سازی کن», «بساز», "do it"); a question or a comment is not a yes. It is closed like any
  plan - [`skills/close-plan`](skills/close-plan/SKILL.md) step 3 says how.
- Read-only work (reading, answering, reviewing, writing an understanding, a preview or a plan file)
  needs no approval.

Findings are `blocker`, `should` or `nit`; a review ends `VERDICT: PASS` or `VERDICT: FINDINGS`
([`prompts/check-plan.md`](prompts/check-plan.md)). A new review round follows only a fixed blocker or should.

## Gate 3 — Branch before you edit

```bash
git switch -c alireza/<topic>
```

From the current local HEAD. Lowercase; no branch may be a prefix of another. Look first —
`git worktree list`, `git status`: changes you did not make mean another session is probably live;
say so and offer a worktree (worktrees only on request). Never `git stash`.
**Dirty means code.** Uncommitted plans, previews, ideas, research and session logs
(`.orchestra/plans/`, `.orchestra/ideas/`, `.orchestra/research/`, `.ai/context/`) never make a tree dirty: the
engine ignores them at gate 3 and in a phase's changed files. The owner often writes the next plan while
another is being implemented. Leave them untouched and never copy them from the working tree.

## Gate 4 — Hand it over uncommitted

The deliverable is a **dirty working tree on the branch**, gates green (plan 0001 writes
[`../.ai/ci.md`](../.ai/ci.md); until then: `dotnet build` + `dotnet test` with zero warnings in
`api/`, `npm run typecheck` + `lint` + `test` + `build` in `ui/`). Screenshots and reports from an
agent's own checks go to `.orchestra/plans/NNNN-<topic>/evidence/phase-<X>/` (git-ignored). No `commit`,
`push`, `merge`, `rebase` or `branch -d` unless the owner asks for that action in that message. When a
commit is authorized, stage the exact paths — never `git add -A` / `git add .`. Saying «close the plan»
is the yes to all three - commit, merge and delete the branch - and the close-plan skill
(`.orchestra/skills/close-plan/SKILL.md`) does it, asking nothing.

## Rules about rules

- **Every rule lives in one doc.** Others link to it; nothing is restated in two places.
- **A rule change reviews the old rules.** Adding or changing a rule means re-reading the rules around
  it and merging, simplifying or deleting what it overlaps or makes obsolete, in the same change. The
  hand-over says what was removed. One simple rule beats three special cases.
- **Tell the owner when a request looks wrong.** Over-engineered, unclear or risky: say so plainly with
  the reason and a better option before doing it — then follow the owner's decision.

## Always, at the end of a session

Write `.ai/context/session-YYYY-MM-DD-<gituser>.md` ([`../.ai/context/README.md`](../.ai/context/README.md))
and promote any newly settled rule out of it into the doc that owns it.
