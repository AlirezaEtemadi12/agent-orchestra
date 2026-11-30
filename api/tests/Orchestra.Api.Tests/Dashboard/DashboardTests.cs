using FluentAssertions;
using Gridify;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Orchestra.Api.Common;
using Orchestra.Api.Common.Errors;
using Orchestra.Api.Data;
using Orchestra.Api.Modules.Import;
using Orchestra.Api.Modules.Projects;
using Orchestra.Api.Modules.Projects.Features.ListProjects;
using Orchestra.Api.Modules.Runs.Entities;
using Orchestra.Api.Modules.Runs.Features.GetRun;
using Orchestra.Api.Modules.Runs.Features.RunsTable;
using Orchestra.Api.Modules.Usage.Features.CostSummary;
using Orchestra.Api.Modules.Usage.Features.ModelQuality;
using Orchestra.Api.Tests.Fixtures;

namespace Orchestra.Api.Tests.Dashboard;

public sealed class DashboardTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly OrchestraDbContext _database;
    private readonly string _runsPath;
    private readonly ProjectRegistry _registry;

    public DashboardTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _database = new OrchestraDbContext(
            new DbContextOptionsBuilder<OrchestraDbContext>().UseSqlite(_connection).Options);

        _database.Database.EnsureCreated();

        _runsPath = Path.Combine(Path.GetTempPath(), $"orchestra-dashboard-{Guid.NewGuid():n}");
        Copy(FixtureFiles.RunsRoot, _runsPath);

        File.Copy(
            Path.Combine(FixtureFiles.Root, "ledger.lifecycle.md"),
            Path.Combine(_runsPath, "_ledger.md"),
            overwrite: true);

        var options = Options.Create(new OrchestraOptions
        {
            SourceTimeZone = "Asia/Tehran",
            Projects =
            [
                new ProjectOptions { Id = "demo", Name = "Demo", RunsPath = _runsPath },
            ],
        });

        _registry = TestRegistries.ConfigOnly(options);

        new ImportService(
            _database,
            _registry,
            options,
            TimeProvider.System,
            NullLogger<ImportService>.Instance)
            .ImportAllAsync(CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    public void Dispose()
    {
        _database.Dispose();
        _connection.Dispose();

        if (Directory.Exists(_runsPath))
        {
            Directory.Delete(_runsPath, recursive: true);
        }
    }

    [Fact]
    public async Task Projects_carry_their_totals_and_last_import()
    {
        var rows = await new ListProjectsHandler(_database, _registry)
            .HandleAsync(CancellationToken.None);

        var project = rows.Should().ContainSingle().Subject;

        project.Id.Should().Be("demo");
        project.RunCount.Should().Be(5);
        project.OpenRunCount.Should().BeGreaterThan(0);
        project.CostUsd.Should().NotBeNull();
        project.LastImport.Should().NotBeNull();
    }

    [Fact]
    public async Task An_unknown_cost_stays_null_for_a_project_and_for_a_model()
    {
        _database.Projects.Add(new ProjectEntity { Id = "fresh", Name = "Fresh", RunsPath = "fresh/runs" });
        _database.Runs.Add(new RunEntity
        {
            Id = Guid.NewGuid(),
            ProjectId = "fresh",
            RunKey = "T-NEW-001.1",
            TaskId = "T-NEW-001",
            Status = "Running",
            CreatedAt = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
            CostMicros = null,
            Sessions =
            [
                new SessionUsageEntity
                {
                    Id = Guid.NewGuid(),
                    SessionId = "session-unpriced",
                    Calls = 1,
                    Requests = 1,
                    CostMicros = null,
                },
            ],
        });

        await _database.SaveChangesAsync();

        var (byProject, projectError) = await new CostSummaryHandler(_database)
            .HandleAsync(null, null, null, "project", null, CancellationToken.None);

        projectError.Should().BeNull();

        var projects = byProject!;

        projects.Single(row => row.Key == "fresh").CostUsd.Should().BeNull();
        projects.Single(row => row.Key == "demo").CostUsd.Should().NotBeNull();
        var (byModel, modelError) = await new CostSummaryHandler(_database)
            .HandleAsync("fresh", null, null, "model", null, CancellationToken.None);

        modelError.Should().BeNull();
        byModel!.Should().ContainSingle().Which.CostUsd.Should().BeNull();
    }

    [Fact]
    public async Task The_project_list_keeps_an_unknown_cost_null()
    {
        _database.Projects.Add(new ProjectEntity { Id = "fresh", Name = "Fresh", RunsPath = "fresh/runs" });
        _database.Runs.Add(new RunEntity
        {
            Id = Guid.NewGuid(),
            ProjectId = "fresh",
            RunKey = "T-NEW-001.1",
            TaskId = "T-NEW-001",
            Status = "Running",
            CreatedAt = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
            CostMicros = null,
        });

        await _database.SaveChangesAsync();

        var rows = await new ListProjectsHandler(_database, _registry).HandleAsync(CancellationToken.None);

        rows.Single(row => row.Id == "fresh").CostUsd.Should().BeNull();
        rows.Single(row => row.Id == "demo").CostUsd.Should().NotBeNull();
    }

    [Fact]
    public async Task The_status_filter_is_exact()
    {
        var handler = new RunsTableHandler(_database, _registry);

        var (page, error) = await handler.HandleAsync(
            "demo", new GridifyQuery { Filter = "status=Verified" }, CancellationToken.None);

        error.Should().BeNull();
        page!.Data.Should().NotBeEmpty();
        page.Data.Select(run => run.Status).Should().OnlyContain(status => status == "Verified");
    }

    [Fact]
    public async Task An_unknown_project_is_a_not_found()
    {
        var (page, error) = await new RunsTableHandler(_database, _registry)
            .HandleAsync("nope", new GridifyQuery(), CancellationToken.None);

        page.Should().BeNull();
        error!.Code.Should().Be(Error.ProjectNotFound.Code);
    }

    [Fact]
    public async Task A_run_detail_orders_review_read_back_phases_and_verify()
    {
        var (run, error) = await new GetRunHandler(_database, TimeProvider.System)
            .HandleAsync("demo", "T-DEMO-001.2", CancellationToken.None);

        error.Should().BeNull();

        run!.Stages.Should().NotBeEmpty();
        run.Stages[0].Stage.Should().Be("Review");
        run.Stages[^1].Stage.Should().Be("Verify");
        run.Stages.Count(stage => stage.Stage == "Review").Should().BeGreaterThanOrEqualTo(1);
        run.Texts.Should().HaveCount(4);
        run.SessionRows.Should().NotBeEmpty();
        run.TotalCostUsd.Should().NotBeNull();
    }

    [Fact]
    public async Task An_unknown_run_is_a_not_found()
    {
        var (run, error) = await new GetRunHandler(_database, TimeProvider.System)
            .HandleAsync("demo", "T-DEMO-999.1", CancellationToken.None);

        run.Should().BeNull();
        error!.Code.Should().Be(Error.RunNotFound.Code);
    }

    [Fact]
    public async Task Cost_groups_by_model_and_project()
    {
        var handler = new CostSummaryHandler(_database);

        var (byModel, _) = await handler.HandleAsync("demo", null, null, "model", "Asia/Tehran", CancellationToken.None);
        var (byProject, _) = await handler.HandleAsync("demo", null, null, "project", "Asia/Tehran", CancellationToken.None);

        byModel!.Should().NotBeEmpty();
        byModel!.Select(row => row.Key).Should().OnlyContain(key => key.Length > 0);
        byProject!.Should().ContainSingle().Which.Key.Should().Be("demo");
    }

    [Fact]
    public async Task Cost_by_day_uses_the_requested_zone_and_range()
    {
        var handler = new CostSummaryHandler(_database);

        var (allDays, _) = await handler.HandleAsync("demo", null, null, "day", "UTC", CancellationToken.None);
        var day = allDays!.First().Key;

        var date = DateOnly.Parse(day, System.Globalization.CultureInfo.InvariantCulture);
        var (narrow, _) = await handler.HandleAsync("demo", date, date, "day", "UTC", CancellationToken.None);

        narrow!.Should().ContainSingle().Which.Key.Should().Be(day);
        narrow![0].CostUsd.Should().Be(allDays![0].CostUsd);
    }

    [Fact]
    public async Task Bad_cost_queries_are_rejected()
    {
        var handler = new CostSummaryHandler(_database);

        (await handler.HandleAsync(null, null, null, "week", null, CancellationToken.None)).Error!.Code
            .Should().Be(Error.InvalidGroupBy.Code);

        (await handler.HandleAsync(null, new DateOnly(2026, 2, 2), new DateOnly(2026, 1, 1), "day", null, CancellationToken.None)).Error!.Code
            .Should().Be(Error.InvalidRange.Code);

        (await handler.HandleAsync(null, null, null, "day", "Mars/Olympus", CancellationToken.None)).Error!.Code
            .Should().Be(Error.InvalidTimeZone.Code);
    }

    [Fact]
    public async Task Quality_lists_the_models_that_did_the_work()
    {
        var quality = await new ModelQualityHandler(_database).HandleAsync("demo", CancellationToken.None);

        quality.Reviewers.Should().NotBeEmpty();
        quality.Implementers.Should().NotBeEmpty();
        quality.Cache.Should().NotBeEmpty();
        quality.Reviewers.Should().OnlyContain(row => row.Runs > 0);
    }

    [Fact]
    public async Task Quality_groups_one_model_by_its_base_name_with_every_route()
    {
        SeedRun("quality", "T-Q-001", Review("opencode-go/x"));
        SeedRun("quality", "T-Q-002", Review("opencode/x-free"));

        var quality = await new ModelQualityHandler(_database).HandleAsync("quality", CancellationToken.None);

        var row = quality.Reviewers.Should().ContainSingle().Subject;

        row.Model.Should().Be("x");
        row.Runs.Should().Be(2);
        row.Routes.Should().Equal("opencode-go/x", "opencode/x-free");
    }

    [Fact]
    public async Task An_implementer_is_credited_with_the_verify_rows_of_its_run()
    {
        SeedRun(
            "quality",
            "T-Q-010",
            Implement("coder"),
            Verify("checker", "FAIL"),
            Verify("checker", "PASS"));

        var quality = await new ModelQualityHandler(_database).HandleAsync("quality", CancellationToken.None);

        var row = quality.Implementers.Should().ContainSingle().Subject;

        row.Model.Should().Be("coder");
        row.Phases.Should().Be(1);
        row.VerifyRuns.Should().Be(2);
        row.VerifyFailRate.Should().Be(0.5);
        quality.Implementers.Should().NotContain(item => item.Model == "checker");
    }

    [Fact]
    public async Task The_findings_share_counts_the_final_round_too()
    {
        SeedRun(
            "quality",
            "T-Q-020",
            Review("reviewer", "FINDINGS", isFinal: false, round: 1),
            Review("reviewer", "PASS", isFinal: true, round: 2));

        var quality = await new ModelQualityHandler(_database).HandleAsync("quality", CancellationToken.None);

        quality.Reviewers.Should().ContainSingle().Which.FindingsShare.Should().Be(0.5);
    }

    [Fact]
    public async Task A_review_row_without_a_model_makes_no_quality_row()
    {
        SeedRun("quality", "T-Q-030", Review(null));

        var quality = await new ModelQualityHandler(_database).HandleAsync("quality", CancellationToken.None);

        quality.Reviewers.Should().BeEmpty();
    }

    private static StageResultEntity Review(string? model, string verdict = "PASS", bool isFinal = true, int round = 1)
    {
        return new StageResultEntity
        {
            Id = Guid.NewGuid(),
            Stage = StageKind.Review,
            Round = round,
            Model = model,
            Verdict = verdict,
            IsFinal = isFinal,
            At = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
        };
    }

    private static StageResultEntity Implement(string? model)
    {
        return new StageResultEntity
        {
            Id = Guid.NewGuid(),
            Stage = StageKind.Implement,
            Phase = 1,
            Model = model,
            Verdict = "PASS",
            IsFinal = true,
            At = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
        };
    }

    private static StageResultEntity Verify(string? model, string verdict)
    {
        return new StageResultEntity
        {
            Id = Guid.NewGuid(),
            Stage = StageKind.Verify,
            Model = model,
            Verdict = verdict,
            IsFinal = true,
            At = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
        };
    }

    private RunEntity SeedRun(string projectId, string taskId, params StageResultEntity[] stages)
    {
        if (_database.Projects.Find(projectId) is null)
        {
            _database.Projects.Add(new ProjectEntity { Id = projectId, Name = projectId, RunsPath = $"{projectId}/runs" });
        }

        var run = new RunEntity
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            RunKey = $"{taskId}.1",
            TaskId = taskId,
            Status = "Verified",
            CreatedAt = new DateTime(2026, 11, 24, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 11, 24, 9, 0, 0, DateTimeKind.Utc),
        };

        foreach (var stage in stages)
        {
            stage.RunId = run.Id;
            run.Stages.Add(stage);
        }

        _database.Runs.Add(run);
        _database.SaveChanges();

        return run;
    }

    private static void Copy(string source, string target)
    {
        Directory.CreateDirectory(target);

        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(target, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
    }
}
