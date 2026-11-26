# Plan 0016 — The executor judges findings, fixes what needs no decision, and goes on; setup brings every project's rules up to date; plans and notes never make a tree dirty

**Status:** Done 2026-11-26 — implemented by hand (no run), committed as `6abf4c7`, merged as `9d6646a` (not pushed)
**Created:** 2026-11-26 · **Updated:** 2026-11-26 · **Done:** 2026-11-26
**Preview:** [`preview.html`](preview.html) — approved by the owner in the chat on 2026-11-26, with the changes the owner asked for already in it (D1, D4, D5, D11)
**Run:** —
**Planned by:** Claude Sonnet 5.5, 2026-11-26 (review fixes); first written by Claude Opus 5.5, 2026-11-26. **Executor:** another agent, ideally a cheaper model.
**Plan review:** v1 FINDINGS (blocker 2, should 11, nit 7) by deepseek-v4.1-flash; all judged right and fixed in v2 — (a different model family than the planner's)
**Decided by:** Alireza, 2026-11-26, in the chat. Every choice below is already decided — **decide nothing new.** If reality
contradicts this plan, see §8.
**Branch:** `alireza/executor-goes-on` — named here; the orchestrator creates it at the first phase.
**Base:** `main` @ `3e84f04`
**Companion:** None. The other projects receive this through setup (D8, D9), never by an edit from here.
**Steps changed:** none

---

## فهم من از درخواست

- مجری (معمولاً Sonnet که پلن را در ارکستر اجرا می‌کند) بعد از مرور و read-back دیگر برای تأیید منتظر مالک
  نمی‌ماند. تأیید پیش‌نمایش و فهم درخواست، تأیید کل اجراست.
- مرورکننده و read-back فقط پیشنهاد می‌دهند و فقط‌خواندنی می‌مانند. مجری هر پیشنهاد را جدا می‌سنجد: اگر درست نیست با
  یک خط دلیل ردش می‌کند؛ اگر درست است و درست‌کردنش انتخابی لازم ندارد، خودش پلن را درست می‌کند؛ فقط اگر انتخاب لازم
  دارد یک سؤال کوتاه از مالک می‌پرسد. این قاعده پیش‌تر فقط در `CONDUCTOR.md` بود و در مهارت پروژه‌ها نبود.
- سؤال‌ها موقع نوشتن پلن پرسیده می‌شوند، نهایتاً موقع مرور. موقع پیاده‌سازی مجری برای سؤال نمی‌ایستد؛ سؤال implementer
  را خودش جواب می‌دهد و در گزارش آخر می‌نویسد چه انتخاب کرد.
- وقتی verify رد می‌شود، implement بعدی علتش را می‌داند (خروجی gateهای قرمز و گزارش verifier) و مجری یک دور اصلاح
  می‌زند. باز هم رد: می‌ایستد و گزارش می‌دهد.
- commit، merge و push همچنان فقط با حرف مالک، با مهارت close-plan. engine چیزی را خودکار تأیید نمی‌کند؛ این رفتار
  مجری است.
- قانون در نسخهٔ خود هر پروژه نوشته می‌شود (مهارت `orchestrate`)، چون همکار مالک در CarChi24 بدون Orchestra کار
  می‌کند. setup فایل‌های «مال template» (مهارت‌ها، promptها، `run.ps1`) را به‌روز می‌کند و بخش مخصوص پروژه در
  انتهایشان را نگه می‌دارد. فایل‌های «مال پروژه» (`workflow.md`، قالب پلن) را بازنویسی نمی‌کند و به‌جایش یک prompt
  برای ایجنت همان پروژه می‌دهد.
- پلن، پیش‌نمایش، ایده، research و یادداشت جلسه هیچ‌وقت درخت را کثیف نمی‌کنند، چه پیش از فاز ۱ چه وسط اجرا.

**آنچه این پلن نمی‌کند:** مرورکننده را ویرایشگر پلن نمی‌کند؛ نام وضعیت‌های engine را عوض نمی‌کند؛ رابط کاربری تازه‌ای
جز یک بخش در نتیجهٔ setup نمی‌سازد؛ پروژه‌های دیگر را از این‌جا ویرایش نمی‌کند؛ graphify را به پلن‌ها اضافه نمی‌کند
(engine خودش گراف را در `new` تازه می‌کند).

## جریان کار

1. مالک پیش‌نمایش و فهم را تأیید می‌کند؛ مجری `run.ps1 new -PlanFile … -NoReadBack` را اجرا می‌کند.
2. هر یافتهٔ مرور را می‌سنجد: رد با دلیل، اصلاح بی‌سؤال، یا یک سؤال برای مالک اگر انتخاب است. blocker یا should
   اصلاح‌شده ← `revise`؛ فقط nit ← در یادداشت approve.
3. مرور PASS ← `readback`؛ همان سنجش. بدون blocker و should ← `approve` بدون پرسیدن.
4. همهٔ فازها پشت‌سرهم، بعد یک `verify`. سؤال implementer ← مجری جواب می‌دهد و همان فاز را با جوابش دوباره اجرا می‌کند.
5. verify رد ← فاز آخر دوباره با علت رد شدن، بعد verify. اگر علت بیرون از کد است فقط verify دوباره. باز رد ← گزارش.
6. گزارش آخر به مالک. بستن (commit، merge، پاک‌کردن branch) فقط با «پلن را ببند».

فازها: (1) engine: درخت تمیز، جواب و علت verify برای implement؛ (2) قانون‌ها در template و در این ریپو؛
(3) setup: به‌روزرسانی فایل‌های template و prompt قانون؛ (4) رابط: بخش prompt قانون در نتیجهٔ setup.

## نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید

مجری از این به بعد فقط برای تصمیم واقعی می‌ایستد؛ قانون در هر پروژه همراه خودش است و setup آن را به‌روز نگه می‌دارد؛
پلن‌نوشتن هم‌زمان با اجرا دیگر هشدار درخت کثیف نمی‌دهد.

1. Orchestra → Projects → CarChi24 → «بررسی راه‌اندازی» ← ردیف‌های `.orchestra/skills/orchestrate/SKILL.md` و
   `.orchestra/skills/pick-plan/SKILL.md`, `.orchestra/prompts/plan.md`, `.orchestra/prompts/implement.md` با «به‌روز می‌شود»، و ردیف `.orchestra/orchestrator.json` برای نسخهٔ template.
2. «راه‌اندازی» ← در CarChi24 مهارت‌ها عوض شده‌اند؛ `git diff` نشان می‌دهد بخش «This workspace» در close-plan دست
   نخورده؛ `workflow.md` و قالب پلن دست نخورده‌اند؛ در صفحهٔ نتیجه بخش «هماهنگ کردن workflow.md…» با متن prompt و دکمهٔ
   کپی هست.
3. دوباره «بررسی راه‌اندازی» ← همان ردیف‌ها «هست» و بخش prompt قانون نیست.
4. همان کار در DrivingScore، The89Group و خود Orchestra.
5. در Orchestra یک پوشهٔ پلن تازه بساز و commit نکن، بعد یک run را تا فاز ۱ ببر ← فاز ۱ شروع می‌شود.
6. وسط یک فاز یک فایل در `.orchestra/plans/` ذخیره کن ← خلاصهٔ آن فاز «not in plan: none» می‌گوید.
7. پلن بعدی را به مجری بده ← بعد از مرور و read-back بدون سؤال approve می‌کند و تا verify می‌رود.

## 0. Ground rules for the executor

1. Follow [`../../workflow.md`](../../../workflow.md): never commit/push/merge unless asked in that message; one
   phase = one uncommitted diff. The orchestrator creates the branch.
2. Every new rule text below is given **verbatim**. Copy it; do not reword, shorten or "improve" it.
3. Persian text appears only in §6.4 (two catalogue strings) and §6.2.6 (none). Copy it byte for byte.
4. Every file you touch is in §5. A file not in §5 is out of scope.

### Baseline

Before the first edit, green and counted (record the counts in the phase-1 report; they never drop):

- `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`
- `npm --prefix ui run typecheck; npm --prefix ui run lint; npm --prefix ui run test; npm --prefix ui run build`
- `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`

## 1. Goal

1. One rule, in one place per project: the executor judges findings, fixes what needs no decision, approves,
   implements every phase and verifies without asking; it stops only for a decision (before implementation),
   a violation, or a verify that still fails after one fix round.
2. The engine gives `implement` what it needs for that: an answer from the executor, and the reason the last
   verify failed.
3. Plans, previews, ideas, research and session logs never block gate 3 and never count as files outside the
   plan, in every project, with or without `cleanTree` in its config.
4. Setup updates the files the template owns in an existing project, keeps the project's own section, and
   hands over a prompt for the files the project owns.

## 2. Out of scope

- The board, the cost pages, the Runs list. Plan 0017.
- `plans/done/`, plan status from git, `run.ps1 plans`. Plan 0018.
- Making the reviewer or read-back write the plan.
- Any change in another project's repository from this repository.
- `engine/docs/REVIEW-BRIEF.md`, `engine/docs/history/`, `.orchestra/prompts/review-plan.md` (the review prompt
  for a reviewer outside the orchestrator, where the owner relays the review — unchanged).

## 3. Rules that apply

- [`AGENTS.md`](../../../../AGENTS.md) rules 2, 3, 4, 6.
- [ADR 0002](../../../../.ai/decisions/0002-runner-reports-dashboard-never-commands.md): the engine never depends on the dashboard.
- [ADR 0009](../../../../.ai/decisions/0009-local-app-sets-projects-up.md): Orchestra writes into a project only through setup.
- [`workflow.md` → Rules about rules](../../../workflow.md#rules-about-rules): §6.2.9 lists what this plan removes.
- `.ai/ui/i18n.md`: Persian and English catalogues have the same keys; Persian copied from this plan.

## 4. Decisions already made

| # | Decision |
|---|---|
| D1 | Review and read-back only suggest. The executor judges each finding: wrong → reject in one line, reason kept for the report; right and needs no choice → the executor fixes the plan; right and needs a choice → stop and ask the owner one short question. |
| D2 | A fixed blocker or should → `revise` (review again; read-back again once review is PASS). Nits only → no new round; they go into the approve notes. Three revise rounds without a PASS → stop and bring the disagreement to the owner. |
| D3 | Review PASS and a read-back with no blocker and no should → the executor runs `approve` itself and starts phase 1. No question. |
| D4 | Questions belong to plan writing, at the latest to review. During implementation the executor never stops for a question: it answers the implementer's `NEED_INPUT` itself from the plan, the code and the docs; where it is a choice, it takes the option closest to the plan's decisions; it reruns that phase with the answer (`implement <id> <phase> "<answer>"`) and lists every such answer in the final report under "Decided during implementation". |
| D5 | The executor stops only for: a finding that is a decision (before implementation), three revise rounds without PASS, a `Violation`, a verify that still fails after one fix round (D11), or a crash it cannot rerun. |
| D6 | A plan's line number or name that no longer matches the code is not a reason to stop: the implementer follows the plan's intent and says so in its phase report. A real contradiction is `BLOCKED: <reason>`, which the executor handles like a finding (D1). |
| D7 | The rule lives in each project's `.orchestra/skills/orchestrate/SKILL.md` (copied from the template). `workflow.md` gate 2 points to it; `CONDUCTOR.md` and `WORKING-MODEL.md` point to it and restate nothing. |
| D8 | Template-owned files: everything under the template's `skills/`, `claude-skills/`, `prompts/`, and `run.ps1`. Setup marks an existing one `update` when its text before the project section differs from the template, and writes the template text followed by the project's section unchanged. The project section starts at the first line that is exactly `## This project`, `## This workspace` or `## This repository` and runs to the end of the file. Every other template file is project-owned and is never overwritten. |
| D9 | `engine/templates/project/CHANGES.md` lists numbered rule changes for project-owned files, each as a prompt for an agent in that project. A project's `orchestrator.json` records `templateVersion` (absent = 0). Setup shows a `template-version` row when the project is behind; applying it sets `templateVersion` to the newest entry's number, and the result page shows the entries newer than the old value as one prompt to copy. A new project gets the newest number and no prompt. |
| D10 | The engine always ignores `.orchestra/plans/`, `.orchestra/ideas/`, `.orchestra/research/` and `.ai/context/` (repo-relative prefixes) for gate 3, for the read-only fingerprint, and for the changed / not-in-plan lists; `cleanTree.ignore` only adds to them. A changed path the approved plan mentions is never dropped from the changed list. |
| D11 | `verify` saves the gate output of every run to `runs/<id>/outbox/verifier/gates.md`. `implement` on a `VerifyFailed` run puts the last gate summary, the tail of that gate output and the tail of the verifier's report into the implementer's prompt. The executor's fix round: rerun the last phase, then `verify`; when the failure is outside the code (a tool missing, a flaky test that passes on rerun), only `verify` again. Still failing → stop and report. |
| D12 | The template's plan header says the orchestrator creates the branch (the implementer creating it was the 0046 read-back's should). |
| D13 | No graphify line in plans: `run.ps1 new` refreshes the target repo's graph (`defaults.refreshGraph`, default on). |

## 5. File manifest

| # | File | NEW/EDIT |
|---|---|---|
| 1 | `engine/lib/gates.ps1` | EDIT |
| 2 | `engine/run.ps1` | EDIT |
| 3 | `engine/tests/offline/run-offline.ps1` | EDIT |
| 3b | `engine/tests/offline/mock-agent.ps1` | EDIT |
| 3c | `engine/lib/agents.ps1` | EDIT |
| 4 | `engine/templates/project/skills/orchestrate/SKILL.md` | EDIT |
| 5 | `engine/templates/project/skills/pick-plan/SKILL.md` | EDIT |
| 6 | `engine/templates/project/workflow.md` | EDIT |
| 7 | `engine/templates/project/plans/TEMPLATE.md` | EDIT |
| 7b | `engine/templates/project/prompts/plan.md` | EDIT |
| 7c | `engine/templates/project/prompts/implement.md` | EDIT |
| 7d | `engine/README.md` | EDIT |
| 8 | `engine/templates/project/CHANGES.md` | NEW |
| 9 | `.orchestra/skills/orchestrate/SKILL.md` | EDIT |
| 10 | `.orchestra/skills/pick-plan/SKILL.md` | EDIT |
| 10b | `.orchestra/skills/close-plan/SKILL.md` | EDIT |
| 11 | `.orchestra/workflow.md` | EDIT |
| 12 | `.orchestra/plans/TEMPLATE.md` | EDIT |
| 12b | `.orchestra/prompts/plan.md` | EDIT |
| 12c | `.orchestra/prompts/implement.md` | EDIT |
| 13 | `.orchestra/orchestrator.json` | EDIT |
| 14 | `AGENTS.md` | EDIT |
| 15 | `engine/docs/CONDUCTOR.md` | EDIT |
| 16 | `engine/docs/WORKING-MODEL.md` | EDIT |
| 17 | `api/src/Orchestra.Api/Modules/Projects/Features/Setup/TemplateSet.cs` | EDIT |
| 18 | `api/src/Orchestra.Api/Modules/Projects/Features/Setup/TemplateChanges.cs` | NEW |
| 19 | `api/src/Orchestra.Api/Modules/Projects/Features/Setup/SetupPlanner.cs` | EDIT |
| 20 | `api/src/Orchestra.Api/Modules/Projects/Features/Setup/SetupApplier.cs` | EDIT |
| 21 | `api/src/Orchestra.Api/Modules/Projects/Features/Setup/SetupDtos.cs` | EDIT |
| 22 | `api/tests/Orchestra.Api.Tests/Projects/SetupPlannerTests.cs` | EDIT |
| 23 | `api/tests/Orchestra.Api.Tests/Projects/SetupApplierTests.cs` | EDIT |
| 24 | `api/tests/Orchestra.Api.Tests/Projects/TemplateChangesTests.cs` | NEW |
| 25 | `ui/src/features/projects/types.ts` | EDIT |
| 26 | `ui/src/features/projects/components/setup-result.tsx` | EDIT |
| 27 | `ui/src/features/projects/i18n/fa.ts` | EDIT |
| 28 | `ui/src/features/projects/i18n/en.ts` | EDIT |
| 29 | `ui/src/features/projects/setup.test.tsx` | EDIT |
| 30 | `.ai/decisions/0009-local-app-sets-projects-up.md` | EDIT |
| 31 | `README.md` | EDIT |
| 32 | `.ai/architecture/overview.md` | EDIT |
| 33 | `.ai/ci.md` | EDIT |

## 6. Per-file specification

### 6.1 Engine

**6.1.1 `engine/lib/gates.ps1`** — add, right after `Get-DirtyPaths`:

```powershell
$script:DefaultCleanTreeIgnore = @('.orchestra/plans/', '.orchestra/ideas/', '.orchestra/research/', '.ai/context/')

function Get-CleanTreeIgnore {
    # Plan 0016 D10: plans, previews, ideas, research and session logs are records, never code. They are
    # ignored in every project; cleanTree.ignore in orchestrator.json only adds to them.
    param($Ctx)
    $extra = @()
    if ($Ctx -and $Ctx.Config -and $Ctx.Config.PSObject.Properties['cleanTree'] -and $Ctx.Config.cleanTree.PSObject.Properties['ignore']) {
        $extra = @($Ctx.Config.cleanTree.ignore | Where-Object { $_ })
    }
    return @(@($script:DefaultCleanTreeIgnore) + $extra | Select-Object -Unique)
}

```

Then replace the three inline reads of `cleanTree.ignore` with `$ignore = Get-CleanTreeIgnore $Ctx`:
in `Write-DirtyTreeWarning` (the `$ignore = @()` line and the `if` after it) and in `Get-WorkspaceFingerprint`
(the same two lines). `Get-DirtyPaths` keeps its `-Ignore` parameter but tests with the existing `Test-FingerprintIgnoredLine`
instead of `$rel.StartsWith($p)` (case-insensitive, like the fingerprint's); no second matcher is added.
In `engine/lib/agents.ps1` (`Invoke-Manual`, both `Get-RepoFingerprint $RepoPath` calls, ~lines 549 and 611) pass
`-Ignore (Get-CleanTreeIgnore $Ctx)`, so a plan or preview saved while a manual answer is pending no longer makes it
refuse ("repo changed after the prompt"); if `$Ctx` is not in scope there, pass it down from the caller.

**6.1.2 `engine/run.ps1`**

1. **Gate 3** (the block after the comment `# D11: records under cleanTree.ignore …`, ~line 1792): replace the
   `$ignore = @()` line and the `if ($Ctx.Config.PSObject.Properties['cleanTree'] …)` line with
   `$ignore = Get-CleanTreeIgnore $Ctx`.
2. **Changed / not in plan** (after `$changed = @(Get-GitChangedFiles $repoPath $state.baseSha)`, ~line 1906), add
   before the `$pre` lines:

   ```powershell
           # Plan 0016 D10: a plan, preview or session log written while this phase ran is not its work -
           # unless the approved plan names that path itself.
           $mentions = @(Get-PlanPathMentions $planText $repo)
           $recIgnore = Get-CleanTreeIgnore $Ctx
           $changed = @($changed | Where-Object { -not (Test-FingerprintIgnoredLine -Path $_ -Ignore $recIgnore) -or @(Get-FilesOutsidePlan -Changed @($_) -Mentions $mentions).Count -eq 0 })
   ```

   and change the `$outside = …` line to use `-Mentions $mentions`.
3. **`implement` takes the executor's answer.** In the dispatch (`'implement' { Cmd-Implement … }`, ~line 2100) add
   `-Notes $Arg3`. In `Cmd-Implement`: add `[string]$Notes` to `param(...)`; in the usage throw text write
   `usage: run.ps1 implement <taskId> [phase] ["answer"]`; in `Show-Usage` change the implement line to
   `run.ps1 implement <taskId> [phase] ["answer"] [-Force]` and add under it, aligned like the others:
   `"answer": the executor's reply to the phase's NEED_INPUT; a run that failed verify also passes the reason`.
4. **What `implement` tells the implementer.** Right after `$phaseLines = …` (~line 1830) add:

   ```powershell
           # Plan 0016 D4/D11: the executor's answer, and why the last verify failed, travel with the phase -
           # in the full prompt and in a continued session alike ($phaseLines is in both).
           if ($Notes) { $phaseLines += "`n`n### The executor's answer for this phase (authoritative where the plan is silent)`n$Notes" }
           if ($state.status -eq 'VerifyFailed') { $phaseLines += "`n`n" + (Get-VerifyFailureText -Ctx $Ctx -TaskId $TaskId -State $state) }
   ```

   and add this function next to `Get-ImplementPhase`:

   ```powershell
   function Get-VerifyFailureText {
       # Plan 0016 D11: the last verify's gate summary, the tail of its gate output and of the verifier's
       # report. Read from the run's outbox; a missing file is simply left out.
       param($Ctx, [string]$TaskId, $State)
       $dir = Join-Path (Join-Path (Get-TaskDir $Ctx $TaskId) 'outbox') 'verifier'
       $tail = { param($f, $n) if (Test-Path -LiteralPath $f) { $t = [string](Get-Content -LiteralPath $f -Raw -Encoding UTF8); if ($t.Length -gt $n) { $t.Substring($t.Length - $n) } else { $t } } else { '' } }
       $sb = New-Object System.Text.StringBuilder
       [void]$sb.AppendLine('### The last verify FAILED - fix what made it fail, only in files the plan names')
       if ($State.verify) { [void]$sb.AppendLine("Gates: $($State.verify.gates). Verifier verdict: $($State.verify.modelVerdict).") }
       $g = & $tail (Join-Path $dir 'gates.md') 12000
       if ($g) { [void]$sb.AppendLine(); [void]$sb.AppendLine('Gate output (tail):'); [void]$sb.AppendLine($g) }
       $v = & $tail (Join-Path $dir 'verify.md') 6000
       if ($v) { [void]$sb.AppendLine(); [void]$sb.AppendLine("Verifier's report (tail):"); [void]$sb.AppendLine($v) }
       return $sb.ToString().TrimEnd()
   }
   ```

5. **`verify` keeps its gate output.** Right after `$gateText = …` (~line 1983) add
   `Save-Outbox -Ctx $Ctx -TaskId $TaskId -Role 'verifier' -Name 'gates' -Content $gateText | Out-Null`.
6. The two "not passed" hints: change `"not passed. fix by hand, or: implement $TaskId <phase> again, then verify."`
   to `"not passed. implement $TaskId <last phase> carries the failure to the implementer; then verify."` and the
   `'VerifyFailed'` next-step text (~line 594) to `"implement $id <last phase> (it carries the failure), then verify $id"`.

**6.1.3 `engine/tests/offline/run-offline.ps1`** — three scenarios after T19, in its style
(`try { … Check … } catch { Fail-Scenario … }`):

- **T20** — no `cleanTree` in the config. After `new` + `approve`, create untracked
  `Ui/.orchestra/plans/0099-x/plan.md` and `Ui/.orchestra/plans/0099-x/preview.html`; `implement T20-001 1`.
  Check: exit 0, status `Implemented`, both paths in `preexistingDirty`, neither in the phase's `changed` nor
  `outsidePlan`.
- **T21** — same start, clean tree, `implement` run with `-Mode 'write-plan-record'`. In `mock-agent.ps1`, add to the
  implementer's `switch ($mode)`:

  ```powershell
                  'write-plan-record' {
                      # Plan 0016 T21: the owner saves a plan while the phase runs.
                      Write-RepoFile "phase$phase.txt"
                      Write-RepoFile '.orchestra/plans/0098-y/plan.md' '# plan record'
                      Write-Output 'VERDICT: PASS'
                  }
  ```

  Check: `phase1.txt` is in `changed`; `.orchestra/plans/0098-y/plan.md` is in neither `changed` nor `outsidePlan`.
- **T22** — a run whose verify failed (force a red gate the way the existing VerifyFailed scenario does), then
  `implement T22-001 1 "use the second option"` with `-PromptDir`. Check: the captured implementer prompt contains
  `The executor's answer for this phase`, `use the second option` and `The last verify FAILED`, and
  `runs/T22-001/outbox/verifier/gates.md` exists.

### 6.2 Rules

**6.2.1 `engine/templates/project/skills/orchestrate/SKILL.md`** — replace the whole file with:

````markdown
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
````

**6.2.2 `engine/templates/project/skills/pick-plan/SKILL.md`** — replace the table row
`` | `Approved` / `Implemented` | `implement <id> <next phase>` - only after the owner says implement | `` with
`` | `Approved` / `Implemented` | `implement <id> <next phase>` (the owner's pick is the go) | ``, the row
`` | `AwaitingApproval` | show the review verdicts and say: approve, or say "implement" | `` with
`` | `AwaitingApproval` | go on as `skills/orchestrate/SKILL.md` steps 2-5 say | ``, the row
`` | `VerifyFailed` | show the failing gate | `` with
`` | `VerifyFailed` | the fix round of `skills/orchestrate/SKILL.md` step 6 | ``, and step 4 with:

```markdown
4. **Go on, never close.** Once the owner picks, the run continues as `skills/orchestrate/SKILL.md` says. This
   skill never commits, merges or pushes. Every command it runs and every argument is in `run.ps1 help`.
```

**6.2.3 `engine/templates/project/workflow.md`**

- Table row 2 becomes `| 2 | **Review** | Another model family reviews; then the executor goes on, asking only for decisions |`.
- Replace the whole `## Gate 2 — Ask before implementing` section (heading to the line before `## Gate 3`) with:

```markdown
## Gate 2 — Review, then go

The plan is reviewed by a **different model family** than the planner's, then read back by the
implementer's model. The owner's approval of the preview and the understanding (gate 1) is the go for the
whole run: the executor judges the findings, fixes what needs no decision, approves and implements without
asking again, and asks the owner only for a decision - `skills/orchestrate/SKILL.md`. Questions belong to
gate 1, at the latest to review; none stops an implementation.

- Work done by hand outside the orchestrator still asks, in so many words, whether to implement - and waits.
  "do it", "go ahead", «بزن بریم», «پیاده‌سازی کن» are approval. A question or a comment is not.
- Read-only work (reading, answering, reviewing, writing an understanding, a preview or a plan file)
  needs no approval.
```

- In gate 3 replace the two sentences starting `**Dirty means code.**` with:
  `**Dirty means code.** Uncommitted plans, previews, ideas, research and session logs
  (`.orchestra/plans/`, `.orchestra/ideas/`, `.orchestra/research/`, `.ai/context/`) never make a tree dirty: the
  engine ignores them at gate 3 and in a phase's changed files. The owner often writes the next plan while
  another is being implemented. Leave them untouched and never copy them from the working tree.`

**6.2.4 `engine/templates/project/plans/TEMPLATE.md`**

- Line 10-11: `contradicts this plan, STOP and ask.` → `contradicts this plan: a line number or a name that moved -
  follow the plan's intent and say so in the phase report; a real contradiction - answer BLOCKED with the reason.`
- §0 rule 1 (`branch before the first edit;`): replace those words with `the orchestrator creates and checks out the
  branch - create, switch or delete none;` (this repo's `.orchestra/plans/TEMPLATE.md` too).
- The `**Branch:**` line: `— named here; the implementer creates it.` → `— named here; the orchestrator creates it at
  the first phase.`
- `## 8. Stop and ask` → `## 8. Blocked`, and the placeholder line under it (add one if there is none):
  `<what makes a phase BLOCKED: a real contradiction with the code. The executor answers questions; nothing here
  waits for the owner.>`

**6.2.5 `engine/templates/project/CHANGES.md`** (NEW):

````markdown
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
````

**6.2.6 This repository's own copies** (Project Orchestra is also a project; after this plan setup must find them
current):

- `.orchestra/skills/orchestrate/SKILL.md` = the text of §6.2.1, a blank line, then exactly:

  ```markdown
  ## This repository

  - **One repo, one branch.** `api/`, `ui/`, `engine/` and `scripts/` are one repository and one branch
    (`alireza/<topic>`), so a plan of this repo names no repos and carries no `**Repos:**` list
    ([ADR 0001](../../../../.ai/decisions/0001-one-repo-dotnet-nextjs-sqlite.md)).
  - **Plan files:** plans are folders, `.orchestra/plans/NNNN-<topic>/plan.md`
    ([ADR 0010](../../../../.ai/decisions/0010-plan-is-a-folder.md)); plans 0001-0012 were flat files and live in
    git history only.
  - **Which engine runs.** `.orchestra/run.ps1` runs the engine at `enginePath` in
    `.orchestra/orchestrator.local.json` - the published copy under `dist/`. To run this checkout's own engine:
    `powershell -NoProfile -File engine/run.ps1 -Config .orchestra/orchestrator.json <command>`.
  ```

- `.orchestra/skills/pick-plan/SKILL.md` = the template file after §6.2.2, a blank line, then exactly:

  ```markdown
  ## This repository

  Plans 0001-0012 were flat files and live in git history only; plans from 0013 are folders
  ([ADR 0010](../../../../.ai/decisions/0010-plan-is-a-folder.md)). `.orchestra/run.ps1` runs the published engine
  at `enginePath` (`.orchestra/orchestrator.local.json`).
  ```

- `.orchestra/skills/close-plan/SKILL.md` = the template's `skills/close-plan/SKILL.md`, a blank line, then its
  current `## This repository` section minus its last line `**Never push. Never force. Never stash.**` (the template
  already ends with it) (today its general part differs from the template only in where
  the `**Never push…**` line sits; after this the first setup check finds it current).
- `.orchestra/workflow.md`: the same three changes as §6.2.3 (row 2, gate 2, the dirty-means-code sentences),
  keeping its `alireza/<topic>` and the Persian «فهم من از درخواست» wording elsewhere; in its gate 2 text keep the
  `«بزن بریم», «پیاده‌سازی کن», «بساز», "do it"` list it has today and the line `A reviewer outside the orchestrator
  starts from [`prompts/review-plan.md`](prompts/review-plan.md).` after the first paragraph.
- `.orchestra/plans/TEMPLATE.md`: the same four changes as §6.2.4 (the §0 rule 1 wording, the `**Branch:**` line, the header's contradiction sentence, `## 8`).
- `.orchestra/orchestrator.json`: add `"templateVersion": 1` after `"planFiling": "number",`.

**6.2.7 `AGENTS.md`** — rule 1 becomes:
`1. **Understanding, preview, plan; then review, branch, hand over uncommitted** — [`workflow.md`](.orchestra/workflow.md); the executor's procedure is [`skills/orchestrate`](.orchestra/skills/orchestrate/SKILL.md).`

**6.2.8 `engine/docs/CONDUCTOR.md`**

- In "Two sessions", replace the Session B bullet's sentences from `On findings it triages:` to the end of the
  bullet with: `It judges every finding, fixes what needs no decision, approves, implements and verifies without
  asking - the procedure is the project's .orchestra/skills/orchestrate/SKILL.md, and this file does not restate
  it. A version it wrote itself carries its own **Planned by:** line (e.g. Claude Sonnet 5.5), so gate 2 still
  picks a different-family reviewer.`
- Replace step 5's text after the bold title with: `On review FINDINGS: judge and fix the plan as the
  orchestrate skill's steps 2-3 say, then run.ps1 revise <taskId> -PlanFile <plan> -NoReadBack.`
- In step 5b, delete the two bullets `PASS, or nits only: …` and `A blocker or should: …` and put in their place:
  `- Its findings are judged like the review's (orchestrate skill, step 4).` Keep the other bullets.
- Replace step 6 (title and text) with: `6. **Approve** - the orchestrate skill, step 5: no second approval.`
- In step 7, replace `**Stop and report** on: an implementer question (NEED_INPUT) or a manual DEFER, BLOCKED, a
  violation, a file outside the plan, a crash, or a verify FAIL.` with `An implementer question, a BLOCKED phase
  and a failed verify are handled as the orchestrate skill's step 6 says; **stop and report** on a manual DEFER,
  a violation, a file outside the plan, a crash, or a verify still failing after its fix round.`
- In "Running plans in parallel", replace the sentence saying the clean-tree check (gate 3) ignores uncommitted records
  under `.ai/plans/` and `.ai/context/` with: `That clean-tree check (gate 3) always ignores uncommitted plans, previews,
  ideas, research and session logs (.orchestra/plans/, .orchestra/ideas/, .orchestra/research/, .ai/context/) in
  every project; cleanTree.ignore in orchestrator.json only adds to them.`
- In "When something goes wrong", the `Violation` / `VerifyFailed` bullet becomes: `Violation: report what the
  summary says, show the relevant diff lines, propose the fix; do not fix silently. VerifyFailed: the fix round
  of the orchestrate skill, step 6.`

**6.2.9 `engine/docs/WORKING-MODEL.md`**

- In "The flow" block replace `-> user approves in chat -> conductor runs approve [notes]     (plan.approved.md frozen, sha256)`
  with `-> conductor approves (the owner's go was the preview) (plan.approved.md frozen, sha256)`.
- Replace the sentence about "uncommitted records under `.ai/plans/` and `.ai/context/`" with the same four prefixes,
  "in every project; `cleanTree.ignore` only adds".
- Decision 3 becomes: `3. **Questions are settled up front.** While the plan is written, at the latest in review.
  Answers in the code or docs are the conductor's job; product decisions are the user's. During implementation
  the executor answers the implementer itself and reports what it chose (the orchestrate skill, step 6).`
- Decision 6 becomes: `6. **One go per run.** The owner's approval of the preview and the understanding is the
  go; the executor approves and implements without asking again. Nothing is ever committed by the orchestrator;
  commit, merge and push happen on the owner's word (close-plan).`

**6.2.10 Prompts, template README, and the docs setup touches** (D1, D4, D6, D8):

- `engine/templates/project/prompts/plan.md` and `.orchestra/prompts/plan.md`: the line `- Decide everything. The
  executor decides nothing: if you leave a choice open, it stops and asks, and the gate is wasted.` becomes
  `- Decide everything. The executor answers what the plan, the code and the docs settle and reports what it chose;
  only a real product choice comes back to the owner, before implementation.`
- `engine/templates/project/prompts/implement.md` and `.orchestra/prompts/implement.md`: `Where the plan and the code
  disagree, stop and say so; do not pick the one you prefer.` becomes `Where a line number or a name moved, follow the
  plan's intent and say so in your report; a real contradiction with the code is BLOCKED with the reason - do not pick
  the one you prefer.` Likewise `A file outside it is a stop-and-ask, not an improvisation.` becomes `A file outside it
  is BLOCKED with the reason, not an improvisation.`
- `engine/README.md`: one sentence that `templates/project/CHANGES.md` is read by setup and never copied into a project
  (a template-folder file, not a `.orchestra/` one).
- `README.md`: line 16 `- **You** approve, explicitly.` becomes `- **You** approve the preview and the plan's understanding; the executor then approves and implements without asking again.`; the Approve row `You approve. The engine creates the branch.` becomes `The executor approves under your go on the preview. The engine creates the branch.`; and the paragraph "Two things may change in a project that already has them" says that setup also updates
  the files the template owns (skills, `claude-skills`, prompts, `run.ps1`) keeping the project's own section, and records
  `templateVersion` in `orchestrator.json` (its own row); "Nothing else is touched" stays.
- `.ai/architecture/overview.md`: in the setup bullet and in data-flow rule 3, add that setup updates template-owned
  files and hands over the CHANGES prompt (plan 0016 D8-D9).
- `.ai/decisions/0009-local-app-sets-projects-up.md`: ADRs are amended, not rewritten - add a header line (next to the
  `Status:` line, as ADR 0005 does) `**Amended:** 2026-11-26 - plan 0016: the write policy also allows updating a template-owned file (skills, claude-skills,
  prompts, run.ps1) when its text before the project section differs from the template, keeping the project section
  unchanged, and recording templateVersion in orchestrator.json - each its own row; project-owned files are still
  never overwritten.`
- `README.fa.md` mirrors README.md (lines ~22, ~79-82, ~91) and is **not touched**: the Persian is the owner's (AGENTS.md
  rule 6). The phase-2 report names those lines so the owner updates them.
- `.ai/ci.md`: after each phase, update its table with the real counts from the gate output (the file's own rule).

**Removed by this plan** (for the hand-over): "Never approve on the owner's behalf" and "A NeedsInput stop is a
real question for the owner" (orchestrate skill, here and in the template); "Never approve" and "only after the
owner says implement" (pick-plan); gate 2's "ask … and stop" for orchestrated runs (workflow, here and in the
template); "Approval is per message" (WORKING-MODEL 6); CONDUCTOR's own triage rules in Session B, step 5, step 5b
and step 6 (now one pointer); the template header's "STOP and ask" and "the implementer creates it"; the per-project
need for a `cleanTree.ignore` list for plans and session logs.

### 6.3 Setup (API)

**6.3.1 `TemplateSet.cs`** — add:

```csharp
/// <summary>Plan 0016 D8: the files the template owns. Setup updates them in an existing project and keeps the
/// project's own section; every other template file belongs to the project once it exists.</summary>
public static bool IsTemplateOwned(string relative) =>
    relative.StartsWith("skills/", StringComparison.Ordinal)
    || relative.StartsWith("claude-skills/", StringComparison.Ordinal)
    || relative.StartsWith("prompts/", StringComparison.Ordinal)
    || relative == "run.ps1";

/// <summary>Plan 0016 D8: the project's own section — from the first line that is exactly "## This project",
/// "## This workspace" or "## This repository" to the end. Empty when there is none.</summary>
public static (string Head, string Section) SplitProjectSection(string text)
```

`SplitProjectSection` splits on `\n`, compares each line with its trailing `\r` removed (the skills here are CRLF), finds the first line equal to one of the three headings, and
returns the text before it (trailing blank lines trimmed) and the rest (from the heading, unchanged). No heading:
`(text with trailing blank lines trimmed, "")`. It does not rewrite line endings: the section is returned exactly as read, so applying an update keeps it byte for byte. Also exclude `CHANGES.md` from `Files` in `Enumerate` (it is read by
setup, never copied).

**6.3.2 `TemplateChanges.cs`** (NEW) — `public sealed record TemplateChange(int Number, string Title, string Body);`
and `public static class TemplateChanges` with:

- `IReadOnlyList<TemplateChange> Read(TemplateSet templates)`: reads `CHANGES.md` from `templates.Root`; each entry
  starts at a line matching `^## (\d+) - (.+)$`; `Body` is the text up to the next such line, trimmed. A missing file
  → empty list.
- `int Latest(IReadOnlyList<TemplateChange> changes)` → the highest number, 0 when empty.
- `string Prompt(IReadOnlyList<TemplateChange> changes, int after)` → the bodies of the entries with
  `Number > after`, in order, each preceded by `## <Number> - <Title>` and separated by a blank line; empty string
  when there are none.
- `int ProjectVersion(string orchestratorJsonPath)` → `templateVersion` from that file, 0 when absent, unreadable or
  not an integer.

**6.3.3 `SetupPlanner.cs`**

- In step 2, call a new `TemplateItem(root, target, file)` instead of `FileItem(root, target, file, false)`:
  missing → `create`; present and `TemplateSet.IsTemplateOwned(file)` and
  `SplitProjectSection(existing).Head != SplitProjectSection(template).Head` → `update` with detail `"template"`;
  else `exists`.
- Add `public const string TemplateVersion = "template-version";`. In step 3, when `orchestrator.json` exists and
  `TemplateChanges.ProjectVersion(configPath) < TemplateChanges.Latest(changes)`, add
  `new SetupItemDto(TemplateVersion, ".orchestra/orchestrator.json", SetupActions.Update, false, $"templateVersion {old} -> {latest}")`.

**6.3.4 `SetupApplier.cs`**

- Before `Run(...)`, compute `var oldVersion = TemplateChanges.ProjectVersion(<orchestrator.json path>)` and the
  change list.
- `Execute`: for an `update` row whose Id is a template file, write `template + "\n\n" + section` when the project
  section is non-empty, else the template bytes unchanged (keep the template's own line endings for the head).
  For `TemplateVersion`: set `templateVersion` in `orchestrator.json` to `Latest` by inserting `"templateVersion": N` as bytes after the
  `"planFiling"` line (a comma added only when that line has none), or after the first `{` when the key is absent
  (like `AddReportBlock`), or by replacing the number when `templateVersion` exists - the same byte-insertion approach `AddReportBlock`
  uses, so the rest of the file stays byte-identical; return the row's detail.
- `RenderConfig` (new project): write `"templateVersion": <Latest>` after `planFiling`.
- `SetupResultDto` gets `RulesPrompt`: `TemplateChanges.Prompt(changes, oldVersion)` when the `TemplateVersion` row
  was applied successfully, else `""`.

**6.3.5 `SetupDtos.cs`** — `SetupResultDto` gains a last parameter `string RulesPrompt`; the class comment of
`SetupActions` stays.

**6.3.6 Tests**

- `TemplateChangesTests.cs`: parse two entries; `Latest` = 2; `Prompt(after: 1)` holds only entry 2; a missing file
  → empty; `ProjectVersion` of a config without the key → 0, with `"templateVersion": 1` → 1, with `"x"` → 0.
- `SetupPlannerTests.cs`: an existing `skills/orchestrate/SKILL.md` that differs only below `## This workspace` →
  `exists`; one that differs above it → `update`; an existing `workflow.md` that differs → `exists`; a config with
  `templateVersion` 0 and a template with one change → a `template-version` row.
- `SetupApplierTests.cs`: applying the `update` row keeps the `## This workspace` section byte for byte and replaces
  the head; applying the `template-version` row writes `templateVersion: 1` and returns a non-empty `RulesPrompt`;
  a second plan right after has no `update` and no `template-version` row; a new project's config has
  `templateVersion` and `RulesPrompt` is empty.

### 6.4 Setup (UI)

- `types.ts`: `SetupResult` gains `rulesPrompt: string;`.
- `setup-result.tsx`: below the knowledge `<details>`, the same block for `result.rulesPrompt` when it is not empty:
  summary `t('setup.rules')`, the `<pre data-ltr …>` and its own copy button with its own `copied` state.
- `fa.ts`, under `setup`, after `knowledge` — copy exactly:
  `"rules": "هماهنگ کردن workflow.md و قالب پلن با قانون‌های تازه — این متن را به ایجنت همین پروژه بدهید"`
- `en.ts`, the same place: `"rules": "Bring workflow.md and the plan template up to the new rules — give this to an agent in this project"`
- `setup.test.tsx`: add `rulesPrompt: ''` to the shared apply-response fixture (lines ~78-82) so the existing tests keep passing; a result with a `rulesPrompt` shows the summary and the text; a result with `rulesPrompt: ''`
  does not.

## 7. Tests

New: T20, T21, T22 (engine); `TemplateChangesTests`, the planner and applier cases of §6.3.6 (API); the two cases of
§6.4 (UI). Every existing test stays green; the counts never drop.

## 8. Blocked

- A line in §6 quotes text that is not in the file: find the passage by its meaning, change that, and say so in
  the phase report. Answer `BLOCKED` only when no passage means it.

## 9. Phases

**Phase 1 — Engine.** §6.1. **Gate:** `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.

**Phase 2 — Rules.** §6.2. **Gate:** the offline suite again (T17 reads CONDUCTOR); take `git status --short` before the phase and
after it: the paths that differ are only manifest rows 4-16 (including 10b), 7b-7d, 12b, 12c and 30-33. (The engine's own
changed list is cumulative from the base, so it cannot show this.)

**Phase 3 — Setup API.** §6.3. **Gate:** `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`.

**Phase 4 — Setup UI.** §6.4. **Gate:** `npm --prefix ui run typecheck; npm --prefix ui run lint; npm --prefix ui run test; npm --prefix ui run build`.

**Owner checks** (after the last phase): `scripts/publish.ps1` first - the app and `.orchestra/run.ps1` run the
published copy under `dist/` - then the list in «نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید».

## 10. Definition of done

Every gate in §9 green with counts at or above the baseline; the owner's checks pass; the hand-over names what was
removed (§6.2.9); then `Status: Done`, the `Done:` date, the commit and the merge in this header.
