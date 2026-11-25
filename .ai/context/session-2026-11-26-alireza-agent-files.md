# Session 2026-11-26 — plan 0015 (agent files stay out of git; setup, board, import and cost fixes), all three phases

## Repository state

- Branch `alireza/agent-files`, made by the orchestrator from `main` @ `6eedb0d` (plan 0010 merged as `4694ec9`).
- The whole plan is **one uncommitted tree**, as plan 0015 §0 asks: the owner commits and merges.
- Run `0015-agent-files`: plan v4 approved, review PASS (0/0/0, deepseek-v4.1-flash), read-back PASS
  (0/0/0, glm-5.3-flash), phases 1–3 PASS, `verify` PASS after one red `dotnet test` round (below).
  Usage in `.orchestra/runs/_ledger.md`; about $0.87 for the run.
- Plan 0015 was reviewed four times before approval: v1 → 3 blockers / 6 should / 4 nits, v2 → 2 should /
  3 nits, v3 → PASS 1 nit, v4 (after read-back) → PASS 0/0/0. The plan file's D9/D12 carry the one
  decision the owner made mid-implementation.

## What changed

### Phase 1 — API (36 files)

- `FolderCheck`: `RequiredItems` (AGENTS.md, .ai/, .orchestra/, always listed, `Required = true`) and
  `OptionalItems` (agent files + `orchestrator/`, only when found, `Required = false`); `FolderCheckItemDto`
  gains `bool Required = false` last; both not-a-folder paths list the three required, `Found: false`.
- `ScaffoldPromptBuilder`: one `.gitignore` line after section 1 and in the `NothingMissing` path, with the
  `.claude/*` + `!.claude/skills/` sentence only when `.claude/` is found.
- `ImportService`: empty `RunsPath` keeps the error; a missing folder skips the file reads and the import
  goes on (events → assembly → library → log). Rows keep mirroring the files.
- `SetupPlanner.RepoKey` (non-`[A-Za-z0-9_.-]` → `-`, trimmed, empty → `repo`) used for the `verifyCommands`
  and `repos` keys; `VerifyCommandDetector` looks one folder down (solutions then `npm --prefix`).
- `ImportQueue` + `ImportQueueService` (D11): a new stored event of `run.created`/`status`/`history`/
  `ledger.written`/`run.closed` requests that project; 3 s quiet window, 30 s cap, `0` off; one scope per
  batch, `ImportOneAsync` waits the gate, an unregistered project is skipped.
- `BoardHandler` + `RunAssembler`: `health` gets no card and no `health.1` row. **As narrowed at
  implementation by the owner:** only a pool-only group that carries `pool.acquired`/`pool.released`
  (`EventKinds.IsPoolSlot`) and matches no run is dropped — health takes its slot with `-NoWait` and never
  sends `pool.waiting`, so a queued run keeps its card (existing test `A_waiting_pool_is_a_wait_not_a_question`
  retained; new `A_waiting_only_pool_group_is_a_run`).
- `Money.SumMicros` (D13) in both cost-summary groupings and the project list; `RunsSummaryDto.CostUsd`
  `decimal?`; `LedgerParser` `branch -` → null, any space-free run id, spaced repo name, `phase 1 2 3`, an
  unrecognised `## ` line is one error (`Heading` = the line); `RunAssembler` takes the earlier `CreatedAt`
  in `MergeLiveRuns`, `MergeArchives` and `ApplyEvent`.
- Deviation, same contract: `RunsSummaryHandler` counts the priced runs and sums the known ones instead of
  "drop `?? 0`" (EF Core's `SumAsync` over a nullable projection returns 0, not null).
- Tests: 48 new/rewritten across the manifest's files; `A_missing_runs_path_is_one_error_…` renamed to
  `A_missing_runs_path_is_no_error_and_the_rows_follow_the_files` (§8's named change).

### Phase 2 — UI (11 files)

- `check-result.tsx`, `projects/types.ts`, both catalogues: required rows as before, then an "Also found"
  group with `found` badges, `old layout` after `orchestrator/`, the muted note, and
  "The folder itself is the repo." for `['.']`. The four Persian strings are byte-identical to the plan.
- `run-title.ts` (new) + `runs-list.tsx` + `run-detail.tsx` + `page-header.tsx` (`subtitle`): a run is
  titled like its board card (`0010 · <title>`), the run key muted under it, no `v0010`, detail description
  = project name.
- `RunsSummary.costUsd` is `number | null`; `MoneyText` already renders `-`.

### Phase 3 — rule and this repo (6 files)

- ADR 0005: the `Amended` line and the bullet that keeps agent-specific files out of git, with
  `.claude/skills/` the one exception; `AGENTS.md`'s line now links to it.
- `.gitignore`: the comment and the six lines (`.claude/*`, `!.claude/skills/`).
- `data-model.md` "The ledger block" gets the D18 line; `overview.md` says the importer also runs after an
  event that moves a run; `.ai/ci.md` has a baseline section per phase.

## Verified

- `dotnet build Orchestra.slnx -warnaserror`: 0 warnings, 0 errors.
- `dotnet test Orchestra.slnx`: **393 passed**, 0 failed — three consecutive full runs after the last fix,
  and again in `verify`.
- `ui`: `npm run typecheck` clean, `npm run lint` clean, `npm test` **110 passed**, `npm run build` static
  export, 34/34 routes.
- `engine/tests/offline/run-offline.ps1`: 146/146 (T-RP2 passed on its alone rerun, the protocol ci.md
  provides for).
- Phase 3's own checks: only `AGENTS.md`, ADR 0005 and the 0003 row of `roadmap.md` match the
  `CLAUDE.md|.cursor` grep; `git check-ignore -v .claude/settings.local.json` names `.gitignore`'s
  `.claude/*`; `git ls-files .claude` still lists the three skill pointers.
- The first `verify` was red on one api test: `ImportQueueTests`' poll used the same `DbContext` as the
  background import (the earlier `until` deadline change only hid it). Fixed by hand: the test database is
  a temp **file** with its own connection per context, and `OrchestraDbContext` is registered scoped as in
  real DI. The verify report's "future cleanup" note is stale — it compared against its earlier,
  truncated diff.

## Not verified

- The owner's checklist in the running app: the New project check (both languages, both themes), Library
  after Re-import, auto-import after a run's events, `health` with no card/row, the cost dashboards,
  Project B after Re-import, the 0010 ledger row and the run title.
- The setup check needs a throwaway single-repo project with a space in its name.

## Open

- Owner checks, then commit, merge and delete the branch — one action per message; the orchestrator does
  none of them.
- After `run.ps1 close`: rename the repo key `Project Orchestra` → `Project-Orchestra` in
  `.orchestra/orchestrator.json` (`repos` and `verifyCommands`, one edit, parse-check it). That edit stays
  uncommitted on `main`; commit it before the next run, or its gate 3 refuses.
- Plan 0015's header: `Status` becomes `Done` with the date, commit and merge, plus the `plans/README.md`
  row, when the plan is closed; `**Plan review:**` still carries the planner's placeholder and can take
  the four rounds the way plan 0010's does.
- Engine nit, not fixed here: `Get-PlanPathMentions` only counts a backticked token as a path when it has a
  `/` or a short extension, so a root `.gitignore` is reported "not in plan" although manifest #7 names it.
