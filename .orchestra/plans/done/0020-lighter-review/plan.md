# Plan 0020 — Lighter review, a manual route, and a guide to the orchestrator

**Status:** Done 2026-11-30 — run 0020-lighter-review, committed as `f264a4c`, merged as `edf03fe` (not pushed)
**Created:** 2026-11-30 · **Updated:** 2026-11-30 · **Done:** 2026-11-30
**Preview:** [`preview.html`](preview.html) — approved by the owner on 2026-11-30
**Run:** 0020-lighter-review
**Repos:** Project-Orchestra
**Planned by:** Claude Opus 5.5, 2026-11-30. **Executor:** another agent, ideally a cheaper model.
**Plan review:** v1 → FINDINGS (2 blocker, 5 should, 6 nit) by opencode / deepseek-v4.1-flash (a different family than Claude Opus), all 13 applied in v2; v2 → PASS (0 blocker, 0 should, 2 nit) — the two nits are frozen in the approve notes as amendments; no read-back was run for v2 (the executor skipped it — verify covered the diff instead).
**Decided by:** Alireza, 2026-11-30. Every choice below is already decided — **decide nothing new.** If reality
contradicts this plan: a line number or a name that moved - follow the plan's intent and say so in the phase
report; a real contradiction - answer BLOCKED with the reason.
**Branch:** `alireza/lighter-review` — named here; the orchestrator creates it at the first phase.
**Base:** `main` @ `628a4a0`
**Companion:** None. The database bugs found in the same session (verify's model column, ledger rows sharing one
time, one model under three names, a phaseless Implement row) are plan 0021, written separately.
**Steps changed:** None

---

## فهم من از درخواست

- مرور کمتر، بدون از دست دادن کیفیت: مرور دوباره فقط وقتی لازم است که blocker یا should اصلاح شده باشد (جایی که پیاده‌ساز مجبور به حدس می‌شد). nit هیچ‌وقت دور تازه نمی‌سازد.
- read-back می‌ماند، ولی یافته‌اش فقط با یک مرور بسته می‌شود؛ اگر آن مرور تمیز بود، مستقیم approve. اگر چیزی پیدا کرد، اصلاح و یک read-back دیگر. سقف: سه چرخه، بعد از مالک می‌پرسد.
- بعد از PASS نهایی پلن بازنویسی نمی‌شود؛ nitها در یادداشت approve می‌روند و engine جلوی revise بعد از PASS را می‌گیرد.
- «مرور کن» یعنی فقط مرور؛ «ارکستر را اجرا کن» یعنی تا verify خودکار. بعد از نوشتن پلن دو سؤال: «پلن تأیید است؟» و «ارکستر یا دستی؟». شروع مرور یعنی تأیید پلن.
- روال دستی رسمی می‌شود: مرور با مدل دیگر، بعد یا ثبت مرور در ارکستر و ادامه از approve، یا پیاده‌سازی و verify دستی با ایجنت ارزان.
- یک زبان برای یافته‌ها: blocker / should / nit و PASS / FINDINGS همه‌جا.
- مانیفست: فایل تست یا استایل کنار فایل‌های فهرست مجاز است و فقط گزارش می‌شود.
- راهنما با دو شماتیک، جدول دستورها و «به ایجنت چه بگویم».
- همهٔ پروژه‌ها: هر تغییر در قالب‌های setup هم می‌رود.

آنچه این پلن نمی‌کند: باگ‌های دیتابیس (پلن 0021)؛ اجرای setup روی پروژه‌ها (بعد از پیاده‌سازی به مالک یادآوری می‌شود)؛ engine هیچ‌وقت خودش approve نمی‌کند؛ داشبورد چیزی را تأیید یا اجرا نمی‌کند.

## جریان کار

- مالک پلن را با پلنر قوی می‌نویسد؛ پلنر می‌پرسد «پلن تأیید است؟» و «ارکستر یا دستی؟».
- ارکستر: مرور، read-back طبق حلقهٔ تازه، approve با nitها، همهٔ فازها، verify — بدون توقف جز برای یک تصمیم.
- دستی: مالک پلن را با پرامپت مرور به مدل دیگری می‌دهد و جواب را به پلنر برمی‌گرداند تا blocker و should صفر شوند. بعد یا با دستور تازه مرور را در ارکستر ثبت می‌کند و ارکستر از approve ادامه می‌دهد، یا با پرامپت‌های دستی پیاده‌سازی و verify را به ایجنت ارزان می‌دهد.
- اگر engine یک revise بعد از PASS را رد کند، پیام می‌گوید nitها را در یادداشت approve بگذار.
- فازها: ۱) engine — رد revise بعد از PASS و ثبت مرور بیرونی، با تست‌ها. ۲) قوانین، پرامپت‌ها، مهارت‌ها، قالب‌ها و راهنما.

## نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید

مرور دوباره فقط برای blocker و should؛ یک زبان برای یافته‌ها؛ یک راه رسمی برای مرور دستی و ادامه با ارکستر یا دستی؛ راهنما برای هر کسی که تازه می‌آید.

