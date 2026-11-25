using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Orchestra.Api.Common;
using Orchestra.Api.Data;
using Orchestra.Api.Modules.Import;
using Orchestra.Api.Modules.Projects;
using Orchestra.Api.Tests.Fixtures;

namespace Orchestra.Api.Tests.Import;

/// <summary>Plan 0015 D11: which requests one import covers, and that the hosted service imports each
/// project once, skipping one that left the registry.</summary>
public sealed class ImportQueueTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 25, 8, 0, 0, TimeSpan.Zero);

    private static readonly TimeSpan Quiet = TimeSpan.FromSeconds(3);

    [Fact]
    public async Task Zero_seconds_keeps_nothing()
    {
        var clock = new ManualTimeProvider(Start);
        var queue = new ImportQueue(Options.Create(new OrchestraOptions { ImportAfterEventSeconds = 0 }), clock);

        queue.Request("demo");
        clock.Advance(Quiet + TimeSpan.FromSeconds(1));

        (await TakeOrNull(queue)).Should().BeNull();
        clock.TimerCount.Should().Be(0);
    }

    [Fact]
    public async Task Three_requests_for_one_project_are_one_batch()
    {
        var clock = new ManualTimeProvider(Start);
        var queue = Queue(clock);

        queue.Request("demo");
        queue.Request("demo");
        queue.Request("demo");

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        var batch = queue.TakeAsync(timeout.Token);

        await WaitForTimerAsync(clock);
        clock.Advance(Quiet);

        (await batch).Should().Equal("demo");
    }

    [Fact]
    public async Task Two_projects_are_one_batch_of_two()
    {
        var clock = new ManualTimeProvider(Start);
        var queue = Queue(clock);

        queue.Request("demo");
        queue.Request("other");

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        var batch = queue.TakeAsync(timeout.Token);

        await WaitForTimerAsync(clock);
        clock.Advance(Quiet);

        (await batch).Should().BeEquivalentTo("demo", "other");
    }

    [Fact]
    public async Task A_new_request_restarts_the_quiet_window()
    {
        var clock = new ManualTimeProvider(Start);
        var queue = Queue(clock);

        queue.Request("demo");

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        var batch = queue.TakeAsync(timeout.Token);

        await WaitForTimerAsync(clock);
        clock.Advance(TimeSpan.FromSeconds(2));

        queue.Request("other");

        await WaitForTimerAsync(clock);
        clock.Advance(TimeSpan.FromSeconds(2));

        // Four seconds from the first request, but only two from the last: still waiting.
        batch.IsCompleted.Should().BeFalse();

        clock.Advance(TimeSpan.FromSeconds(1));

        (await batch).Should().BeEquivalentTo("demo", "other");
    }

    [Fact]
    public async Task The_service_imports_each_requested_project_once()
    {
        using var app = new QueueApplication();

        await app.Service.StartAsync(CancellationToken.None);

        try
        {
            app.Queue.Request(QueueApplication.Project);
            app.Queue.Request(QueueApplication.Project);

            await app.AdvanceAsync();
            await app.UntilAsync(async database => await database.ImportLogs.CountAsync() == 1);

            app.Queue.Request(QueueApplication.Other);

            await app.AdvanceAsync();
            await app.UntilAsync(async database => await database.ImportLogs.CountAsync() == 2);

            var logs = await app.Database.ImportLogs.Select(log => log.ProjectId).ToListAsync();

            logs.Should().BeEquivalentTo(QueueApplication.Project, QueueApplication.Other);
        }
        finally
        {
            await app.Service.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task The_service_skips_a_project_that_left_the_registry_and_goes_on()
    {
        using var app = new QueueApplication();

        await app.Service.StartAsync(CancellationToken.None);

        try
        {
            app.Queue.Request("gone");

            await app.AdvanceAsync();
            await Task.Delay(100);

            (await app.Database.ImportLogs.CountAsync()).Should().Be(0);

            app.Queue.Request(QueueApplication.Project);

            await app.AdvanceAsync();
            await app.UntilAsync(async database => await database.ImportLogs.CountAsync() == 1);
        }
        finally
        {
            await app.Service.StopAsync(CancellationToken.None);
        }
    }

    private static ImportQueue Queue(TimeProvider clock)
    {
        return new ImportQueue(Options.Create(new OrchestraOptions { ImportAfterEventSeconds = 3 }), clock);
    }

    private static async Task<IReadOnlyList<string>?> TakeOrNull(ImportQueue queue)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));

        try
        {
            return await queue.TakeAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }

    private static async Task WaitForTimerAsync(ManualTimeProvider clock)
    {
        for (var attempt = 0; attempt < 200 && clock.TimerCount == 0; attempt++)
        {
            await Task.Delay(10);
        }
    }
}

/// <summary>A clock the test moves by hand: <c>GetUtcNow</c> is what the queue's window reads, and a
/// timer fires when <see cref="Advance"/> passes its due time.</summary>
internal sealed class ManualTimeProvider(DateTimeOffset start) : TimeProvider
{
    private readonly object _gate = new();
    private readonly List<ManualTimer> _timers = [];
    private DateTimeOffset _now = start;

    public int TimerCount
    {
        get
        {
            lock (_gate)
            {
                return _timers.Count;
            }
        }
    }

