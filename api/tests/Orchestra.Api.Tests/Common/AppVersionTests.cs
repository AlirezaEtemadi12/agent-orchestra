using Microsoft.AspNetCore.Mvc;
using Orchestra.Api.Common;
using Orchestra.Api.Modules.Health;

namespace Orchestra.Api.Tests.Common;

/// <summary>Plan 0019 D8/D9: the version the app reports is the one publish.ps1 wrote into the assembly.</summary>
public sealed class AppVersionTests
{
    [Fact]
    public void A_published_build_splits_the_version_from_the_short_commit()
    {
        var (version, commit, builtAt) = AppVersion.Parse(
            "0.1.214+b1719b3f00e2a4c",
            "2026-11-26T15:22:00.0000000Z");

        version.Should().Be("0.1.214");
        commit.Should().Be("b1719b3");
        builtAt.Should().Be(new DateTimeOffset(2026, 11, 26, 15, 22, 0, TimeSpan.Zero));
    }

    [Fact]
    public void A_dirty_build_keeps_the_dirty_mark()
    {
        var (version, commit, _) = AppVersion.Parse("0.1.214+b1719b3-dirty", null);

        version.Should().Be("0.1.214");
        commit.Should().Be("b1719b3-dirty");
    }

    [Fact]
    public void A_build_from_source_has_no_commit()
    {
        var (version, commit, builtAt) = AppVersion.Parse("0.1.0", null);

        version.Should().Be("0.1.0");
        commit.Should().BeNull();
        builtAt.Should().BeNull();
    }

    [Fact]
    public void A_missing_or_garbage_build_time_is_null()
    {
        AppVersion.Parse("0.1.214+b1719b3", "not a time").BuiltAtUtc.Should().BeNull();
        AppVersion.Parse("0.1.214+b1719b3", "").BuiltAtUtc.Should().BeNull();
    }

    [Fact]
    public void No_informational_version_is_0_0_0()
    {
        AppVersion.Parse(null, null).Version.Should().Be("0.0.0");
        AppVersion.Parse("", null).Version.Should().Be("0.0.0");
    }

    [Fact]
    public void The_controller_returns_the_version_this_assembly_carries()
    {
        var result = new VersionController().Get().Should().BeOfType<OkObjectResult>().Subject;
        var version = result.Value!.GetType().GetProperty("version")!.GetValue(result.Value) as string;

        version.Should().NotBeNullOrWhiteSpace();
    }
}
