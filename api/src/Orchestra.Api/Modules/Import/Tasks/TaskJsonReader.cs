using System.Text.Json;
using Orchestra.Api.Modules.Runs.Entities;
using static Orchestra.Api.Modules.Import.Tasks.JsonFields;

namespace Orchestra.Api.Modules.Import.Tasks;

public static class TaskJsonReader
{
    public static TaskSnapshotResult Read(string json, string file, SourceClock clock)
    {
        JsonDocument document;

        try
        {
            document = JsonDocument.Parse(json, new JsonDocumentOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip,
            });
        }
        catch (JsonException exception)
        {
            return new TaskSnapshotResult(null, $"{file}: {exception.Message}");
        }

        using (document)
        {
            return new TaskSnapshotResult(Map(document.RootElement, file, clock), null);
        }
    }

    internal static TaskSnapshot Map(JsonElement root, string file, SourceClock clock)
    {
        var snapshot = new TaskSnapshot
        {
            File = file,
            TaskId = Text(root, "id"),
            Repo = Text(root, "repo"),
            Task = Text(root, "task"),
            Status = Text(root, "status"),
            Branch = Text(root, "branch"),
            Round = Number(Property(root, "round")),
        };

        snapshot.CreatedAt = Convert(clock, Text(root, "createdAt"));
        snapshot.UpdatedAt = Convert(clock, Text(root, "updatedAt"));

        var plan = Property(root, "plan");

        if (plan is { ValueKind: JsonValueKind.String })
        {
            snapshot.PlanTitle = plan.Value.GetString();
        }
        else if (plan is { ValueKind: JsonValueKind.Object })
        {
            snapshot.PlanVersion = Number(Property(plan, "version"));
            snapshot.PlanNumber = Text(plan, "number");
            snapshot.PlanTitle = Text(plan, "title");
        }

        snapshot.Review = Stage(Property(root, "review"), StageKind.Review, null, clock);
        snapshot.ReadBack = Stage(Property(root, "readback") ?? Property(root, "readBack"), StageKind.ReadBack, null, clock);
        snapshot.Implement = Stage(Property(root, "implement"), StageKind.Implement, null, clock);
        snapshot.Verify = Stage(Property(root, "verify"), StageKind.Verify, null, clock);

        if (Property(root, "phases") is { ValueKind: JsonValueKind.Array } phases)
        {
            foreach (var phase in phases.EnumerateArray())
            {
                var stage = Stage(phase, StageKind.Implement, Number(Property(phase, "phase")), clock);

                if (stage is not null)
                {
                    snapshot.Phases.Add(stage);
                }
            }
        }

        if (Property(root, "history") is { ValueKind: JsonValueKind.Array } history)
        {
            foreach (var entry in history.EnumerateArray())
            {
                // Plan 0021 D2: the engine writes { at, event, data }; the old flat shape is read too.
                var name = Text(entry, "event") ?? Text(entry, "stage") ?? Text(entry, "type");
                var kind = JsonFields.Stage(name);

                if (kind is null)
                {
                    continue;
                }

                var data = Property(entry, "data");
                JsonElement? source = data is { ValueKind: JsonValueKind.Object } ? data : entry;
                var stage = Stage(source, kind.Value, Number(Property(source, "phase")), clock, Property(entry, "at"));

                if (stage is not null)
                {
                    snapshot.History.Add(stage);
                }
            }
        }

        return snapshot;
    }

    private static DateTime? Convert(SourceClock clock, string? text)
    {
        return Utc(text, clock);
    }

    private static StageSnapshot? Stage(
        JsonElement? element,
        StageKind kind,
        int? phase,
        SourceClock clock,
        JsonElement? atElement = null)
    {
        if (element is not { ValueKind: JsonValueKind.Object })
        {
            return null;
        }

        // Plan 0021 D5: an empty text or a verdict word is no model, so no row carries Model == "".
        var (adapter, model) = ModelName.Split(Text(element, "model"));
        var hasModel = model.Length > 0 && !ModelName.IsVerdictWord(model);
        var at = Utc(atElement ?? Property(element, "at"), clock);

        return new StageSnapshot
        {
            Stage = kind,
            Round = Number(Property(element, "round")),
            Phase = phase,
            Adapter = hasModel ? adapter : null,
            Model = hasModel ? model : null,
            Verdict = Text(element, "verdict"),
            Blockers = Number(Property(element, "blockers") ?? Property(element, "blocker")),
            Should = Number(Property(element, "should")),
            Nits = Number(Property(element, "nits") ?? Property(element, "nit")),
            Changed = Number(Property(element, "changed")),
            OutsidePlan = Number(Property(element, "outsidePlan") ?? Property(element, "notInPlan")),
            Violations = Number(Property(element, "violations")),
            GatesGreen = Flag(Property(element, "gatesGreen")),
            GatesNote = Text(element, "gatesNote"),
            ModelVerdict = Text(element, "modelVerdict"),
            At = at,
        };
    }
}
