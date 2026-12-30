namespace BlockLauncher.Minecraft.Launch;

/// <summary>Expands placeholders in Minecraft version and game argument templates.</summary>
public static class LaunchTokenReplacer
{
    /// <summary>
    /// Replaces both standard ${name} placeholders and plain {name} placeholders.
    /// Dictionary keys may be supplied with or without the surrounding placeholder syntax.
    /// Unknown placeholders are preserved so callers can report unsupported metadata.
    /// </summary>
    public static string Replace(string value, IReadOnlyDictionary<string, string> tokens)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(tokens);

        foreach (var pair in tokens)
        {
            if (string.IsNullOrEmpty(pair.Key))
                continue;

            var key = pair.Key;
            var rawKey = key.StartsWith("${", StringComparison.Ordinal) && key.EndsWith('}')
                ? key[2..^1]
                : key.StartsWith('{') && key.EndsWith('}')
                    ? key[1..^1]
                    : key;

            value = value.Replace("${" + rawKey + "}", pair.Value ?? string.Empty, StringComparison.Ordinal);
            value = value.Replace("{" + rawKey + "}", pair.Value ?? string.Empty, StringComparison.Ordinal);
        }

        return value;
    }
}
