# Plan 0019 — The app's version; a plan done by hand closes as «دستی انجام شد»; the board card's header and footer

**Status:** Done 2026-11-27 — implemented by hand (no run), committed as `d4e565f`, merged as `e315c9f` (not pushed)
**Created:** 2026-11-26 · **Updated:** 2026-11-27 · **Done:** 2026-11-27
**Preview:** [`preview.html`](preview.html) — approved by the owner on 2026-11-26, with the label «دستی انجام شد» / `Done by hand`
**Run:** —
**Repos:** Project-Orchestra
**Planned by:** Claude Opus 5.5, 2026-11-26. **Executor:** another agent, ideally a cheaper model.
**Plan review:** Buffy (Freebuff; the owner confirmed on 2026-11-27 that its family differs from Claude, the reviewer runs DeepSeek). v1 → changes requested (1 blocker, 4 important, 8 minor), applied in v2. v2 → changes requested (1 blocker, 2 important, 5 minor), applied in v3 (one minor was already fixed: the preview says two offline tests). v3 → changes requested (0 blockers, 1 important, 3 minor), applied in v4. v4 → approve (0 blockers, 0 important, 0 minor), nothing left to change.
**Decided by:** Alireza, 2026-11-26. Every choice below is already decided — **decide nothing new.** If reality
contradicts this plan: a line number or a name that moved - follow the plan's intent and say so in the phase
report; a real contradiction - answer BLOCKED with the reason.
**Branch:** `alireza/version-and-hand-close` — already exists and already holds phase 1's diff (uncommitted).
**Base:** `main` @ `b1719b3`
**Companion:** None
**Steps changed:** Phase 1 was made in the planning session, before the plan (the owner asked for it directly);
the executor checks it and does not redo it.

---

## فهم من از درخواست

- پلن 0016 تا 0018 را orchestrator ساخت و مرور کرد، ولی پیاده‌سازی و چک را مالک دستی انجام داد و پلن را بست.
  چون `run.ps1 close` اجرا نشد، run هنوز «منتظر تأیید شما» است. اگر close همین‌طور اجرا شود، کارت به «تمام‌شده»
  می‌رود ولی برچسب «بازبینی‌شده · منتظر شما» را نگه می‌دارد.
  - `close` وقتی پلن Done است ولی run به Verified نرسیده، وضعیت run را `DoneByHand` می‌گذارد. ledger، آرشیو و
    رویداد `run.closed` همین را می‌برند.
  - تخته برای آن برچسب «دستی انجام شد» (`Done by hand`) نشان می‌دهد، جدا از «وریفای‌شده».
  - مهارت close-plan برای run دستی `verify` نمی‌زند؛ چک خود مالک همان verify است.
- «بدانم کی آپدیت شده» یعنی: نسخه‌ای که الان باز است کی build شده. شماره `0.1.<تعداد commitها>` است و
  `publish.ps1` آن را همراه hash کوتاه commit و زمان build روی برنامه می‌زند. در عنوان پنجره و پایین سایدبار دیده
  می‌شود. build از سورس `0.1.0 · local` نشان می‌دهد.
- تغییر کارت (شماره و اسم پلن bold، اسم پروژه یک اندازه بزرگ‌تر، هدر و فوتر با خط جدا) جزو همین پلن است.

**آنچه این پلن نمی‌کند:** مرور یا هزینه‌ی کار دستی در ledger ثبت نمی‌شود. «بررسی آپدیت» یا بنر ساخته نمی‌شود.
زمان آخرین import نشان داده نمی‌شود. سه run قدیمی 0016 تا 0018 را مالک بعد از ادغام با `run.ps1 close` می‌بندد.

## جریان کار

مالک پلنی را با orchestrator می‌سازد و مرور می‌کند، بعد دستی پیاده و چک می‌کند و با close-plan می‌بندد
(commit، merge، Done، انتقال به `done/`). در قدم آخر close-plan، `run.ps1 close` می‌بیند پلن Done است ولی run
وریفای نشده، پس وضعیت را «دستی انجام شد» می‌گذارد و run را بایگانی می‌کند. تخته کارت را در «تمام‌شده» با همین
برچسب نشان می‌دهد. اگر پلن Done نباشد، close مثل امروز رد می‌کند؛ با `-Force` وضعیت دست نمی‌خورد.

