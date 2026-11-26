# Plan 0017 — Board card: project first, plan second, a step strip and a progress bar; a closed card shows only its outcome

**Status:** Done 2026-11-26 — implemented by hand (no run), committed as `9e46480`, merged as `61e7176` (not pushed)
**Created:** 2026-11-26 · **Updated:** 2026-11-26 · **Done:** 2026-11-26
**Preview:** [`preview.html`](preview.html) — approved by the owner in the chat on 2026-11-26; Latin digits as in The89Group
**Run:** —
**Planned by:** Claude Sonnet 5.5, 2026-11-26 (review fixes); first written by Claude Opus 5.5, 2026-11-26. **Executor:** another agent, ideally a cheaper model.
**Plan review:** v1 FINDINGS (blocker 1, should 10, nit 4) by deepseek-v4.1-flash; judged and fixed in v2 except one open question for the owner (the preview's "between two hops" label row) — (a different model family than the planner's)
**Decided by:** Alireza, 2026-11-26, in the chat. Every choice below is already decided — **decide nothing new.** If reality
contradicts this plan: a line number or a name that moved - follow the plan's intent and say so in the phase report;
a real contradiction - answer BLOCKED with the reason.
**Branch:** `alireza/board-card` — named here; the orchestrator creates it at the first phase.
**Base:** `main` @ `3e84f04` plus plan 0016 merged — both touch `engine/lib/gates.ps1`, `engine/run.ps1` and the offline suite, so they run one after the other
**Companion:** None
**Steps changed:** none

---

## فهم من از درخواست

- ردیف اول کارت نام پروژه است، پررنگ، همان نامی که صفحهٔ Runs نشان می‌دهد («Project The89Group»)، نه شناسه.
- ردیف دوم «شماره · عنوان پلن» است، کوچک‌تر ولی پررنگ، تا دو خط.
- نوار پیشرفت همان عدد `run.ps1 watch` را نشان می‌دهد: زمان گذشتهٔ گام جاری تقسیم بر زمان معمول همان نقش و مدل،
  حداکثر 99٪ تا گام تمام نشده؛ بدون سابقه نوار راه‌راه؛ بعد از زمان معمول نوار پر و نارنجی با «… بیشتر از معمول».
- یک نوار بخش‌بخش بالای آن جای کل run را نشان می‌دهد: مرور · read-back · فاز 1 … فاز N · verify.
- برچسب کارت در «در حال اجرا» کار جاری است (در بازبینی، بازخوانی، پیاده‌سازی، وارسی، در صف)؛ در بقیهٔ ستون‌ها همان
  برچسب‌های امروز.
- کارت بسته‌شده گام، مدل و خط آخر hop را نشان نمی‌دهد؛ فقط «بسته شد» و مدت کل (باگ 0010: «running» و
  «> plan · glm» روی کارت تمام‌شده).
- مثل The89Group و قانون خود Orchestra: فونت Vazirmatn، رقم لاتین و تقویم جلالی؛ هر عدد از formatter برنامه
  می‌آید، و عدد داخل یک جمله از پیش قالب‌بندی‌شده به پیام داده می‌شود.

**آنچه این پلن نمی‌کند:** نام وضعیت‌های engine عوض نمی‌شود؛ صفحهٔ Runs دست نمی‌خورد؛ علت گم‌شدن رویدادهای
fire-and-forget بررسی نمی‌شود (کارت فقط دیگر به آن وابسته نیست)؛ engine فرمانی از داشبورد نمی‌گیرد.

## جریان کار

1. engine هنگام ثبت هر نسخهٔ پلن تعداد فازهایش را می‌شمارد و با هر رویداد وضعیت می‌فرستد.
2. هر hop که اجرا می‌شود مثل امروز هر چند ثانیه نقش، فاز، زمان گذشته و زمان معمولش را می‌فرستد.
3. داشبورد از این رویدادها برای هر کارت می‌سازد: نام پروژه، کار جاری، فاز جاری، تعداد فازها، فازهای تمام‌شده، زمان
   گذشته و زمان معمول گام جاری. برای run بسته‌شده هیچ‌کدام از چیزهای hop را نمی‌فرستد.
