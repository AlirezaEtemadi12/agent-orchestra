using Orchestra.Api.Modules.Projects.Features.Setup;

namespace Orchestra.Api.Tests.Projects;

/// <summary>Plan 0015 D7: a single-repo key has no spaces, because plan 0013 D3 reads a repo name in a
/// phase heading with <c>[A-Za-z0-9_.-]+</c>.</summary>
public sealed class SetupKeysTests : IDisposable
{
    private readonly SetupTestBed _bed = new();

    [Theory]
    [InlineData("Project Orchestra", "Project-Orchestra")]
    [InlineData("  a  b ", "a-b")]
    [InlineData("!!", "repo")]
    [InlineData("My_App.v2", "My_App.v2")]
    [InlineData("Shop", "Shop")]
    public void A_key_has_no_spaces(string name, string expected)
    {
        SetupPlanner.RepoKey(name).Should().Be(expected);
    }

    [Fact]
    public void A_single_repo_plan_keys_the_commands_by_the_name_without_spaces()
    {
        var root = _bed.Repo("spaced");

        var plan = _bed.Planner.Plan(_bed.Request(root, "My App", "myapp"), root);

        plan.IsSingleRepo.Should().BeTrue();
        plan.VerifyCommands.Keys.Should().Equal("My-App");
    }

    public void Dispose()
    {
        _bed.Dispose();
    }
}
