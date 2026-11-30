# Plan 0021 — Run data the dashboard shows is right: models, times, one row per attempt, counts, closed runs

**Status:** Done 2026-11-30 — run 0021-run-data-fixes, committed as `662a896`, merged as `f901402` (not pushed)
**Created:** 2026-11-30 · **Updated:** 2026-11-30 · **Done:** 2026-11-30
**Preview:** — none; see **Steps changed**
**Run:** 0021-run-data-fixes
**Repos:** Project-Orchestra
**Planned by:** Claude Opus 5.5, 2026-11-30. **Executor:** another agent, ideally a cheaper model.
**Plan review:** DeepSeek V4.1 Flash, 2026-11-30 — a different family than Claude Opus (PASS, three nits applied).
**Decided by:** Alireza, 2026-11-30 (a separate plan for the database bugs found while analysing runs for plan
0020). Every choice below is already decided — **decide nothing new.** If reality contradicts this plan: a line
number or a name that moved - follow the plan's intent and say so in the phase report; a real contradiction -
answer BLOCKED with the reason.
**Branch:** `alireza/run-data-fixes` — named here; the orchestrator creates it at the first phase.
**Base:** `main` @ `dea5de4` (the commit after plan 0020's merge and plan filing; the engine records its own `baseSha` in `task.json`). Plan 0020 also edits
`engine/run.ps1` and `engine/tests/offline/run-offline.ps1` and raises the offline test count; this plan
starts only after it.
**Companion:** None
**Steps changed:** No preview page. The owner saw the database findings in the chat on 2026-11-30 and asked for the
plan directly. D9–D12 were proposed by the planner and confirmed by the owner on 2026-11-30.

---

## فهم من از درخواست

داده‌هایی که داشبورد از ران‌ها نشان می‌دهد چند ایراد دارد. این ایرادها در تحلیل کیفیت مدل‌ها برای پلن 0020 پیدا شدند. این پلن علتِ هر کدام را درست می‌کند:

- **ستون مدلِ verify به‌جای نام مدل «PASS» یا «FAIL» نشان می‌دهد.**
  - علت: موتور در رویداد `verify` حکم را در فیلد `model` می‌نویسد.
- **ستون مدلِ فازهای implement خالی است.**
  - علت اول: موتور در رویداد `implement` مدل را نمی‌فرستد.
  - علت دوم: وقتی رویداد جای ردیفِ task.json را می‌گیرد، مدلی که task.json داشت از دست می‌رود.
- **بیشتر ران‌ها یک ردیف Implement بی‌فاز و بی‌مدل دارند، و زمانش ۳:۳۰ عقب است.**
  - علت اول: history در task.json به شکل `{at, event, data}` نوشته می‌شود، ولی import دنبال `stage` می‌گردد. هر رویدادی که نشناسد، مثل `plan` و `approve` و `close-by-hand`، Implement حساب می‌شود.
  - علت دوم: زمان ردیف‌های task.json و آرشیو دو بار به UTC تبدیل می‌شود.
  - علت سوم: موتور شمارهٔ فاز را به‌صورت متن ("1") می‌نویسد و import فقط عدد می‌خواند؛ پس فازهای task.json و آرشیو هم بی‌فاز ثبت می‌شوند.
- **ردیف‌ها تکرار می‌شوند و ردیف‌های ledger همه یک زمان دارند.**
  - علت: ردیف نهاییِ ledger و ردیفِ رویدادِ همان مرحله هر دو می‌مانند.
  - ledger برای هر مرحله زمان جدا ندارد، فقط زمان بلوک را دارد.
- **«تعداد فایل تغییرکرده» و «بیرون از پلن» برای ران‌های تازه خالی است.**
  - علت: موتور فهرست فایل‌ها را می‌فرستد، ولی import فقط عدد را می‌خواند.
- **یک مدل در صفحهٔ کیفیت به چند نام دیده می‌شود.**
  - مثال: `opencode-go/deepseek-v4.1-flash`، `opencode/deepseek-v4.1-flash-free`، `freebuff/…` و نام خالیِ مدل.
- **نرخ FAILِ verify در جدول پیاده‌سازها به مدلِ verifier گره خورده، نه به پیاده‌ساز.**
  - به همین دلیل ردیف‌هایی با نام «PASS» و «FAIL» هم در آن جدول پیدا می‌شوند.
- **۱۲ ران قدیمی The89Group بسته شده‌اند ولی وضعیتشان هنوز «پیش‌نویس» یا «تأییدشده» است.**

**بررسی شد و ایراد نیست:**
- **T-AGENT-030 دو بار آمده است.** این دو پلنِ جدا هستند (0157 و 0158) که شناسهٔ task یکسان دارند.
- **ران 0052.** حالا بسته شده است.
- **خطای «پوشهٔ runs وجود ندارد».** فقط در لاگ‌های قدیمیِ import مانده و آخرین import خطایی ندارد.
- **هزینهٔ ۱۷ دلاری 0169.** واقعی است و ایراد داده نیست.

**آنچه این پلن نمی‌کند:**
- RunEventهای قدیمی را پاک یا بازنویسی نمی‌کند.
- ledger را عوض نمی‌کند. ledger همچنان زمانِ هر مرحله را ندارد.
- صفحهٔ هزینه را عوض نمی‌کند. آنجا مسیرهای رایگان و پولی جدا می‌مانند.

## جریان کار

مالک بعد از ادغام، برنامه را باز می‌کند یا import را دستی می‌زند. import همهٔ ران‌های هر پروژه را دوباره از فایل‌ها و رویدادها می‌سازد. پس دادهٔ قدیمی هم بدون migration درست می‌شود.

ران‌های تازه از همان اول مدلِ implement و verify را در رویدادها می‌فرستند.

**فازها:**
1. **engine:** رویدادهای `implement` و `verify` نام مدل را درست می‌فرستند.
2. **api / import:**
   - شکل واقعی history را می‌خواند.
   - زمان را یک بار تبدیل می‌کند.
   - برای هر تلاش یک ردیف می‌سازد.
   - تعداد فایل‌ها را از فهرست می‌شمارد.
   - مدلِ حکم‌مانند را نادیده می‌گیرد.
   - ران بسته با وضعیت باز را «Closed» ثبت می‌کند.
3. **api / quality و ui:**
   - صفحهٔ کیفیت مدل‌ها را با نام پایه گروه می‌کند و مسیرهای هر مدل را زیر نامش نشان می‌دهد.
   - verify را به پیاده‌ساز نسبت می‌دهد.
   - روی تخته برچسب «بسته‌شده» را اضافه می‌کند.
4. **مستندات:** data-model و baseline تست‌ها.

## نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید

ستون مدل در همهٔ مرحله‌ها نام مدل را نشان می‌دهد. هر تلاش یک ردیف دارد و هر ردیف زمان واقعیِ خودش را. صفحهٔ کیفیت هر مدل را یک بار نشان می‌دهد.

1. **صفحهٔ یک ران تازه، مثلاً 0169 در The89Group:**
   - ردیف verify نام مدل دارد، نه PASS یا FAIL.
   - فازها مدل دارند.
   - ردیف Implementِ بی‌فاز وجود ندارد.
   - زمان‌ها با ساعت واقعیِ اجرا جور است، نه ۳:۳۰ عقب‌تر، و همه یک زمان نیستند.
2. **صفحهٔ کیفیت مدل‌ها:**
   - `deepseek-v4.1-flash` یک ردیف است و مسیرهایش زیر نامش آمده.
   - ردیفی به نام PASS یا FAIL نیست.
   - ستون «بیرون از پلن» برای ران‌های تازه عدد دارد.
3. **صفحهٔ Runها، فیلتر The89Group:** ران‌های T-AGENT-013 تا T-AGENT-026 وضعیت `Closed` دارند.
4. **پرس‌وجوی فقط‌خواندنی روی DB** (§10) هیچ ردیفی برنمی‌گرداند.

## 0. Ground rules for the executor

1. Follow [`../../workflow.md`](../../../workflow.md): the orchestrator creates and checks out the branch - create,
   switch or delete none; never commit/push/merge unless asked in that message; one phase = one uncommitted diff.
2. **No migration.** Every import deletes and rebuilds a project's runs (`ImportService.SaveProjectAsync`), so a
   fixed import repairs old rows. The schema does not change.
3. **RunEvent rows are never written or deleted** (ADR 0006). Old events keep their wrong `model`; the import
   reads around it (D5).
4. **New Persian text:** only the one string in D10, copied byte for byte (ADR 0004). No other Persian changes.
5. **Fixtures are synthetic** (AGENTS.md rule 5): invented task ids, repos and file names, never a copy of a real
   run.
6. Line numbers below are from `main @ 1dc7d72`; plan 0020 moves those in `run.ps1`. Find the line by the quoted
   text.

### Baseline

From the newest `Baseline after plan …` section of `.ai/ci.md` when the run starts (at writing time, after 0019:
api 414, ui 130, engine 157; plan 0020 adds engine tests):
- `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`
- `cd ui; npm run typecheck; npm run lint; npm run test; npm run build`
- `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`

Record the three counts in the phase 1 report. No count drops.

## 1. Goal

Every stage row the dashboard shows names the model that did the work, carries its own time, appears once per
attempt and has its file counts. The quality page compares models, not routes. A closed run no longer reads as
open.

## 2. Out of scope

- Changing the ledger format (per-stage times in the ledger).
- Deleting or rewriting `RunEvent` rows or the files under `runs/`.
- The cost page: it keeps grouping by the route (`opencode-go/…` and `…-free` cost differently).
- A verifier table on the quality page.
- The duplicate phase records task.json keeps when a phase is implemented twice (`AddTaskStages` keeps the
  first; events carry each attempt).
- Old import logs: kept as the dashboard's own history (last 50 per project).

## 3. Rules that apply

- ADR 0002: the engine fix is in the history payload only; the run never waits on the dashboard.
- ADR 0004: one new Persian string (D10), given here.
- ADR 0006: events are read, never changed.
- [`data-model.md`](../../../../.ai/architecture/data-model.md) is the contract for `StageResult` and `IsFinal`; it
  changes in the same plan (§6.16).

## 4. Decisions already made

| # | Decision |
|---|---|
| D1 | **Engine payloads.** The `implement` history entry adds `model = "$($impl.Adapter):$($impl.Model)"`. The `verify` history entry's `model` becomes `"$($v.Adapter):$($v.Model)"` (today it is `$vk`, the verdict). The model's own verdict already travels as `modelVerdict` from `state.verify` (`Get-HistoryEventData`), so nothing is lost. |
| D2 | **task.json history shape.** The engine writes `{ "at", "event", "data": { round, phase, model, verdict, … } }`. The reader takes the stage name from `event`, falling back to `stage` and then `type` (the old flat shape stays readable; the fixture `T-DEMO-002` uses it). Fields come from `data` when `data` is an object, else from the entry itself; `at` is always on the entry. |
| D3 | **Unknown history events are skipped.** `JsonFields.Stage` returns `StageKind?`: `review`, `readback` / `read-back`, `implement` / `phase` and `verify` map as today, and anything else (`plan`, `approve`, `revise`, `close-by-hand`, …) returns `null`, so no row is made. Its only caller is the history loop in `TaskJsonReader.Map`. |
| D4 | **One time conversion.** `TaskJsonReader` already returns `At` in UTC (`JsonFields.Utc`). `RunAssembler.ToEntity` stores `stage.At` as it is, with `DateTimeKind.Utc`, and does not call `clock.ToUtc` again. This applies to live runs and archives (`ArchiveReader` calls `TaskJsonReader.Map`). |
| D5 | **A verdict word or an empty text is not a model.** On import, a model text that is empty, or that after `ModelName.Split` matches `^[A-Z_]+$` (`PASS`, `FAIL`, `NO_VERDICT`, `BLOCKED`, `NEED_INPUT`, …), is stored as no model (`null`, adapter `null`) - in `TaskJsonReader`, in `AddEventStage` and in `ToEntity`, so no stored row has `Model == ""`. This covers old events and old task.json/archive history. Model names are lowercase (`hy3`, `opencode-go/glm-5.3-flash`). |
| D6 | **A list counts as its length.** `changed`, `outsidePlan` (and `notInPlan`) and `violations` arrive as file lists in real task.json phases and in events (`Get-HistoryEventData` copies them from `state.implement`). `JsonFields.Number` and `EventData.Int` return an array's length; a number stays a number; anything else stays `null`. |
| D7 | **One row per attempt (the fold).** This replaces the `RemoveAll` in `RunAssembler.AddEventStage`. After all sources are merged, a new last step in `RunAssembler.Build` (before `NumberRunKeys`) folds each run's rows. The key is `(Stage, Round, Phase)`, with null equal to null. In each key group that has at least one row from an event, the file rows (ledger, task.json, archive) are folded into the **last** event row, ordered by event `At`, then `Seq`. That row takes `IsFinal = true` if any file row in the group was final. Every field it lacks (`null`, or an empty model) takes the value from the file rows, the newest file row first. Its `At` stays the event's. The folded file rows are removed, and the earlier event rows in the group stay as non-final rows. A group with no event row is unchanged, so an old ledger-only run keeps the block time; nothing else knows a better time. `AddEventStage` keeps only its stage mapping and adds the row. The set of rows that came from events replaces `fromTask` as the fold's input. |
| D8 | **What the fold gives** (the tests in §7 pin it). The 0169 shape (3 verify events, then a close block with one verify line) gives 3 verify rows: the last is final, with the event's time and a real model. The model comes from the event, or from the ledger line when the event's model was a verdict word (D5). A ledger phase line plus one implement event without a model gives one row: final, with the event's time and the ledger's model. A live run (task.json phase row plus its event) gives one row: final, with the event's time and counts and the task row's model. |
| D9 | **Model base name, on the quality page only**. `ModelName.Base(model)` takes the text after the last `/` and drops one trailing `-free` (case-insensitive). So `opencode-go/deepseek-v4.1-flash`, `opencode/deepseek-v4.1-flash-free`, `freebuff/deepseek-v4.1-flash` and `deepseek-v4.1-flash` are all `deepseek-v4.1-flash`, and `hy3` stays `hy3`. Every table on the quality page groups by the base name. Each quality DTO gets `Routes`: the distinct raw names in the group, sorted ordinally. The UI shows them under the name in small muted LTR text, joined by ` · `. The stored `Model` and the cost page keep the raw route. |
| D10 | **A closed run with an open status reads `Closed`**. After the fold, a run with `ClosedAt` set and `Status` in {`Planning`, `Reviewing`, `NeedsInput`, `AwaitingApproval`, `Approved`, `DryRun`, `Implementing`, `Implemented`} gets `Status = "Closed"`. `Verified`, `DoneByHand`, `VerifyFailed` and `Violation` stay, because they are outcomes. The engine's own word stays in its files. Board label: en `Closed`, fa «بسته‌شده», through a `Closed` entry in `STATUS_KEYS`. `StatusBadge` gets no new tone; the default muted tone is right for it. |
| D11 | **Implementer quality**. The model list is built from Implement rows only; a verifier's model is not an implementer. `Phases`, `NeedInput`, `ChangedAvg`, `OutsidePlan` and `Violations` count every Implement row of the model, each attempt once after D7. `VerifyRuns` counts the Verify rows of every run in which this model implemented at least one row. `VerifyFailRate` is the share of those rows with `Verdict == "FAIL"`. A run implemented by two models counts for both. |
| D12 | **Reviewer rounds**. `FindingsShare` counts all of the model's Review rows, final and non-final: after D7 each round is one row. Today it counts non-final rows only, which leaves out the round the ledger or task.json marks final. `AvgRounds`, `PassFirstRound` and the final counts still read final rows, as today. `GetRunHandler` and `RunsTableHandler` are unchanged: final rows are still the outcome and non-final rows the history. |
| D13 | **A phase may be a string.** The engine writes `phase` as a string (`"1"`) in `task.json` `phases[]` and in history `data`, so today every task.json and archive implement row is stored with `Phase = null`. `JsonFields.Number` also reads a string that parses as an integer (`int.TryParse`, invariant culture, `NumberStyles.Integer`); `EventData.Int` already does. From now on the engine writes `[int]$Phase` in the implement history entry and in `phaseRec`. Old files stay strings, and the reader handles them. |
| D14 | **The `phases` record is a phase's outcome in task.json.** In `RunAssembler.AddTaskStages`, a history Implement row is skipped when `task.Phases` has a record with the same phase. The `phases` record is final and carries the model and file counts, and it is added as today. A history Implement row with no matching `phases` record is added as today. The fold (D7) then merges an event of that phase into the `phases` row. |
| D15 | **One place for the open statuses.** A new `Modules/Runs/RunStatus.cs` holds `Closed = "Closed"` and `IsOpen(string?)` for the D10 set. `RunAssembler` (D10) uses it, and so does `BoardHandler`: when a card is closed and the status it resolves (from the `run.closed` event, else the run row) is open, the card's status is `Closed`. A `close -Force` of a `Planning` run sends `Planning` in `run.closed`, so without this the card would still read `Planning`. |

## 5. File manifest

| # | File | NEW/EDIT | Phase |
|---|---|---|---|
| 1 | `engine/run.ps1` | EDIT | 1 |
| 2 | `engine/tests/offline/run-offline.ps1` | EDIT | 1 |
| 3 | `api/src/Orchestra.Api/Modules/Import/Tasks/JsonFields.cs` | EDIT | 2 |
| 4 | `api/src/Orchestra.Api/Modules/Import/Tasks/TaskJsonReader.cs` | EDIT | 2 |
| 5 | `api/src/Orchestra.Api/Modules/Events/EventData.cs` | EDIT | 2 |
| 6 | `api/src/Orchestra.Api/Modules/Import/ModelName.cs` | EDIT | 2 |
| 7 | `api/src/Orchestra.Api/Modules/Import/RunAssembler.cs` | EDIT | 2 |
| 7b | `api/src/Orchestra.Api/Modules/Runs/RunStatus.cs` | NEW | 2 |
| 8 | `api/tests/Orchestra.Api.Tests/Fixtures/task.real-shape.json` | NEW | 2 |
| 9 | `api/tests/Orchestra.Api.Tests/Import/TaskJsonReaderTests.cs` | EDIT | 2 |
| 10 | `api/tests/Orchestra.Api.Tests/Import/RunAssemblerEventsTests.cs` | EDIT | 2 |
| 11 | `api/tests/Orchestra.Api.Tests/Import/RunAssemblerTests.cs` | EDIT | 2 |
| 12 | `api/tests/Orchestra.Api.Tests/Import/ModelNameTests.cs` | EDIT | 2 |
| 13 | `api/src/Orchestra.Api/Modules/Usage/Features/ModelQuality/ModelQualityHandler.cs` | EDIT | 3 |
| 14 | `api/src/Orchestra.Api/Modules/Usage/Features/ModelQuality/QualityDtos.cs` | EDIT | 3 |
| 15 | `api/tests/Orchestra.Api.Tests/Dashboard/DashboardTests.cs` (it holds the quality tests) | EDIT | 3 |
| 15b | `api/src/Orchestra.Api/Modules/Runs/Features/Board/BoardHandler.cs` | EDIT | 3 |
| 15c | `api/tests/Orchestra.Api.Tests/Runs/BoardTests.cs` | EDIT | 3 |
| 16 | `ui/src/features/quality/types.ts` | EDIT | 3 |
| 17 | `ui/src/features/quality/components/quality-page.tsx` | EDIT | 3 |
| 18 | `ui/src/features/board/components/board.tsx` | EDIT | 3 |
| 19 | `ui/src/features/board/i18n/en.ts` | EDIT | 3 |
| 20 | `ui/src/features/board/i18n/fa.ts` | EDIT | 3 |
| 21 | `ui/src/features/board/board.test.tsx` | EDIT | 3 |
| 21b | `ui/src/features/quality/quality.test.tsx` | NEW | 3 |
| 22 | `.ai/architecture/data-model.md` | EDIT | 4 |
| 23 | `.ai/ci.md` | EDIT | 4 |

Test and style files beside a listed file may change too; the phase report names them.

## 6. Per-file specification

**6.1 `engine/run.ps1`** (D1, D13)
- In the implement step, the line
  `Add-History -Ctx $Ctx -State $state -Event 'implement' -Data @{ phase = $Phase; verdict = $ik; violations = $violations.Count }`
  gets `model = "$($impl.Adapter):$($impl.Model)"` in its hashtable, and its `phase = $Phase` becomes
  `phase = [int]$Phase`. In `$phaseRec` just above it, `phase = $Phase` becomes `phase = [int]$Phase`.
- In the verify step, the line
  `Add-History -Ctx $Ctx -State $state -Event 'verify' -Data @{ verdict = $final; model = $vk; gates = $gatesSummary }`
  becomes `@{ verdict = $final; model = "$($v.Adapter):$($v.Model)"; gates = $gatesSummary }`.
- Nothing else changes; `Get-HistoryEventData` already forwards `model` and `phase`.

**6.2 `run-offline.ps1`** — two checks right after the `S6` checks (`S5` runs implement, `S6` verify, so both
history entries exist there), reading that scenario's `task.json`:
- `T-H1` the last `implement` history entry's `data.model` equals `state.implement.model`
  (`"<adapter>:<model>"`). Its `data.phase` and `state.implement.phase` are integers, equal to 1: `-is [int]`
  after `ConvertFrom-Json`, which reads a JSON number as an integer type.
- `T-H2` the last `verify` history entry's `data.model` is `"$($state.verify.adapter):$($state.verify.model)"`,
  and is not `PASS`/`FAIL`.

**6.3 `JsonFields.cs`** (D3, D6)
- `Number(JsonElement?)`: an `Array` returns `GetArrayLength()`; a `String` that parses as an integer (D13)
  returns it; the rest as today.
- `Stage(string?)` returns `StageKind?`; the default arm is `null`. Accept `readback` and `read-back` (the
  existing `Replace("-", "")` does that).

**6.4 `TaskJsonReader.cs`** (D2, D3, D5)
- History loop: `name = Text(entry, "event") ?? Text(entry, "stage") ?? Text(entry, "type")`; `kind =
  JsonFields.Stage(name)`; `null` → `continue`.
- The field source is `Property(entry, "data")` when it is an object, else `entry`. Phase is read from the
  source; `at` is read from `entry` (pass both to `Stage`, or read `at` first and pass it in — the executor's
  choice of signature).
- In `Stage(...)`, after `ModelName.Split`, apply D5 through a helper `ModelName.IsVerdictWord(string)` (6.6):
  an empty text or a verdict word gives `Adapter = null`, `Model = null` (D5; `StageSnapshot.Model` is already `string?`).

**6.5 `EventData.cs`** (D6) — `Int(name)`: when the property is an `Array`, return its length; otherwise as
today. `Text` is unchanged.

**6.6 `ModelName.cs`** (D5, D9)
- `public static bool IsVerdictWord(string? model)` — true for a non-empty text matching `^[A-Z_]+$`.
- `public static string Base(string model)` — D9. An empty input returns it unchanged.

**6.7 `RunAssembler.cs`** (D4, D5, D7, D10)
- `ToEntity`: `At = stage.At is null ? null : DateTime.SpecifyKind(stage.At.Value, DateTimeKind.Utc)`; the
  `clock` parameter goes if nothing else uses it. `Model = string.IsNullOrEmpty(stage.Model) ? null : stage.Model`
  (D5).
- `AddTaskStages`: D14 - skip a history Implement row whose `Phase` is named by a `task.Phases` record.
- `AddEventStage`: drop the `RemoveAll`. Model: `ModelName.Split`, then D5 (a verdict word → `null` model and
  adapter). Add the row with `IsFinal = false` and record it in a `fromEvents` set, together with the event's
  `(At, Seq)` so the fold can order the rows. A dictionary from row to `(At, Seq)` is enough.
- New `Fold(RunEntity run, …)` per D7, called for every run in `Build` after `MergeEvents`. Fields filled from
  file rows: `Adapter`, `Model`, `Verdict`, `Blockers`, `Should`, `Nits`, `Changed`, `OutsidePlan`, `Violations`,
  `GatesGreen`, `GatesNote`, `ModelVerdict`. A `null` or empty string counts as missing.
- New `SettleClosedStatus(run)` per D10, after the fold, using `RunStatus.IsOpen` (D15).

**6.7b `RunStatus.cs`** (D15) — `public static class RunStatus` with `public const string Closed = "Closed";` and
`public static bool IsOpen(string? status)` true for exactly the D10 set (ordinal).
- The `fromTask` set stays only as long as something still reads it; after the change, the fold tells file rows
  from event rows by `fromEvents`.

**6.8 Fixture `Fixtures/task.real-shape.json`** — outside `Fixtures/runs/`, so no import test that counts the
fixture's runs changes; the reader test loads it by its own path. Synthetic, the engine's real shape:
- `id` `T-DEMO-011`, `repo` `demo-repo`, `status` `Verified`, `branch` `plan-0110-real-shape`.
- `history`:
  - `plan` r1
  - `review` r1 `FINDINGS`, model `opencode:opencode-go/demo-reviewer`
  - `plan` r2
  - `review` r2 `PASS`
  - `approve`
  - `implement` with `data.phase` `"1"` (a string, as the engine writes it), `PASS`, model
    `opencode:opencode-go/demo-coder`
  - `verify` `PASS`, model `PASS` (the old bug)
  - `close-by-hand`
- Each `at` has no offset, at a different minute.
- `phases`: one record with `phase` `"1"` (a string), `changed` (3 paths), `outsidePlan` (1 path), `violations` `[]`, model
  `opencode:opencode-go/demo-coder`.
- `verify`: `{ adapter, model, verdict: "PASS", modelVerdict: "PASS" }`.

**6.9–6.12 API tests** — §7.

**6.13 `ModelQualityHandler.cs` / `QualityDtos.cs`** (D9, D11, D12)
- Every group key becomes `ModelName.Base(model)`: reviewers, read-backs, implementers, stage times (with the
  stage) and cache.
- Each DTO adds `IReadOnlyList<string> Routes` as its last member.
- Reviewers: `FindingsShare` over all rows of the group (D12).
- Implementers per D11.

**6.13b `BoardHandler.cs`** (D15) — after the block that resolves a closed card's status (the comment
`Plan 0014 D1`), add: when the card is closed and `RunStatus.IsOpen(status)`, `status = RunStatus.Closed`.