4. کارت درصد را حساب می‌کند و نوار بخش‌بخش را می‌کشد.
5. داشبورد خاموش: runها همان‌طور اجرا می‌شوند؛ کارت فقط عقب می‌ماند.

فازها: (1) engine: تعداد فازها در رویداد وضعیت؛ (2) API: فیلدهای تازهٔ کارت و کارت بسته؛ (3) UI: کارت تازه.

## نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید

کارت با یک نگاه می‌گوید کدام پروژه، کدام پلن، الان چه کاری و تقریباً چقدر از آن مانده.

1. یک run شروع کن و Runs board را باز کن ← ردیف اول نام پروژه، ردیف دوم «شماره · عنوان» تا دو خط.
2. وقتی مرور در حال اجراست ← برچسب «در بازبینی»، بخش اول نوار بخش‌بخش نیمه‌رنگ، و درصد یا نوار راه‌راه.
3. وقتی فاز 2 اجرا می‌شود ← برچسب «پیاده‌سازی»، زیرش «فاز 2 از N»، درصد تقریباً همان عدد `run.ps1 watch`.
4. زبان را انگلیسی کن ← «Implementing» و «Phase 2 of N».
5. بعد از `close` ← کارت در «تمام‌شده»، بدون «running» و بدون خط آخر hop؛ «بسته شد» و مدت کل.
6. همهٔ عددها رقم لاتین‌اند؛ در حالت تاریک همه چیز خواناست.

## 0. Ground rules for the executor

1. Follow [`../../workflow.md`](../../../workflow.md): never commit/push/merge unless asked in that message.
2. Persian and English strings are in §6.3.3, **verbatim**. Copy them byte for byte; never retype, never translate.
3. Every number on the card goes through `useAppFormatter()` (`ui/src/lib/i18n/formatter.ts`); a number inside a
   message is passed as an already formatted string (`.ai/ui/i18n.md`).

### Baseline

