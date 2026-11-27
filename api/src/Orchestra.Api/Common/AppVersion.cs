using System.Globalization;
using System.Reflection;

namespace Orchestra.Api.Common;

/// <summary>Plan 0019 D8: which build this is. <c>publish.ps1</c> passes the commit as
/// <c>SourceRevisionId</c> (the SDK appends it after <c>+</c> in the informational version) and the build
/// time as an <c>AssemblyMetadata</c> item; a build from source has neither.</summary>
public static class AppVersion
{
    private static readonly (string Version, string? Commit, DateTimeOffset? BuiltAtUtc) Current = Read();

    public static string Version => Current.Version;

    public static string? Commit => Current.Commit;

    public static DateTimeOffset? BuiltAtUtc => Current.BuiltAtUtc;

    /// <summary>D8: the informational version before <c>+</c>; the commit after it, cut to seven
    /// characters but keeping a <c>-dirty</c> mark; the time parsed round-trip or null.</summary>
    public static (string Version, string? Commit, DateTimeOffset? BuiltAtUtc) Parse(
        string? informational,
        string? builtAt)
    {
        DateTimeOffset? built = null;

        if (!string.IsNullOrWhiteSpace(builtAt) &&
            DateTimeOffset.TryParse(builtAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
        {
            built = parsed;
        }

        if (string.IsNullOrWhiteSpace(informational))
        {
            return ("0.0.0", null, built);
        }

        var text = informational.Trim();
        var plus = text.IndexOf('+');

        if (plus < 0)
        {
            return (text, null, built);
        }

        var version = text[..plus];
        var raw = text[(plus + 1)..];

        return (version, raw.Length == 0 ? null : Shorten(raw), built);
    }

    private static string Shorten(string raw)
    {
        const string dirty = "-dirty";
        var head = raw.EndsWith(dirty, StringComparison.Ordinal) ? raw[..^dirty.Length] : raw;
        var shortHead = head.Length > 7 ? head[..7] : head;

        return raw.EndsWith(dirty, StringComparison.Ordinal) ? shortHead + dirty : shortHead;
    }

    private static (string Version, string? Commit, DateTimeOffset? BuiltAtUtc) Read()
    {
        var assembly = typeof(AppVersion).Assembly;
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        var builtAt = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "BuiltAtUtc")
            ?.Value;

        return Parse(informational, builtAt);
    }
}
