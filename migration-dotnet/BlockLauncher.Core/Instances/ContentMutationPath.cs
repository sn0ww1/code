namespace BlockLauncher.Core.Instances;

public static class ContentMutationPath
{
    public static string Canonicalize(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var normalized = path.Replace('\\', '/');
        return normalized.EndsWith(".disabled", StringComparison.Ordinal)
            ? normalized[..^".disabled".Length]
            : normalized;
    }

    public static string GetFileName(string path)
    {
        var canonical = Canonicalize(path);
        var index = canonical.LastIndexOf('/');
        var name = index >= 0 ? canonical[(index + 1)..] : canonical;
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidDataException("Invalid content filename.");
        return name;
    }
}