Green and counted before the first edit (record the counts; they never drop):
`cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`;
`npm --prefix ui run typecheck; npm --prefix ui run lint; npm --prefix ui run test; npm --prefix ui run build`;
`powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.

## 1. Goal

A board card that reads project → plan → where the run is → how far the current step is, in both languages, with
a closed card that shows only its outcome.

## 2. Out of scope

The Runs list and run page; the board's lanes and their windows; engine status names; why fire-and-forget events
were lost for 0010 and 0015.

## 3. Rules that apply

- [ADR 0002](../../../../.ai/decisions/0002-runner-reports-dashboard-never-commands.md): additive event fields; the engine never waits for the dashboard.
- `.ai/ui/design.md` (tokens only, `tabular-nums` for numbers), `.ai/ui/i18n.md` (catalogues, formatter, logical properties).
- [ADR 0004](../../../../.ai/decisions/0004-persian-and-english.md) and AGENTS.md rule 6.

## 4. Decisions already made

| # | Decision |
|---|---|
| D1 | Row 1: the project's display name (`ProjectOptions.Name` from the registry; the id when the project is gone), `text-sm font-semibold`, one line. Row 2: `"<number> · <title>"` (or the task id), `text-xs font-semibold text-muted-foreground`, `line-clamp-2`, `data-ltr`. The `projectId · taskId` line is removed. |
| D2 | The phase count comes from the plan: the engine counts distinct `Phase <n>` headings when it records a plan version and sends it as `phases` on every `status` event. Unknown (no status event yet) → the strip shows one implement segment. |
| D3 | The strip has `2 + N + 1` segments: review, read-back, phase 1 … N, verify. A segment is done, current (half-tinted) or pending. Its tint follows the lane: running → `primary`, needs you → `warning`, done → `success`, failed → `destructive`. |
| D4 | Activity (running lane only) is read from the newest progress event only, and only when its `state` is `running` or `queued` (a hop that has sent `done` gives none): `plan-reviewer` → review, `readback` → readback, `implementer` → implement, `verifier` → verify. A pool wait keeps the waiting hop's role in `Activity` and sets `Queued = true`. No hop running → no activity; the badge then shows the status label it shows today. Known limit: a profile without a `readback` role runs read-back on the implementer chain, and its card then reads as implement. |
| D5 | The bar: `percent = round(100 × hopElapsed ÷ typical)`, capped at 99 while the hop runs. No typical, or a typical of 0 → a striped bar and «هنوز سابقه‌ای نیست». Past the typical → a full `warning` bar and «{time} بیشتر از معمول». Queued → an empty bar. The bar is shown only while there is an activity. |
| D6 | A closed or verified card (lane done) gets no stage, model, last line, activity or hop times from the API. Its meta line is «بسته شد» and «مدت کل {time}» (the run's created-to-last-event time, as today). A failed card keeps its last line (the failure). |
| D7 | Phases done = the distinct phases whose newest `implement` history event has verdict `PASS`. |
| D8 | All the strip and bar logic is a pure function in the UI (`card-progress.ts`), tested without rendering. |

## 5. File manifest

| # | File | NEW/EDIT |
|---|---|---|
| 1 | `engine/lib/gates.ps1` | EDIT |
| 2 | `engine/run.ps1` | EDIT |
| 3 | `engine/lib/bus.ps1` | EDIT |
| 4 | `engine/tests/offline/run-offline.ps1` | EDIT |
| 5 | `api/src/Orchestra.Api/Modules/Runs/Features/Board/BoardDtos.cs` | EDIT |
| 6 | `api/src/Orchestra.Api/Modules/Runs/Features/Board/BoardHandler.cs` | EDIT |
| 7 | `api/tests/Orchestra.Api.Tests/Runs/BoardTests.cs` | EDIT |
| 7b | `api/src/Orchestra.Api/Modules/Events/EventData.cs` | EDIT |
| 8 | `ui/src/features/board/types.ts` | EDIT |
| 9 | `ui/src/features/board/card-progress.ts` | NEW |
| 10 | `ui/src/features/board/components/board.tsx` | EDIT |
| 11 | `ui/src/features/board/i18n/fa.ts` | EDIT |
| 12 | `ui/src/features/board/i18n/en.ts` | EDIT |
| 13 | `ui/src/features/board/board.test.tsx` | EDIT |
| 14 | `ui/src/features/board/card-progress.test.ts` | NEW |
| 15 | `.ai/ci.md` | EDIT |

## 6. Per-file specification

### 6.1 Engine

- `gates.ps1`, after `Get-PhaseRepo`:

  ```powershell
  function Get-PlanPhaseCount {
      # Plan 0017 D2: the distinct phase numbers of a plan, whatever the heading style -
      # "### Phase 2 — Ui", "### 6.2 Phase 2 — UI" or "**Phase 2 — Rules.**". 0 when none.
      param([string]$PlanText)
      $rx = [regex]'(?m)^\s*(?:#{2,4}\s*(?:[0-9.]+\s+)?|\*\*)Phase\s+([0-9]+)\b'
      return @($rx.Matches([string]$PlanText) | ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique).Count
  }
  ```

- `run.ps1`, `Add-PlanVersion`: after `Set-Prop $State 'round' $round` add
  `Set-Prop $State 'phaseCount' (Get-PlanPhaseCount $PlanText)`.
- `bus.ps1`, `Save-TaskState`: the status event's data becomes
  `[ordered]@{ from = $before; to = [string]$State.status; phases = $(if ($State.PSObject.Properties['phaseCount']) { [int]$State.phaseCount } else { $null }) }`.
- `run-offline.ps1`, scenario **T23** in the T18 style: `Get-PlanPhaseCount` returns 3 for a text with
  `### Phase 1 — a`, `### 6.2 Phase 2 — b`, `**Phase 3 — c.**` and a repeated `### Phase 3 — c`; 0 for a text with
  none; and after `new` on a two-phase plan, `task.json` has `phaseCount` 2.

### 6.2 API

**`BoardDtos.cs`** — `BoardCardDto` gains, after `Repos`:

```csharp
    string ProjectName,
    string? Activity,
    bool Queued,
    int? Phase,
    int? PhaseCount,
    int PhasesDone,
    long? HopElapsedSec,
    long? TypicalSec
```