    public override DateTimeOffset GetUtcNow()
    {
        lock (_gate)
        {
            return _now;
        }
    }

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(this, callback, state);

        lock (_gate)
        {
            timer.DueAt = dueTime == Timeout.InfiniteTimeSpan ? DateTimeOffset.MaxValue : _now + dueTime;
            _timers.Add(timer);
        }

        return timer;
    }

    public void Advance(TimeSpan by)
    {
        List<ManualTimer> due;

        lock (_gate)
        {
            _now += by;
            due = [.. _timers.Where(timer => timer.DueAt <= _now)];
            _timers.RemoveAll(timer => timer.DueAt <= _now);
        }

        foreach (var timer in due)
        {
            timer.Fire();
        }
    }

    private void Remove(ManualTimer timer)
    {
        lock (_gate)
        {
            _timers.Remove(timer);
        }
    }

    internal sealed class ManualTimer(ManualTimeProvider owner, TimerCallback callback, object? state) : ITimer
    {
        public DateTimeOffset DueAt { get; set; } = DateTimeOffset.MaxValue;

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            lock (owner._gate)
            {
                DueAt = dueTime == Timeout.InfiniteTimeSpan ? DateTimeOffset.MaxValue : owner._now + dueTime;

                if (DueAt != DateTimeOffset.MaxValue && !owner._timers.Contains(this))
                {
                    owner._timers.Add(this);
                }
            }

            return true;
        }

        public void Dispose() => owner.Remove(this);

        public ValueTask DisposeAsync()
        {
            owner.Remove(this);

            return ValueTask.CompletedTask;
        }

        public void Fire() => callback(state);
    }
}

/// <summary>One database, two registered projects and the queue service, on a clock the test moves. A file
/// database (not <c>:memory:</c>) is deliberate: the background service imports on its own context while the
/// test polls on another, so the two must not share one connection.</summary>
internal sealed class QueueApplication : IDisposable
{
    public const string Project = "queue-project";

    public const string Other = "queue-other";

    private readonly string _databasePath;
    private readonly DbContextOptions<OrchestraDbContext> _options;
    private readonly ServiceProvider _provider;

    public QueueApplication()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"orchestra-queue-{Guid.NewGuid():n}.db");
        _options = new DbContextOptionsBuilder<OrchestraDbContext>()
            .UseSqlite($"Data Source={_databasePath}")
            .Options;

        Database = new OrchestraDbContext(_options);
        Database.Database.EnsureCreated();

        var root = Path.Combine(Path.GetTempPath(), $"orchestra-queue-{Guid.NewGuid():n}");

        Settings = Options.Create(new OrchestraOptions
        {
            ImportAfterEventSeconds = 3,
            Projects =
            [
                ProjectOptions(Project, Path.Combine(root, "one")),
                ProjectOptions(Other, Path.Combine(root, "two")),
            ],
        });

        Clock = new ManualTimeProvider(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero));
        Registry = TestRegistries.ConfigOnly(Settings);
        Queue = new ImportQueue(Settings, Clock);

        var services = new ServiceCollection();

        services.AddSingleton(Settings);
        services.AddSingleton(Clock);
        services.AddSingleton<TimeProvider>(Clock);
        services.AddSingleton(Registry);
        services.AddLogging();
        services.AddScoped(_ => new OrchestraDbContext(_options));
        services.AddScoped<ImportService>();

        _provider = services.BuildServiceProvider();

        Service = new ImportQueueService(
            Queue,
            _provider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ImportQueueService>.Instance);
    }

    public OrchestraDbContext Database { get; }

    public IOptions<OrchestraOptions> Settings { get; }

    public ProjectRegistry Registry { get; }

    public ManualTimeProvider Clock { get; }

    public ImportQueue Queue { get; }

    public ImportQueueService Service { get; }

    /// <summary>Waits for the queue to arm its window, then moves the clock past it.</summary>
    public async Task AdvanceAsync()
    {
        for (var attempt = 0; attempt < 500 && Clock.TimerCount == 0; attempt++)
        {
            await Task.Delay(10);
        }

        Clock.Advance(TimeSpan.FromSeconds(3));
    }

    /// <summary>A real-time deadline only: the service's own waits are on the manual clock, but its import
    /// waits for the import gate, which other test classes hold while they run.</summary>
    public async Task UntilAsync(Func<OrchestraDbContext, Task<bool>> condition)
    {
        for (var attempt = 0; attempt < 1_000; attempt++)
        {
            if (await condition(Database))
            {
                return;
            }

            await Task.Delay(10);

            if (Clock.TimerCount > 0)
            {
                Clock.Advance(TimeSpan.FromSeconds(3));
            }
        }

        throw new TimeoutException("The import after an event did not happen.");
    }

    public void Dispose()
    {
        _provider.Dispose();
        Database.Dispose();

        foreach (var path in new[] { _databasePath, _databasePath + "-wal", _databasePath + "-shm" })
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (IOException)
            {
                // A temp file the machine keeps; never fails a test run.
            }
        }
    }

    private static ProjectOptions ProjectOptions(string id, string root)
    {
        var runs = Path.Combine(root, ".orchestra", "runs");

        Directory.CreateDirectory(Path.Combine(root, ".orchestra", "plans", "0001-demo"));
        Directory.CreateDirectory(runs);

        return new ProjectOptions { Id = id, Name = id, RunsPath = runs };
    }
}
