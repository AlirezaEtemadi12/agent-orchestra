using Orchestra.Api.Modules.Events;
using Orchestra.Api.Modules.Import;
using Orchestra.Api.Modules.Import.Archive;
using Orchestra.Api.Modules.Import.Ledger;
using Orchestra.Api.Modules.Import.Tasks;
using Orchestra.Api.Modules.Runs.Entities;
using Orchestra.Api.Tests.Fixtures;

namespace Orchestra.Api.Tests.Import;

public sealed class RunAssemblerTests
{
    private static readonly SourceClock Clock = SourceClock.From("Asia/Tehran");

    private static IReadOnlyList<RunEntity> Build()
    {
        var blocks = LedgerParser.Parse(FixtureFiles.LedgerLifecycle, "_ledger.md").Blocks;

        var tasks = new[] { "T-DEMO-002/task.json", "T-DEMO-003/task.json" }
            .Select(relative => TaskJsonReader.Read(
                File.ReadAllText(Path.Combine(FixtureFiles.RunsRoot, relative)),
                relative,
                Clock).Snapshot!)
            .ToList();

        var archives = new[] { "T-DEMO-001.json", "T-DEMO-009.json" }
            .Select(name => ArchiveReader.Read(
                File.ReadAllText(Path.Combine(FixtureFiles.RunsRoot, "_archive", name)),
                $"_archive/{name}",
                Clock).Snapshot!)
            .ToList();

        return RunAssembler.Build("demo", blocks, tasks, archives, [], Clock);
    }

    [Fact]
    public void A_reused_task_id_on_a_new_branch_is_a_new_run()
    {
        var runs = Build();

        runs.Select(run => run.RunKey).Should().Contain(["T-DEMO-001.1", "T-DEMO-001.2"]);
        runs.Single(run => run.RunKey == "T-DEMO-001.1").Branch.Should().Be("plan-0100-lifecycle");
        runs.Single(run => run.RunKey == "T-DEMO-001.2").Branch.Should().Be("plan-0101-reused");
    }

    [Fact]
    public void A_later_block_replaces_the_usage_instead_of_adding_to_it()
    {
        var run = Build().Single(item => item.RunKey == "T-DEMO-001.1");

        run.Sessions.Should().ContainSingle();
        run.CostMicros.Should().Be(30_000);
    }

    [Fact]
    public void A_second_close_on_the_same_branch_joins_the_run()
    {
        var runs = Build();
        var run = runs.Single(item => item.RunKey == "T-DEMO-001.2");

        runs.Count(item => item.TaskId == "T-DEMO-001").Should().Be(2);
        run.CostMicros.Should().Be(16_000);
        run.ClosedAt.Should().NotBeNull();
    }

    [Fact]
    public void An_open_task_merges_with_its_ledger_run_and_the_live_status_wins()
    {
        var run = Build().Single(item => item.RunKey == "T-DEMO-002.1");

        run.Source.Should().Be(RunSource.Both);
        run.Status.Should().Be("Implementing");
        run.Sessions.Should().HaveCount(1);
        run.Stages.Should().Contain(stage => stage.Stage == StageKind.Verify);
    }

    [Fact]
    public void A_task_without_a_ledger_run_is_a_live_run()
    {
        var run = Build().Single(item => item.RunKey == "T-DEMO-003.1");

        run.Source.Should().Be(RunSource.Live);
        run.Status.Should().Be("Planning");
    }

    [Fact]
    public void History_rows_are_not_final_except_the_last_of_each_stage()
    {
        var run = Build().Single(item => item.RunKey == "T-DEMO-003.1");

        run.Stages.Should().BeEmpty();
    }

    [Fact]
    public void The_archive_joins_the_run_with_its_branch_not_the_first_one()
    {
        var runs = Build();
        var second = runs.Single(item => item.RunKey == "T-DEMO-001.2");
        var first = runs.Single(item => item.RunKey == "T-DEMO-001.1");

        second.Texts.Should().HaveCount(4);
        first.Texts.Should().BeEmpty();
        second.Source.Should().Be(RunSource.Both);
    }

