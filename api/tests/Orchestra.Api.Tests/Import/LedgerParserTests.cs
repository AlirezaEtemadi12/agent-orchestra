using Orchestra.Api.Modules.Import.Ledger;
using Orchestra.Api.Modules.Runs.Entities;
using Orchestra.Api.Tests.Fixtures;

namespace Orchestra.Api.Tests.Import;

public sealed class LedgerParserTests
{
    private static readonly LedgerParseResult Parsed = LedgerParser.Parse(FixtureFiles.LedgerShapes, "ledger.shapes.md");

    [Fact]
    public void Three_blocks_are_read_and_nothing_is_dropped()
    {
        Parsed.Errors.Should().BeEmpty();
        Parsed.Blocks.Select(block => block.Kind).Should().Equal("close", "verify", "close");
        Parsed.Blocks.Should().OnlyContain(block => block.TaskId == "T-DEMO-101");
    }

    [Fact]
    public void The_repo_line_gives_status_plan_and_branch()
    {
        var block = Parsed.Blocks[2];

        block.Repo.Should().Be("Agent");
        block.Status.Should().Be("Verified");
        block.PlanVersion.Should().Be(3);
        block.Branch.Should().Be("plan-0101-shapes");
        block.LocalTime.Should().Be(new DateTime(2026, 11, 18, 11, 30, 0, DateTimeKind.Unspecified));
    }

    [Fact]
    public void Review_read_back_phase_and_verify_lines_are_kept()
    {
        var block = Parsed.Blocks[0];

        block.Stages.Should().HaveCount(4);

        var review = block.Stages[0];
        review.Stage.Should().Be(StageKind.Review);
        review.Verdict.Should().Be("FINDINGS");
        review.Blockers.Should().Be(1);
        review.Should.Should().Be(2);
        review.Nits.Should().Be(3);
        review.Round.Should().Be(1);
        review.Adapter.Should().Be("opencode");
        review.Model.Should().Be("opencode-go/glm-5.3-flash");

        var readBack = block.Stages[1];
        readBack.Stage.Should().Be(StageKind.ReadBack);
        readBack.Adapter.Should().BeNull();
        readBack.Model.Should().Be("opencode-go/deepseek-v4.1-flash");

        var implement = block.Stages[2];
        implement.Stage.Should().Be(StageKind.Implement);
        implement.Phase.Should().Be(1);
        implement.Verdict.Should().Be("NEED_INPUT");
        implement.OutsidePlan.Should().Be(1);
    }

    [Fact]
    public void A_red_gate_keeps_its_note_and_the_model_verdict()
    {
        var verify = Parsed.Blocks[0].Stages[3];

        verify.Stage.Should().Be(StageKind.Verify);
        verify.Verdict.Should().Be("FAIL");
        verify.GatesGreen.Should().BeFalse();
        verify.GatesNote.Should().Be("dotnet test");
        verify.ModelVerdict.Should().Be("PASS");
    }

    [Fact]
    public void The_oldest_session_table_has_no_requests_and_no_cost()
    {
        var session = Parsed.Blocks[0].Sessions[0];

        session.SessionId.Should().Be("s-1");
        session.FirstRole.Should().Be("implementer");
        session.Calls.Should().Be(12);
        session.Requests.Should().BeNull();
        session.Input.Should().Be(529_900);
        session.Output.Should().Be(2_200_000);
        session.Reasoning.Should().Be(15_400);
        session.CacheRead.Should().Be(100_200);
        session.CostMicros.Should().BeNull();
    }

    [Fact]
    public void The_requests_only_shape_reads_requests()
    {
        Parsed.Blocks[1].Sessions.Should().ContainSingle();
        Parsed.Blocks[1].Sessions[0].Requests.Should().Be(9);
    }

    [Fact]
    public void The_newest_shape_reads_the_stage_table_and_the_total()
    {
        var block = Parsed.Blocks[2];

        block.Sessions.Should().HaveCount(2);
        block.Sessions[1].CostMicros.Should().Be(58_000);
        block.TotalCostMicros.Should().Be(170_000);

        block.StageUsage.Should().HaveCount(2);
        block.StageUsage[0].Stage.Should().Be("review");
        block.StageUsage[0].Seconds.Should().Be(1_325);
        block.StageUsage[1].Seconds.Should().Be(9_481);
        block.StageUsage[1].CostMicros.Should().Be(112_000);
    }

