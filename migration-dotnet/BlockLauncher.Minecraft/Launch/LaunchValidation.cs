namespace BlockLauncher.Minecraft.Launch;

/// <summary>Validates launch requests before Java process creation.</summary>
public static class LaunchValidation
{
    public static void Validate(LaunchRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.InstancePath))
            throw new ArgumentException("Instance path is required.", nameof(request));
        if (!Directory.Exists(request.InstancePath))
            throw new DirectoryNotFoundException($"Minecraft instance directory does not exist: {request.InstancePath}");
        if (string.IsNullOrWhiteSpace(request.VersionId))
            throw new ArgumentException("Version id is required.", nameof(request));
        if (string.IsNullOrWhiteSpace(request.JavaExecutable))
            throw new ArgumentException("Java executable path is required.", nameof(request));
        if (!File.Exists(request.JavaExecutable))
            throw new FileNotFoundException("Java executable was not found.", request.JavaExecutable);

        new MemorySettings(request.MinimumMemoryMb, request.MaximumMemoryMb).Validate();

        if (request.ExtraArguments is null)
            throw new ArgumentException("Extra arguments collection cannot be null.", nameof(request));
        if (request.Environment is null)
            throw new ArgumentException("Environment collection cannot be null.", nameof(request));

        foreach (var pair in request.Environment)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || pair.Key.Contains('='))
                throw new ArgumentException("Environment variable names must be non-empty and cannot contain '='.", nameof(request));
            if (pair.Value is null)
                throw new ArgumentException($"Environment variable '{pair.Key}' has a null value.", nameof(request));
        }
    }
}