**6.14 UI quality** — `types.ts` adds `routes: string[]` to the five row types. `quality-page.tsx` shows, under the
model name in each table, `routes.join(' · ')` in `text-xs text-muted-foreground` with `data-ltr`. When there is
one route equal to the name, it shows nothing. Row keys stay as they are: `model` for reviewers, read-backs, implementers and cache, and `${stage}.${model}` for stage times (each unique after grouping).

**6.15 UI board** — `STATUS_KEYS` adds `Closed: 'status.Closed'`; `en.ts` `"Closed": "Closed"`; `fa.ts`
`"Closed": "بسته‌شده"` (copy byte for byte; the character between «بسته» and «شده» is U+200C).

**6.16 `.ai/architecture/data-model.md`** — replace the paragraph that starts `` `IsFinal` is true for a ledger
line`` with:
- one row per attempt;
- the fold of D7, in two sentences;
- `IsFinal` marks the outcome row of each (stage, round, phase);
- a closed run with an open status is `Closed` (D10);
- history entries are read from `event` + `data`, or from the old flat `stage`;
- a list counts as its length.

**6.17 `.ai/ci.md`** — a new section on top: `## Baseline after plan 0021 — run data fixes (<date>)` with the three
counts.

## 7. Tests

API (phase 2):
- `TaskJsonReaderTests`:
  - (a) `task.real-shape.json`'s history has exactly 4 rows: review r1, review r2, implement with `Phase == 1`, verify. There are no rows from `plan`, `approve` or `close-by-hand`. The reviews carry model `opencode-go/demo-reviewer` and adapter `opencode`.
  - (b) The verify history row has model `null` and adapter `null` (D5).
  - (c) The phase record has `Phase == 1`, `Changed == 3`, `OutsidePlan == 1` and `Violations == 0`.
  - (d) The existing flat-shape tests still pass unchanged.
