# Plan 0018 — Finished plans move to `plans/done/` with their links fixed by the engine; a plan's state is read from git

**Status:** Done 2026-11-26 — implemented by hand (no run), committed as `03960d7`, merged as `73a1ddf` (not pushed)
**Created:** 2026-11-26 · **Updated:** 2026-11-26 · **Done:** 2026-11-26
**Preview:** [`preview.html`](preview.html) — approved by the owner in the chat on 2026-11-26 (option A: a `done/` folder with automatic link fixing)
**Run:** —
**Planned by:** Claude Sonnet 5.5, 2026-11-26 (review fixes); first written by Claude Opus 5.5, 2026-11-26. **Executor:** another agent, ideally a cheaper model.
**Plan review:** v1 FINDINGS (blocker 1, should 13, nit 4), v2 (should 2, nit 2), v3 (should 1, nit 3) by deepseek-v4.1-flash, v4 PASS; read-back v4 FINDINGS (blocker 1, should 4, nit 3) by glm-5.3-flash - the blocker ("0016/0017 are not merged yet") rejected, the rest fixed in v5; review v5 (should 1, nit 2) fixed in v6 — (a different model family than the planner's)
**Decided by:** Alireza, 2026-11-26, in the chat. Every choice below is already decided — **decide nothing new.** If reality
contradicts this plan: a line number or a name that moved - follow the plan's intent and say so in the phase report;
a real contradiction - answer BLOCKED with the reason.
**Branch:** `alireza/plans-done-folder` — named here; the orchestrator creates it at the first phase.
**Base:** `main` @ `3e84f04` plus plans 0016 and 0017 merged (they are Draft today: this plan is reviewed now and implemented only after both are merged, so a read-back before then sees none of their files) — this plan edits the skills 0016 rewrites, `CHANGES.md`
(0016's new file) and the engine files both touch.
**Companion:** None. Other projects receive the skills through setup and the rest through `CHANGES.md` entry 2.
**Steps changed:** none

---

## فهم من از درخواست

- با یک نگاه به `plans/` باید معلوم باشد چه مانده. پلن Done یا Dropped به `plans/done/` می‌رود، با همان نام پوشه.
- دلیل برداشتن `done/` شکستن لینک‌ها بود. حالا یک فرمان رایگان engine انتقال را انجام می‌دهد و لینک‌ها را در هر دو جهت
  درست می‌کند: لینک‌هایی که از داخل پلن به بیرون می‌روند و لینک‌هایی که از جاهای دیگر به پلن اشاره می‌کنند. اگر لینکی
  را نتواند درست کند، هیچ چیزی را جابه‌جا نمی‌کند و فهرستش را می‌دهد.
- پلنی که merge شده ولی کسی `close-plan` نزده، دیگر «مانده» دیده نمی‌شود: یک فرمان رایگان دیگر وضعیت هر پلن را از روی
  git و run می‌گوید و چنین پلنی را «merge شده، بسته نشده» نشان می‌دهد. بستن دیرهنگامش فقط Done می‌نویسد و منتقل
  می‌کند؛ دوباره merge نمی‌کند.
- داشبورد (Library) پلن‌های `done/` را هم پیدا می‌کند و شناسهٔ run همان نام پوشه می‌ماند.

**آنچه این پلن نمی‌کند:** چیزی را خودکار commit یا merge نمی‌کند (`close-plan` با حرف مالک)؛ شکل قدیمی
پروژه‌هایی که پلن‌ها را زیر نام هر ریپو نگه می‌دارند دست نمی‌خورد؛ پلنی که هنوز run باز دارد جابه‌جا نمی‌شود؛ تاریخچهٔ
git عوض نمی‌شود.

## جریان کار

1. «پلن‌ها» ← `run.ps1 plans` جدول پلن‌های مانده را با وضعیت از روی git نشان می‌دهد (بی‌هزینه، بدون مدل).
2. «پلن را ببند» ← `close-plan`: اگر merge نشده، commit و merge؛ اگر شده، این دو را رد می‌کند. بعد Done، بعد
   `run.ps1 plans file <NNNN>`، بعد commit، پاک‌کردن branch و `run.ps1 close`.
3. `plans file`: همهٔ لینک‌ها را از پیش حساب می‌کند؛ اگر یکی درست نشود، دست نمی‌زند و فهرست می‌دهد؛ وگرنه پوشه را با
   `git mv` منتقل می‌کند، فایل‌های لینک‌دار را می‌نویسد و stage می‌کند.
4. چهار پلن Done فعلی همین‌جا منتقل می‌شوند.

فازها: (1) engine: `plans` و `plans file`، و پیدا کردن پلن منتقل‌شده در `close`؛ (2) API: Library در `done/`؛
(3) قانون‌ها و انتقال 0010، 0013، 0014، 0015.

## نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید

`plans/` فقط پلن‌های مانده را نشان می‌دهد؛ هیچ لینکی نمی‌شکند؛ پلنی که دستی merge شده خودش را نشان می‌دهد.

1. `.orchestra/plans` را در Explorer باز کن ← 0010، 0013، 0014، 0015 داخل `done/` هستند.
2. در VS Code یا GitHub از `plans/README.md` روی لینک 0015 کلیک کن ← باز می‌شود؛ داخل پلن روی یک لینک به `.ai/` کلیک کن
   ← باز می‌شود.
3. Orchestra → Library ← پلن‌های `done/` هست و پیش‌نمایش 0013 باز می‌شود.
4. `.orchestra/run.ps1 plans` ← 0016 تا 0018 با وضعیتشان و یک خط «4 plans in done/».
5. در یک پروژه branch یک پلن را دستی merge کن و `close-plan` نزن ← `plans` آن را «merged, not closed» نشان می‌دهد؛
   «پلن را ببند» فقط Done می‌نویسد و منتقل می‌کند.
6. پیش از بستن یک پلن، داخلش لینکی به فایلی بگذار که وجود ندارد ← `plans file` آن را «already broken» می‌شمارد،
   پلن را منتقل می‌کند و لینک را به همان اندازه خراب نگه می‌دارد، نه بیشتر.

## 0. Ground rules for the executor

1. Follow [`../../workflow.md`](../../../workflow.md): never commit/push/merge unless asked in that message. Phase 3 moves
   files with `git mv` (that stages them) — that is part of this plan, not a commit.
2. Rule texts below are verbatim. Copy them.
3. No Persian string is added to the UI.

### Baseline

Green and counted before the first edit (record the counts; they never drop):
`cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`;
`npm --prefix ui run typecheck; npm --prefix ui run lint; npm --prefix ui run test; npm --prefix ui run build`;
`powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.

## 1. Goal

1. `run.ps1 plans`: the open plans with a state read from git and the runs.
2. `run.ps1 plans file <NNNN>`: move a Done or Dropped plan folder into `plans/done/` and fix every link to and from
   it, or change nothing and list what it cannot fix.
3. `close-plan` and `pick-plan` use them; `close` and the Library find a plan in `done/`.

## 2. Out of scope

Projects without a top-level `plansDir` (the old per-repo `.ai/plans/done/` filing) and a `plansDir` that contains `{repo}`
(plans kept under each repo's name): `plans` and `plans file` refuse such a project with a one-line message, and the
Library's existing `*/done/` globs for that shape stay as they are; flat plans 0001-0012; commit
messages and other git history; the board.

## 3. Rules that apply

AGENTS.md rules 2, 3, 4; [ADR 0010](../../../../.ai/decisions/0010-plan-is-a-folder.md) (amended by this plan);
`.ai/decisions/README.md` (an ADR is amended by a dated note, never rewritten); ADR 0009 (other projects only through
setup).

## 4. Decisions already made

| # | Decision |
|---|---|
| D1 | Done and Dropped plans live in `<plansDir>/done/NNNN-<slug>/`; the folder name, number and run id do not change. Open plans stay in `<plansDir>/`. |
| D2 | `run.ps1 plans file <NNNN>` does the move; it calls no model. It refuses a plan whose Status is not `Done` or `Dropped`, a plan already in `done/`, a project without `plansDir`, and a `plansDir` containing `{repo}`. |
| D3 | Links: Markdown `](target)` and HTML `href="…"` / `src="…"` in every `.md` and `.html` file git tracks in the repo that holds `plansDir` (no git: every such file under `.orchestra/`), plus the files inside the moved folder. Skipped: targets starting with any URI scheme (`http:`, `https:`, `mailto:`, `data:`, `tel:` …), `#` or `/`, anything inside a fenced code block (```` ``` ````) in Markdown, and a link whose whole match lies inside a Markdown inline code span. A `#anchor` or `?query` is kept as it was. `%20` is decoded to resolve and kept encoded when written back. |
| D4 | Outgoing: a link inside the moved folder whose target is outside it is rewritten relative to the new place. Incoming: a link outside whose target is inside the old folder is rewritten to the new place. Links inside the folder to the folder are untouched. |
| D5 | Before writing anything, every rewritten link's new target must exist (the moved folder counted at its new place). If one does not, print each as `broken  <file>: <link>` and exit 1 with nothing changed. A link that was already broken before the move is reported as `already broken` and does not block. |
| D6 | The move is `git mv` when `plansDir` is inside a git work tree, else `Move-Item`; edited files are `git add`ed (git only). Nothing is committed. |
| D7 | State from git: a plan is **merged** when, in every repo of its `**Repos:**` line, either its `**Branch:**` exists, its run's `baseSha` is known, the tip differs from `baseSha` and is an ancestor of the base branch — or a merge commit on the base branch names the branch or `plan <NNNN>` (case-insensitive). Base branch: the run's `baseBranch`, else the first of `main`, `master` that exists. `Test-PlanMerged` returns `$false` when the repo list is empty, when there is no run, or when no repo has a known `baseSha` or base branch. `baseSha` and `baseBranch` come from `Get-RepoRunState` per repo (the top-level fields as fallback); a header without `**Repos:**` uses `@(Get-RunRepos $RunState)` (the parameter, never a caller's `$state`). |
| D8 | `run.ps1 plans` lists every plan outside `done/` whose Status is not `Done`/`Dropped`, newest first, with one state: `no run yet`, `in run: <status>` (the status exactly as `task.json` has it, e.g. `in run: Implemented`; while the run is `Approved` or `Implemented`, ` - phase n of N done`, where n is the newest `phases[-1].phase` in `task.json` and N is `phaseCount` when it has it (plan 0017), else ` - phase n done`; a rerun never raises n above N), `verified, not merged`, `merged, not closed`. The run's status decides first; the git check for `merged` runs only when the run is `Verified`; then plans outside `done/` that are `Done`/`Dropped` as `done, not filed -> plans file NNNN`; then one line `(<n> plans in done/)`. A `done, not filed` line is printed as ` <NNNN>  <title cut to 44>  <Status>  done, not filed -> plans file <NNNN>` (the table's columns, a row after the table) - the lines sit between the table and the count. |
| D9 | `close-plan` skips commit and merge when `plans` says `merged, not closed`; it always marks Done, runs `plans file`, commits that, deletes the branch, then `run.ps1 close`. |
| D10 | `run.ps1 close` finds a moved plan: when the run's `planFile` is missing, it tries `<plansDir>/done/<folder>/plan.md`. |
| D11 | The Library globs add the `done/` folder forms of plans, previews, research and evidence. |
| D12 | ADR 0010 gets a dated amendment note; the plans READMEs say what D1 says. Other projects: `CHANGES.md` entry 2. |

## 5. File manifest

| # | File | NEW/EDIT |
|---|---|---|
| 1 | `engine/lib/plans.ps1` | EDIT |
| 2 | `engine/run.ps1` | EDIT |
| 3 | `engine/tests/offline/run-offline.ps1` | EDIT |
| 4 | `api/src/Orchestra.Api/Modules/Library/LibraryDefaults.cs` | EDIT |
| 5 | `api/tests/Orchestra.Api.Tests/Library/LibraryIndexerTests.cs` | EDIT |
| 6 | `engine/templates/project/skills/close-plan/SKILL.md` | EDIT |
| 7 | `engine/templates/project/skills/pick-plan/SKILL.md` | EDIT |
| 8 | `engine/templates/project/plans/README.md` | EDIT |
| 9 | `engine/templates/project/CHANGES.md` | EDIT |
| 10 | `.orchestra/skills/close-plan/SKILL.md` | EDIT |
| 11 | `.orchestra/skills/pick-plan/SKILL.md` | EDIT |
| 12 | `.orchestra/plans/README.md` | EDIT |
| 13 | `.orchestra/orchestrator.json` | EDIT |
| 14 | `.ai/decisions/0010-plan-is-a-folder.md` | EDIT |
| 14b | `.orchestra/workflow.md`, `engine/templates/project/workflow.md` | EDIT |
| 14c | `engine/README.md`, `engine/docs/CONDUCTOR.md`, `.ai/engine/conventions.md`, `.orchestra/README.md` | EDIT |
| 14d | `.ai/ci.md` | EDIT (record each phase's counts in its baseline table; no claim in it is false) |
| 15 | `.orchestra/plans/0010-gridify-tables/`, `0013-workspace-plans/`, `0014-tidy-plans/`, `0015-agent-files/` → `.orchestra/plans/done/…` | MOVE (by the command) |
| 16 | `.ai/vision/roadmap.md` (its link to 0010) and `.ai/context/session-2026-11-24-alireza-local-app.md` (a link to 0013's plan) - the only links into the four folders outside `.orchestra/plans/`, checked 2026-11-26 | EDIT (by the command) |
| 17 | `.orchestra/plans/README.md` rows and links inside the four moved plans | EDIT (by the command; row 12 already) |

## 6. Per-file specification

### 6.1 Engine

**`plans.ps1`**

0. The header comment of `plans.ps1` ("Nothing here calls a model, starts a run or touches git") now says only that nothing
   here calls a model or starts a run; the git helpers below read and move, and never commit.
1. `Read-PlanHeader` also returns `Branch`: the first backtick-quoted token on the `**Branch:**` line
   (`'^\s*\**\s*Branch:?\s*\**\s*:?\s*`([^`]+)`'`), `''` when absent. Add `Branch = ''` to the object.
2. `Get-NextPlanNumber` (same file) also scans `<PlansDir>/done/`, so a filed plan's number is never reused.
   `Get-PlanFolders -PlansDir`: `[pscustomobject]@{ Open = <plan.md paths in <PlansDir>/*/plan.md, not under done/>; Done = <plan.md paths in <PlansDir>/done/*/plan.md> }`.
3. `Test-PlanMerged -Ctx -Header -RunState` → `$true`/`$false` per D7. Use `git -C <repo> rev-parse --verify --quiet refs/heads/<branch>`,
   `git merge-base --is-ancestor <tip> <base>` (exit code), and
   `git -C <repo> log <base> --merges --format=%s -i --grep=<branch> --grep="plan <NNNN>"` (non-empty = merged).
   Repo paths come from `Get-RepoPath $Ctx <repo>`; a header without Repos uses `@(Get-RunRepos $RunState)` (the parameter, never a caller's `$state`), with `baseSha`/`baseBranch` from `Get-RepoRunState` per repo.
4. `Get-PlanState -Ctx -Header` → the D8 state string; the run is `runs/<folder name>/task.json` when it exists
   (`status`, `phases`, `phaseCount` when present).
5. `Get-PlanLinks -File -Text` → objects `{ Start; Length; Target }` for every link of D3 in that text (a Markdown file
   skips fenced blocks; HTML has none to skip).
6. `Move-PlanToDone -Ctx -Number` → does D2-D6 and returns `{ Moved; Fixed; Broken; AlreadyBroken; Files }`. Order:
   find the folder `<plansDir>/<NNNN>-*`; check Status; collect files (D3); compute every rewrite in memory; check
   D5; only then move and write. Write each edited file with its own encoding and line endings (read bytes, keep a
   BOM if there was one, replace only the link spans).

**`run.ps1`**

- Dispatch `'plans' { Cmd-Plans -Ctx $ctx -Sub $Arg1 -Number $Arg2 }`: `run.ps1 plans` lists (D8);
  `run.ps1 plans file <NNNN>` moves (D2). Usage lines (in the USAGE block, after the `pools` line, else after the last FREE line):
  `run.ps1 plans                               FREE: open plans and their state from git and runs (no model)` and
  `run.ps1 plans file <NNNN>                   move a Done/Dropped plan into plans/done/ and fix every link to and from it`.
- `Cmd-Plans` list output exactly in this shape (columns padded, newest first):

  ```text
   #     Plan                                         Header    From git
   0018  Plans: status from git, done/ folder         Draft     no run yet
                                                                (4 plans in done/)
  ```

  Title cut to 44 characters with `…`.
- `Cmd-Plans file` prints `moved   <old>  ->  <new>`, `links   inside the plan: <n> fixed`, `links   pointing at it: <n>
  fixed (<files, comma-separated>)`, `links   left broken: <n>`, `already broken: <n>` and `staged  git mv + the edited
  files (not committed)` (or `moved, not staged (no git)`); on D5 it prints the `broken` lines and exits 1.
- `close` (D10): where `$ownPlan` is set from `$state.planFile`, add: when that path does not exist, try
  `Join-Path (Join-Path (Split-Path -Parent (Split-Path -Parent $ownPlan)) 'done') (Join-Path (Split-Path -Leaf (Split-Path -Parent $ownPlan)) 'plan.md')`
  and use it when it exists.

**`run-offline.ps1`** — scenarios in the T18 style:

- **T24** — a workspace whose `plansDir` is inside one repo's work tree (e.g. `Agent/.orchestra/plans`, so the move is a real
  git rename), plans `0001-a` (Done) and `0002-b` (Draft), `plans/README.md` linking
  `0001-a/plan.md`, and `0001-a/plan.md` linking `../../x.md` (a file that exists) and `#top`. `plans file 0001`:
  exit 0; the folder is under `done/`; README links `done/0001-a/plan.md`; the plan links `../../../x.md` and still
  `#top`; `git status` shows a rename; the test also dot-sources `plans.ps1` and calls `Get-NextPlanNumber` in-process (as T16 calls `Invoke-Manual`): it returns above `0002`.
- **T25** — `plans file 0002` (Draft) exits non-zero and moves nothing.
- **T26** — a link from `README.md` to `0001-a/nothing.md` (missing before the move) and one inside the plan to
  `../../gone.md` (missing): `plans file 0001` exits 0, prints `already broken: 2`, rewrites both to the new place
  textually (so they stay as broken as they were, no worse), and moves the folder. (D5's `broken` check is a guard: a
  link that resolved before the move always resolves after it.)
- **T27** — `plans` on a repo where the plan's branch was merged with `--no-ff` and the run's `task.json` has a
  `baseSha`: the line says `merged, not closed`; with the branch deleted, the same (from the merge commit message).
- **T28** — `close` on a run whose plan was moved to `done/` finds it (no "not in" error).

### 6.2 API

`LibraryDefaults.cs`: Plans adds `".orchestra/plans/done/*/plan.md"`; Previews adds `".orchestra/plans/done/*/preview.html"`
after the first line; Research adds `".orchestra/plans/done/*/research.md"`; Evidence adds
`".orchestra/plans/done/*/evidence/**/*"`. Add to the comment above Plans (LibraryDefaults.cs ~9-12) the new line first, and make the old sentence name its globs ("The flat `done/*.md` and `*/done/*.md` globs keep…"); the rest of the old text stays: `Plan 0018 D11: a finished plan lives in
plans/done/<folder>/.` In `LibraryIndexerTests.cs` add one case: a
`plans/done/0010-x/plan.md` and `plans/done/0010-x/preview.html` are indexed as a plan and a preview, and the plan's `PreviewRelPath == ".orchestra/plans/done/0010-x/preview.html"`.

### 6.3 Rules and the move

**Statements this plan makes false, one line each** (rows 14b-14d and `engine/run.ps1`): `engine/README.md`, `engine/docs/CONDUCTOR.md`
("that one file stays there for the plan's whole life"), `.orchestra/README.md` and both `workflow.md` copies (the number is
"the next free one in `plans/`" → "the highest number in `plans/` and `plans/done/`, plus one") now say that `plans file`
moves a finished plan into `done/` and stages it - nothing else is deleted and nothing is committed;
`.ai/engine/conventions.md` ("the engine never commits, merges, pushes or deletes anything in a repo") gets the same
exception (a `git mv` that is staged, never committed); in `engine/run.ps1` the NOTES text about nothing being deleted,
the comment "there is no done/ folder" (~line 1663) and the usage's SUMMARY list (`plans` added) are updated alike.
Each is edited in the file's own voice; only the claim changes.

**A project `plans` refuses** (no top-level `plansDir`, or `{repo}`): the engine prints the line `this project keeps its plans under each repo's name or has no plansDir` (exit 0 for `plans`, 1 for `plans file`). The skills then say, at the end of `pick-plan` step 1: `If run.ps1 plans prints "this project keeps its plans under each repo's name or has no plansDir", list the plans as before (.orchestra/plans/*/plan.md).` and at the end of `close-plan` step 2: `If run.ps1 plans prints "this project keeps its plans under each repo's name or has no plansDir", skip the move.` The same sentences (not another wording) go into the two blocks below, rows 10-11 and CHANGES entry 2 step 2 (there: "list the plans as before (.orchestra/plans/*/plan.md) and skip the rest of this step").

**`engine/templates/project/skills/close-plan/SKILL.md`** — steps 1-8 become:

```markdown
1. **Find the plan.** By its number or slug. Without one, the only run whose status is `Verified`.
2. **Read its state.** `run.ps1 plans`. `merged, not closed`: skip steps 3 and 4. If `run.ps1 plans` prints "this project
   keeps its plans under each repo's name or has no plansDir", skip the move in step 5.
3. **Check the run.** Read `runs/<id>/task.json`. When it is not `Verified`, run `run.ps1 verify <id>`
   once; if it is still not `Verified`, stop and report - that is a report, not a question.
4. **Commit, then merge, per repo of `repoState`, in plan order.** Stage the exact paths. Where `plan.md` sits
   inside that repo (a single-repo project), stage it too, with the `Approved`/`Running` Status the engine wrote.
   Commit with: run id, the verdicts, the gate counts from the logs. Then `git switch <baseBranch>` and
   `git merge --no-ff <branch>`. On a conflict: `git merge --abort`, stop, and report which repos merged.
5. **Mark the plan Done and file it.** On the base branch: set the Status line to
   `Done <date> - run <id>, merged as <hash per repo> (not pushed)`, update its row in the plans README, then
   `run.ps1 plans file <NNNN>` (it moves the folder into `plans/done/` and fixes every link). If it reports a broken
   link, fix that link by hand and run it again. Commit it in the repo that holds `.orchestra/`.
6. **Delete branches.** `git branch -d <branch>` per repo. Also delete any other branch `--merged` lists
   whose plan is Done. Never `-D`, never a remote branch, never the current or base branch, never a stash.
7. **Close the run.** `run.ps1 close <id>`.
8. **Report.** One table per repo: commit, merge, close hash, branches deleted, foreign files left
   unstaged. Then the ledger usage. Then one line: nothing was pushed; say "push" to push.
```

**`engine/templates/project/skills/pick-plan/SKILL.md`** — steps 1 and 2 become:

```markdown
1. **Read the plans.** `run.ps1 plans` - the open plans, each with its state from git and its run. If it prints "this
   project keeps its plans under each repo's name or has no plansDir", list the plans as before (`.orchestra/plans/*/plan.md`).
2. **Show its table** as it prints it, and the `merged, not closed` and `done, not filed` lines first, each with
   "say: close the plan NNNN".
```

and in the step-3 table add the row `` | `merged, not closed` | say "close the plan NNNN" (close-plan skips the merge) | ``
after the `Verified` row.

**This repository's skills** — the same text in `.orchestra/skills/close-plan/SKILL.md` and
`.orchestra/skills/pick-plan/SKILL.md` above their `## This repository` sections; in close-plan's own `## This repository` section update the two step references ("step 3 and step 4 run once", "step 3
stages it … step 5 writes `Done`") to the new numbering (merge and staging are step 4, `Done` and filing step 5); in pick-plan's section replace the
sentence `Plans 0001-0012 were flat files and live in git history only; plans from 0013 are folders
([ADR 0010](../../../../.ai/decisions/0010-plan-is-a-folder.md)).` (written by plan 0016) with: `Plans 0001-0012 were flat
files and live in git history only; open plans are folders in plans/, finished ones in plans/done/
([ADR 0010](../../../../.ai/decisions/0010-plan-is-a-folder.md)).`

**`engine/templates/project/plans/README.md`** and **`.orchestra/plans/README.md`** — replace the bullet that starts
`- A plan **stays where it is**` with:

```markdown
- An open plan lives in `NNNN-<topic>/`; a `Done` or `Dropped` one in `done/NNNN-<topic>/`, moved there by
  `run.ps1 plans file NNNN` when it is closed - the engine fixes every link to and from it. Its header carries
  `Status` (`Draft` · `Approved` · `Running` · `Done` · `Dropped`) and the dates `Created`, `Updated`, `Done`;
  `run.ps1 plans` lists the open ones with their state from git. A `Done` plan also records the commit and merge.
```

In `.orchestra/plans/README.md` the table rows of 0010, 0013, 0014, 0015 then point to `done/…` (the command does
this).

**`engine/templates/project/CHANGES.md`** — append:

```markdown
## 2 - finished plans move to plans/done/ (Orchestra plan 0018, 2026-11-26)

1. In `.orchestra/plans/README.md`, replace what it says about a plan staying where it is (no `done/` folder) with:
   an open plan lives in `NNNN-<topic>/`; a Done or Dropped one in `done/NNNN-<topic>/`, moved there by
   `run.ps1 plans file NNNN` when it is closed, and the engine fixes every link to and from it; `run.ps1 plans`
   lists the open ones with their state from git.
2. Run `.orchestra/run.ps1 plans`. If it prints "this project keeps its plans under each repo's name or has no plansDir",
   list the plans as before (`.orchestra/plans/*/plan.md`) and skip the rest of this step. For every line `done, not filed`, run `.orchestra/run.ps1 plans file NNNN`. If one
   reports a broken link, fix that link by hand and run it again.
3. Show the diff and the moves; do not commit.
```

**`.orchestra/orchestrator.json`** — `templateVersion` 1 → 2.

**`.ai/decisions/0010-plan-is-a-folder.md`** — after the `**Decided by:**` line add:

```markdown
**Amended 2026-11-26 (plan 0018):** a `Done` or `Dropped` plan moves to `plans/done/<folder>/`, by
`run.ps1 plans file NNNN`, which fixes every link to and from it. This also replaces the Library bullet and the
Consequences line that said the template uses no `done/` folder: the template now files into `done/` and the Library
indexes it. The rest stands: one plan = one folder, and the folder name is its identity and its run id.
```

**The move** (last step of phase 3), with this checkout's engine - `.orchestra/run.ps1` runs the published copy,
which does not have the command yet: `powershell -NoProfile -File engine/run.ps1 -Config .orchestra/orchestrator.json
plans file 0010`, then `0013`, `0014`, `0015`. Each must exit 0. Paste the four outputs in the phase report.

## 7. Tests

T24-T28 (engine); one Library case (API). Counts never drop.

## 8. Blocked

- `engine/templates/project/CHANGES.md` without entry 1, or pick-plan without the plan-0016 sentence quoted in §6.3: the Base
  (0016 and 0017 merged) does not hold - answer BLOCKED.
- A plan header whose `**Branch:**` line has no backticks: its state is `no run yet` or the run's status; never
  `merged`. Not a block.
- One of the four moves reports a broken link: fix that link in its file by hand (the smallest edit), run the move
  again, and list the edit in the phase report.

## 9. Phases

### Phase 1 — engine
§6.1. **Gate:** `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.

### Phase 2 — API
§6.2. **Gate:** `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`.

### Phase 3 — rules and the move
§6.3. **Gate:** the offline suite; `npm --prefix ui run build` (the Library reads the moved files at run time only, the
build proves nothing broke); `git status` shows the four renames plus the files the command lists as edited.

**Owner checks** (after the last phase): `scripts/publish.ps1` first - the app and `.orchestra/run.ps1` run the
published copy under `dist/` - then the list in «نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید».

## 10. Definition of done

All gates green at or above the baseline counts; the owner's checks pass; then `Status: Done`, the `Done:` date, the
commit and the merge in this header — and this plan itself is filed with `run.ps1 plans file 0018`.