1. به یک ایجنت بگویید «پلن NNNN را مرور کن» ← فقط گزارش با خطوط `FINDING [..]` و `VERDICT:` می‌دهد و ارکستر را اجرا نمی‌کند.
2. بعد از یک مرور PASS، `run.ps1 revise <id> -PlanFile …` ← رد می‌شود و پیام می‌گوید nitها را در یادداشت approve بگذارید.
3. یک فایل مرور با `VERDICT: PASS` بسازید و `run.ps1 new -PlanFile … -ReviewedBy "GPT-5.5" -ReviewFile …` ← ران در AwaitingApproval است و در داشبورد ردیف Review با همان مدل دیده می‌شود. با `-ReviewedBy "Claude Opus 5.5"` برای پلنی که Opus نوشته ← رد می‌شود.
4. `.orchestra/GUIDE.md` را در GitHub یا VS Code باز کنید ← دو شماتیک رسم شده‌اند و همهٔ لینک‌ها باز می‌شوند.
5. «پلن‌ها» را بگویید و یک پلن Draft انتخاب کنید ← قبل از هر اجرایی می‌پرسد «پلن تأیید است؟ ارکستر یا دستی؟».

## 0. Ground rules for the executor

1. Follow [`../../workflow.md`](../../../workflow.md): the orchestrator creates and checks out the
   branch - create, switch or delete none; never commit/push/merge unless asked in that message; one
   phase = one uncommitted diff.
2. **No Persian is typed by the executor.** Every Persian string this plan needs is quoted in §6 and is copied
   byte for byte. The new docs, prompts and skills are English.
3. **A file in `.orchestra/` and its copy in `engine/templates/project/` get the same text**, except the
   `## This repository` section that only the `.orchestra/` copy has (keep it as it is). §6 says each file once;
   apply it to both copies where §5 lists both.
4. Severity and verdict words are exactly `blocker`, `should`, `nit`, `PASS`, `FINDINGS` (D6). After phase 2
   this finds nothing (`grep` is not on PATH here; `plans/`, `runs/` and `CHANGES.md` are allowed to name the
   old words — CHANGES.md says what to replace):
   ```powershell
   Get-ChildItem .orchestra, engine/templates, engine/lib -Recurse -File |
     Where-Object { $_.FullName -notmatch '\\plans\\|\\runs\\|\\CHANGES\.md$' } |
     Select-String -Pattern 'must-fix|should-fix|changes requested|"important"'
   Select-String -Path engine/docs/CONDUCTOR.md -Pattern 'must-fix|should-fix|changes requested|"important"'
   ```

### Baseline

Before the first edit, all green, and record the counts (they never drop):

- `powershell -NoProfile -File engine/tests/offline/run-offline.ps1` — record the number of passed checks.
- `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx` — record the test count.
- `npm --prefix ui run typecheck`, `lint`, `test`, `build`.

## 1. Goal

Fewer review rounds with the same safety, one vocabulary for findings, a manual route that can rejoin the
orchestrator after an outside review, and a guide, in this repository and in the template every project gets
from setup.

## 2. Out of scope

- The dashboard's database bugs (plan 0021).
- Running setup on any project; changing setup's code (it already copies new files under `skills/`,
  `claude-skills/` and `prompts/` and hands `CHANGES.md` entries to the owner).