- `RunAssemblerTests`:
  - (e) With a clock in a fixed +03:30 zone (`TimeZoneInfo.CreateCustomTimeZone`, so the test runs the same on any machine), a task row's `At` equals the reader's `At`. It is not shifted again.
  - (e2) Building a run from `task.real-shape.json` alone (no events) gives one Implement row: `Phase == 1`, final,
    with the `phases` record's model and counts (D14). No Implement row has `Phase == null`, and no row has
    `Model == ""`.
  - (f) A closed run with status `Approved` is `Closed`. Closed runs with `Verified`, `DoneByHand`, `VerifyFailed` or `Violation` keep their status, and so does an open run with `Approved`.
- `RunAssemblerEventsTests`:
  - (g) The 0169 shape gives the result in D8.
  - (h) A ledger phase line plus an implement event without a model gives the result in D8.
  - (i) A live run, where a task.json phase plus its event carries `changed` as an array, gives one final row with the task row's model and `Changed` equal to the array length.
  - (j) Two review events for rounds 1 and 2, plus a ledger review line for round 2, give two rows. Round 2 is final with the event's time.
  - (k) An old verify event with model `FAIL` and no file row gives a row with a null model.
- `ModelNameTests`: (l) `Base` for the four D9 examples and `hy3`, and `IsVerdictWord` for `PASS`, `NO_VERDICT`, `hy3` and `""`.

