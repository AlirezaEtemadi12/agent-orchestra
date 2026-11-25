namespace Orchestra.Api.Modules.Events;

/// <summary>The event kinds the engine sends (plan 0004 §6.1). An unknown kind is refused, never
/// stored: the schema is the contract, and a typo must not become a silent new kind.</summary>
public static class EventKinds
{
    public const string RunCreated = "run.created";

    public const string History = "history";

    public const string Status = "status";

    public const string Progress = "progress";

    public const string PoolWaiting = "pool.waiting";

    public const string PoolAcquired = "pool.acquired";

    public const string PoolReleased = "pool.released";

    public const string LedgerWritten = "ledger.written";

    public const string RunClosed = "run.closed";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        RunCreated,
        History,
        Status,
        Progress,
        PoolWaiting,
        PoolAcquired,
        PoolReleased,
        LedgerWritten,
        RunClosed,
    };

    public static bool IsKnown(string? kind) => kind is not null && All.Contains(kind);

    /// <summary>Plan 0015 D9/D12: a pool slot's events, from `run.ps1 health` too. Never a run by itself.</summary>
    public static bool IsPool(string? kind) => kind is not null && kind.StartsWith("pool.", StringComparison.Ordinal);

    /// <summary>Plan 0015 D9/D12, as narrowed at implementation: a slot taken or handed back. `run.ps1 health`
    /// always emits one of these (it takes its slot with `-NoWait`, so it never sends `pool.waiting`), while a run
    /// that is only queued sends `pool.waiting` and keeps its card.</summary>
    public static bool IsPoolSlot(string? kind) => kind is PoolAcquired or PoolReleased;
}