    [Fact]
    public void The_code_fence_is_ignored_and_footnotes_are_ignored()
    {
        Parsed.Blocks[2].Stages.Should().HaveCount(5);
        Parsed.Blocks[2].Sessions.Should().HaveCount(2);
    }

    [Fact]
    public void The_bom_and_the_crlf_line_ends_read_the_same_as_lf()
    {
        var bytes = File.ReadAllBytes(Path.Combine(FixtureFiles.Root, "ledger.shapes.md"));
        var text = FixtureFiles.LedgerShapes;

        bytes.Take(3).Should().Equal(new byte[] { 0xEF, 0xBB, 0xBF });
        text.Should().Contain("\r\n");

        var plain = text.TrimStart('\uFEFF').Replace("\r\n", "\n", StringComparison.Ordinal);
        var fromLf = LedgerParser.Parse(plain, "ledger.shapes.md");

        fromLf.Blocks.Should().HaveCount(Parsed.Blocks.Count);
        fromLf.Blocks[2].TotalCostMicros.Should().Be(170_000);
        fromLf.Errors.Should().BeEmpty();
    }

    [Fact]
    public void A_plan_folder_id_a_spaced_repo_and_a_phase_list_are_read()
    {
        var text = string.Join('\n', [
            "## 2026-11-25 14:53 - 0010-gridify-tables - verify",
            string.Empty,
            "repo Project Orchestra | status Verified | plan v4 | branch alireza/gridify-tables",
            string.Empty,
            "- review: PASS (blocker 0, should 0, nit 3) by opencode:opencode-go/deepseek-v4.1-flash (round 4)",
            "- phase 1 2 3: PASS by opencode:opencode-go/deepseek-v4.1-flash | changed 46 | not in plan 0 | violations 0",
            string.Empty,
            "| session | first role | model | calls | requests | input | output | reasoning | cache read | cost |",
            "|---|---|---|---|---|---|---|---|---|---|",
            "| ses_1 | plan-reviewer | opencode-go/deepseek-v4.1-flash | 2 | 52 | 1.5m | 15.6k | 110.9k | 5.4m | $0.326 |",
            "| **total** | | | 2 | 52 | 1.5m | 15.6k | 110.9k | 5.4m | $0.326 |",
            string.Empty,
        ]);

        var parsed = LedgerParser.Parse(text, "_ledger.md");

        parsed.Errors.Should().BeEmpty();

        var block = parsed.Blocks.Should().ContainSingle().Subject;

        block.TaskId.Should().Be("0010-gridify-tables");
        block.Repo.Should().Be("Project Orchestra");
        block.Status.Should().Be("Verified");
        block.PlanVersion.Should().Be(4);
        block.Branch.Should().Be("alireza/gridify-tables");
        block.Stages.Should().Contain(row => row.Stage == StageKind.Implement && row.Phase == 1);
        block.Stages.Should().NotContain(row => row.Phase == 3);
        block.Sessions.Should().ContainSingle();
        block.TotalCostMicros.Should().Be(326_000);
    }

    [Fact]
    public void An_unrecognised_heading_is_one_error_and_ends_the_block()
    {
        var text = string.Join('\n', [
            "## 2026-11-25 14:53 - 0010-a - verify",
            string.Empty,
            "repo Agent | status Verified | plan v1 | branch x",
            string.Empty,
            "## Notes",
            string.Empty,
            "- review: PASS (blocker 0, should 0, nit 0) by a:b (round 1)",
        ]);

        var parsed = LedgerParser.Parse(text, "_ledger.md");

        parsed.Blocks.Should().ContainSingle();
        parsed.Blocks[0].Stages.Should().BeEmpty();

        var error = parsed.Errors.Should().ContainSingle().Subject;

        error.Heading.Should().Be("## Notes");
        error.Line.Should().Be(5);
        error.Message.Should().Be("Unrecognised ledger heading.");
    }

    [Fact]
    public void A_dash_branch_is_no_branch()
    {
        var text = string.Join('\n', [
            "## 2026-11-25 14:53 - T-AGENT-015 - close",
            string.Empty,
            "repo Agent | status Verified | plan v2 | branch -",
        ]);

        LedgerParser.Parse(text, "_ledger.md").Blocks.Should().ContainSingle().Which.Branch.Should().BeNull();
    }
}
