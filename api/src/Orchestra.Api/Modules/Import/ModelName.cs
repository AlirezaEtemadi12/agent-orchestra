namespace Orchestra.Api.Modules.Import;

public static class ModelName
{
    /// <summary>opencode:opencode-go/glm-5.3-flash → (opencode, opencode-go/glm-5.3-flash).</summary>
    public static (string? Adapter, string Model) Split(string? raw)
    {
        var text = raw?.Trim();

        if (string.IsNullOrEmpty(text))
        {
            return (null, string.Empty);
        }

        var separator = text.IndexOf(':', StringComparison.Ordinal);

        if (separator <= 0 || separator == text.Length - 1)
        {
            return (null, text);
        }

        return (text[..separator], text[(separator + 1)..]);
    }

    /// <summary>Plan 0021 D5: a verdict word in the model field (PASS, FAIL, NO_VERDICT, …) is not a model.</summary>
    public static bool IsVerdictWord(string? model)
    {
        if (string.IsNullOrEmpty(model))
        {
            return false;
        }

        foreach (var character in model)
        {
            if (!((character >= 'A' && character <= 'Z') || character == '_'))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Plan 0021 D9: the name a model is compared by - after the last route separator, without one
    /// trailing <c>-free</c>. <c>opencode-go/deepseek-v4.1-flash</c> → <c>deepseek-v4.1-flash</c>.</summary>
    public static string Base(string model)
    {
        if (string.IsNullOrEmpty(model))
        {
            return model;
        }

        var slash = model.LastIndexOf('/');
        var name = slash >= 0 ? model[(slash + 1)..] : model;

        return name.EndsWith("-free", StringComparison.OrdinalIgnoreCase) ? name[..^5] : name;
    }
}
