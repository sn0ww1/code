using System.Diagnostics;

namespace BlockLauncher.Minecraft.Launch;

/// <summary>Builds a shell-free Java process configuration using argument-list semantics.</summary>
public static class JavaProcessStartInfo
{
    public static ProcessStartInfo Create(
        string executable,
        string workingDirectory,
        IEnumerable<string> args,
        IReadOnlyDictionary<string, string>? environment = null)
    {
        if (string.IsNullOrWhiteSpace(executable))
            throw new ArgumentException("Java executable path is required.", nameof(executable));
        if (!File.Exists(executable))
            throw new FileNotFoundException("Java executable was not found.", executable);
        if (string.IsNullOrWhiteSpace(workingDirectory) || !Directory.Exists(workingDirectory))
            throw new DirectoryNotFoundException("Minecraft working directory does not exist.");
        ArgumentNullException.ThrowIfNull(args);

        var info = new ProcessStartInfo(executable)
        {
            WorkingDirectory = Path.GetFullPath(workingDirectory),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        foreach (var arg in args)
        {
            if (arg is null)
                throw new ArgumentException("Java arguments cannot contain null values.", nameof(args));
            info.ArgumentList.Add(arg);
        }

        if (environment is not null)
        {
            foreach (var pair in environment)
            {
                if (string.IsNullOrWhiteSpace(pair.Key) || pair.Key.Contains('='))
                    throw new ArgumentException("Environment variable names must be non-empty and cannot contain '='.", nameof(environment));
                if (pair.Value is null)
                    throw new ArgumentException($"Environment variable '{pair.Key}' has a null value.", nameof(environment));
                info.Environment[pair.Key] = pair.Value;
            }
        }

        return info;
    }
}
