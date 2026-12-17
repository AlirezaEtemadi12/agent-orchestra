using Orchestra.Api.Modules.Events;
using Orchestra.Api.Modules.Runs.Entities;
using Orchestra.Api.Modules.Runs.Features.Board;

namespace Orchestra.Api.Tests.Runs;

public sealed class BoardTests : IDisposable
{
    private readonly LiveFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public async Task A_run_waiting_for_approval_is_in_needs_you()
    {
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Planning")), _fixture.Now.AddHours(-2));
        _fixture.AddEvent(EventKinds.Status, Data(("from", "Planning"), ("to", "AwaitingApproval")), _fixture.Now.AddMinutes(-30));

        var board = await BoardAsync();

        var card = board.Lanes.NeedsYou.Should().ContainSingle().Subject;
        card.WaitingFor.Should().Be("approval");
        card.Status.Should().Be("AwaitingApproval");
    }

    [Fact]
    public async Task A_failed_verify_is_its_own_lane()
    {
        _fixture.AddEvent(EventKinds.Status, Data(("to", "VerifyFailed")), _fixture.Now.AddMinutes(-10));

        var board = await BoardAsync();

        board.Lanes.Failed.Should().ContainSingle();
        board.Lanes.NeedsYou.Should().BeEmpty();
    }

    [Fact]
    public async Task A_verify_fail_followed_by_a_pass_leaves_needs_you()
    {
        _fixture.AddEvent(EventKinds.History, Data(("event", "verify"), ("verdict", "FAIL")), _fixture.Now.AddHours(-1));
        _fixture.AddEvent(EventKinds.History, Data(("event", "verify"), ("verdict", "PASS")), _fixture.Now.AddMinutes(-30), seq: 2);

        var board = await BoardAsync();

        board.Lanes.NeedsYou.Should().BeEmpty();
        board.Lanes.Running.Should().ContainSingle();
    }

    [Fact]
    public async Task A_run_without_an_event_for_a_day_is_in_no_lane()
    {
        _fixture.AddEvent(EventKinds.Status, Data(("to", "Implementing")), _fixture.Now.AddHours(-30));

        var board = await BoardAsync();

        board.Lanes.Running.Should().BeEmpty();
        board.Lanes.NeedsYou.Should().BeEmpty();
        board.Lanes.Done.Should().BeEmpty();
        board.Lanes.Failed.Should().BeEmpty();
    }

    [Fact]
    public async Task A_run_waiting_for_approval_longer_than_thirty_days_is_dropped()
    {
        _fixture.AddEvent(EventKinds.Status, Data(("to", "AwaitingApproval")), _fixture.Now.AddDays(-31));

        var board = await BoardAsync();

        board.Lanes.NeedsYou.Should().BeEmpty();
    }

    [Fact]
    public async Task An_unknown_status_word_runs_while_it_is_fresh_and_shows_as_written()
    {
        _fixture.AddEvent(EventKinds.Status, Data(("to", "SomethingNew")), _fixture.Now.AddMinutes(-5));

        var board = await BoardAsync();

        var card = board.Lanes.Running.Should().ContainSingle().Subject;
        card.Status.Should().Be("SomethingNew");
    }