مالک `scripts/publish.ps1` را اجرا می‌کند؛ برنامه‌ی ساخته‌شده شماره، commit و زمان build را با خود دارد و آن را در
عنوان پنجره و پایین سایدبار نشان می‌دهد.

فازها:
1. کارت تخته: هدر و فوتر جدا (انجام شده؛ فقط بررسی).
2. engine و قواعد: `close` ← `DoneByHand`، متن راهنما، تست offline، close-plan و workflow.
3. api و scripts: شماره‌ی نسخه، `GET /api/version`، عنوان پنجره، `publish.ps1`.
4. ui: برچسب `DoneByHand` و نسخه پایین سایدبار.

## نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید

کارت پلنی که دستی بسته شده «دستی انجام شد» می‌گوید؛ برنامه‌ی publish‌شده می‌گوید کدام build است و کی ساخته شده.

1. `scripts/publish.ps1` را اجرا کنید و برنامه را از `dist/Orchestra-win-x64` باز کنید. عنوان پنجره
   `Orchestra — v0.1.<N>` است و پایین سایدبار `v0.1.<N> · <تاریخ و ساعت build>`. با hover روی آن hash کوتاه commit
   دیده می‌شود. خط آخر خروجی publish همین نسخه را چاپ می‌کند.
2. `npm --prefix ui run dev` با API از سورس: پایین سایدبار `v0.1.0 · local`.
3. بعد از ادغام: `.orchestra/run.ps1 close 0016-executor-goes-on` (و همین برای 0017 و 0018). هر سه کارت در
   «تمام‌شده» با برچسب «دستی انجام شد» و هدر و فوتر جدا. در صفحه‌ی Runها وضعیتشان `DoneByHand` است.
4. شکست: `close` روی runی که پلنش Done نیست مثل قبل رد می‌کند و چیزی پاک نمی‌شود.

## 0. Ground rules for the executor

1. Follow [`../../workflow.md`](../../../workflow.md): the branch already exists and is checked out - create,
   switch or delete none; never commit/push/merge unless asked in that message; one phase = one uncommitted diff.
2. `scripts/publish.bat` is the owner's untracked file: leave it untracked and untouched.
3. No new Persian text beyond the one string in §6 (ADR 0004). Copy «دستی انجام شد» byte for byte.
4. The executor never runs `run.ps1 close` on a real run under `.orchestra/runs/` - that is the owner's check.

### Baseline