- Any change in `api/` or `ui/`.
- `revise.maxAutoRounds` and `-AutoRevise` (the planner chain's own loop) stay as they are.
- `engine/VERSION` is not bumped.

## 3. Rules that apply

- [`workflow.md`](../../../workflow.md) "Rules about rules": this plan removes the rules it replaces (listed in §4 D14).
- [ADR 0002](../../../../.ai/decisions/0002-runner-reports-dashboard-never-commands.md): the engine reports; the
  new `-ReviewFile` path sends the same `review` history event as a model review, fire-and-forget.
- [ADR 0004](../../../../.ai/decisions/0004-persian-and-english.md): no Persian retyped.
- [`.ai/engine/conventions.md`](../../../../.ai/engine/conventions.md) for `engine/` code (PowerShell 5.1).

## 4. Decisions already made

| # | Decision |
|---|---|
| D1 | "Review the plan" means review only: report and stop. "Run the orchestrator" means automatic to the end of verify, stopping only for a real decision. A new skill `review-plan` answers "review"; the `orchestrate` skill's description does not offer a review-only run — it
never opens with review, and §6.12's wording (including "Not for \"review the plan\"") is what the description says. |
| D2 | After a plan is written, the planner asks two questions and waits: "Is the plan approved?" and "Orchestrator or by hand?". Starting a review counts as approving the plan. The sentence in gate 2 that makes the preview's approval the go for the whole run is removed. |
| D3 | A new review round only after a blocker or a should was fixed. A nit never makes a round. |
| D4 | The read-back loop: read-back clean → approve. Read-back with a blocker or should → fix → one review (`revise -NoReadBack`). That review clean → approve, no second read-back. That review with a blocker or should → fix → read-back again (`revise`, which reviews and then reads back). At most 3 such cycles; then stop and bring the disagreement to the owner. "Clean" = no blocker and no should; nits allowed. |
| D5 | After the final PASS the plan is not rewritten; nits go into `approve` notes. Engine: `revise` refuses when the current version's review is PASS and nothing is open (`Get-OpenFindings` empty), unless `-Force`. |
| D6 | One vocabulary everywhere: findings are `FINDING [blocker|should|nit] <section>: <finding> — FIX: <smallest change>`, the reply ends with `VERDICT: PASS` or `VERDICT: FINDINGS`; PASS = no blocker and no should. |
| D7 | `prompts/check-plan.md` keeps the review rules (the engine reads it). `prompts/review-plan.md` becomes a short paste-block that points to it, and also exists in the template. |
| D8 | Manifest: a test file or a style file (`*.css`, `*.scss`, `*.razor.css`) beside a file the manifest names may be changed and is named in the phase report. New production code files, config, project files, lock files and migrations outside the manifest stay BLOCKED. A reviewer does not raise a missing test or style file as a blocker. |
| D9 | New: `run.ps1 new -PlanFile <plan.md> -ReviewedBy "<model>" -ReviewFile <review.md>` records an outside review as review v1 and leaves the run `AwaitingApproval`. No model is called. |
| D10 | Two new paste-prompts: `prompts/implement-by-hand.md` and `prompts/verify-by-hand.md`. |
| D11 | Skills: `orchestrate` rewritten (D1, D3–D5, D8, entry from a recorded review); `pick-plan` asks D2's questions before `new`; `close-plan` closes a plan that never had a run. |
| D12 | Guide: `.orchestra/GUIDE.md`, English, two mermaid diagrams, the commands table and "what to tell an agent". It links; it restates no rule. Not in the template — it describes Orchestra's own engine; §6.22 only lists the
new prompts and skills in the template README. |
| D13 | Every changed rule file also changes in `engine/templates/project/`; the gate-2 and vocabulary changes reach other projects through a new `CHANGES.md` entry 4, and this repo's `.orchestra/orchestrator.json` moves to `templateVersion: 4`. |
| D14 | Removed: gate 2's "approval of the preview is the go for the whole run"; orchestrate steps 3–5 as written; CONDUCTOR's "at most 10 read-backs"; the three-vocabulary texts; the claim "inbox hops only in plan-reviewer, readback and verifier" (the code allows every role but the planner, `engine/lib/agents.ps1:93`). |

## 5. File manifest

| # | File | NEW/EDIT | Phase |
|---|---|---|---|
| 1 | `engine/run.ps1` | EDIT | 1 |
| 2 | `engine/tests/offline/run-offline.ps1` | EDIT | 1 |
| 3 | `engine/docs/CONDUCTOR.md` | EDIT | 1 |
| 4 | `engine/examples/orchestrator.json` | EDIT | 1 |
| 5 | `.orchestra/workflow.md` | EDIT | 2 |
| 6 | `engine/templates/project/workflow.md` | EDIT | 2 |
| 7 | `.orchestra/roles/README.md` + `engine/templates/project/roles/README.md` | EDIT | 2 |
| 8 | `.orchestra/prompts/check-plan.md` + `engine/templates/project/prompts/check-plan.md` | EDIT | 2 |
| 9 | `.orchestra/prompts/review-plan.md` (EDIT) + `engine/templates/project/prompts/review-plan.md` (NEW) | EDIT/NEW | 2 |
| 10 | `.orchestra/prompts/implement.md` + `engine/templates/project/prompts/implement.md` | EDIT | 2 |
| 11 | `.orchestra/prompts/implement-by-hand.md` + `engine/templates/project/prompts/implement-by-hand.md` | NEW | 2 |
| 12 | `.orchestra/prompts/verify-by-hand.md` + `engine/templates/project/prompts/verify-by-hand.md` | NEW | 2 |
| 13 | `.orchestra/skills/orchestrate/SKILL.md` + `engine/templates/project/skills/orchestrate/SKILL.md` | EDIT | 2 |
| 14 | `.orchestra/skills/pick-plan/SKILL.md` + `engine/templates/project/skills/pick-plan/SKILL.md` | EDIT | 2 |
| 15 | `.orchestra/skills/close-plan/SKILL.md` + `engine/templates/project/skills/close-plan/SKILL.md` | EDIT | 2 |
| 16 | `.orchestra/skills/review-plan/SKILL.md` + `engine/templates/project/skills/review-plan/SKILL.md` | NEW | 2 |
| 17 | `.claude/skills/review-plan/SKILL.md` + `engine/templates/project/claude-skills/review-plan/SKILL.md` | NEW | 2 |
| 18 | `.claude/skills/orchestrate/SKILL.md` + `engine/templates/project/claude-skills/orchestrate/SKILL.md` | EDIT | 2 |
| 19 | `engine/templates/project/CHANGES.md` | EDIT | 2 |
| 20 | `.orchestra/orchestrator.json` | EDIT | 2 |
| 21 | `.orchestra/GUIDE.md` | NEW | 2 |
| 22 | `.orchestra/README.md` | EDIT | 2 |
| 23 | `engine/templates/project/README.md` | EDIT | 2 |
| 24 | `AGENTS.md` | EDIT | 2 |
| 25 | `engine/lib/agents.ps1` | EDIT | 1 |
| 26 | `.orchestra/prompts/verify.md` + `engine/templates/project/prompts/verify.md` | EDIT | 2 |
`.orchestra/prompts/verify.md` and its template copy change only in rule 1 (D8's test/style exception, §6.24);
check-plan.md already serves the reviewer.

## 6. Per-file specification

### 6.1 `engine/run.ps1` (phase 1)

1. **Script parameters:** add `[string]$ReviewedBy` and `[string]$ReviewFile` after `[string]$PlanFamily`.
2. **Dispatch (`'new'` line, ~2203):** pass `-ReviewedBy $ReviewedBy -ReviewFile $ReviewFile`. **`'revise'` line
   (~2204):** pass `-Force:$Force`.
3. **`Cmd-Revise`:** add `[switch]$Force` to its params. After the status check and before taking the lock:
   ```powershell
   $cur = [int]$state.round
   $reviewPassed = ($state.review -and [int]$state.review.round -eq $cur -and $state.review.verdict -eq 'PASS')
   if ($reviewPassed -and -not (Get-OpenFindings $state) -and -not $Force) {
       throw ("nothing is open on v$cur (review PASS" + $(if ($state.PSObject.Properties['readback'] -and $state.readback -and [int]$state.readback.round -eq $cur) { ', read-back PASS' } else { '' }) +
           "). Put the nits in the approval: run.ps1 approve $TaskId `"<nits>`" - or revise -Force to review a new version anyway.")
   }
   ```
4. **`Cmd-New`:** add `[string]$ReviewedBy, [string]$ReviewFile` to its params. Rules, checked in this order
   right after the existing `$TaskId/$Repo/$TaskText` and "already exists" checks, before `$DryRun`:
   - one of `-ReviewedBy` / `-ReviewFile` without the other → throw
     `"-ReviewedBy and -ReviewFile go together: the model that reviewed and its review file."`;
   - with them, no `-PlanFile`, or `-AutoRevise`, or `-DryRun` → throw
     `"-ReviewedBy/-ReviewFile record an outside review of a plan file; they cannot be combined with -AutoRevise or -DryRun, and need -PlanFile."`;
   - review file missing → throw `"review file not found: <path>"`.

   Then, in the non-dry-run path, after `$family` is resolved from the plan (existing code) and **before**
   `New-TaskRun`, validate the review (nothing is written if it fails):
   - `$revFamily = Get-FamilyFromAuthor $ReviewedBy`; `$null` → throw
     `"-ReviewedBy '<text>' names no known model; name the model, e.g. -ReviewedBy ""GPT-5.5""."`;
   - `-not (Test-Gate2ModelDiffer -Ctx $Ctx -PlannerFamily $family -ReviewerFamily $revFamily)` → throw
     `"gate 2: the review is by '<revFamily>', the plan's own family; the review must come from another family."`;
   - `$revText = Get-Content -LiteralPath $ReviewFile -Raw -Encoding UTF8`; `$rv = Get-Verdict $revText`;
     `$c = Get-Counts $revText`; `-not $rv -or $rv.Kind -ne 'PASS' -or ($c.blockers + $c.should) -gt 0` → throw
     `"the review file must end with VERDICT: PASS and list no blocker or should (found: verdict=<kind or none>, blockers=<n>, should=<n>). Fix the plan with the reviewer first."`.

   Then, inside the lock where `if ($PlanFile)` handles conductor mode, a branch **before** `Invoke-Gate2`:
   when `$ReviewFile` is set, skip the graph refresh (the `refreshGraph` block runs only when `-not $ReviewFile`),
   add the plan version as today (`Add-PlanVersion … -Adapter 'conductor' -Model 'chat' -Family $family`), then:
   ```powershell
   $round = [int]$state.round
   $file = Save-Artifact -Ctx $Ctx -TaskId $TaskId -Name "plan.findings.v$round" -Content $revText
   Set-Prop $state 'review' ([pscustomobject]@{
       adapter = 'manual'; model = $ReviewedBy; family = $revFamily; artifact = $file; round = $round
       verdict = 'PASS'; verdictLine = $true; modelsDiffer = $true
       blockers = 0; should = 0; nits = $c.nits; session = ''; outside = $true
   })
   Add-History -Ctx $Ctx -State $state -Event 'review' -Data @{ round = $round; model = "manual:$ReviewedBy"; verdict = 'PASS' }
   Set-Prop $state 'status' 'AwaitingApproval'
   Save-TaskState -Ctx $Ctx -TaskId $TaskId -State $state
   Write-Host "review v$round recorded from $ReviewedBy (outside the orchestrator); no read-back. Next: run.ps1 approve $TaskId [`"nits`"]" -ForegroundColor Green
   ```
   and no `Invoke-Gate2`, no read-back. `Write-RunSummary` runs as today.
   `Add-History`'s `review` event must carry the same `blockers`/`should`/`nits` fields a model review sends;
   if `Add-History` takes them from `$State.review` (as for model reviews), nothing more is needed; if a model
   review passes them in `-Data`, pass `blockers = 0; should = 0; nits = $c.nits` the same way.
5. **Vocabulary (D6), three strings, nothing else in them:** `New-PlannerExtra`'s revision line (~298) reads
   `Resolve every blocker and should finding` (was `should-fix`); the comment above `Get-Verdict`'s use (~523)
   reads `blockers/shoulds` (was `blockers/should-fixes`); in `engine/lib/agents.ps1` the `plan-reviewer` branch's
   line (~915) reads `- PASS means no blocker and no should finding remains; nits alone still PASS.` (only that
   line in that file).
6. **Help text (usage block, ~line 60–95):** add after the conductor-mode `new` line:
   ```
     run.ps1 new -PlanFile <folder>/plan.md -ReviewedBy "<model>" -ReviewFile <review.md>
                                                 a review done outside the orchestrator (VERDICT: PASS, no
                                                 blocker or should) is recorded as review v1; the run waits
                                                 for approve. No model is called.
   ```
   and change the `revise` line's description to
   `one more round: your new plan file, or the planner with your notes; refused after a PASS with nothing open (-Force)`.
7. Nothing else in `run.ps1` changes (item 5's third string is `engine/lib/agents.ps1`, row 25 of §5).
   Implement after an outside review starts a fresh implementer session
   (the review has no session to continue); if the code instead fails on the empty `session`, guard that one
   read with the existing `Test-SessionCanContinue` and say so in the phase report.

### 6.2 `engine/tests/offline/run-offline.ps1` (phase 1)

Add one section `# ---------------------------------------------------------------- RV: lighter review (plan 0020)`
using the existing helpers (`New-WorkSpace`, `Write-Plan`, `Run-Orch`, `Get-State`, `Check`, `Count-MockCalls`).
The plan written by `Write-Plan` has a `Planned by:` line naming Claude Opus (as the other cases do). Every
`new` in the table is the **positional** form `new <id> Ui "mock demo task" -PlanFile <plan> …` (exactly what
`Invoke-New` builds): `Write-Plan` writes no `**Repos:**` line and the offline workspace has three repos, so
the repo-less `new -PlanFile …` form throws "the plan names no **Repos:** line" (`engine/run.ps1:1221-1224`)
before any review check runs.

| Id | Steps | Asserts |
|---|---|---|
| RV1 | `new` (mock review returns PASS, no read-back: `-NoReadBack`), then `revise <id> -PlanFile <v2>` | exit code ≠ 0, output contains `nothing is open on v1`, state round still 1 |
| RV2 | as RV1, then `revise <id> -PlanFile <v2> -Force` | exit 0, round 2 |
| RV3 | `new` with a review that has FINDINGS, then `revise -PlanFile <v2>` | exit 0 (findings open, no refusal) |
| RV4 | review file `FINDING [nit] §1: x — FIX: y` + `VERDICT: PASS`; `new -PlanFile <p> -ReviewedBy "GPT-5.5" -ReviewFile <f>` | exit 0; status `AwaitingApproval`; `review.adapter = manual`, `review.model = GPT-5.5`, `review.verdict = PASS`, `review.nits = 1`; mock reviewer called 0 times; artifact `plan.findings.v1.md` exists |
| RV5 | RV4, then `approve <id>` and `implement <id> 1` | both exit 0; status after implement `Implemented` |
| RV6 | `-ReviewedBy "Claude Opus 5.5"` on the Opus plan | exit ≠ 0, output contains `the plan's own family`; no `runs/<id>/task.json` |
| RV7 | review file with `FINDING [should] …` + `VERDICT: FINDINGS` | exit ≠ 0, output contains `must end with VERDICT: PASS`; no task.json |
| RV8 | `-ReviewedBy "someone"` | exit ≠ 0, output contains `names no known model` |
| RV9 | `-ReviewFile` without `-ReviewedBy` | exit ≠ 0, output contains `go together` |

### 6.3 `engine/docs/CONDUCTOR.md` (phase 1)

- Steps 5 and 5b (review loop): replace the round rules with one sentence pointing to the orchestrate skill's steps
  (the skill owns D3–D5), and delete "At most 10 read-backs per run; past that, bring the disagreement to the
  owner. (The owner may lower it to 2 if long loops start to hurt.)".
- Under "How each agent is reached": replace "Inbox hops are allowed only in plan-reviewer, readback and
  verifier." with "An inbox hop is allowed in every role but the planner (the plan's author must be a model)."
- Add under "Procedure" step 1b's end, one line: "A review done outside the orchestrator joins a run with
  `run.ps1 new -PlanFile <plan> -ReviewedBy "<model>" -ReviewFile <review.md>`."

### 6.4 `engine/examples/orchestrator.json` (phase 1)

In `adapterTransport`, replace "An inbox hop is only allowed in plan-reviewer, readback and verifier." with
"An inbox hop is allowed in every role but the planner."

### 6.5 `.orchestra/workflow.md` and `engine/templates/project/workflow.md` (phase 2)

Gate 2 section becomes (both files; keep each file's other sections):

```markdown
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
```

The approval words are copied from the current gate 2 text of **each file**, byte for byte: the Orchestra copy
keeps «بزن بریم», «پیاده‌سازی کن», «بساز», "do it" (its own line 48); the template copy keeps its own
`"do it", "go ahead", «بزن بریم», «پیاده‌سازی کن»` (its own line 42) — §6.18 item 1 keeps a project's approval
words as they are. Delete the old gate 2
paragraphs (including "The owner's approval of the preview and the understanding (gate 1) is the go for the
whole run" and "A reviewer outside the orchestrator starts from …"). In the gates table, row 2's one-liner becomes
`Another model family reviews; the owner approves the plan and picks orchestrator or by hand`.
Add one line at the top of `.orchestra/workflow.md` after the AUTHORITATIVE note:
`A walk-through with both flows drawn: [GUIDE.md](GUIDE.md).`

### 6.6 `roles/README.md` (both copies)

`plan-reviewer`: replace "answers must-fix / should-fix / minor with the smallest change that resolves each one"
with "answers with `blocker` / `should` / `nit` findings and the smallest change that resolves each one, as
[`../prompts/check-plan.md`](../../prompts/check-plan.md) says". `implementer`: add "Test and style files beside a
listed file may change; it names them in its report." `verifier`: add "A test or style file beside a listed file
is not outside the plan; the report names it."

### 6.7 `prompts/check-plan.md` (both copies)

Replace the three bullets and the reply shape with:

```markdown
Write each finding on its own line:

    FINDING [blocker|should|nit] <plan section>: <the finding> (<file or doc that proves it>) — FIX: <the smallest change>

- `blocker` — the implementer cannot proceed as written, or would break something: a wrong path, a production
  file the plan forgets, a test that will fail, an order that cannot work, a decision left open.
- `should` — implementable, but the implementer would have to guess, or would leave a stale rule behind.
- `nit` — wording, a link, a nicety. Never a reason for another round.

A test file or a style file beside a file the plan lists is not a blocker when it is missing from the manifest:
the implementer may change it and names it in its report.

Then list what you verified and found correct — with the file and line each claim rests on — and say what you
could not check and why. End with exactly one line:
`VERDICT: PASS` (no blocker and no should; nits allowed) or `VERDICT: FINDINGS`.
```

Keep the first two paragraphs ("You are reviewing…", "Read the plan…").

### 6.8 `prompts/review-plan.md` (Orchestra: rewrite; template: new)

```markdown
# Review a plan by hand

Paste this into a session opened in the project's folder, in a model whose family differs from the plan's
**Planned by:** line.

    You review one plan: <the plan's path>. Read-only: change no file, run nothing that writes, implement nothing,
    and do not run the orchestrator. Read AGENTS.md, then the whole plan, then the files and docs it names.
    Review it exactly as .orchestra/prompts/check-plan.md says, including its FINDING lines and its last line,
    VERDICT: PASS or VERDICT: FINDINGS. Start your reply with one line naming your model.
    Never write Persian text; quote it if a finding depends on it.

Give the reply to the planner. When it ends `VERDICT: PASS`, save it as a file: it is what
`run.ps1 new -PlanFile <plan> -ReviewedBy "<model>" -ReviewFile <file>` records.
```

The Orchestra copy keeps one extra line inside the paste-block, after "Read AGENTS.md…":
`You may not read anything inside "Project A" or "Project B"; list what the plan says about them as not verified.`

### 6.9 `prompts/implement.md` (both copies)

Replace the first bullet with: "Touch only the files the plan's manifest names for this phase, plus test or
style files beside them, which you name in your report. Any other file outside it - production code, config,
project or lock files, migrations - is BLOCKED with the reason, not an improvisation."

### 6.10 `prompts/implement-by-hand.md` (new, both copies)

```markdown
# Implement a phase by hand

For an agent working outside the orchestrator. Say: "Read .orchestra/prompts/implement-by-hand.md and implement
phase <N> of <the plan's path>."

1. Read AGENTS.md, then the whole plan, then the docs its rules section names.
2. Phase 1 only: check `git status` is clean apart from plans, ideas, research and session logs, and create the
   plan's branch (its **Branch:** line) from the plan's **Base:**. Later phases: stay on that branch.
3. Do exactly that phase, as .orchestra/prompts/implement.md says (files, decisions, gates, no commit).
4. Run the phase's gate commands and report: the files changed, the gate output with counts, and what you could
   not verify. End with `VERDICT: PASS`, `VERDICT: BLOCKED <reason>` or `VERDICT: NEED_INPUT <question>`.
5. Stop after the phase. The owner starts the next one.
```

### 6.11 `prompts/verify-by-hand.md` (new, both copies)

```markdown
# Verify a plan by hand

For an agent working outside the orchestrator. Say: "Read .orchestra/prompts/verify-by-hand.md and verify
<the plan's path>."

Read-only. Read the plan and `git diff <the plan's Base>` on its branch. Then:
1. Run every command in the plan's definition of done and the project's gates; report each exit code.
2. Every file in the diff is in the manifest, or a test or style file beside one; list any other file.
3. Every decision and every test the plan promises is in the diff; list what is missing.
End with `VERDICT: PASS` or `VERDICT: FAIL` and the reasons. Fix nothing.
```

### 6.12 `skills/orchestrate/SKILL.md` (both copies; the `## This repository` section of the Orchestra copy stays)

- Front matter `description:` becomes `Run the orchestrator on a plan to the end: review loop, approve, every
  phase and one verify - only when the owner says to run the orchestrator. Not for "review the plan".`
- New first section `## When this skill applies`: the owner said to run the orchestrator for a plan (or picked
  "orchestrator" in pick-plan). "Review the plan" is the `review-plan` skill, never this one.
- `## The owner's go` becomes: "The owner's word to run the orchestrator is the go for the whole run: you
  approve, implement every phase and verify without asking again; you stop only where this skill says so."
- Step 1 **Start**: two entries: (a) `run.ps1 new -PlanFile <plan.md> -NoReadBack`; (b) the owner says the
  review was done by hand and gives the reply file and the model → `run.ps1 new -PlanFile <plan.md> -ReviewedBy
  "<model>" -ReviewFile <file>`, then go to step 5.
- Step 2 **Judge every finding**: unchanged, but its three kinds stay "wrong / right without a choice / right
  with a choice".
- Steps 3–5 replaced by:
  3. **Review loop.** A fixed blocker or should: `run.ps1 revise <id> -PlanFile <plan.md> -NoReadBack`. Only
     nits: no round; they go in the approve notes. Never revise a version whose review is PASS with nothing
     open (the engine refuses it).
  4. **Read-back after the review is clean.** `run.ps1 readback <id>`; judge it as in step 2. Clean → step 5.
     A blocker or should → fix it → `revise … -NoReadBack` (one review). That review clean → step 5 without a
     second read-back. That review with a blocker or should → fix → `revise <id> -PlanFile <plan.md>` (review
     and read-back again) and judge again. After three such cycles: stop and bring the disagreement to the owner.
  5. **Approve.** `run.ps1 approve <id> "<the nits>"` (frozen into the approved plan as amendments; rejected
     findings stay in the report). Do not ask.
- Step 6: add under "BLOCKED, or a red gate": "A test or style file beside a listed file is not outside the
  plan; name it in the report and go on."
- "Clean" is defined once in step 3: no blocker and no should.

### 6.13 `skills/pick-plan/SKILL.md` (both copies)

Row `no run, plan Draft` becomes: ask "Is the plan approved? Orchestrator or by hand?" and wait. Orchestrator →
the orchestrate skill, step 1. By hand → give the line from [`../../prompts/review-plan.md`](../../../prompts/review-plan.md)
to paste into another model, and stop. Add a row: `no run, plan Approved (done by hand)` → ask "Record the review
and run the orchestrator, or implement by hand?"; the first → orchestrate step 1(b); the second → give the line
from `prompts/implement-by-hand.md`. Step 4's sentence "Once the owner picks, the run continues as
`skills/orchestrate/SKILL.md` says" gains "(after the two questions above, for a plan without a run)".

### 6.14 `skills/close-plan/SKILL.md` (both copies)

Step 3 adds: "No run at all (`runs/<id>/` does not exist and `run.ps1 plans` shows none): the plan was done by
hand - skip the run check here and skip step 7; the Status line in step 5 says `Done <date> - by hand, merged as
<hash per repo> (not pushed)`." Step 4 for such a plan: the repos are its `**Repos:**` line and the branch is its
`**Branch:**` line (there is no `repoState` and no run branch). Step 1's "Without one, the only run whose status
is `Verified`" is unchanged.

### 6.15 `skills/review-plan/SKILL.md` (new, both copies)

```markdown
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
```

The Persian trigger words are copied from this plan byte for byte.

### 6.16 `.claude/skills/review-plan/SKILL.md` and `engine/templates/project/claude-skills/review-plan/SKILL.md` (new)

```markdown
---
name: review-plan
description: Review a plan and report - read-only; never runs the orchestrator or implements.
---

Read `.orchestra/skills/review-plan/SKILL.md` and follow it.
```

### 6.17 `.claude/skills/orchestrate/SKILL.md` and `engine/templates/project/claude-skills/orchestrate/SKILL.md`

`description:` becomes `Run the orchestrator on a plan to the end - only when the owner says to run it.`

### 6.18 `engine/templates/project/CHANGES.md`

Append:

```markdown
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
```

### 6.19 `.orchestra/orchestrator.json`

`"templateVersion": 3` → `4`.

### 6.20 `.orchestra/GUIDE.md` (new)

English. Sections, in this order:

1. `# How work moves through Orchestra` — two sentences: what the guide is; the rules live in the linked docs.
2. `## The whole flow` — a mermaid `flowchart TD` with these nodes and edges (ids are free):
   understanding + preview → write the plan → owner: plan approved? → owner: orchestrator or by hand?;
   orchestrator → review loop (see below) → approve with nits → implement every phase → verify;
   by hand → review with another model → planner fixes until no blocker or should → owner: continue how?;
   continue how? → record the review (`new … -ReviewedBy … -ReviewFile`) → approve with nits;
   continue how? → implement by hand → verify by hand;
   verify and verify by hand → owner closes the plan. Owner decisions styled with one `classDef`.
3. `## The review loop` — a mermaid `flowchart TD`: review → (blocker/should: fix → review) → clean → read-back
   → clean → approve; read-back blocker/should → fix → one review → clean → approve; that review
   blocker/should → fix → read-back. A note line under it: nits never make a round; at most three cycles.
4. `## Words` — blocker, should, nit, PASS, FINDINGS, read-back, one line each, matching check-plan.md.
5. `## Commands` — a table of every `run.ps1` command from its help: `health`, `agents`, `graph`, `pools`,
   `plans`, `plans file`, `new` (three forms:
   plan file, `-ReviewedBy/-ReviewFile`, `-DryRun`), `revise`, `review`, `readback`, `approve`, `implement`,
   `verify`, `status`, `watch`, `watch -ThenResume`, `queue`, `answer`, `close` — one line each, as the help says.
6. `## What to tell an agent` — table: review by hand; record the review and run the orchestrator; run the
   orchestrator; implement a phase by hand; verify by hand; pick a plan; close a plan — each with the sentence to
   say (the prompts' "Say:" lines and the skills' triggers).
7. `## Where the rules live` — links: workflow.md, skills/orchestrate, skills/review-plan, skills/pick-plan,
   skills/close-plan, prompts/check-plan.md, engine/docs/CONDUCTOR.md.

### 6.21 `.orchestra/README.md`

Table: add a row `[GUIDE.md](GUIDE.md) | both flows drawn, the commands, what to tell an agent | yes` under
`workflow.md`; the `skills/` row lists `orchestrate, review-plan, close-plan, pick-plan`.

### 6.22 `engine/templates/project/README.md`

Add one line where it lists the folder's files: the prompts `review-plan.md`, `implement-by-hand.md`,
`verify-by-hand.md` and the `review-plan` skill, one short description each.

### 6.23 `AGENTS.md`

"The rules that bite first" rule 1 becomes: `**Understanding, preview, plan; the owner approves the plan and picks
orchestrator or by hand; "review" is review only** — [workflow.md](.orchestra/workflow.md); the orchestrator run is
[skills/orchestrate](.orchestra/skills/orchestrate/SKILL.md), the flows are drawn in [GUIDE.md](.orchestra/GUIDE.md).`
"Start here" gains item 5: `[.orchestra/GUIDE.md](.orchestra/GUIDE.md) - both flows drawn and every command.`

### 6.24 `prompts/verify.md` (both copies, phase 2)

Rule 1, after "Report each file changed but not planned", add: `— except a test or style file
(*.css, *.scss, *.razor.css) beside a file the plan's manifest names: the report names it, it is not a FAIL.`
Nothing else in the file changes.

## 7. Tests

- Phase 1: RV1–RV9 in §6.2. The offline suite's passed count rises by at least 9 and nothing fails.
- Phase 2 has no code; its checks are the vocabulary check in §0 rule 4 and: every link in `GUIDE.md`, `workflow.md`,
  `AGENTS.md` and the new prompts and skills resolves to an existing file (check by hand or with a short script;
  report the result).

## 8. Blocked

BLOCKED only on a real contradiction with the code, e.g. `Get-Counts` or `Get-Verdict` not existing under those
names (then use the functions `Invoke-ReviewStep` uses for the same purpose and say so), or `Add-History`'s
`review` event shape making the dashboard row impossible without an `api/` change.

## 9. Phases

**Phase 1 — engine.** §6.1–6.4. **Gate:** `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.

**Phase 2 — rules, prompts, skills, template, guide.** §6.5–6.24. **Gate:** the vocabulary check in
§0 rule 4, the link check in §7, and `cd api; dotnet test Orchestra.slnx` (setup's tests read the template's
shape). The offline suite runs once, in phase 1: phase 2 touches no engine code, and the suite reads the engine,
not `engine/templates` (its own header says a doc-only change needs no run).

**Owner checks**, after the last phase: the five checks under «نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید»; then
the reminder: run setup for every project (CarChi24, The89Group, DrivingScore) so they take template change 4.

## 10. Definition of done

- Both phases' gates green; offline count ≥ baseline + 9; API and UI counts not below baseline.
- The §0 rule 4 grep finds nothing; every link resolves.
- `Status: Done`, the `Done:` date, the commit and the merge in the header.
