namespace Orchestra.Api.Modules.Projects.Features.Setup;

/// <summary>Plan 0012 D9: the project templates in <c>engine/templates/project/</c>, copied as bytes.
/// The root folder is passed in, so a test can point it at a temp folder.</summary>
public sealed class TemplateSet
{
    public TemplateSet(string root)
    {
        Root = root;
        Files = Enumerate(root);
    }

    public string Root { get; }

    /// <summary>Relative paths with forward slashes, sorted, under <c>knowledge/</c> left out (those go to
    /// the knowledge rows, not into <c>.orchestra/</c>).</summary>
    public IReadOnlyList<string> Files { get; }

    public bool IsAvailable => Root.Length > 0 && Directory.Exists(Root);

    /// <summary>Plan 0016 D8: the files the template owns. Setup updates them in an existing project and keeps the
    /// project's own section; every other template file belongs to the project once it exists.</summary>
    public static bool IsTemplateOwned(string relative)
    {
        return relative.StartsWith("skills/", StringComparison.Ordinal)
            || relative.StartsWith("claude-skills/", StringComparison.Ordinal)
            || relative.StartsWith("prompts/", StringComparison.Ordinal)
            || relative == "run.ps1";
    }

    /// <summary>Plan 0016 D8: the project's own section — from the first line that is exactly "## This project",
    /// "## This workspace" or "## This repository" to the end. Empty when there is none.</summary>
    public static (string Head, string Section) SplitProjectSection(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return (string.Empty, string.Empty);
        }

        string[] headings = ["## This project", "## This workspace", "## This repository"];
        var lines = text.Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            // The skills in the template are CRLF; the line's \r is not part of the heading.
            if (headings.Contains(lines[index].TrimEnd('\r'), StringComparer.Ordinal))
            {
                return (
                    string.Join("\n", lines.Take(index)).TrimEnd(),
                    string.Join("\n", lines.Skip(index)));
            }
        }

        return (text.TrimEnd(), string.Empty);
    }

    public byte[] Read(string relative)
    {
        return File.ReadAllBytes(System.IO.Path.Combine(Root, relative.Replace('/', System.IO.Path.DirectorySeparatorChar)));
    }

    public string ReadText(string relative)
    {
        return File.ReadAllText(
            System.IO.Path.Combine(Root, relative.Replace('/', System.IO.Path.DirectorySeparatorChar)),
            System.Text.Encoding.UTF8);
    }

    private static List<string> Enumerate(string root)
    {
        var files = new List<string>();

        if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
        {
            return files;
        }

        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            var relative = System.IO.Path.GetRelativePath(root, file).Replace('\\', '/');

            // Plan 0016 D9: setup reads CHANGES.md; it is never copied into a project.
            if (relative.StartsWith("knowledge/", StringComparison.Ordinal)
                || string.Equals(relative, "CHANGES.md", StringComparison.Ordinal))
            {
                continue;
            }

            files.Add(relative);
        }

        files.Sort(StringComparer.Ordinal);

        return files;
    }
}
