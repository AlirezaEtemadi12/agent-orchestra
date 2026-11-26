namespace Orchestra.Api.Modules.Runs.Features.Board;

/// <summary><c>GET api/runs/board</c>: the lanes. The reporter is always on since the dashboard keeps its
/// own token (plan 0009 D6), so the board no longer says whether it is configured.</summary>
public sealed record BoardDto(BoardLanesDto Lanes);

public sealed record BoardLanesDto(
    IReadOnlyList<BoardCardDto> Running,
    IReadOnlyList<BoardCardDto> NeedsYou,
    IReadOnlyList<BoardCardDto> Done,
    IReadOnlyList<BoardCardDto> Failed);

/// <summary>One repo of a plan's run: its name and what its last phase reported (plan 0013 D12).</summary>
public sealed record BoardRepoDto(string Name, string? Status);

/// <summary>One card. <see cref="RunKey"/> is null until the import has seen the run, so the UI links
/// only what it can open. Status is the engine's own word (D15). Plan 0013 D12 adds one chip per repo.</summary>
public sealed record BoardCardDto(
    string ProjectId,
    string? RunKey,
    string TaskId,
    string Status,
    string? PlanNumber,
    string? PlanTitle,
    string? Stage,
    string? Model,
    DateTime StartedAt,
    long ElapsedSec,
    string? LastLine,
    string? WaitingFor,
    string? Pool,
    string? HeldBy,
    IReadOnlyList<BoardRepoDto> Repos,
    string ProjectName,
    // Plan 0017: what the card's strip and bar need. Activity is review, readback, implement or verify (the role
    // of the running or waiting hop) and is null when no hop runs or the card is not running; Queued is true while
    // that hop waits for a pool slot.
    string? Activity,
    bool Queued,
    int? Phase,
    int? PhaseCount,
    int PhasesDone,
    long? HopElapsedSec,
    long? TypicalSec);
