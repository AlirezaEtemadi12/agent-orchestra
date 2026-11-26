using Orchestra.Api.Modules.Projects.Features.Setup;

namespace Orchestra.Api.Tests.Projects;

/// <summary>Plan 0016 §6.3.6: the template's numbered rule changes and a project's templateVersion.</summary>
public sealed class TemplateChangesTests : IDisposable
{
    private readonly string _root = Path.Combine(AppContext.BaseDirectory, $"changes-{Guid.NewGuid():n}");

    public TemplateChangesTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void Two_entries_parse_and_only_the_newer_one_is_in_the_prompt()
    {
        File.WriteAllText(
            Path.Combine(_root, "CHANGES.md"),
            "# Template changes\n\n## 1 - the executor goes on\n\nFirst change.\n\n## 2 - finished plans\n\nSecond change.\n");

        var changes = TemplateChanges.Read(new TemplateSet(_root));

        changes.Should().HaveCount(2);
        changes[0].Number.Should().Be(1);
        changes[0].Title.Should().Be("the executor goes on");
        changes[0].Body.Should().Be("First change.");
        TemplateChanges.Latest(changes).Should().Be(2);

        var prompt = TemplateChanges.Prompt(changes, after: 1);

        prompt.Should().Contain("## 2 - finished plans").And.Contain("Second change.");
        prompt.Should().NotContain("First change.");
    }

    [Fact]
    public void A_missing_file_is_no_change()
    {
        TemplateChanges.Read(new TemplateSet(_root)).Should().BeEmpty();
        TemplateChanges.Latest([]).Should().Be(0);
        TemplateChanges.Prompt([], 0).Should().BeEmpty();
    }

    [Fact]
    public void The_project_version_is_zero_when_it_is_absent_unreadable_or_not_an_integer()
    {
        var config = Path.Combine(_root, "orchestrator.json");

        TemplateChanges.ProjectVersion(config).Should().Be(0);

        File.WriteAllText(config, "{\"profile\":\"default\"}");
        TemplateChanges.ProjectVersion(config).Should().Be(0);

        File.WriteAllText(config, "{\"templateVersion\":1}");
        TemplateChanges.ProjectVersion(config).Should().Be(1);

        File.WriteAllText(config, "{\"templateVersion\":\"x\"}");
        TemplateChanges.ProjectVersion(config).Should().Be(0);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
