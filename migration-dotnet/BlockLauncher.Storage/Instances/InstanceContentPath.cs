namespace BlockLauncher.Storage.Instances;

/// <summary>Canonicalizes and validates relative paths within managed content folders.</summary>
public static class InstanceContentPath
{
    private static readonly HashSet<string> Folders = new(StringComparer.Ordinal)
        { "mods", "datapacks", "resourcepacks", "shaderpacks" };

    public static string Normalize(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (Path.IsPathRooted(path) || path.StartsWith('/') || path.StartsWith('\\\\'))
            throw new InvalidDataException("Content path must be relative.");
        var normalized = path.Replace('\\\\', '/');
        var parts = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || parts.Any(p => p is "." or ".." || p.Contains(':')))
            throw new InvalidDataException("Content path must be a file directly inside a managed content folder.");
        if (!Folders.Contains(parts[0]))
            throw new InvalidDataException("Unsupported Minecraft content folder.");
        return string.Join('/', parts);
    }

    public static bool IsEnabledName(string fileName) =>
        !fileName.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase);
}