    [Fact]
    public void An_archive_without_a_ledger_block_is_a_run_of_its_own()
    {
        var run = Build().Single(item => item.RunKey == "T-DEMO-009.1");

        run.Source.Should().Be(RunSource.Archive);
        run.Texts.Should().HaveCount(2);
        run.ClosedAt.Should().NotBeNull();
    }

    [Fact]
    public void Run_keys_are_numbered_per_task_id_in_order()
    {
        var runs = Build();

        runs.Select(run => run.RunKey).Should().Equal(
            "T-DEMO-001.1",
            "T-DEMO-001.2",
            "T-DEMO-002.1",
            "T-DEMO-003.1",
            "T-DEMO-009.1");
    }

    [Fact]
    public void A_closed_block_without_a_branch_merges_with_its_archive()
    {
        var blocks = LedgerParser.Parse(Block("T-DEMO-030", "close", "2026-11-20 09:30", "-"), "_ledger.md").Blocks;
        var at = Clock.ToUtc(new DateTime(2026, 11, 20, 9, 30, 0, DateTimeKind.Unspecified));
        var archive = Archive("T-DEMO-030", null, createdAt: at.AddHours(-6), archivedAt: at.AddHours(1));

        var run = RunAssembler.Build("demo", blocks, [], [archive], [], Clock).Should().ContainSingle().Subject;

        run.Source.Should().Be(RunSource.Both);
        run.ClosedAt.Should().NotBeNull();
        run.TaskId.Should().Be("T-DEMO-030");
    }

    [Fact]
    public void A_run_starts_at_the_earliest_time_its_sources_give()
    {
        var blocks = LedgerParser.Parse(Block("T-DEMO-031", "close", "2026-11-20 09:30", "plan-0110"), "_ledger.md").Blocks;
        var at = Clock.ToUtc(new DateTime(2026, 11, 20, 9, 30, 0, DateTimeKind.Unspecified));
        var archive = Archive("T-DEMO-031", "plan-0110", createdAt: at.AddHours(-6), archivedAt: at.AddHours(1));

        var run = RunAssembler.Build("demo", blocks, [], [archive], [], Clock).Should().ContainSingle().Subject;

        run.CreatedAt.Should().Be(at.AddHours(-6));
    }

    [Fact]
    public void A_later_source_does_not_move_the_start()
    {
        var blocks = LedgerParser.Parse(Block("T-DEMO-032", "close", "2026-11-20 09:30", "plan-0111"), "_ledger.md").Blocks;
        var at = Clock.ToUtc(new DateTime(2026, 11, 20, 9, 30, 0, DateTimeKind.Unspecified));
        var archive = Archive("T-DEMO-032", "plan-0111", createdAt: at.AddHours(3), archivedAt: at.AddHours(4));

        var run = RunAssembler.Build("demo", blocks, [], [archive], [], Clock).Should().ContainSingle().Subject;

        run.CreatedAt.Should().Be(at);
    }