API (phase 3), quality:
- (m) Two runs: run A has rows with `opencode-go/x` and run B has rows with `opencode/x-free`. They give one reviewer row `x` with `Routes` = both names.
- (n) A run implemented by `coder` and verified by `checker`, with verify rows FAIL then PASS:
  - the implementer list has only `coder`;
  - `coder` has `VerifyRuns == 2` and `VerifyFailRate == 0.5`.
- (o) `FindingsShare` counts the final round. Two rows, FINDINGS (non-final) and PASS (final), give 0.5.
- (o2) A Review row with `Model == null` makes no quality row (no row with an empty name).
- (o3) `BoardTests`: a closed card whose `run.closed` event says `Planning` shows status `Closed`; one that says
  `DoneByHand` keeps it.

UI (phase 3):
- (p) The quality page renders a route line under a grouped model.
- (q) It renders no route line when the only route equals the name.
- (r) A done-lane card with status `Closed`: the **status badge** reads `Closed` in en and «بسته‌شده» in fa.
  Query inside the badge, not with a page-wide `getByText`, because the footer also says `Closed` in en and
  «بسته شد» in fa.

Engine (phase 1): T-H1 and T-H2.

## 8. Blocked

- `Get-HistoryEventData` or the payload shape differs from §6.1 so that `model` does not reach the event → BLOCKED.
- An existing API test asserts the old behaviour of D3/D4/D5/D7/D13/D14 → update the test to this plan's rule
  and name it in the report; not BLOCKED. Known cases:
  - `RunAssemblerEventsTests.An_event_wins_over_the_task_json_row_of_the_same_round` expects one row with
    `IsFinal = false`; under D7 the row folded with the task row is final.
  - Any test that compares a task.json row's `At` using a clock that is not UTC (D4).
