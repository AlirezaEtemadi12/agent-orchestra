using Orchestra.Api.Common.Hosting;

namespace Orchestra.Api.Modules.Projects.Features.CheckFolder;

/// <summary>Plan 0015 D1: <c>Required</c> is the items Orchestra needs, always listed; the rest appear
/// only when found.</summary>
public sealed record FolderCheckItemDto(string Name, string Kind, bool Found, bool InEachRepo = false, bool Required = false);

public sealed record RepoKnowledgeDto(string Repo, bool Found);

/// <summary>Plan 0009 D4/D7: the check never fails, it answers <c>visible: false</c> for a path it cannot
/// reach, and <c>isReady</c> is the config-file rule.</summary>
public sealed record FolderCheckDto(
    bool Exists,
    bool IsAbsolute,
    IReadOnlyList<FolderCheckItemDto> Items,
    IReadOnlyList<string> Repos,
    string SuggestedRunsPath,
    IReadOnlyList<RepoKnowledgeDto> RepoKnowledge,
    string HostPath,
    string SuggestedName,
    bool IsReady,
    bool Visible);

/// <summary>Existence only — never a file's content. The check never writes; setup does (ADR 0009).</summary>
public static class FolderCheck
{
    private const int ReposMax = 20;

    /// <summary>Plan 0015 D1: what Orchestra needs, so these always carry found/missing.</summary>
    private static readonly (string Name, string Kind)[] RequiredItems =
    [
        ("AGENTS.md", "file"),
        (".ai/", "folder"),
        (".orchestra/", "folder"),
    ];

    /// <summary>Plan 0015 D1: what an agent writes for itself. Needs nothing from the owner, so a row
    /// appears only when the thing is there.</summary>
    private static readonly (string Name, string Kind)[] OptionalItems =
    [
        ("CLAUDE.md", "file"),
        (".claude/", "folder"),
        (".cursor/", "folder"),
        (".cursorrules", "file"),
        (".github/copilot-instructions.md", "file"),
        ("orchestrator/", "folder"),
    ];

    /// <summary>Plan 0009 D7: ready means the config file exists, in either layout.</summary>
    public static bool IsReady(string folder)
    {
        return File.Exists(Path.Combine(folder, ".orchestra", "orchestrator.json"))
            || File.Exists(Path.Combine(folder, "orchestrator", "orchestrator.json"));
    }

    public static bool IsRepo(string folder)
    {
        return Directory.Exists(Path.Combine(folder, ".git"))
            || File.Exists(Path.Combine(folder, ".git"));
    }

    public static FolderCheckDto Run(string? rootPath)
    {
        var typed = (rootPath ?? string.Empty).Trim();
        var isAbsolute = LocalPaths.LooksAbsolute(typed);

        if (typed.Length == 0 || !Path.IsPathRooted(typed))
        {
            return Invisible(isAbsolute, typed, SuggestedName(typed));
        }

        string full;

        try
        {
            full = Path.GetFullPath(typed);
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return Invisible(isAbsolute, typed, SuggestedName(typed));
        }

        if (!Directory.Exists(full))
        {
            return new FolderCheckDto(
                Exists: false,
                IsAbsolute: isAbsolute,
                Items: NotThere(),
                Repos: [],
                SuggestedRunsPath: Path.Combine(full, ".orchestra", "runs"),
                RepoKnowledge: [],
                HostPath: full,
                SuggestedName: SuggestedName(typed),
                IsReady: false,
                Visible: true);
        }

        var repos = Repos(full);

        var knowledge = repos
            .Select(repo => new RepoKnowledgeDto(repo, Directory.Exists(KnowledgeFolder(full, repo))))
            .ToList();

        var rootKnowledge = Directory.Exists(Path.Combine(full, ".ai"));
        var eachRepoKnowledge = repos.Count > 0
            && repos.All(repo => Directory.Exists(KnowledgeFolder(full, repo)));

        var rootAgents = File.Exists(Path.Combine(full, "AGENTS.md"));
        var eachRepoAgents = repos.Count > 0
            && repos.All(repo => File.Exists(Path.Combine(full, repo == "." ? "AGENTS.md" : Path.Combine(repo, "AGENTS.md"))));

        var items = RequiredItems
            .Select(item => item.Name switch
            {
                ".ai/" => new FolderCheckItemDto(
                    item.Name,
                    item.Kind,
                    rootKnowledge || eachRepoKnowledge,
                    InEachRepo: !rootKnowledge && eachRepoKnowledge,
                    Required: true),
                "AGENTS.md" => new FolderCheckItemDto(
                    item.Name,
                    item.Kind,
                    rootAgents || eachRepoAgents,
                    InEachRepo: !rootAgents && eachRepoAgents,
                    Required: true),
                _ => new FolderCheckItemDto(item.Name, item.Kind, Exists(full, item.Name, item.Kind), Required: true),
            })
            .ToList();

        foreach (var item in OptionalItems)
        {
            if (Exists(full, item.Name, item.Kind))
            {
                items.Add(new FolderCheckItemDto(item.Name, item.Kind, Found: true));
            }
        }

        var orchestratorRuns = Path.Combine(full, "orchestrator", "runs");
        var suggested = Directory.Exists(orchestratorRuns)
            ? orchestratorRuns
            : Path.Combine(full, ".orchestra", "runs");

        return new FolderCheckDto(
            Exists: true,
            IsAbsolute: isAbsolute,
            Items: items,
            Repos: repos,
            SuggestedRunsPath: suggested,
            RepoKnowledge: knowledge,
            HostPath: full,
            SuggestedName: SuggestedName(typed),
            IsReady: IsReady(full),
            Visible: true);
    }