    [Fact]
    public void A_task_rows_time_is_the_readers_time_and_is_not_converted_again()
    {
        var zone = TimeZoneInfo.CreateCustomTimeZone(
            "test-plus-0330", TimeSpan.FromMinutes(210), "Test +03:30", "Test +03:30");
        var clock = new SourceClock(zone);

        const string json = """
            {
              "id": "T-CK-001",
              "status": "Implemented",
              "branch": "plan-0103-clock",
              "history": [
                { "event": "review", "round": 1, "verdict": "PASS", "at": "2026-11-16T14:40:00" }
              ]
            }
            """;

        var task = TaskJsonReader.Read(json, "T-CK-001/task.json", clock).Snapshot!;
        var row = RunAssembler.Build("demo", [], [task], [], [], clock)
            .Should().ContainSingle().Subject.Stages.Should().ContainSingle().Subject;

        row.At.Should().Be(task.History[0].At);
        row.At.Should().Be(new DateTime(2026, 11, 16, 11, 10, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void The_real_shape_gives_one_final_implement_row_from_the_phase_record()
    {
        var task = TaskJsonReader
            .Read(FixtureFiles.Text("task.real-shape.json"), "task.real-shape.json", Clock)
            .Snapshot!;

        var run = RunAssembler.Build("demo", [], [task], [], [], Clock).Should().ContainSingle().Subject;
        var implement = run.Stages.Where(row => row.Stage == StageKind.Implement).ToList();

        implement.Should().ContainSingle().Which.Phase.Should().Be(1);
        implement[0].IsFinal.Should().BeTrue();
        implement[0].Adapter.Should().Be("opencode");
        implement[0].Model.Should().Be("opencode-go/demo-coder");
        implement[0].Changed.Should().Be(3);
        implement[0].OutsidePlan.Should().Be(1);

        run.Stages.Should().NotContain(row => row.Stage == StageKind.Implement && row.Phase == null);
        run.Stages.Should().NotContain(row => row.Model == string.Empty);
    }

    [Theory]
    [InlineData("Planning")]
    [InlineData("Reviewing")]
    [InlineData("NeedsInput")]
    [InlineData("AwaitingApproval")]
    [InlineData("Approved")]
    [InlineData("DryRun")]
    [InlineData("Implementing")]
    [InlineData("Implemented")]
    public void A_closed_run_with_an_open_status_reads_Closed(string status)
    {
        ClosedRun(status).Should().ContainSingle().Which.Status.Should().Be("Closed");
    }

    [Theory]
    [InlineData("Verified")]
    [InlineData("DoneByHand")]
    [InlineData("VerifyFailed")]
    [InlineData("Violation")]
    public void A_closed_run_keeps_its_outcome_status(string status)
    {
        ClosedRun(status).Should().ContainSingle().Which.Status.Should().Be(status);
    }

    [Fact]
    public void An_open_run_keeps_its_status()
    {
        RunAssembler.Build("demo", [], [StatusTask("Approved")], [], [], Clock)
            .Should().ContainSingle().Which.Status.Should().Be("Approved");
    }

    private static IReadOnlyList<RunEntity> ClosedRun(string status)
    {
        var task = StatusTask(status);
        var closed = new RunEventEntity
        {
            Id = Guid.NewGuid(),
            ProjectId = "demo",
            TaskId = task.TaskId!,
            Branch = task.Branch,
            At = new DateTime(2026, 11, 20, 7, 0, 0, DateTimeKind.Utc),
            Seq = 2,
            Kind = EventKinds.RunClosed,
            DataJson = "{}",
            ReceivedAt = new DateTime(2026, 11, 20, 7, 0, 0, DateTimeKind.Utc),
        };

        return RunAssembler.Build("demo", [], [task], [], [closed], Clock);
    }

    private static TaskSnapshot StatusTask(string status)
    {
        return new TaskSnapshot
        {
            File = "T-CL-001/task.json",
            TaskId = "T-CL-001",
            Repo = "Api",
            Status = status,
            Branch = "plan-0104-closed",
            CreatedAt = new DateTime(2026, 11, 20, 6, 0, 0, DateTimeKind.Utc),
        };
    }

    private static string Block(string taskId, string kind, string localTime, string branch)
    {
        return string.Join('\n', [
            $"## {localTime} - {taskId} - {kind}",
            string.Empty,
            $"repo Agent | status Verified | plan v1 | branch {branch}",
            string.Empty,
        ]);
    }

    private static ArchiveSnapshot Archive(string taskId, string? branch, DateTime createdAt, DateTime archivedAt)
    {
        return new ArchiveSnapshot
        {
            File = $"_archive/{taskId}.json",
            TaskId = taskId,
            Schema = 2,
            ArchivedAt = archivedAt,
            Task = new TaskSnapshot
            {
                File = $"_archive/{taskId}/task.json",
                TaskId = taskId,
                Branch = branch,
                Status = "Verified",
                CreatedAt = createdAt,
                UpdatedAt = archivedAt,
            },
        };
    }
}
