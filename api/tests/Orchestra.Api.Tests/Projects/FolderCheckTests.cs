using Orchestra.Api.Modules.Projects.Features.CheckFolder;

namespace Orchestra.Api.Tests.Projects;

public sealed class FolderCheckTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"orchestra-check-{Guid.NewGuid():n}");

    [Fact]
    public void Each_required_item_is_found_or_missing_and_an_agent_file_is_listed_when_found()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Path.Combine(_root, "CLAUDE.md"), "x");
        Directory.CreateDirectory(Path.Combine(_root, ".git"));

        var check = FolderCheck.Run(_root);

        check.Exists.Should().BeTrue();
        check.IsAbsolute.Should().BeTrue();
        // Plan 0015 D1: the three Orchestra needs, then what an agent wrote for itself.
        check.Items.Select(item => item.Name).Should().Equal("AGENTS.md", ".ai/", ".orchestra/", "CLAUDE.md");
        check.Items.Where(item => item.Required).Select(item => item.Name)
            .Should().Equal("AGENTS.md", ".ai/", ".orchestra/");
        check.Items.Single(item => item.Name == "CLAUDE.md").Required.Should().BeFalse();
        check.Items.Single(item => item.Name == "CLAUDE.md").Found.Should().BeTrue();
        check.Items.Single(item => item.Name == "AGENTS.md").Found.Should().BeFalse();
    }

    [Fact]
    public void An_empty_folder_lists_the_three_required_items_and_nothing_else()
    {
        Directory.CreateDirectory(_root);

        var check = FolderCheck.Run(_root);

        check.Items.Should().HaveCount(3);
        check.Items.Should().OnlyContain(item => item.Required && !item.Found);
        check.Items.Select(item => item.Name).Should().Equal("AGENTS.md", ".ai/", ".orchestra/");
    }

    [Fact]
    public void An_agent_folder_and_the_old_layout_are_optional_and_found()
    {
        Directory.CreateDirectory(_root);
        Directory.CreateDirectory(Path.Combine(_root, ".cursor"));
        Directory.CreateDirectory(Path.Combine(_root, "orchestrator"));

        var check = FolderCheck.Run(_root);

        check.Items.Select(item => item.Name).Should().Equal(
            "AGENTS.md", ".ai/", ".orchestra/", ".cursor/", "orchestrator/");
        check.Items.Where(item => !item.Required).Should().OnlyContain(item => item.Found);
    }

    [Fact]
    public void A_folder_with_no_agent_files_has_no_optional_item()
    {
        Directory.CreateDirectory(_root);
        Directory.CreateDirectory(Path.Combine(_root, ".ai"));
        Directory.CreateDirectory(Path.Combine(_root, ".orchestra"));
        File.WriteAllText(Path.Combine(_root, "AGENTS.md"), "x");

        var check = FolderCheck.Run(_root);

        check.Items.Should().HaveCount(3);
        check.Items.Should().OnlyContain(item => item.Required);
        check.Items.Should().OnlyContain(item => item.Found);
    }

    [Fact]
    public void Repos_come_from_the_root_git_or_its_subfolders()
    {
        Directory.CreateDirectory(_root);
        Directory.CreateDirectory(Path.Combine(_root, ".git"));

        FolderCheck.Run(_root).Repos.Should().Equal(".");

        Directory.Delete(Path.Combine(_root, ".git"));

        foreach (var name in new[] { "web", "api" })
        {
            Directory.CreateDirectory(Path.Combine(_root, name, ".git"));
        }

        FolderCheck.Run(_root).Repos.Should().Equal("api", "web");

        // Setup makes .orchestra a repo in a workspace (plan 0012 D8); it never counts as one of the repos.
        Directory.CreateDirectory(Path.Combine(_root, ".orchestra", ".git"));

        FolderCheck.Run(_root).Repos.Should().Equal("api", "web");
    }

    [Fact]
    public void The_suggested_runs_path_prefers_orchestrator_then_orchestra()
    {
        Directory.CreateDirectory(_root);
        FolderCheck.Run(_root).SuggestedRunsPath.Should().Be(Path.Combine(_root, ".orchestra", "runs"));

        Directory.CreateDirectory(Path.Combine(_root, "orchestrator", "runs"));
        FolderCheck.Run(_root).SuggestedRunsPath.Should().Be(Path.Combine(_root, "orchestrator", "runs"));
    }

    [Fact]
    public void A_missing_folder_and_a_relative_path_are_not_errors()
    {
        var missing = FolderCheck.Run(Path.Combine(_root, "nope"));

        missing.Exists.Should().BeFalse();
        missing.IsAbsolute.Should().BeTrue();
        missing.Items.Should().OnlyContain(item => !item.Found);

        var relative = FolderCheck.Run(".orchestra/runs");

        relative.Exists.Should().BeFalse();
        relative.IsAbsolute.Should().BeFalse();
        relative.Items.Should().HaveCount(3);
        relative.Items.Should().OnlyContain(item => item.Required && !item.Found);
    }

    [Fact]
    public void Repo_knowledge_is_reported_per_repo()
    {
        Directory.CreateDirectory(_root);
        Directory.CreateDirectory(Path.Combine(_root, "api", ".git"));
        Directory.CreateDirectory(Path.Combine(_root, "api", ".ai"));
        Directory.CreateDirectory(Path.Combine(_root, "web", ".git"));

        var check = FolderCheck.Run(_root);

        check.RepoKnowledge.Should().BeEquivalentTo(
        [
            new RepoKnowledgeDto("api", true),
            new RepoKnowledgeDto("web", false),
        ]);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
