using Orchestra.Api.Modules.Import;
using Orchestra.Api.Modules.Import.Tasks;
using Orchestra.Api.Modules.Runs.Entities;
using Orchestra.Api.Tests.Fixtures;

namespace Orchestra.Api.Tests.Import;

public sealed class TaskJsonReaderTests
{
    private static readonly SourceClock Clock = SourceClock.From("Asia/Tehran");

    private static TaskSnapshot Read(string relative)
    {
        var path = Path.Combine(FixtureFiles.RunsRoot, relative);

        return TaskJsonReader.Read(File.ReadAllText(path), relative, Clock).Snapshot!;
    }

    [Fact]
    public void The_open_run_keeps_its_fields_and_plan()
    {
        var task = Read("T-DEMO-002/task.json");

        task.TaskId.Should().Be("T-DEMO-002");
        task.Status.Should().Be("Implementing");
        task.Branch.Should().Be("plan-0102-open");
        task.PlanNumber.Should().Be("0102");
        task.PlanTitle.Should().Be("The open run");
        task.Round.Should().Be(2);
        task.CreatedAt.Should().Be(new DateTime(2026, 11, 16, 11, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void The_history_carries_both_rounds_of_each_stage()
    {
        var task = Read("T-DEMO-002/task.json");

        task.History.Should().HaveCount(4);
        task.History[0].Stage.Should().Be(StageKind.Review);
        task.History[0].Verdict.Should().Be("FINDINGS");
        task.History[1].Round.Should().Be(2);
        task.History[2].Stage.Should().Be(StageKind.ReadBack);
    }

    [Fact]
    public void Phases_and_verify_are_kept()
    {
        var task = Read("T-DEMO-002/task.json");

        task.Phases.Should().HaveCount(2);
        task.Phases[1].Phase.Should().Be(2);
        task.Phases[1].OutsidePlan.Should().Be(1);

        task.Verify.Should().NotBeNull();
        task.Verify!.Verdict.Should().Be("FAIL");
        task.Verify.GatesGreen.Should().BeTrue();
        task.Verify.ModelVerdict.Should().Be("FAIL");
    }

    [Fact]
    public void A_planning_run_reads_nulls_and_an_empty_branch()
    {
        var task = Read("T-DEMO-003/task.json");

        task.Status.Should().Be("Planning");
        task.Branch.Should().BeEmpty();
        task.Review.Should().BeNull();
        task.Implement.Should().BeNull();
        task.Verify.Should().BeNull();
        task.Phases.Should().BeEmpty();
        task.History.Should().BeEmpty();
        task.PlanTitle.Should().Be("Nothing yet");
    }

    private static TaskSnapshot ReadRealShape()
    {
        return TaskJsonReader
            .Read(FixtureFiles.Text("task.real-shape.json"), "task.real-shape.json", Clock)
            .Snapshot!;
    }

    [Fact]
    public void The_engine_history_reads_event_and_data_and_skips_other_events()
    {
        var task = ReadRealShape();

        task.History.Should().HaveCount(4);
        task.History.Select(row => row.Stage).Should().Equal(
            StageKind.Review,
            StageKind.Review,
            StageKind.Implement,
            StageKind.Verify);

        task.History[0].Round.Should().Be(1);
        task.History[0].Verdict.Should().Be("FINDINGS");
        task.History[0].Adapter.Should().Be("opencode");
        task.History[0].Model.Should().Be("opencode-go/demo-reviewer");

        task.History[1].Round.Should().Be(2);
        task.History[1].Verdict.Should().Be("PASS");

        task.History[2].Phase.Should().Be(1);
        task.History[2].Verdict.Should().Be("PASS");
        task.History[2].Model.Should().Be("opencode-go/demo-coder");
    }

    [Fact]
    public void A_verdict_word_in_the_model_field_is_no_model()
    {
        var verify = ReadRealShape().History.Single(row => row.Stage == StageKind.Verify);

        verify.Model.Should().BeNull();
        verify.Adapter.Should().BeNull();
        verify.Verdict.Should().Be("PASS");
    }

    [Fact]
    public void A_phase_record_reads_its_text_phase_and_counts_its_file_lists()
    {
        var phase = ReadRealShape().Phases.Should().ContainSingle().Subject;

        phase.Phase.Should().Be(1);
        phase.Changed.Should().Be(3);
        phase.OutsidePlan.Should().Be(1);
        phase.Violations.Should().Be(0);
        phase.Model.Should().Be("opencode-go/demo-coder");
    }

    [Fact]
    public void Bad_json_is_one_error_naming_the_file()
    {
        var result = TaskJsonReader.Read("{ not json", "T-DEMO-404/task.json", Clock);

        result.Snapshot.Should().BeNull();
        result.Error.Should().StartWith("T-DEMO-404/task.json");
    }
}