    private static FolderCheckDto Invisible(bool isAbsolute, string hostPath, string suggestedName)
    {
        return new FolderCheckDto(
            Exists: false,
            IsAbsolute: isAbsolute,
            Items: NotThere(),
            Repos: [],
            SuggestedRunsPath: string.Empty,
            RepoKnowledge: [],
            HostPath: hostPath,
            SuggestedName: suggestedName,
            IsReady: false,
            Visible: false);
    }

    /// <summary>Plan 0015 D1: a folder that is not there asks only for what Orchestra needs.</summary>
    private static List<FolderCheckItemDto> NotThere()
    {
        return [.. RequiredItems.Select(item => new FolderCheckItemDto(item.Name, item.Kind, Found: false, Required: true))];
    }

    private static string SuggestedName(string typed)
    {
        var normalized = LocalPaths.Normalize(typed);

        if (normalized.Length == 0)
        {
            return string.Empty;
        }

        var separator = normalized.LastIndexOf('/');

        return separator < 0 ? normalized : normalized[(separator + 1)..];
    }

    private static bool Exists(string full, string name, string kind)
    {
        var target = Path.Combine(full, name.TrimEnd('/').Replace('/', Path.DirectorySeparatorChar));

        return kind == "folder" ? Directory.Exists(target) : File.Exists(target);
    }

    /// <summary><c>.git</c> in the root means the root is the repo; otherwise every direct subfolder that
    /// holds <c>.git</c>, sorted, at most 20. <c>.orchestra</c> is never a repo of the project: setup makes
    /// it a repo of its own in a workspace (plan 0012 D8).</summary>
    private static List<string> Repos(string full)
    {
        if (Directory.Exists(Path.Combine(full, ".git")))
        {
            return ["."];
        }

        try
        {
            return [.. Directory.EnumerateDirectories(full)
                .Order(StringComparer.OrdinalIgnoreCase)
                .Where(folder => Directory.Exists(Path.Combine(folder, ".git")) || File.Exists(Path.Combine(folder, ".git")))
                .Select(folder => Path.GetFileName(folder))
                // .orchestra is the orchestrator's folder; setup makes it a repo of its own in a
                // workspace (plan 0012 D8), but it is never one of the project's repos.
                .Where(name => !string.Equals(name, ".orchestra", StringComparison.OrdinalIgnoreCase))
                .Take(ReposMax)];
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static string KnowledgeFolder(string full, string repo)
    {
        return repo == "."
            ? Path.Combine(full, ".ai")
            : Path.Combine(full, repo, ".ai");
    }
}