From `.ai/ci.md`, on the branch before phase 2 (phase 1's diff included):
- `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx` — 408.
- `cd ui; npm run typecheck; npm run lint; npm run test; npm run build` — 127.
- `powershell -NoProfile -File engine/tests/offline/run-offline.ps1` — 155.

(The `Baseline after plan 0018` section of `.ai/ci.md`.)

No count drops.

## 1. Goal

A run whose plan the owner finished by hand closes with an honest status, and the published app tells which
build it is and when it was built. The board card's sections are set apart.

## 2. Out of scope

- Recording a review, implementation or cost made outside the orchestrator.
- An update check, banner or changelog; a hand-raised version number.
- Changing `GET /api/health` (the desktop app's single-instance check reads it).
- Closing the existing runs 0016–0018 (owner check 3).
- The truncation of a long project name in the card header (shown by phase 1, accepted).

## 3. Rules that apply

- ADR 0002: the engine never depends on the dashboard; `DoneByHand` is written to `task.json` first, the event is
  fire-and-forget as today.
- ADR 0004: Persian text is never machine-translated; the one Persian string is given in §6.
- AGENTS.md rule 5: no personal path in source; the version comes from git at publish time.
- `workflow.md` "Rules about rules": the close-plan skill owns how a hand-done run closes (its step 3 is replaced, not added to); `workflow.md` only links to it.

## 4. Decisions already made

| # | Decision |
|---|---|
| D1 | Card: header (`CardHeader` with `border-b`) = project name `text-base font-semibold` + status badge; body = plan line `text-sm font-semibold text-foreground/85`, waiting badge, repos, step strip, and while running the step text and progress bar; footer (`CardFooter`, its own `border-t` and muted background) = the closed/total-time row, the model/hop-time row or the stage/model/elapsed row, then `lastLine`. Done in phase 1. |
| D2 | `run.ps1 close` without `-Force`, once the plan check has passed, sets a run whose status is not `Verified` to `DoneByHand`, adds a history entry `close-by-hand` with `from = <old status>`, and saves it with `Save-TaskState`. The ledger, archive and `run.closed` already re-read `task.json` (`$ledgerState`), so they carry `DoneByHand`. A `Verified` run is unchanged. With `-Force` nothing changes. This includes `VerifyFailed` and `Violation`: once the plan is Done, the owner's verdict replaces the engine's, and the card leaves the failed lane for Done. `Save-TaskState` already sends a `status` event with `from`/`to`, so the dashboard sees the change; only the `history` event's payload drops `from` (`Get-HistoryEventData` keeps round/phase/model/verdict). — The plan's Done line is the owner's verdict; the engine records only that it did not verify. |
| D3 | The status word is `DoneByHand`. Board label: en `Done by hand`, fa «دستی انجام شد», read through a `DoneByHand` entry in the card's `STATUS_KEYS`. Tone: `bg-muted text-success` with a dashed `outline-success/50` outline (the preview's muted pill with a dashed green edge), so it reads done but not like `Verified`. — Owner-approved in the preview. |
| D4 | The close-plan skill's step 3, in **both** copies (this repo's and `engine/templates/project/`'s; the skill is template-owned, so setup rewrites this repo's head from the template): a run whose status is anything other than `Implemented`, `Verified`, `VerifyFailed` or `Violation` (today `Planning`, `NeedsInput`, `Reviewing`, `AwaitingApproval`, `Approved`, and any status added before implementation later) was implemented by hand - skip verify; the owner's own check stands for it and step 7 records `DoneByHand`. `Implemented`/`VerifyFailed`/`Violation` still runs `verify` once as today. |
| D4b | `workflow.md` (project-owned) changes in this repo and in `engine/templates/project/`; other projects get it through a new `engine/templates/project/CHANGES.md` entry `## 3`, and this repo's `.orchestra/orchestrator.json` `templateVersion` goes 2 → 3, which this plan applies in phase 2 (§6.5c). — The precedent is plan 0018's entry 2. |
| D5 | Version: `api/Directory.Build.props` sets `VersionPrefix` `0.1.$(BuildNumber)` with `BuildNumber` default `0`, so every assembly is `0.1.N`; local builds are `0.1.0`. — Same shape as The89Group Agent's `3.0.$(BuildNumber)`. |
| D6 | `publish.ps1` computes once, before `npm run build`: `BuildNumber = git rev-list --count HEAD`; `Commit = git rev-parse --short HEAD`, plus `-dirty` when `git status --porcelain --untracked-files=no` prints anything (tracked changes only, so the owner's untracked `publish.bat` or a new plan folder never marks a build dirty); `BuiltAtUtc = (Get-Date).ToUniversalTime().ToString('o')`. Passes `-p:BuildNumber=… -p:SourceRevisionId=<Commit> -p:BuiltAtUtc=…` to `dotnet publish`, and prints `version 0.1.N (<Commit>, <BuiltAtUtc>)` in its last line. No git → the script stops with that message. |
| D7 | `BuiltAtUtc` travels as an `AssemblyMetadata` item (`Key="BuiltAtUtc"`) added in `Directory.Build.props` only when the property is set. |
| D8 | `Orchestra.Api/Common/AppVersion.cs` reads its own assembly once: `Version` = informational version before `+`; `Commit` = the part after `+`, cut to its first 7 characters unless it ends `-dirty` (then kept whole up to 7 + `-dirty`), `null` when absent; `BuiltAtUtc` = the metadata parsed as `DateTimeOffset`, `null` when absent. A pure `Parse(string? informational, string? builtAt)` does the work so it is testable. |
| D9 | `GET /api/version` (a new `VersionController` in `Modules/Health`) returns `{ version, commit, builtAtUtc }`; health stays as is. |
| D10 | The desktop window title is `Orchestra — v{AppVersion.Version}`. |
| D11 | The desktop sidebar ends with one muted line (`mt-auto`, `border-t`, `text-xs`; only the version number is `data-ltr` and the date sits in a `<bdi>` - corrected at verify, 2026-11-27: a Persian date inside an LTR run came out scrambled); in the mobile sheet it simply follows the menu (the sheet's wrapper has no height): `v{version} · {builtAt formatted with the app's dateTime formatter}`, or `v{version} · local` when `builtAtUtc` is null; `title` = the commit when there is one. No catalogue string: `local` is a fixed technical word. While loading or on error, the line is not shown. |

## 5. File manifest

| # | File | NEW/EDIT | Phase |
|---|---|---|---|
| 1 | `ui/src/features/board/components/board.tsx` | EDIT (D1 done in 1; `STATUS_KEYS` line in 4) | 1, 4 |
| 2 | `engine/run.ps1` | EDIT | 2 |
| 3 | `engine/tests/offline/run-offline.ps1` | EDIT | 2 |
| 4 | `.orchestra/skills/close-plan/SKILL.md`, `engine/templates/project/skills/close-plan/SKILL.md` | EDIT | 2 |
| 5 | `.orchestra/workflow.md`, `engine/templates/project/workflow.md` | EDIT | 2 |
| 5b | `engine/templates/project/CHANGES.md` | EDIT | 2 |
| 5c | `.orchestra/orchestrator.json` | EDIT | 2 |
| 6 | `api/Directory.Build.props` | EDIT | 3 |
| 7 | `api/src/Orchestra.Api/Common/AppVersion.cs` | NEW | 3 |
| 8 | `api/src/Orchestra.Api/Modules/Health/VersionController.cs` | NEW | 3 |
| 9 | `api/src/Orchestra.Desktop/Program.cs` | EDIT | 3 |
| 10 | `api/tests/Orchestra.Api.Tests/Common/AppVersionTests.cs` | NEW | 3 |
| 11 | `scripts/publish.ps1` | EDIT | 3 |
| 12 | `ui/src/features/board/i18n/en.ts`, `fa.ts` | EDIT | 4 |
| 13 | `ui/src/components/app/status-badge.tsx` | EDIT | 4 |
| 14 | `ui/src/components/layout/app-version.tsx` | NEW | 4 |
| 15 | `ui/src/components/layout/app-sidebar.tsx` | EDIT | 4 |
| 16 | `ui/src/features/board/board.test.tsx` | EDIT | 4 |
| 17 | `ui/src/components/layout/app-version.test.tsx` | NEW | 4 |
| 18 | `.ai/ci.md` | EDIT | 4 |

## 6. Per-file specification

**1. `board.tsx`** — phase 1: already as D1. Check only: `CardHeader` keeps `flex items-start justify-between gap-2 border-b`;
`CardFooter` has `flex-col items-stretch gap-1`. Phase 4: add `DoneByHand: 'status.DoneByHand',` to `STATUS_KEYS`
(after `Verified`), so the badge reads the catalogue (without it `StatusBadge` shows the raw word).

**2. `engine/run.ps1`**
- In `Cmd-Close`, at the end of the `if (-not $Force) { … }` block (after every filed/Done check passed), using the
  `$state` that block already read: `$from = [string]$state.status`; if `$from -ne 'Verified'`: set
  `$state.status = 'DoneByHand'`, `Add-History -Ctx $Ctx -State $state -Event 'close-by-hand' -Data @{ from = $from }`,
  `Save-TaskState -Ctx $Ctx -TaskId $TaskId -State $state`, and print `run '<id>' was '<from>'; the plan is Done, so it closes as DoneByHand.` in DarkGray.
- The help text of `close` gains one line: `a run not Verified closes as DoneByHand (the plan was finished by hand)`.

**3. `run-offline.ps1`** — new scenario `T-C9` after the T-C block, same workspace style as T-C1/T-C2 (`planFiling`
`number`, no `plansDir`): a run approved on `plan-0098-hand-test` (status `Approved`), its plan filed as the bare file
`Ui\.ai\plans\done\0098-hand-test.md` with content `# Plan 0098` and no `Status:` line (the T-C2 shape, not T-PD1's), `close` → exit 0, the archive's
`task.status` is `DoneByHand`, its history's last event is `close-by-hand` with `from = Approved`, and the
ledger's close block says `status DoneByHand`. `T-C10`: the same with `-Force` and no filed plan → the archive's
`task.status` is `Approved`. The engine count goes 155 → 157.

**4. close-plan `SKILL.md`, step 3** — in both copies (§5 row 4), the same text; this repo's `## This repository`
section is not touched. Replace step 3 with:
"**Check the run.** Read `runs/<id>/task.json`. `Verified`: go on. `Implemented`, `VerifyFailed` or `Violation`: see
below. Any other status (`Planning`, `NeedsInput`, `Reviewing`, `AwaitingApproval`, `Approved`, …): the plan was
implemented by hand - go on; the owner's check is the verify, and step 7 records
the run as `DoneByHand`. For `Implemented`, `VerifyFailed` or `Violation`, run `run.ps1 verify <id>` once; if it is still not `Verified`, stop and report -
that is a report, not a question."

**5. `workflow.md`** — in both copies, under the "Work done by hand outside the orchestrator" bullet, add one sub-sentence that only
links: "It is closed like any plan - [`skills/close-plan`](skills/close-plan/SKILL.md) step 3 says how." No status
word and no Persian here: the skill owns the rule.

**5b. `CHANGES.md`** — append, in the style of entries 1 and 2:

```
## 3 - a plan done by hand closes as DoneByHand (Orchestra plan 0019, 2026-11-27)

1. In `.orchestra/workflow.md`, under the bullet that says work done by hand outside the orchestrator still asks
   before implementing, add: "It is closed like any plan - [`skills/close-plan`](skills/close-plan/SKILL.md) step 3
   says how."
2. Show the diff; do not commit.
```

**5c. `orchestrator.json`** — `templateVersion` 2 → 3 (this repo's copy is applied by item 5).

**6. `Directory.Build.props`** — a second `PropertyGroup`:
`<BuildNumber Condition="'$(BuildNumber)' == ''">0</BuildNumber>` and `<VersionPrefix>0.1.$(BuildNumber)</VersionPrefix>`;
an `ItemGroup Condition="'$(BuiltAtUtc)' != ''"` with
`<AssemblyMetadata Include="BuiltAtUtc" Value="$(BuiltAtUtc)" />`. A comment points to plan 0019 D5–D7.

**7. `AppVersion.cs`** — `public static class AppVersion` with `Version` (string), `Commit` (string?),
`BuiltAtUtc` (DateTimeOffset?), read once from `typeof(AppVersion).Assembly`
(`AssemblyInformationalVersionAttribute`, `AssemblyMetadataAttribute` with key `BuiltAtUtc`); the time is read with
`DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out …)`, never a bare
parse, so garbage gives `null`; via
`public static (string Version, string? Commit, DateTimeOffset? BuiltAtUtc) Parse(string? informational, string? builtAt)`
per D8. Null/empty informational → `0.0.0`.

**8. `VersionController.cs`** — `[ApiController] [Route(ApiRoutes.Controller)]`, `[HttpGet]` returns
`Ok(new { version = AppVersion.Version, commit = AppVersion.Commit, builtAtUtc = AppVersion.BuiltAtUtc })`.

**9. Desktop `Program.cs`** — `.SetTitle($"Orchestra — v{AppVersion.Version}")` (`using Orchestra.Api.Common;`).

**10. `AppVersionTests.cs`** — `Parse`: `0.1.214+b1719b3f00…` → `0.1.214`, `b1719b3`; `0.1.214+b1719b3-dirty` →
commit `b1719b3-dirty`; `0.1.0` → commit null; builtAt `2026-11-26T15:22:00.0000000Z` → that instant; builtAt
null/garbage → null; informational null → `0.0.0`. And one controller test: `new VersionController().Get()` is an
`OkObjectResult`; its value's `version` is read with `result.Value!.GetType().GetProperty("version")!.GetValue(result.Value)`
and is non-empty (the test project calls controllers directly; it has no HTTP host; no `dynamic`).

**11. `publish.ps1`** — per D6; the step lines stay `n/6`; the version is computed before step 1, inside the `try`;
the `version 0.1.N (<Commit>, <BuiltAtUtc>)` line is printed after `6/6 done: $zip`, so it is the script's last line.

**12. catalogues** — `status.DoneByHand`: en `"Done by hand"`, fa `"دستی انجام شد"`.

**13. `status-badge.tsx`** — `DoneByHand: 'bg-muted text-success outline-1 outline-dashed outline-success/50'`.

**14. `app-version.tsx`** — `'use client'`; `useQuery({ queryKey: ['version'], queryFn: () => apiClient.get<AppVersionResponse>('version', locale), staleTime: Infinity })`;
renders D11. `AppVersionResponse = { version: string; commit: string | null; builtAtUtc: string | null }`.

**15. `app-sidebar.tsx`** — `SidebarNav` renders `<AppVersion />` as its last child (the column is already
`flex h-full flex-col`), so it sits at the bottom of the desktop sidebar (`h-svh`); in the mobile sheet it follows
the menu. The sheet is not changed.

**16. `board.test.tsx`** — `BoardCardView` with `status: 'DoneByHand'` in lane `done` shows `Done by hand`.

**17. `app-version.test.tsx`** — harness as `ui/src/features/imports/imports.test.tsx`: `vi.mock('@/lib/api/client')`
with `apiClient.get` resolving the response; wrap in `NextIntlClientProvider` (en messages) and `QueryClientProvider`
(`retry: false`); assert with `findBy…`, since the value arrives from the query. Cases: renders `v0.1.214 ·` + a date for a built response; `v0.1.0 · local` for
`builtAtUtc: null`; `title` is the commit.

**18. `.ai/ci.md`** — a `Baseline after plan 0019` section above the 0018 one, same table, with the real counts:
engine from phase 2's suite, api from phase 3's `dotnet test`, ui from phase 4's `npm run test`.

## 7. Tests

As in §6 items 3, 10, 16, 17. Every existing test stays green.

## 8. Blocked

- `Save-TaskState` or `Add-History` no longer exist with these parameters, and no equivalent writes `task.json`.
- `apiClient.get` cannot reach `api/version` without a feature registration.
- Photino's `SetTitle` cannot take the string.

## 9. Phases

**Phase 1 — card.** Already in the working tree. Check D1 against the file. **Gate:** `cd ui; npm run typecheck; npm run lint; npm run test; npm run build`.

**Phase 2 — engine and rules.** Items 2–5c. **Gate:** `powershell -NoProfile -File engine/tests/offline/run-offline.ps1` (157);
`cd api; dotnet test Orchestra.slnx` (408, unchanged - setup reads `CHANGES.md` and the template at runtime).

**Phase 3 — api and publish.** Items 6–11. **Gate:** `cd api; dotnet build Orchestra.slnx -warnaserror; dotnet test Orchestra.slnx`;
`powershell -NoProfile -File scripts/publish.ps1` runs to `6/6` and prints the version line.

**Phase 4 — ui.** Items 1 (the `STATUS_KEYS` line), 12–18. **Gate:** `cd ui; npm run typecheck; npm run lint; npm run test; npm run build`.

**Owner checks**, after the last phase: the four in «نتیجه و آنچه بعد از پیاده‌سازی تست می‌کنید».

## 10. Definition of done

All gates green with no count dropped; `.ai/ci.md` has the `Baseline after plan 0019` section; the owner checks pass; the plan closed with close-plan (commit, merge,
`Status: Done`, the `Done:` date, the commit and the merge in the header, filed into `plans/done/`); then the owner
closes runs 0016–0018.
