namespace Orchestra.Api.Modules.Runs;

/// <summary>Plan 0021 D10/D15: the one place that knows which statuses are still "open" for a run that
/// has already closed.</summary>
public static class RunStatus
{
    public const string Closed = "Closed";

    /// <summary>A closed run in one of these reads <see cref="Closed"/>: they say where the work stopped,
    /// not how it ended. <c>Verified</c>, <c>DoneByHand</c>, <c>VerifyFailed</c> and <c>Violation</c> are
    /// outcomes and stay.</summary>
    public static bool IsOpen(string? status)
    {
        return status is "Planning"
            or "Reviewing"
            or "NeedsInput"
            or "AwaitingApproval"
            or "Approved"
            or "DryRun"
            or "Implementing"
            or "Implemented";
    }
}
