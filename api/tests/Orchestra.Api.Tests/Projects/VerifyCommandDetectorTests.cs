using Orchestra.Api.Modules.Projects.Features.Setup;

namespace Orchestra.Api.Tests.Projects;

public sealed class VerifyCommandDetectorTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"orchestra-verify-{Guid.NewGuid():n}");

    public VerifyCommandDetectorTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void A_solution_means_the_dotnet_commands()
    {
        File.WriteAllText(Path.Combine(Folder("sln"), "App.sln"), string.Empty);
        File.WriteAllText(Path.Combine(Folder("slnx"), "App.slnx"), string.Empty);

        VerifyCommandDetector.Detect(Path.Combine(_root, "sln"))
            .Should().Equal("dotnet build", "dotnet test");
        VerifyCommandDetector.Detect(Path.Combine(_root, "slnx"))
            .Should().Equal("dotnet build", "dotnet test");
    }

    [Fact]
    public void A_package_json_means_one_command_per_script_it_has_in_order()
    {
        Package("npm", "{\"scripts\":{\"build\":\"x\",\"test\":\"x\",\"typecheck\":\"x\"}}");

        VerifyCommandDetector.Detect(Path.Combine(_root, "npm"))
            .Should().Equal("npm run typecheck", "npm run test", "npm run build");
    }

    [Fact]
    public void Both_means_dotnet_first()
    {
        var folder = Folder("both");
        File.WriteAllText(Path.Combine(folder, "App.sln"), string.Empty);
        File.WriteAllText(Path.Combine(folder, "package.json"), "{\"scripts\":{\"test\":\"x\"}}");

        VerifyCommandDetector.Detect(folder)
            .Should().Equal("dotnet build", "dotnet test", "npm run test");
    }

    [Fact]
    public void One_folder_down_gives_the_dotnet_and_npm_commands_with_their_folder()
    {
        File.WriteAllText(Path.Combine(Folder("api"), "X.slnx"), string.Empty);
        Package("ui", "{\"scripts\":{\"lint\":\"x\",\"test\":\"x\"}}");

        VerifyCommandDetector.Detect(_root).Should().Equal(
            "dotnet build api/X.slnx",
            "dotnet test api/X.slnx",
            "npm --prefix ui run lint",
            "npm --prefix ui run test");
    }

    [Fact]
    public void A_hidden_dependency_or_build_folder_one_down_is_skipped()
    {
        foreach (var name in new[] { ".hidden", "node_modules", "bin", "obj" })
        {
            File.WriteAllText(Path.Combine(Folder(name), "X.slnx"), string.Empty);
        }

        VerifyCommandDetector.Detect(_root).Should().BeEmpty();
    }

    [Fact]
    public void A_folder_with_its_own_package_json_does_not_look_one_down()
    {
        Package("own", "{\"scripts\":{\"test\":\"x\"}}");
        File.WriteAllText(Path.Combine(Folder("own/api"), "X.slnx"), string.Empty);

        VerifyCommandDetector.Detect(Path.Combine(_root, "own")).Should().Equal("npm run test");
    }

    [Fact]
    public void A_slnx_wins_over_a_sln_in_the_same_folder_one_down()
    {
        var folder = Folder("both");

        File.WriteAllText(Path.Combine(folder, "B.sln"), string.Empty);
        File.WriteAllText(Path.Combine(folder, "A.slnx"), string.Empty);

        VerifyCommandDetector.Detect(_root).Should().Equal("dotnet build both/A.slnx", "dotnet test both/A.slnx");
    }

    [Fact]
    public void Nothing_found_and_an_unreadable_package_give_an_empty_list()
    {
        VerifyCommandDetector.Detect(Folder("empty")).Should().BeEmpty();

        Package("broken", "not json");
        VerifyCommandDetector.Detect(Path.Combine(_root, "broken")).Should().BeEmpty();

        Package("noscripts", "{\"name\":\"x\"}");
        VerifyCommandDetector.Detect(Path.Combine(_root, "noscripts")).Should().BeEmpty();
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    private string Folder(string name)
    {
        var path = Path.Combine(_root, name);
        Directory.CreateDirectory(path);

        return path;
    }

    private void Package(string folder, string text)
    {
        File.WriteAllText(Path.Combine(Folder(folder), "package.json"), text);
    }
}
