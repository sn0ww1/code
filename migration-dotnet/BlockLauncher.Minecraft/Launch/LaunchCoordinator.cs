using System.Globalization;

namespace BlockLauncher.Minecraft.Launch;

/// <summary>
/// Validates a resolved Minecraft launch profile and starts Java with a deterministic,
/// shell-free argument list. Downloading/installing files and account authentication
/// must be completed by the caller before this coordinator is invoked.
/// </summary>
public sealed class LaunchCoordinator
{
    public LaunchProcess Start(
        LaunchRequest request,
        LaunchProfile profile,
        IReadOnlyDictionary<string, string> tokens)
    {
        LaunchValidation.Validate(request);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(tokens);

        if (string.IsNullOrWhiteSpace(profile.MainClass))
            throw new LaunchException("Minecraft main class is missing.");
        if (profile.ClassPath is null || profile.ClassPath.Count == 0)
            throw new LaunchException("Minecraft classpath is empty.");
        if (profile.ClassPath.Any(string.IsNullOrWhiteSpace))
            throw new LaunchException("Minecraft classpath contains an empty entry.");
        if (profile.Arguments is null)
            throw new LaunchException("Minecraft game arguments are missing.");

        var classPath = string.Join(Path.PathSeparator, profile.ClassPath.Select(Path.GetFullPath));
        var nativeDirectory = Path.Combine(request.InstancePath, "natives");
        Directory.CreateDirectory(nativeDirectory);

        var vmArguments = new LaunchArgumentBuilder()
            .Add($"-Xms{request.MinimumMemoryMb.ToString(CultureInfo.InvariantCulture)}M")
            .Add($"-Xmx{request.MaximumMemoryMb.ToString(CultureInfo.InvariantCulture)}M")
            .Add($"-Djava.library.path={nativeDirectory}")
            .Add("-cp")
            .Add(classPath)
            .Build();

        var gameArguments = profile.Arguments
            .Select(argument => LaunchTokenReplacer.Replace(argument, tokens))
            .Concat(request.ExtraArguments)
            .ToArray();

        var allArguments = new LaunchArgumentBuilder()
            .AddRange(vmArguments)
            .Add(profile.MainClass)
            .AddRange(gameArguments)
            .Build();

        var startInfo = JavaProcessStartInfo.Create(
            request.JavaExecutable,
            request.InstancePath,
            allArguments,
            request.Environment);

        return LaunchProcess.Start(startInfo);
    }
}
