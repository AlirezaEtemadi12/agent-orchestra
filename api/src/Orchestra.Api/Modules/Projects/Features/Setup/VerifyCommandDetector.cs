using System.Text.Json;

namespace Orchestra.Api.Modules.Projects.Features.Setup;

/// <summary>Plan 0012 D11: what the form is prefilled with. A solution means the .NET commands; a
/// package.json means one npm script per command it actually has; both means .NET first. Plan 0015 D8:
/// a folder that has neither looks one folder down, because a single-repo project can keep `api/` and
/// `ui/` side by side.</summary>
public static class VerifyCommandDetector
{
    private static readonly string[] NpmScripts = ["typecheck", "lint", "test", "build"];

    private static readonly string[] SkippedFolders = ["node_modules", "bin", "obj"];

    public static IReadOnlyList<string> Detect(string repoFolder)
    {
        if (string.IsNullOrWhiteSpace(repoFolder))
        {
            return [];
        }

        if (!HasSolution(repoFolder) && !File.Exists(Path.Combine(repoFolder, "package.json")))
        {
            return OneFolderDown(repoFolder);
        }

        var commands = new List<string>();

        if (HasSolution(repoFolder))
        {
            commands.Add("dotnet build");
            commands.Add("dotnet test");
        }

        commands.AddRange(NpmScriptsIn(repoFolder).Select(name => $"npm run {name}"));

        return commands;
    }

    /// <summary>Plan 0015 D8: .NET subfolders first, then npm, each sorted by folder name; paths use `/`.</summary>
    private static IReadOnlyList<string> OneFolderDown(string folder)
    {
        if (!Directory.Exists(folder))
        {
            return [];
        }

        var subfolders = Directory.EnumerateDirectories(folder)
            .Select(path => Path.GetFileName(path))
            .Where(name => !name.StartsWith('.')
                && !SkippedFolders.Contains(name, StringComparer.OrdinalIgnoreCase))
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var commands = new List<string>();

        foreach (var name in subfolders)
        {
            // A solution at the top of the subfolder, its .slnx before its .sln, so `dotnet build` runs it
            // from the repo root.
            var solution = SolutionFile(Path.Combine(folder, name));

            if (solution is not null)
            {
                commands.Add($"dotnet build {name}/{solution}");
                commands.Add($"dotnet test {name}/{solution}");
            }
        }

        foreach (var name in subfolders)
        {
            commands.AddRange(NpmScriptsIn(Path.Combine(folder, name)).Select(script => $"npm --prefix {name} run {script}"));
        }

        return commands;
    }

    private static bool HasSolution(string folder)
    {
        if (!Directory.Exists(folder))
        {
            return false;
        }

        return Directory.EnumerateFiles(folder, "*.slnx", SearchOption.TopDirectoryOnly).Any()
            || Directory.EnumerateFiles(folder, "*.sln", SearchOption.TopDirectoryOnly).Any();
    }

    private static string? SolutionFile(string folder)
    {
        if (!Directory.Exists(folder))
        {
            return null;
        }

        var slnx = Directory.EnumerateFiles(folder, "*.slnx", SearchOption.TopDirectoryOnly)
            .Select(path => Path.GetFileName(path))
            .Order(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();

        if (slnx is not null)
        {
            return slnx;
        }

        return Directory.EnumerateFiles(folder, "*.sln", SearchOption.TopDirectoryOnly)
            .Select(path => Path.GetFileName(path))
            .Order(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();
    }

    private static IReadOnlyList<string> NpmScriptsIn(string folder)
    {
        var package = Path.Combine(folder, "package.json");

        if (!File.Exists(package))
        {
            return [];
        }

        JsonDocument document;

        try
        {
            document = JsonDocument.Parse(File.ReadAllText(package));
        }
        catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
        {
            return [];
        }

        using (document)
        {
            if (!document.RootElement.TryGetProperty("scripts", out var scripts)
                || scripts.ValueKind != JsonValueKind.Object)
            {
                return [];
            }

            return
            [
                .. NpmScripts
                    .Where(name => scripts.TryGetProperty(name, out _)),
            ];
        }
    }
}
