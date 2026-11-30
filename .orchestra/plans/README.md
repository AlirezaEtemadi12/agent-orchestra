# Plans

A plan is a spec an executor (often a cheaper model, possibly through the orchestrator) can follow
without deciding anything. The process is [`../workflow.md`](../workflow.md); the shape is
[`TEMPLATE.md`](TEMPLATE.md).

- One plan is one folder: `NNNN-<topic>/plan.md`, with its page at `NNNN-<topic>/preview.html` and its
  evidence at `NNNN-<topic>/evidence/` (git-ignored). The number is reserved when the folder is made
  ([ADR 0010](../../.ai/decisions/0010-plan-is-a-folder.md)). The flat plans 0001–0012 were deleted on
  2026-11-25 (0010 moved into its folder); git keeps them: `git show 361658b:.orchestra/plans/<file>`.
- An open plan lives in `NNNN-<topic>/`; a `Done` or `Dropped` one in `done/NNNN-<topic>/`, moved there by
  `run.ps1 plans file NNNN` when it is closed - the engine fixes every link to and from it. Its header carries
  `Status` (`Draft` · `Approved` · `Running` · `Done` · `Dropped`) and the dates `Created`, `Updated`, `Done`;
  `run.ps1 plans` lists the open ones with their state from git. A `Done` plan also records the commit and merge.
- The header names the author on a **`Planned by:`** line (`Claude Opus 5.5, 2026-11-19`): the
  orchestrator reads the author's model family from it and keeps the review on another family.
- One plan may change `api/`, `ui/`, `engine/` and `scripts/` together — one repo, one branch ([ADR 0001](../../.ai/decisions/0001-one-repo-dotnet-nextjs-sqlite.md)).
- A change the plan needs in another repository (an orchestrator in `Project A` or
  `Project B`) is a **companion plan in that repo**, never an edit from here.

| # | Plan | Status | Created | Updated |
|---|---|---|---|---|
| [0010](done/0010-gridify-tables/plan.md) | Every growing table (runs, import log, library, profile versions) is a server-side Gridify table | Done | 2026-11-23 | 2026-11-25 |
| [0013](done/0013-workspace-plans/plan.md) | One plan per change, one folder per plan, one run across a workspace's repos; board by plan; close-plan and pick-plan skills; back and reload | Done | 2026-11-24 | 2026-11-25 |
| [0014](done/0014-tidy-plans/plan.md) | One plan shape in Orchestra (old flat plans deleted, 0010 moved); a closed card reads closed; card titles from the plan; sticky header | Done | 2026-11-25 | 2026-11-25 |
| [0015](done/0015-agent-files/plan.md) | Agent-specific files stay out of git (`.claude/skills/` excepted); the New project check asks only for what Orchestra needs; import without a runs folder; single-repo key without spaces; verify commands one folder down; no health card or row; card title before the import; import after a run's events; an unknown cost shows "—"; `branch -` is no branch; a run starts at its earliest time; the ledger reads plan-folder run ids; a run is titled like its board card | Done | 2026-11-25 | 2026-11-26 |
| [0016](done/0016-executor-goes-on/plan.md) | The executor judges findings, fixes what needs no decision and goes on; setup brings every project's rules up to date; plans and notes never make a tree dirty | Done | 2026-11-26 | 2026-11-26 |
| [0017](done/0017-board-card/plan.md) | Board card: project first, plan second, a step strip and a progress bar; a closed card shows only its outcome | Done | 2026-11-26 | 2026-11-26 |
| [0018](done/0018-plans-done-folder/plan.md) | Finished plans move to plans/done/ with their links fixed by the engine; a plan's state is read from git | Done | 2026-11-26 | 2026-11-26 |
| [0019](done/0019-version-and-hand-close/plan.md) | The app's version in the title and sidebar; a plan done by hand closes as «دستی انجام شد»; the board card's header and footer | Done | 2026-11-26 | 2026-11-27 |
| [0020](done/0020-lighter-review/plan.md) | Lighter review: a new round only for a fixed blocker or should; one vocabulary; record an outside review; manual prompts; a guide | Done | 2026-11-30 | 2026-11-30 |
| [0021](done/0021-run-data-fixes/plan.md) | Run data: the verify and implement model, one time conversion, history read from `event` + `data`, one row per attempt, file counts from lists, models grouped on the quality page, a closed run reads `Closed` | Done | 2026-11-30 | 2026-11-30 |