    [Fact]
    public async Task A_closed_run_is_done()
    {
        _fixture.AddEvent(EventKinds.Status, Data(("to", "Verified")), _fixture.Now.AddHours(-3));
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "Verified")), _fixture.Now.AddHours(-2), seq: 2);

        var board = await BoardAsync();

        board.Lanes.Done.Should().ContainSingle();
        board.Lanes.Running.Should().BeEmpty();
    }

    [Fact]
    public async Task A_run_that_planned_without_a_branch_shows_as_one_card_on_its_branch()
    {
        _fixture.AddProject();
        _fixture.AddRun("T-LIVE-001", "alireza/violation-photos-ui", "AwaitingApproval", "T-LIVE-001.1", _fixture.Now.AddHours(-3));

        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Planning")), _fixture.Now.AddHours(-3), branch: null);
        _fixture.AddEvent(EventKinds.Status, Data(("from", "Planning"), ("to", "AwaitingApproval")), _fixture.Now.AddHours(-2), branch: null, seq: 2);
        _fixture.AddEvent(EventKinds.Progress, Data(("phase", "review")), _fixture.Now.AddMinutes(-1), branch: "alireza/violation-photos-ui", seq: 3);

        var board = await BoardAsync();

        board.Lanes.NeedsYou.Should().ContainSingle().Which.Status.Should().Be("AwaitingApproval");
        board.Lanes.Running.Should().BeEmpty();
        board.Lanes.Done.Should().BeEmpty();
    }

    [Fact]
    public async Task A_closed_run_and_a_new_run_with_the_same_id_are_two_cards()
    {
        _fixture.AddProject();
        var closed = _fixture.AddRun("T-LIVE-001", "alireza/old", "Verified", "T-LIVE-001.1", _fixture.Now.AddHours(-6));
        closed.ClosedAt = _fixture.Now.AddHours(-5);
        _fixture.Database.SaveChanges();
        _fixture.AddRun("T-LIVE-001", "alireza/old", "Reviewing", "T-LIVE-001.2", _fixture.Now.AddHours(-1));

        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Approved")), _fixture.Now.AddHours(-6), branch: null, seq: 1);
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "Verified")), _fixture.Now.AddHours(-5), branch: null, seq: 2);
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Reviewing")), _fixture.Now.AddHours(-1), branch: null, seq: 3);

        var board = await BoardAsync();

        board.Lanes.Done.Should().ContainSingle().Which.RunKey.Should().Be("T-LIVE-001.1");
        board.Lanes.Running.Should().ContainSingle().Which.RunKey.Should().Be("T-LIVE-001.2");
    }

    [Fact]
    public async Task A_close_from_before_the_instances_run_created_does_not_close_it()
    {
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "Verified")), _fixture.Now.AddHours(-3), branch: null);
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Implemented")), _fixture.Now.AddHours(-1), branch: null, seq: 2);

        var board = await BoardAsync();

        board.Lanes.Done.Should().BeEmpty();
        board.Lanes.Running.Should().ContainSingle().Which.Status.Should().Be("Implemented");
    }

    [Fact]
    public async Task The_card_takes_its_plan_and_key_from_the_imported_run()
    {
        _fixture.AddProject();
        _fixture.AddRun(
            "T-LIVE-001",
            "plan-0159-live",
            "Reviewing",
            "T-LIVE-001.1",
            _fixture.Now.AddHours(-2),
            planNumber: "0159",
            planTitle: "The live plan");

        _fixture.AddEvent(EventKinds.Progress, Data(("phase", "review"), ("model", "opencode:glm-5.3"), ("lastLine", "reading src")), _fixture.Now.AddMinutes(-1));

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;
        card.RunKey.Should().Be("T-LIVE-001.1");
        card.PlanNumber.Should().Be("0159");
        card.PlanTitle.Should().Be("The live plan");
        card.Stage.Should().Be("review");
        card.Model.Should().Be("opencode:glm-5.3");
        card.LastLine.Should().Be("reading src");
    }

    [Fact]
    public async Task A_review_in_flight_reads_in_review_while_the_run_still_plans()
    {
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Planning")), _fixture.Now.AddHours(-1));
        _fixture.AddEvent(
            EventKinds.Progress,
            Data(("role", "plan-reviewer"), ("state", "running")),
            _fixture.Now.AddMinutes(-2),
            seq: 2);

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;
        card.Status.Should().Be("Reviewing");
    }

    [Fact]
    public async Task A_waiting_pool_is_a_wait_not_a_question()
    {
        _fixture.AddEvent(
            EventKinds.PoolWaiting,
            Data(("pool", "agent"), ("slot", 1), ("heldBy", "T-OTHER")),
            _fixture.Now.AddMinutes(-2));

        var board = await BoardAsync();

        board.Lanes.NeedsYou.Should().BeEmpty();
        board.Lanes.Running.Should().ContainSingle().Which.WaitingFor.Should().Be("pool");
    }

    [Fact]
    public async Task A_closed_run_shows_the_status_of_its_close_event()
    {
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Planning")), _fixture.Now.AddHours(-4));
        _fixture.AddEvent(EventKinds.Status, Data(("to", "AwaitingApproval")), _fixture.Now.AddHours(-3), seq: 2);
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "Verified")), _fixture.Now.AddHours(-2), seq: 3);

        var board = await BoardAsync();

        var card = board.Lanes.Done.Should().ContainSingle().Subject;
        card.Status.Should().Be("Verified");
        card.WaitingFor.Should().BeNull();
        board.Lanes.NeedsYou.Should().BeEmpty();
    }

    [Fact]
    public async Task A_run_closed_through_its_row_shows_the_row_status()
    {
        _fixture.AddProject();
        _fixture.AddEvent(EventKinds.Status, Data(("to", "AwaitingApproval")), _fixture.Now.AddHours(-3));

        var run = _fixture.AddRun(
            "T-LIVE-001",
            "plan-0159-live",
            "Verified",
            "T-LIVE-001.1",
            _fixture.Now.AddHours(-1));
        run.ClosedAt = _fixture.Now.AddHours(-1);
        _fixture.Database.SaveChanges();

        var board = await BoardAsync();

        var card = board.Lanes.Done.Should().ContainSingle().Subject;
        card.Status.Should().Be("Verified");
        card.WaitingFor.Should().BeNull();
    }

    [Fact]
    public async Task A_closed_run_still_waiting_for_approval_does_not_ask_for_it()
    {
        _fixture.AddEvent(EventKinds.Status, Data(("to", "AwaitingApproval")), _fixture.Now.AddHours(-3));
        _fixture.AddEvent(EventKinds.RunClosed, Data(), _fixture.Now.AddHours(-2), seq: 2);

        var board = await BoardAsync();

        var card = board.Lanes.Done.Should().ContainSingle().Subject;
        // Plan 0021 D15: a closed run never shows a status that reads open.
        card.Status.Should().Be("Closed");
        card.WaitingFor.Should().BeNull();
        board.Lanes.NeedsYou.Should().BeEmpty();
    }

    [Fact]
    public async Task A_closed_card_whose_close_event_says_Planning_reads_Closed()
    {
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Planning")), _fixture.Now.AddHours(-2));
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "Planning")), _fixture.Now.AddHours(-1), seq: 2);

        var card = (await BoardAsync()).Lanes.Done.Should().ContainSingle().Subject;

        card.Status.Should().Be("Closed");
    }

    [Fact]
    public async Task A_closed_card_that_says_DoneByHand_keeps_it()
    {
        _fixture.AddEvent(EventKinds.RunCreated, Data(("status", "Approved")), _fixture.Now.AddHours(-2));
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "DoneByHand")), _fixture.Now.AddHours(-1), seq: 2);

        var card = (await BoardAsync()).Lanes.Done.Should().ContainSingle().Subject;

        card.Status.Should().Be("DoneByHand");
    }

    [Fact]
    public async Task A_health_pool_group_gets_no_card()
    {
        _fixture.AddEvent(EventKinds.PoolAcquired, Data(("pool", "agent")), _fixture.Now.AddMinutes(-5), taskId: "health");
        _fixture.AddEvent(EventKinds.PoolReleased, Data(("pool", "agent")), _fixture.Now.AddMinutes(-4), taskId: "health", seq: 2);

        var board = await BoardAsync();

        board.Lanes.Running.Should().BeEmpty();
        board.Lanes.NeedsYou.Should().BeEmpty();
        board.Lanes.Done.Should().BeEmpty();
        board.Lanes.Failed.Should().BeEmpty();
    }

    [Fact]
    public async Task A_new_card_takes_its_plan_from_the_run_created_task()
    {
        _fixture.AddEvent(
            EventKinds.RunCreated,
            Data(("status", "Planning"), ("task", "Plan 0010: Gridify tables")),
            _fixture.Now.AddHours(-1),
            taskId: "0010-gridify-tables",
            branch: null);

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        card.PlanNumber.Should().Be("0010");
        card.PlanTitle.Should().Be("Gridify tables");
    }

    [Fact]
    public async Task A_card_names_its_project_by_its_display_name()
    {
        _fixture.AddProject();
        _fixture.AddEvent(EventKinds.Status, Data(("to", "Implementing")), _fixture.Now.AddMinutes(-2));

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        card.ProjectName.Should().Be("Live project");
    }

    [Fact]
    public async Task An_implement_hop_carries_the_phase_the_count_the_progress_and_the_typical_time()
    {
        _fixture.AddEvent(
            EventKinds.Status,
            Data(("from", "Approved"), ("to", "Implementing"), ("phases", 3)),
            _fixture.Now.AddHours(-1));
        _fixture.AddEvent(
            EventKinds.History,
            Data(("event", "implement"), ("phase", "1"), ("verdict", "PASS")),
            _fixture.Now.AddMinutes(-40),
            seq: 2);
        _fixture.AddEvent(
            EventKinds.Progress,
            Data(
                ("role", "implementer"),
                ("state", "running"),
                ("phase", 2),
                ("elapsedSec", 600),
                ("estimate", new Dictionary<string, object?> { ["typicalSec"] = 1200 })),
            _fixture.Now.AddMinutes(-1),
            seq: 3);

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        card.Activity.Should().Be("implement");
        card.Phase.Should().Be(2);
        card.PhaseCount.Should().Be(3);
        card.PhasesDone.Should().Be(1);
        card.Queued.Should().BeFalse();
        card.HopElapsedSec.Should().Be(600);
        card.TypicalSec.Should().Be(1200);
    }

    [Fact]
    public async Task Phases_finished_while_the_app_was_closed_come_from_the_imported_run()
    {
        _fixture.AddProject();
        var run = _fixture.AddRun("T-LIVE-001", "alireza/x", "Implemented", "T-LIVE-001.1", _fixture.Now.AddHours(-2));
        _fixture.Database.StageResults.Add(new StageResultEntity
        {
            Id = Guid.NewGuid(),
            RunId = run.Id,
            Stage = StageKind.Implement,
            Phase = 1,
            Verdict = "PASS",
            At = _fixture.Now.AddMinutes(-30),
        });
        _fixture.Database.SaveChanges();

        // Older than the import, so it does not undo the pass.
        _fixture.AddEvent(
            EventKinds.History,
            Data(("event", "implement"), ("phase", "1"), ("verdict", "FAIL")),
            _fixture.Now.AddMinutes(-50));

        _fixture.AddEvent(
            EventKinds.Progress,
            Data(("role", "implementer"), ("state", "running"), ("phase", 2), ("phases", 3)),
            _fixture.Now.AddMinutes(-1),
            seq: 2);

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        card.PhaseCount.Should().Be(3);
        card.PhasesDone.Should().Be(1);
    }

    [Fact]
    public async Task A_closed_card_keeps_only_its_outcome()
    {
        _fixture.AddEvent(
            EventKinds.Progress,
            Data(("role", "implementer"), ("state", "running"), ("phase", 2), ("model", "opencode:glm-5.3"), ("lastLine", "reading src")),
            _fixture.Now.AddHours(-3));
        _fixture.AddEvent(EventKinds.RunClosed, Data(("status", "Verified")), _fixture.Now.AddHours(-2), seq: 2);

        var card = (await BoardAsync()).Lanes.Done.Should().ContainSingle().Subject;

        card.Stage.Should().BeNull();
        card.Model.Should().BeNull();
        card.LastLine.Should().BeNull();
        card.Activity.Should().BeNull();
    }

    [Fact]
    public async Task A_progress_without_a_typical_time_has_none()
    {
        _fixture.AddEvent(
            EventKinds.Progress,
            Data(
                ("role", "verifier"),
                ("state", "running"),
                ("elapsedSec", 300),
                ("estimate", new Dictionary<string, object?> { ["typicalSec"] = null })),
            _fixture.Now.AddMinutes(-1));

        var card = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        card.Activity.Should().Be("verify");
        card.HopElapsedSec.Should().Be(300);
        card.TypicalSec.Should().BeNull();
    }

    [Fact]
    public async Task A_queued_readback_is_queued_and_a_finished_hop_is_no_activity()
    {
        _fixture.AddEvent(
            EventKinds.Progress,
            Data(("role", "readback"), ("state", "queued")),
            _fixture.Now.AddMinutes(-5));

        var queued = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        queued.Activity.Should().Be("readback");
        queued.Queued.Should().BeTrue();

        _fixture.AddEvent(
            EventKinds.Progress,
            Data(("role", "readback"), ("state", "done")),
            _fixture.Now.AddMinutes(-1),
            seq: 2);

        var finished = (await BoardAsync()).Lanes.Running.Should().ContainSingle().Subject;

        finished.Activity.Should().BeNull();
        finished.Queued.Should().BeFalse();
    }

    private async Task<BoardDto> BoardAsync()
    {
        var (board, error) = await _fixture.Board.HandleAsync(null, CancellationToken.None);

        error.Should().BeNull();

        return board!;
    }

    private static Dictionary<string, object?> Data(params (string Name, object? Value)[] pairs)
    {
        return pairs.ToDictionary(pair => pair.Name, pair => pair.Value);
    }
}