- `DashboardTests.cs` holds no quality test after all → put (m)–(o) in a new
  `api/tests/Orchestra.Api.Tests/Usage/ModelQualityTests.cs` and say so.

## 9. Phases

**Phase 1 — engine.** §6.1–6.2. **Gate:** `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`
(baseline + 2).

**Phase 2 — import.** §6.3–6.12. **Gate:** `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test
Orchestra.slnx` (baseline + the new tests).

**Phase 3 — quality and board.** §6.13–6.15. **Gate:** the api gate, then `cd ui; npm run typecheck; npm run lint;
npm run test; npm run build`.

**Phase 4 — docs.** §6.16–6.17. **Gate:** all three suites green, counts as recorded.

**Owner checks** (after the last phase, in the running app, after an import):
1. The checklist in «نتیجه».
2. This read-only query on `%LOCALAPPDATA%\Orchestra\orchestra.db` returns `0 | 0 | 0`. The third count ignores
   Verify, which legitimately has many rows per key:

```sql
SELECT
  (SELECT count(*) FROM StageResult WHERE Stage='Verify' AND Model GLOB '[A-Z_]*' AND Model NOT GLOB '*[a-z0-9./-]*'),
  (SELECT count(*) FROM StageResult WHERE Stage='Implement' AND Phase IS NULL),
  (SELECT count(*) FROM (SELECT 1 FROM StageResult WHERE Stage<>'Verify' AND IsFinal=1
                         GROUP BY RunId, Stage, Round, Phase HAVING count(*) > 1));
```

## 10. Definition of done

- §7 tests green.
- Counts recorded in `.ai/ci.md`, and none dropped.
- The owner checks pass.
- `Status: Done`, the `Done:` date, the commit and the merge in the header.