with a doc line: `Plan 0017: what the card's strip and bar need. Activity is review, readback, implement or verify (the role
of the running or waiting hop) and is null when no hop runs or the card is not running; Queued is true while that hop
waits for a pool slot.`

**`EventData.cs`** — add, after `Int`:

```csharp
    /// <summary>Plan 0017: a nested object (`estimate` in a progress event); an empty reader when absent.</summary>
    public EventData Child(string name)
    {
        return _root.ValueKind == JsonValueKind.Object
            && _root.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.Object
            ? new EventData(value.Clone())
            : new EventData(default);
    }
```

**`BoardHandler.cs`**

- Inject nothing new: `registry` is already there. `ToCards` is static, so resolve the name once in `HandleAsync`
  (`registry.Find(projectId)?.Name ?? projectId`) and pass it through `ToCards` to `ToCard` (a new `string projectName`).
- In the event loop: on `EventKinds.Status` also read `data.Int("phases")` into `phaseCount` when not null. On `EventKinds.History` with
  `event == "implement"`, keep a `Dictionary<string,string>` phase → newest verdict, written only as
  `if (data.Text("phase") is { } phase && data.Text("verdict") is { } verdict) { newest[phase] = verdict; }` (a missing field is
  null, never an exception, and `-warnaserror` refuses a nullable key).
- After the loop:
  - `phasesDone = verdicts.Count(v => v.Value == "PASS")`.
  - `waitingFor` and the lane are computed in `ToCard` before the DTO is built (today the lane is computed in the `Card(...)`
    constructor call).
  - `activity`: `null` unless the lane is `running`; else from the newest `progress` event only, when its `Text("state")` is
    `running` or `queued`: role `plan-reviewer` → `review`, `readback` → `readback`, `implementer` → `implement`,
    `verifier` → `verify`; any other role or state → `null`. `queued` is true when that state is `queued` or
    `WaitingFor(...) == "pool"`, and false otherwise.
  - `phase`: when activity is `implement`, `int.TryParse(progress.Text("phase"))`, else `null`.
  - `hopElapsedSec`: when activity is not null, `progress` `elapsedSec` (long); `typicalSec`: progress
    `estimate.typicalSec` via `progress.Child("estimate").Int("typicalSec")` (null when absent or null).
  - D6: when the lane is `done` (which includes `closed`), pass `null` for `Stage`, `Model` and `LastLine`.
- Keep every existing field and rule (the D12 closed rule, the 1 s tolerance, the windows).

**`BoardTests.cs`** — add cases, using the existing fixture helpers:

1. A card names the project by its registry name: the fixture's `ProjectOptions.Name` is "Live project" (`LiveFixture`), so the
   test asserts `ProjectName == "Live project"`.
2. A running implement hop (`progress` with role `implementer`, phase `2`, `elapsedSec` 600, `estimate.typicalSec`
   1200, state `running`) after a `status` event with `phases: 3` and one `implement` history PASS for phase 1 →
   `Activity == "implement"`, `Phase == 2`, `PhaseCount == 3`, `PhasesDone == 1`, `Queued == false`, `HopElapsedSec == 600`,
   `TypicalSec == 1200`.
3. A closed run whose last progress says `running` with a last line → lane `done`, `Stage`, `Model`, `LastLine` and
   `Activity` all null (the 0010 case).
4. A progress event with `estimate.typicalSec: null` → `TypicalSec` null.
5. A progress event with state `queued` and role `readback` → `Activity == "readback"`, `Queued == true`; a newest progress event
   with state `done` → `Activity` null.

### 6.3 UI

**6.3.1 `types.ts`** — `BoardCard` gains `projectName: string; activity: 'review' | 'readback' | 'implement' | 'verify' | null; queued: boolean; phase: number | null; phaseCount: number | null; phasesDone: number; hopElapsedSec: number | null; typicalSec: number | null;`
and `export type BoardLane = 'running' | 'needsYou' | 'done' | 'failed';`.

**6.3.2 `card-progress.ts`** (NEW, pure):

```ts
export type SegmentState = 'done' | 'current' | 'pending';
export type BarState =
  | { kind: 'none' }
  | { kind: 'queued' }
  | { kind: 'unknown' }
  | { kind: 'percent'; percent: number }
  | { kind: 'over'; overSec: number };

export function cardSegments(card: BoardCard, lane: BoardLane): SegmentState[];
export function cardBar(card: BoardCard): BarState;
```

