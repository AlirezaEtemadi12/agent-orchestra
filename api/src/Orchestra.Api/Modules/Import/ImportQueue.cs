using Microsoft.Extensions.Options;
using Orchestra.Api.Common;

namespace Orchestra.Api.Modules.Import;

/// <summary>Plan 0015 D11: the projects an event asked to import, and the quiet window they share. The
/// events handler only names a project; the hosted service does the import, so a run's event never waits
/// for one (ADR 0002: the engine waits for nothing).</summary>
public sealed class ImportQueue
{
    /// <summary>Plan 0015 D11: a stream of events can keep restarting the wait; it still ends here.</summary>
    private static readonly TimeSpan MaxWait = TimeSpan.FromSeconds(30);

    private readonly SemaphoreSlim _signals = new(0);
    private readonly HashSet<string> _pending = new(StringComparer.Ordinal);
    private readonly object _lock = new();
    private readonly IOptions<OrchestraOptions> _options;
    private readonly TimeProvider _clock;
    private DateTimeOffset _first;
    private DateTimeOffset _last;

    public ImportQueue(IOptions<OrchestraOptions> options, TimeProvider clock)
    {
        _options = options;
        _clock = clock;
    }

    /// <summary>Asks for one project. A project already waiting stays one import; any request restarts the
    /// quiet window. Nothing is kept when <c>ImportAfterEventSeconds</c> is 0.</summary>
    public void Request(string projectId)
    {
        if (_options.Value.ImportAfterEventSeconds <= 0 || string.IsNullOrWhiteSpace(projectId))
        {
            return;
        }

        lock (_lock)
        {
            var now = _clock.GetUtcNow();

            if (_pending.Count == 0)
            {
                _first = now;
            }

            _pending.Add(projectId);
            _last = now;
            _signals.Release();
        }
    }

    /// <summary>Waits for a request, then for the quiet window, and returns every project it named.</summary>
    public async Task<IReadOnlyList<string>> TakeAsync(CancellationToken cancellationToken)
    {
        await _signals.WaitAsync(cancellationToken);

        while (true)
        {
            DateTimeOffset last;
            TimeSpan wait;

            lock (_lock)
            {
                last = _last;

                var quiet = _last + TimeSpan.FromSeconds(_options.Value.ImportAfterEventSeconds);
                var cap = _first + MaxWait;

                wait = (quiet < cap ? quiet : cap) - _clock.GetUtcNow();
            }

            if (wait > TimeSpan.Zero)
            {
                await Task.Delay(wait, _clock, cancellationToken);
            }

            lock (_lock)
            {
                if (_last != last)
                {
                    // A request arrived while this one waited: the window starts again.
                    continue;
                }

                var batch = _pending.ToList();

                _pending.Clear();
                _first = default;
                _last = default;

                while (_signals.Wait(0))
                {
                    // The batch counts once, whatever number of requests made it.
                }

                return batch;
            }
        }
    }
}
