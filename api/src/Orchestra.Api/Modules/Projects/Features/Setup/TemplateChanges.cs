using System.Text.Json;
using System.Text.RegularExpressions;

namespace Orchestra.Api.Modules.Projects.Features.Setup;

/// <summary>One numbered rule change in the template's <c>CHANGES.md</c>.</summary>
public sealed record TemplateChange(int Number, string Title, string Body);

/// <summary>Plan 0016 D9 / §6.3.2: <c>engine/templates/project/CHANGES.md</c> lists the rule changes a project
/// applies to its own files (workflow, plan template). Setup hands the entries newer than the project's
/// <c>templateVersion</c> to the owner as one prompt for an agent working in that project.</summary>
public static class TemplateChanges
{
    private static readonly Regex Heading = new(@"^## (\d+) - (.+)$", RegexOptions.Compiled);

    /// <summary>The entries, in file order; empty when the template has no file.</summary>
    public static IReadOnlyList<TemplateChange> Read(TemplateSet templates)
    {
        var path = Path.Combine(templates.Root, "CHANGES.md");

        if (!templates.IsAvailable || !File.Exists(path))
        {
            return [];
        }

        var changes = new List<TemplateChange>();
        var number = 0;
        var title = string.Empty;
        var body = new List<string>();

        void Close()
        {
            if (number > 0)
            {
                changes.Add(new TemplateChange(number, title, string.Join("\n", body).Trim()));
            }
        }

        foreach (var raw in File.ReadAllText(path, System.Text.Encoding.UTF8).Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            var match = Heading.Match(line);

            if (match.Success)
            {
                Close();
                number = int.Parse(match.Groups[1].Value);
                title = match.Groups[2].Value.Trim();
                body = [];

                continue;
            }

            if (number > 0)
            {
                body.Add(line);
            }
        }

        Close();

        return changes;
    }

    public static int Latest(IReadOnlyList<TemplateChange> changes)
    {
        return changes.Count == 0 ? 0 : changes.Max(change => change.Number);
    }

    /// <summary>The bodies of the entries newer than <paramref name="after"/>, each with its heading.</summary>
    public static string Prompt(IReadOnlyList<TemplateChange> changes, int after)
    {
        var newer = changes.Where(change => change.Number > after).ToList();

        if (newer.Count == 0)
        {
            return string.Empty;
        }

        return string.Join(
            "\n\n",
            newer.Select(change => $"## {change.Number} - {change.Title}\n\n{change.Body}"));
    }

    /// <summary>The project's <c>templateVersion</c>, or 0 when it is absent, unreadable or not an integer.</summary>
    public static int ProjectVersion(string orchestratorJsonPath)
    {
        if (!File.Exists(orchestratorJsonPath))
        {
            return 0;
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(orchestratorJsonPath));

            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("templateVersion", out var version)
                && version.ValueKind == JsonValueKind.Number
                && version.TryGetInt32(out var number)
                ? number
                : 0;
        }
        catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }
}
