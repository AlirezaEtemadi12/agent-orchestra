using Orchestra.Api.Modules.Events;
using Orchestra.Api.Modules.Import.Archive;
using Orchestra.Api.Modules.Import.Ledger;
using Orchestra.Api.Modules.Import.Tasks;
using Orchestra.Api.Modules.Runs;
using Orchestra.Api.Modules.Runs.Entities;

namespace Orchestra.Api.Modules.Import;

/// <summary>Implements data-model § "How a run is identified", steps 1–5, and step 4a for archives.</summary>
public static class RunAssembler
{
    public static IReadOnlyList<RunEntity> Build(
        string projectId,
        IReadOnlyList<LedgerBlock> blocks,
        IReadOnlyList<TaskSnapshot> liveTasks,
        IReadOnlyList<ArchiveSnapshot> archives,
        IReadOnlyList<RunEventEntity> events,
        SourceClock clock)
    {
        var runs = BuildLedgerRuns(projectId, blocks, clock);

        // Plan 0021 D7: the rows an event made, with its (At, Seq), so the fold can order them.
        var fromEvents = new Dictionary<StageResultEntity, (DateTime At, long Seq)>();

        MergeLiveRuns(runs, projectId, liveTasks);
        MergeArchives(runs, projectId, archives);
        MergeEvents(runs, projectId, events, fromEvents);

        foreach (var run in runs)
        {
            Fold(run, fromEvents);
            SettleClosedStatus(run);
        }

        NumberRunKeys(runs);

        return runs;
    }

    private static List<RunEntity> BuildLedgerRuns(
        string projectId,
        IReadOnlyList<LedgerBlock> blocks,
        SourceClock clock)
    {
        var runs = new List<RunEntity>();
        var byTask = new Dictionary<string, List<LedgerBlock>>(StringComparer.Ordinal);

        foreach (var block in blocks)
        {
            if (!byTask.TryGetValue(block.TaskId, out var list))
            {
                list = [];
                byTask[block.TaskId] = list;
            }

            list.Add(block);
        }

        foreach (var (taskId, taskBlocks) in byTask)
        {
            List<LedgerBlock>? current = null;
            var branch = string.Empty;

            foreach (var block in taskBlocks)
            {
                if (current is null)
                {
                    current = [];
                    runs.Add(NewRun(projectId, taskId, RunSource.Ledger));
                    branch = block.Branch ?? string.Empty;
                }
                else if (current.Exists(candidate => candidate.IsClose)
                    && !string.Equals(branch, block.Branch ?? string.Empty, StringComparison.Ordinal))
                {
                    current = [];
                    runs.Add(NewRun(projectId, taskId, RunSource.Ledger));
                    branch = block.Branch ?? string.Empty;
                }

                current.Add(block);

                if (block.IsClose)
                {
                    branch = block.Branch ?? branch;
                }

                ApplyLedgerBlock(runs[^1], block, clock);
            }
        }

        return runs;
    }

    private static void ApplyLedgerBlock(RunEntity run, LedgerBlock block, SourceClock clock)
    {
        var at = clock.ToUtc(Reinterpret(block.LocalTime));

        run.Source = RunSource.Ledger;
        run.SourceRef = block.File;
        run.Status = block.Status ?? run.Status;
        run.Repo = block.Repo ?? run.Repo;
        run.Branch = block.Branch ?? run.Branch;
        run.PlanVersion = block.PlanVersion ?? run.PlanVersion;
        run.CreatedAt = run.CreatedAt == default ? at : run.CreatedAt;
        run.UpdatedAt = at;
        run.ClosedAt = block.IsClose ? at : run.ClosedAt;
        run.CostMicros = block.TotalCostMicros ?? run.CostMicros;
        run.Rounds = block.Stages.Where(stage => stage.Stage == StageKind.Review).Max(stage => stage.Round) ?? run.Rounds;

        var (number, title) = PlanName.From(null, run.Branch, run.TaskId);
        run.PlanNumber = number ?? run.PlanNumber;
        run.PlanTitle = title ?? run.PlanTitle;

        // A later block replaces the snapshot: stages and usage are never summed across blocks.
        run.Stages.Clear();
        run.Sessions.Clear();
        run.StageUsage.Clear();

        foreach (var row in block.Stages)
        {
            run.Stages.Add(new StageResultEntity
            {
                Id = Guid.NewGuid(),
                Stage = row.Stage,
                Round = row.Round,
                Phase = row.Phase,
                Adapter = row.Adapter,
                Model = row.Model,
                Verdict = row.Verdict,
                Blockers = row.Blockers,
                Should = row.Should,
                Nits = row.Nits,
                Changed = row.Changed,
                OutsidePlan = row.OutsidePlan,
                Violations = row.Violations,
                GatesGreen = row.GatesGreen,
                GatesNote = row.GatesNote,
                ModelVerdict = row.ModelVerdict,
                IsFinal = true,
                At = at,
            });
        }

        foreach (var session in block.Sessions)
        {
            session.RunId = run.Id;
            run.Sessions.Add(session);
        }

        foreach (var usage in block.StageUsage)
        {
            usage.RunId = run.Id;
            run.StageUsage.Add(usage);
        }
    }