- `cardSegments`: `n = max(1, card.phaseCount ?? 1)`; segments `[review, readback, phase 1..n, verify]`.
  Index of the current step: from `activity` (`review` 0, `readback` 1, `implement` 1 + (phase ?? phasesDone + 1),
  `verify` n + 2); without an activity, from `card.status`: `Planning`/`Reviewing` 0, `AwaitingApproval` and
  `Approved` 2, `Implemented` 2 + phasesDone (capped at n + 2), `VerifyFailed` and `Violation` n + 2, any other status 0. Lane `done` → every segment
  `done`. Segments before the current one are `done`, the current one `current`, the rest `pending`; lane `failed`
  marks the current one `current` too.
- `cardBar`: no activity → `none`; `queued` → `queued`; no `typicalSec` (or `typicalSec <= 0`) or no `hopElapsedSec` → `unknown`;
  `hopElapsedSec > typicalSec` → `over` with the difference; else `percent` = `min(99, round(100 × elapsed ÷ typical))`.

**6.3.3 Strings** — add to `fa.ts`, after its `status` block (copy exactly):

```ts
  "activity": {
    "review": "در بازبینی",
    "readback": "بازخوانی",
    "implement": "پیاده‌سازی",
    "verify": "وارسی",
    "queued": "در صف"
  },
  "step": {
    "review": "مرور",
    "readback": "read-back",
    "phaseOf": "فاز {phase} از {count}",
    "verify": "verify"
  },
  "progress": {
    "percent": "حدود {value}",
    "noHistory": "هنوز سابقه‌ای نیست",
    "over": "{time} بیشتر از معمول",
    "ofTypical": "{elapsed} از حدود {typical}"
  },
  "closed": "بسته شد",
  "totalTime": "مدت کل {time}"
```

and to `en.ts` the same keys:

```ts
  "activity": {
    "review": "Reviewing",
    "readback": "Reading back",
    "implement": "Implementing",
    "verify": "Verifying",
    "queued": "Queued"
  },
  "step": {
    "review": "Review",
    "readback": "Read-back",
    "phaseOf": "Phase {phase} of {count}",
    "verify": "Verify"
  },
  "progress": {
    "percent": "~{value}",
    "noHistory": "No history yet",
    "over": "{time} over typical",
    "ofTypical": "{elapsed} of ~{typical}"
  },
  "closed": "Closed",
  "totalTime": "{time} in all"
```

Every `{phase}`, `{count}`, `{value}`, `{time}`, `{elapsed}`, `{typical}` is passed as a string from the formatter
(`format.number`, `format.percent(percent / 100)`, `format.duration`). Remove nothing: `elapsed` (used by item 7) and `lastLine` stay
in both catalogues.

