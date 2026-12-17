# Session 2026-12-17 — the reporter retries (by hand, no plan file)

- A run that started before the app was open never showed on the runs board: the first failed post
  muted the reporter for the whole process. It now pauses a minute and tries again (`engine/lib/report.ps1`).
- The board counts finished phases from the imported run as well as from events (newest wins), and
  `progress` events carry the phase count.
- Checks: API tests 457/457; engine offline suite all passed (T-W1, P-12, P-2 on the alone rerun).
- **Open:** `dotnet build api/Orchestra.slnx -warnaserror` fails in `Orchestra.Desktop` with a static web
  assets error (HotReload module, SDK 11.0.100). `main` fails the same way without this change.
