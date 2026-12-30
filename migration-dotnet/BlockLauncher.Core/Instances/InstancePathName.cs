namespace BlockLauncher.Core.Instances;

public static class InstancePathName
{
    private static readonly char[] InvalidCharacters = ['/', '\\', '?', '*', ':', '\'', '"', '|', '<', '>', '!'];

    public static string Sanitize(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name.ReplaceAny(InvalidCharacters, '_').TrimEnd('.', ' ');
    }

    private static string ReplaceAny(this string value, char[] characters, char replacement)
    {
        var builder = new System.Text.StringBuilder(value.Length);
        foreach (var character in value)
            builder.Append(Array.IndexOf(characters, character) >= 0 ? replacement : character);
        return builder.ToString();
    }

    public static string WithSuffix(string baseName, int suffix) =>
        suffix <= 0 ? baseName : $"{baseName} ({suffix})";
}