**6.3.4 `board.tsx`** — `BoardLanes` passes `lane={column.key}` to `BoardCardView` (type the `columns` array's `key` as `BoardLane`, so it typechecks);
`BoardCardView({ card, lane })` - `lane` is required, and the three direct renders in `board.test.tsx` pass it too -
renders, inside the existing `Card size="sm"` / `CardContent className="space-y-2"`:

1. Header row: `<p className="truncate text-sm font-semibold">{card.projectName}</p>` and the badge. Badge: when
   `lane === 'running' && card.activity`, `<StatusBadge status={card.queued ? 'Planning' : 'Implementing'} label={card.queued ? t('activity.queued') : t(`activity.${card.activity}`)} />`;
   otherwise the badge as today.
2. `<p className="line-clamp-2 text-xs font-semibold text-muted-foreground" data-ltr>{number · title}</p>`.
3. The `WaitingBadge` and repo chips as today - except that `WaitingBadge` is hidden when `lane === 'running' && card.activity`
   (a queued card shows its pool sentence once, in the meta row of item 6, as the preview does).
4. The strip: `<div className="flex gap-0.5" aria-hidden>` with one `<span className="h-1 flex-1 rounded-full …">`
   per segment: done → the lane tint (`bg-primary`, `bg-warning`, `bg-success`, `bg-destructive`), current → the same
   with `/50`, pending → `bg-muted`.
5. When `lane === 'done'`: one meta row, `t('closed')` at the start and `t('totalTime', { time: format.duration(card.elapsedSec) })`
   at the end. Nothing else below the strip.
6. Otherwise, when there is an activity: a meta row with the step text (`step.review`, `step.readback`,
   `step.phaseOf` with formatted phase and count, `step.verify`; when `card.queued` the end cell is `t('waiting.pool', …)` as today, the step text stays; the call gets the same arguments `WaitingBadge` gives it - `pool` and `heldBy`) at the start and,
   at the end, `progress.percent` / `progress.noHistory` / `progress.over` (`text-warning`) by `cardBar`; then the bar
   `<div className="h-2 overflow-hidden rounded-full bg-muted">` with an inner `<div>`: percent → `bg-primary` and
   `style={{ inlineSize: \`${percent}%\` }}`; over → full `bg-warning`; unknown → full width with the class
   `bg-[repeating-linear-gradient(45deg,var(--muted-foreground)_0_6px,transparent_6px_12px)] opacity-40`;
   queued → no inner div. Then a meta row: the model (`data-ltr`, truncate) at the start and, at the end,
   `progress.ofTypical` with formatted durations when `typicalSec` is known, else `format.duration(hopElapsedSec)`.
7. Otherwise (needs you, failed, or running without an activity): the existing stage · model · elapsed row.
8. The last line (`font-mono`, `line-clamp-2`, `data-ltr`) when the API sent one and `lane !== 'done'`.

Null guards (the types allow null): the step text of an `implement` activity uses `card.phase ?? card.phasesDone + 1`; when
`hopElapsedSec` is null the meta row's end cell is left out (`cardBar` already gives `unknown`); `format.duration` and
`format.number` are only called with a number.

Logical properties only; every number `tabular-nums`.

**6.3.5 Tests**

- `card-progress.test.ts`: segments for review running, phase 2 of 3 running, `Implemented` with 2 of 3 done and no
  activity, a done card, a failed verify; bar for 600/1200 → 50, 2000/1200 → over 800, 1199/1200 → 99 (cap: use
  1199.9 → 99), no typical → unknown, `queued: true` → queued.
- `board.test.tsx`: the project name is the first text of a card; the plan title is rendered; a running implement
  card shows «پیاده‌سازی» and «فاز 2 از 3» (read both from the `fa` catalogue, never retyped); a done card (its fixture carries a `lastLine`) shows
  `closed` and no last line; the English render shows `Implementing`.

## 7. Tests

T23 (engine); five BoardTests cases (API); `card-progress.test.ts` and the `board.test.tsx` cases (UI). Counts never drop.

## 8. Blocked

- Nothing known blocks this plan; a moved line or name is handled by the header's rule.
- **Two places where this plan departs from the approved `preview.html`, for the owner to confirm at approval:** (a) the
  preview's label table (line ~152) shows the last finished step between two hops; D4 shows today's status label
  instead - the alternative is two new catalogue strings (`step.done`, "Phase {phase} done"), which the owner writes in
  Persian; (b) the preview's done card reads "4 phases · verify PASS · closed"; D6 keeps only the closed label and the
  total time, and the extra words are dropped.

## 9. Phases

### Phase 1 — engine
§6.1. **Gate:** `powershell -NoProfile -File engine/tests/offline/run-offline.ps1`.

### Phase 2 — API
§6.2. **Gate:** `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`.

### Phase 3 — UI
§6.3. **Gate:** `npm --prefix ui run typecheck; npm --prefix ui run lint; npm --prefix ui run test; npm --prefix ui run build`.

**Counts:** after each phase, update `.ai/ci.md`'s table with the real counts from the gate output.

**Owner checks** (after the last phase): `scripts/publish.ps1` first - the app and `.orchestra/run.ps1` run the
published copy under `dist/` - then the list in «نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید».

## 10. Definition of done

All gates green at or above the baseline counts; the owner's checks pass; then `Status: Done`, the `Done:` date, the
commit and the merge in this header.
