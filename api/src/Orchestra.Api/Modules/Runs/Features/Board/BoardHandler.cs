using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Orchestra.Api.Common;
using Orchestra.Api.Common.Errors;
using Orchestra.Api.Data;
using Orchestra.Api.Modules.Events;
using Orchestra.Api.Modules.Import;
using Orchestra.Api.Modules.Projects;
using Orchestra.Api.Modules.Runs.Entities;

namespace Orchestra.Api.Modules.Runs.Features.Board;

/// <summary>D13–D15: the lanes come from events, the plan name and run key from the imported run. A run
/// nothing has reported in 24 hours is not running; a card is shown only while its lane's window holds.
/// Plan 0013 D12: one card per run, so the branch is not part of the grouping key.</summary>
public sealed class BoardHandler(
    OrchestraDbContext database,
    ProjectRegistry registry,
    TimeProvider clock)
{
    private static readonly TimeSpan NeedsYouWindow = TimeSpan.FromDays(30);

    private static readonly TimeSpan DoneWindow = TimeSpan.FromDays(7);

    private static readonly TimeSpan RunningWindow = TimeSpan.FromHours(24);

    public async Task<(BoardDto? Board, Error? Error)> HandleAsync(
        string? project,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(project) && registry.Find(project) is null)
        {
            return (null, Error.ProjectNotFound);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var since = now - NeedsYouWindow;

        var runsQuery = database.Runs.AsNoTracking().AsQueryable();
        var eventsQuery = database.RunEvents
            .AsNoTracking()
            .Where(item => item.At >= since)
            // Progress is the only kind that arrives every few seconds; the board needs the newest one.
            .Where(item => item.Kind != EventKinds.Progress || item.At >= now - RunningWindow);

        if (!string.IsNullOrWhiteSpace(project))
        {
            runsQuery = runsQuery.Where(run => run.ProjectId == project);
            eventsQuery = eventsQuery.Where(item => item.ProjectId == project);
        }

        var runs = await runsQuery.ToListAsync(cancellationToken);
        var events = await eventsQuery.ToListAsync(cancellationToken);

        // An event posted while the app was closed is lost; the imported run still says which phases ended.
        var runIds = runs.Select(run => run.Id).ToList();
        var phaseResults = await database.StageResults
            .AsNoTracking()
            .Where(result => runIds.Contains(result.RunId) && result.Stage == StageKind.Implement)
            .Where(result => result.Phase != null && result.Verdict != null)
            .ToListAsync(cancellationToken);
        var phasesByRun = phaseResults.ToLookup(result => result.RunId);

        var cards = new List<Card>();

        var groups = events
            .OrderBy(item => item.At)
            .ThenBy(item => item.Seq)
            .ThenBy(item => item.ReceivedAt)
            .GroupBy(item => (item.ProjectId, item.TaskId));

        foreach (var group in groups)
        {
            // Plan 0017 D1: the card's first row is the project's display name, never its id.
            var projectName = registry.Find(group.Key.ProjectId)?.Name ?? group.Key.ProjectId;

            cards.AddRange(ToCards(group.Key.ProjectId, projectName, group.Key.TaskId, [.. group], runs, phasesByRun, now));
        }

        var lanes = new BoardLanesDto(
            Lane(cards, "running"),
            Lane(cards, "needsYou"),
            Lane(cards, "done"),
            Lane(cards, "failed"));

        return (new BoardDto(lanes), null);
    }

    private static IReadOnlyList<BoardCardDto> Lane(List<Card> cards, string lane)
    {
        return cards
            .Where(card => card.Lane == lane)
            .OrderByDescending(card => card.LastAt)
            .Select(card => card.Dto)
            .ToList();
    }

    /// <summary>Plan 0013 D12: one card per run instance. The events of one task id are split at each
    /// <c>run.created</c>, and a run row goes to the newest instance that had started when it was created —
    /// so a closed run and the new run reusing its id keep a card each.</summary>
    private static List<Card> ToCards(
        string projectId,
        string projectName,
        string taskId,
        List<RunEventEntity> events,
        List<RunEntity> runs,
        ILookup<Guid, StageResultEntity> phasesByRun,
        DateTime now)
    {
        var instances = Instances(events);
        MatchRuns(instances, runs, projectId, taskId);

        // Plan 0015 D9: `run.ps1 health` takes pool slots under the id `health`; those events are not a
        // run and get no card that would sit in Running for a day. As narrowed at implementation, only a
        // slot taken or handed back counts: a `pool.waiting` alone is a queued run and keeps its card.
        var poolOnly = events.All(item => EventKinds.IsPool(item.Kind));
        var tookSlot = events.Any(item => EventKinds.IsPoolSlot(item.Kind));

        if (poolOnly && tookSlot && instances.All(instance => instance.Run is null))
        {
            return [];
        }

        return [.. instances.Select(instance => ToCard(projectId, projectName, taskId, instance, phasesByRun, now))];
    }

    /// <summary>A new instance starts at every <c>run.created</c> but the first one of the current instance;
    /// events the window cut from before that first one stay with it, as the run's own history.</summary>
    private static List<RunInstance> Instances(List<RunEventEntity> events)
    {
        var instances = new List<RunInstance>();
        var opened = false;

        foreach (var item in events)
        {
            if (instances.Count == 0)
            {
                instances.Add(new RunInstance());
            }
            else if (item.Kind == EventKinds.RunCreated && opened)
            {
                instances.Add(new RunInstance());
                opened = false;
            }

            if (item.Kind == EventKinds.RunCreated)
            {
                opened = true;
            }

            instances[^1].Add(item);
        }

        return instances;
    }

    /// <summary>A run row is matched to at most one instance, and an instance keeps the newest run that
    /// belongs to it.</summary>
    private static void MatchRuns(
        List<RunInstance> instances,
        List<RunEntity> runs,
        string projectId,
        string taskId)
    {
        var candidates = runs
            .Where(run => run.ProjectId == projectId && run.TaskId == taskId)
            .OrderBy(run => run.CreatedAt)
            .ToList();

        foreach (var run in candidates)
        {
            var instance = instances[NewestInstanceBefore(instances, run.CreatedAt)];

            if (instance.Run is null || instance.Run.CreatedAt <= run.CreatedAt)
            {
                instance.Run = run;
            }
        }
    }

    /// <summary>The newest instance that had started by <paramref name="at"/>; the first one when the run
    /// predates every event the board still has (its <c>run.created</c> fell out of the window).</summary>
    private static int NewestInstanceBefore(List<RunInstance> instances, DateTime at)
    {
        for (var index = instances.Count - 1; index > 0; index--)
        {
            if (instances[index].StartedAt <= at)
            {
                return index;
            }
        }

        return 0;
    }

    private static Card ToCard(
        string projectId,
        string projectName,
        string taskId,
        RunInstance instance,
        ILookup<Guid, StageResultEntity> phasesByRun,
        DateTime now)
    {
        var events = instance.Events;
        var run = instance.Run;
        var first = events[0];
        var last = events[^1];

        // D12: a run.closed counts only when it comes after the instance's own run.created. An event from
        // before that is the run's earlier history (the window cut its run.created), not this end.
        var created = events.FindIndex(item => item.Kind == EventKinds.RunCreated);
        // Plan 0014 D1: keep the event that closed the run, not only the fact that one did.
        var closedByEvent = events
            .Where((item, index) => item.Kind == EventKinds.RunClosed && (created < 0 || index > created))
            .LastOrDefault();
        // The ledger stamps CreatedAt to the second, the first event to the tick: allow that second.
        var closed = closedByEvent is not null || (run?.ClosedAt is not null && run.CreatedAt >= first.At.AddSeconds(-1));

        var status = run?.Status ?? string.Empty;
        string? historyVerdict = null;
        string? verifyVerdict = null;
        EventData? progress = null;
        EventData? pool = null;
        string? poolKind = null;
        // D12: one chip per repo of the plan, from the last status/progress event that names one.
        var repos = new List<BoardRepoDto>();
        // Plan 0017 D2/D7: the plan's phase count rides every status event; a phase counts as done when its
        // newest implement history event says PASS.
        int? phaseCount = null;
        var verdicts = new Dictionary<string, (string Verdict, DateTime At)>(StringComparer.Ordinal);

        foreach (var item in events)
        {
            var data = EventData.Read(item.DataJson);

            if ((item.Kind == EventKinds.Status || item.Kind == EventKinds.Progress)
                && data.Text("repo") is { } chipRepo)
            {
                var chip = item.Kind == EventKinds.Status
                    ? data.Text("to")
                    : data.Text("phase") ?? data.Text("state");
                var existing = repos.FindIndex(entry => string.Equals(entry.Name, chipRepo, StringComparison.Ordinal));

                if (existing >= 0)
                {
                    repos[existing] = new BoardRepoDto(chipRepo, chip);
                }
                else
                {
                    repos.Add(new BoardRepoDto(chipRepo, chip));
                }
            }

            switch (item.Kind)
            {
                case EventKinds.RunCreated:
                    status = data.Text("status") ?? status;
                    break;

                case EventKinds.Status:
                    status = data.Text("to") ?? status;
                    phaseCount = data.Int("phases") ?? phaseCount;
                    break;

                case EventKinds.Progress:
                    progress = data;
                    phaseCount = data.Int("phases") ?? phaseCount;
                    break;

                case EventKinds.History:
                    historyVerdict = data.Text("verdict") ?? historyVerdict;

                    if (data.Text("event") == "verify")
                    {
                        verifyVerdict = data.Text("verdict");
                    }

                    if (data.Text("event") == "implement"
                        && data.Text("phase") is { } phaseKey
                        && data.Text("verdict") is { } phaseVerdict)
                    {
                        verdicts[phaseKey] = (phaseVerdict, item.At);
                    }

                    break;

                case EventKinds.PoolWaiting:
                case EventKinds.PoolAcquired:
                case EventKinds.PoolReleased:
                    pool = data;
                    poolKind = item.Kind;
                    break;
            }
        }

        // The newest word on a phase wins, whether an event or the import said it. A run with no row yet
        // has no results: the lookup answers an empty group for the empty id.
        foreach (var result in phasesByRun[run?.Id ?? Guid.Empty])
        {
            var key = result.Phase!.Value.ToString(CultureInfo.InvariantCulture);
            var at = result.At ?? DateTime.MinValue;

            if (!verdicts.TryGetValue(key, out var known) || known.At < at)
            {
                verdicts[key] = (result.Verdict!, at);
            }
        }

        // Plan 0014 D1: a closed card shows how the run closed — the status of the run.closed event, else
        // the run row's — so a lost status event cannot leave it saying "Waiting for your approval".
        if (closedByEvent is not null)
        {
            status = EventData.Read(closedByEvent.DataJson).Text("status") ?? status;
        }
        else if (closed)
        {
            status = run?.Status ?? status;
        }

        // Plan 0021 D15: a closed run whose status still reads open (a `close -Force` of a planning run
        // sends `Planning`) says Closed; the engine's own word stays in its files.
        if (closed && RunStatus.IsOpen(status))
        {
            status = RunStatus.Closed;
        }

        var startedAt = run is not null && run.CreatedAt != default ? run.CreatedAt : first.At;
        var elapsed = (long)Math.Max(0, (last.At - startedAt).TotalSeconds);

        // Plan 0015 D10: before the next import there is no run row — the plan's task text arrives with
        // `run.created`, so the card is named like the board card it will become, not after the slug.
        var taskFromEvent = events
            .Where(item => item.Kind == EventKinds.RunCreated)
            .Select(item => EventData.Read(item.DataJson).Text("task"))
            .LastOrDefault(text => !string.IsNullOrWhiteSpace(text));

        var task = string.IsNullOrWhiteSpace(run?.Task) ? taskFromEvent : run?.Task;
        var (number, title) = PlanName.From(task, instance.Branch, taskId);

        // Plan 0013 §6.3.1: gate 2 and gate 2.5 read "In review" on the card. The engine keeps `Planning`
        // for the whole review (its own state machine depends on that), so the label comes from the hop the
        // progress event names: a plan-reviewer or a read-back hop is a review in flight.
        var label = status == "Planning" && progress?.Text("role") is "plan-reviewer" or "readback"
            ? "Reviewing"
            : status;

        var waitingFor = WaitingFor(closed, status, historyVerdict, verifyVerdict, progress, poolKind);
        var lane = LaneOf(status, waitingFor, last.At, closed, now);

        // Plan 0017 D4: the activity is the role of the newest progress event, only while it runs or waits.
        var activity = lane == "running" ? ActivityOf(progress?.Text("role"), progress?.Text("state")) : null;
        var queued = activity is not null
            && (progress?.Text("state") == "queued" || waitingFor == "pool");
        var phase = activity == "implement" && int.TryParse(progress?.Text("phase"), out var phaseNumber)
            ? phaseNumber
            : (int?)null;
        // Plan 0017 D6: a card in Done (closed or verified) keeps only its outcome.
        var settled = lane == "done";
        long? hopElapsed = null;

        if (activity is not null && long.TryParse(progress?.Text("elapsedSec"), out var elapsedSeconds))
        {
            hopElapsed = elapsedSeconds;
        }

        var card = new BoardCardDto(
            projectId,
            run?.RunKey,
            taskId,
            label,
            run?.PlanNumber ?? number,
            run?.PlanTitle ?? title,
            settled ? null : progress?.Text("phase") ?? progress?.Text("state"),
            settled ? null : progress?.Text("model"),
            startedAt,
            elapsed,
            settled ? null : progress?.Text("lastLine"),
            waitingFor,
            progress?.Text("pool") ?? pool?.Text("pool"),
            progress?.Text("heldBy") ?? pool?.Text("heldBy"),
            repos,
            projectName,
            activity,
            queued,
            phase,
            phaseCount,
            verdicts.Count(entry => entry.Value.Verdict == "PASS"),
            hopElapsed,
            activity is null ? null : progress?.Child("estimate").Int("typicalSec"));

        return new Card(card, lane, last.At);
    }

    /// <summary>Plan 0017 D4: the role of the running (or pool-waiting) hop, as the card's activity.</summary>
    private static string? ActivityOf(string? role, string? state)
    {
        if (state is not ("running" or "queued"))
        {
            return null;
        }

        return role switch
        {
            "plan-reviewer" => "review",
            "readback" => "readback",
            "implementer" => "implement",
            "verifier" => "verify",
            _ => null,
        };
    }

    /// <summary>Why the owner is needed (plan §6.2). <c>pool</c> is a wait, not a question, so it never
    /// puts a card in <c>needsYou</c>.</summary>
    private static string? WaitingFor(
        bool closed,
        string status,
        string? historyVerdict,
        string? verifyVerdict,
        EventData? progress,
        string? poolKind)
    {
        // Plan 0014 D1: a closed run waits for nothing, whatever its last status said.
        if (closed)
        {
            return null;
        }

        if (status == "AwaitingApproval")
        {
            return "approval";
        }

        if (status == "NeedsInput" || historyVerdict == "NEED_INPUT")
        {
            return "needInput";
        }

        if (verifyVerdict is "FAIL" or "Fail" or "Failed")
        {
            return "verifyFail";
        }

        if (progress?.Text("state") == "inbox")
        {
            return "manual";
        }

        return poolKind == EventKinds.PoolWaiting ? "pool" : null;
    }

    private static string? LaneOf(string status, string? waitingFor, DateTime lastAt, bool closed, DateTime now)
    {
        if (status is "VerifyFailed" or "Violation")
        {
            return "failed";
        }

        if (closed || status == "Verified")
        {
            return lastAt >= now - DoneWindow ? "done" : null;
        }

        if (waitingFor is "approval" or "manual" or "needInput" or "verifyFail"
            && lastAt >= now - NeedsYouWindow)
        {
            return "needsYou";
        }

        return lastAt >= now - RunningWindow ? "running" : null;
    }

    /// <summary>One run's events. <see cref="Branch"/> is the first one that names a branch: the run does
    /// not have one while it plans (§6.3.3 keeps reading the branch).</summary>
    private sealed class RunInstance
    {
        public List<RunEventEntity> Events { get; } = [];

        public DateTime StartedAt => Events.Count == 0 ? DateTime.MinValue : Events[0].At;

        public string? Branch =>
            Events.Select(item => item.Branch).FirstOrDefault(branch => !string.IsNullOrEmpty(branch));

        public RunEntity? Run { get; set; }

        public void Add(RunEventEntity item) => Events.Add(item);
    }

    private sealed record Card(BoardCardDto Dto, string? Lane, DateTime LastAt);
}