    private static RunEntity NewRun(string projectId, string taskId, RunSource source)
    {
        return new RunEntity
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            TaskId = taskId,
            Source = source,
        };
    }

    private static void MergeLiveRuns(
        List<RunEntity> runs,
        string projectId,
        IReadOnlyList<TaskSnapshot> liveTasks)
    {
        foreach (var task in liveTasks)
        {
            var taskId = task.TaskId ?? Path.GetFileName(Path.GetDirectoryName(task.File));

            if (string.IsNullOrEmpty(taskId))
            {
                continue;
            }

            var branch = task.Branch ?? string.Empty;

            var target = runs.LastOrDefault(run =>
                run.TaskId == taskId
                && run.ClosedAt is null
                && (string.IsNullOrEmpty(branch)
                    || string.IsNullOrEmpty(run.Branch)
                    || string.Equals(run.Branch, branch, StringComparison.Ordinal)));

            if (target is null)
            {
                target = NewRun(projectId, taskId, RunSource.Live);
                runs.Add(target);
            }
            else
            {
                target.Source = RunSource.Both;
            }

            target.SourceRef = task.File;
            target.Status = task.Status ?? target.Status;
            target.Repo = task.Repo ?? target.Repo;
            target.Task ??= task.Task;
            target.Branch = string.IsNullOrEmpty(task.Branch) ? target.Branch : task.Branch;
            target.Rounds ??= task.Round;
            target.PlanVersion ??= task.PlanVersion;
            target.PlanNumber ??= task.PlanNumber;
            target.PlanTitle ??= task.PlanTitle;
            target.EffectiveConfigJson ??= task.EffectiveConfig;

            var created = task.CreatedAt ?? target.CreatedAt;
            var updated = task.UpdatedAt ?? target.UpdatedAt;

            // Plan 0015 D15: a run starts at the earliest time any source gives.
            target.CreatedAt = Earlier(target.CreatedAt, created);
            target.UpdatedAt = updated ?? target.UpdatedAt;

            var (number, title) = PlanName.From(task.Task, task.Branch, target.TaskId);
            target.PlanNumber ??= number;
            target.PlanTitle ??= title;

            AddTaskStages(target, task);
        }
    }

    private static void MergeArchives(
        List<RunEntity> runs,
        string projectId,
        IReadOnlyList<ArchiveSnapshot> archives)
    {
        foreach (var archive in archives)
        {
            var branch = archive.Task.Branch ?? string.Empty;

            var target = runs
                .Where(run => run.TaskId == archive.TaskId && run.ClosedAt is not null)
                .Where(run => string.Equals(run.Branch ?? string.Empty, branch, StringComparison.Ordinal))
                .OrderBy(run => Math.Abs((run.ClosedAt!.Value - archive.ArchivedAt).TotalSeconds))
                .FirstOrDefault();

            if (target is null)
            {
                target = NewRun(projectId, archive.TaskId, RunSource.Archive);
                target.Status = archive.Task.Status ?? string.Empty;
                target.CreatedAt = archive.Task.CreatedAt ?? archive.ArchivedAt;
                runs.Add(target);
            }
            else
            {
                target.Source = RunSource.Both;

                // Plan 0015 D15: the archive may know an earlier start than the ledger's first block.
                target.CreatedAt = Earlier(target.CreatedAt, archive.Task.CreatedAt);
            }

            target.SourceRef = archive.File;
            target.Status = archive.Task.Status ?? target.Status;
            target.Repo = archive.Task.Repo ?? target.Repo;
            target.Task ??= archive.Task.Task;
            target.Branch = string.IsNullOrEmpty(archive.Task.Branch) ? target.Branch : archive.Task.Branch;
            target.ClosedAt ??= archive.ArchivedAt;
            target.UpdatedAt = archive.Task.UpdatedAt ?? target.UpdatedAt ?? archive.ArchivedAt;
            target.Rounds ??= archive.Task.Round;
            target.PlanVersion ??= archive.Task.PlanVersion;
            target.PlanNumber ??= archive.Task.PlanNumber;
            target.PlanTitle ??= archive.Task.PlanTitle;
            target.EffectiveConfigJson = archive.EffectiveConfig ?? target.EffectiveConfigJson;

            var (number, title) = PlanName.From(archive.Task.Task, archive.Task.Branch, target.TaskId);
            target.PlanNumber ??= number;
            target.PlanTitle ??= title;

            AddTaskStages(target, archive.Task);

            foreach (var text in archive.Texts)
            {
                text.RunId = target.Id;
                target.Texts.Add(text);
            }
        }
    }

    /// <summary>Plan 0004 §6.3 and D7: events fill in what no file carries — every review round's counts
    /// and the status the engine last wrote — and a task only events know about becomes a run with
    /// <see cref="RunSource.Events"/>. Events are read, never written back and never deleted.</summary>
    private static void MergeEvents(
        List<RunEntity> runs,
        string projectId,
        IReadOnlyList<RunEventEntity> events,
        Dictionary<StageResultEntity, (DateTime At, long Seq)> fromEvents)
    {
        var ordered = events
            .OrderBy(item => item.At)
            .ThenBy(item => item.Seq)
            .ThenBy(item => item.ReceivedAt);

        foreach (var group in ordered.GroupBy(item => (item.TaskId, Branch: item.Branch ?? string.Empty)))
        {
            var branch = group.Key.Branch;

            var run = runs.LastOrDefault(candidate =>
                candidate.TaskId == group.Key.TaskId
                && (branch.Length == 0
                    || string.IsNullOrEmpty(candidate.Branch)
                    || string.Equals(candidate.Branch, branch, StringComparison.Ordinal)));

            // Plan 0015 D12: `run.ps1 health` takes pool slots under the id `health`. Those events are not
            // a run unless a file already made one, so no `health.1` row appears. As narrowed at
            // implementation, only a slot taken or handed back counts; a `pool.waiting` alone stays a run.
            if (run is null && group.All(item => EventKinds.IsPool(item.Kind)) && group.Any(item => EventKinds.IsPoolSlot(item.Kind)))
            {
                continue;
            }

            if (run is null)
            {
                run = NewRun(projectId, group.Key.TaskId, RunSource.Events);
                run.Branch = branch.Length == 0 ? null : branch;
                runs.Add(run);
            }

            foreach (var item in group)
            {
                ApplyEvent(run, item, fromEvents);
            }

            var (number, title) = PlanName.From(run.Task, run.Branch, run.TaskId);

            run.PlanNumber ??= number;
            run.PlanTitle ??= title;
        }
    }

    private static void ApplyEvent(
        RunEntity run,
        RunEventEntity item,
        Dictionary<StageResultEntity, (DateTime At, long Seq)> fromEvents)
    {
        var data = EventData.Read(item.DataJson);
        var previous = run.UpdatedAt;

        // Plan 0015 D15: an event can be earlier than the file that created the run.
        run.CreatedAt = Earlier(run.CreatedAt, item.At);

        if (previous is null || item.At >= previous)
        {
            run.UpdatedAt = item.At;
        }

        switch (item.Kind)
        {
            case EventKinds.RunCreated:
                run.Repo = data.Text("repo") ?? run.Repo;
                run.Task = data.Text("task") ?? run.Task;

                if (run.Status.Length == 0)
                {
                    run.Status = data.Text("status") ?? run.Status;
                }

                break;

            case EventKinds.Status:
                if (previous is null || item.At >= previous)
                {
                    run.Status = data.Text("to") ?? run.Status;
                }

                break;

            case EventKinds.History:
                AddEventStage(run, item, data, fromEvents);
                break;

            case EventKinds.RunClosed:
                run.ClosedAt ??= item.At;
                break;
        }
    }

    private static void AddEventStage(
        RunEntity run,
        RunEventEntity item,
        EventData data,
        Dictionary<StageResultEntity, (DateTime At, long Seq)> fromEvents)
    {
        var stage = data.Text("event") switch
        {
            "review" => StageKind.Review,
            "readback" => StageKind.ReadBack,
            "implement" => StageKind.Implement,
            "verify" => StageKind.Verify,
            _ => (StageKind?)null,
        };

        if (stage is null)
        {
            return;
        }

        var round = data.Int("round");
        var phase = data.Int("phase");

        // Plan 0021 D5: an old verify event carried the verdict in `model`; a verdict word is no model.
        var (adapter, model) = ModelName.Split(data.Text("model"));
        var hasModel = model.Length > 0 && !ModelName.IsVerdictWord(model);

        // Plan 0021 D7: the event's row is kept and folds with its file row later, so the file's model
        // survives; no row is removed here.
        var row = new StageResultEntity
        {
            Id = Guid.NewGuid(),
            RunId = run.Id,
            Stage = stage.Value,
            Round = round,
            Phase = phase,
            Adapter = hasModel ? adapter : null,
            Model = hasModel ? model : null,
            Verdict = data.Text("verdict"),
            Blockers = data.Int("blockers"),
            Should = data.Int("should"),
            Nits = data.Int("nits"),
            Changed = data.Int("changed"),
            OutsidePlan = data.Int("outsidePlan"),
            Violations = data.Int("violations"),
            GatesGreen = data.Bool("gates"),
            ModelVerdict = data.Text("modelVerdict"),
            IsFinal = false,
            At = item.At,
        };

        run.Stages.Add(row);
        fromEvents[row] = (item.At, item.Seq);

        if (stage == StageKind.Review
            && round is { } reviewed
            && (run.Rounds is null || reviewed > run.Rounds))
        {
            run.Rounds = reviewed;
        }
    }

    private static void AddTaskStages(RunEntity run, TaskSnapshot task)
    {
        var lastPerStage = task.History
            .GroupBy(row => row.Stage)
            .ToDictionary(group => group.Key, group => group.Last());

        // Plan 0021 D14: the phases record is that phase's outcome - its model and file counts - so the
        // matching history row adds nothing.
        var namedPhases = task.Phases
            .Where(phase => phase.Phase is not null)
            .Select(phase => phase.Phase!.Value)
            .ToHashSet();

        foreach (var row in task.History)
        {
            if (row.Stage == StageKind.Implement && row.Phase is { } named && namedPhases.Contains(named))
            {
                continue;
            }

            if (HasRow(run, row.Stage, row.Phase, row.Round))
            {
                continue;
            }

            run.Stages.Add(ToEntity(run, row, isFinal: ReferenceEquals(lastPerStage[row.Stage], row)));
        }

        foreach (var phase in task.Phases)
        {
            if (!HasRow(run, StageKind.Implement, phase.Phase, null))
            {
                run.Stages.Add(ToEntity(run, phase, isFinal: true));
            }
        }

        if (task.Verify is not null && !HasRow(run, StageKind.Verify, null, null))
        {
            run.Stages.Add(ToEntity(run, task.Verify, isFinal: true));
        }
    }

    private static bool HasRow(RunEntity run, StageKind stage, int? phase, int? round)
    {
        return run.Stages.Any(row =>
            row.Stage == stage
            && (round is null || row.Round == round)
            && (phase is null || row.Phase == phase));
    }

    private static StageResultEntity ToEntity(RunEntity run, StageSnapshot stage, bool isFinal)
    {
        // Plan 0021 D5: no stored row carries Model == "".
        var hasModel = !string.IsNullOrEmpty(stage.Model);

        return new StageResultEntity
        {
            Id = Guid.NewGuid(),
            RunId = run.Id,
            Stage = stage.Stage,
            Round = stage.Round,
            Phase = stage.Phase,
            Adapter = hasModel ? stage.Adapter : null,
            Model = hasModel ? stage.Model : null,
            Verdict = stage.Verdict,
            Blockers = stage.Blockers,
            Should = stage.Should,
            Nits = stage.Nits,
            Changed = stage.Changed,
            OutsidePlan = stage.OutsidePlan,
            Violations = stage.Violations,
            GatesGreen = stage.GatesGreen,
            GatesNote = stage.GatesNote,
            ModelVerdict = stage.ModelVerdict,
            IsFinal = isFinal,
            // Plan 0021 D4: the reader already returns UTC; converting again shifted every row.
            At = stage.At is null ? null : DateTime.SpecifyKind(stage.At.Value, DateTimeKind.Utc),
        };
    }

    /// <summary>Plan 0021 D7: one row per attempt. In each (stage, round, phase) group that has an event
    /// row, the file rows fold into the last event row (the event's time stays, its gaps are filled from
    /// the newest file row first) and are removed; earlier event rows stay as history. A group with no
    /// event row keeps the time its file gave.</summary>
    private static void Fold(
        RunEntity run,
        Dictionary<StageResultEntity, (DateTime At, long Seq)> fromEvents)
    {
        if (fromEvents.Count == 0)
        {
            return;
        }

        var folded = new List<StageResultEntity>();

        foreach (var group in run.Stages.GroupBy(row => (row.Stage, row.Round, row.Phase)))
        {
            var events = group
                .Where(fromEvents.ContainsKey)
                .OrderBy(row => fromEvents[row].At)
                .ThenBy(row => fromEvents[row].Seq)
                .ToList();

            if (events.Count == 0)
            {
                folded.AddRange(group);
                continue;
            }

            var target = events[^1];
            var files = group
                .Where(row => !fromEvents.ContainsKey(row))
                .OrderByDescending(row => row.At ?? DateTime.MinValue)
                .ToList();

            if (files.Exists(row => row.IsFinal))
            {
                target.IsFinal = true;
            }

            foreach (var file in files)
            {
                Fill(target, file);
            }

            folded.AddRange(events);
        }

        run.Stages.Clear();
        run.Stages.AddRange(folded);
    }

    /// <summary>Gives the target every field it lacks; an empty text counts as missing.</summary>
    private static void Fill(StageResultEntity target, StageResultEntity source)
    {
        target.Adapter = Missing(target.Adapter) ? source.Adapter : target.Adapter;
        target.Model = Missing(target.Model) ? source.Model : target.Model;
        target.Verdict = Missing(target.Verdict) ? source.Verdict : target.Verdict;
        target.Blockers ??= source.Blockers;
        target.Should ??= source.Should;
        target.Nits ??= source.Nits;
        target.Changed ??= source.Changed;
        target.OutsidePlan ??= source.OutsidePlan;
        target.Violations ??= source.Violations;
        target.GatesGreen ??= source.GatesGreen;
        target.GatesNote = Missing(target.GatesNote) ? source.GatesNote : target.GatesNote;
        target.ModelVerdict = Missing(target.ModelVerdict) ? source.ModelVerdict : target.ModelVerdict;
    }

    private static bool Missing(string? text)
    {
        return string.IsNullOrEmpty(text);
    }

    /// <summary>Plan 0021 D10: a run that closed while its status still read open says Closed.</summary>
    private static void SettleClosedStatus(RunEntity run)
    {
        if (run.ClosedAt is not null && RunStatus.IsOpen(run.Status))
        {
            run.Status = RunStatus.Closed;
        }
    }

    private static void NumberRunKeys(List<RunEntity> runs)
    {
        var counters = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var run in runs)
        {
            counters[run.TaskId] = counters.GetValueOrDefault(run.TaskId) + 1;
            run.RunKey = $"{run.TaskId}.{counters[run.TaskId]}";
        }
    }

    private static DateTime Reinterpret(DateTime local)
    {
        return DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
    }

    /// <summary>Plan 0015 D15: the earlier of what the run already has and what a source says.</summary>
    private static DateTime Earlier(DateTime current, DateTime? source)
    {
        if (source is null || source.Value == default)
        {
            return current;
        }

        return current == default || source.Value < current ? source.Value : current;
    }
}
