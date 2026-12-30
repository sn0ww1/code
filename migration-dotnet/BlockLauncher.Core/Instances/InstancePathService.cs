namespace BlockLauncher.Core.Instances;

/// <summary>
/// Resolves instance and project paths beneath the launcher's instances root.
/// This is the first isolated C# port of the path-resolution responsibility
/// in Theseus' api/instance/paths.rs.
/// </summary>
public sealed class InstancePathService
{
    private readonly string _instancesRoot;
    private readonly IInstancePathRepository _repository;

    public InstancePathService(
        string instancesRoot,
        IInstancePathRepository repository)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instancesRoot);
        ArgumentNullException.ThrowIfNull(repository);

        _instancesRoot = Path.GetFullPath(instancesRoot);
        _repository = repository;
    }

    public async Task<string> GetFullPathAsync(
        string instanceId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);

        var relativePath = await _repository.GetRelativePathAsync(
            instanceId,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(relativePath))
        {
            throw new KeyNotFoundException(
                $"Unknown Minecraft instance: '{instanceId}'.");
        }

        if (Path.IsPathRooted(relativePath))
        {
            throw new InvalidDataException(
                "The stored instance path must be relative.");
        }

        var fullPath = Path.GetFullPath(
            Path.Combine(_instancesRoot, relativePath));

        EnsureWithinInstancesRoot(fullPath);
        return fullPath;
    }

    public async Task<string> GetProjectPathAsync(
        string instanceId,
        string projectRelativePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectRelativePath);

        if (Path.IsPathRooted(projectRelativePath))
        {
            throw new InvalidDataException(
                "The project path must be relative to its instance.");
        }

        var instancePath = await GetFullPathAsync(
            instanceId,
            cancellationToken);

        var projectPath = Path.GetFullPath(
            Path.Combine(instancePath, projectRelativePath));

        EnsureWithinInstancesRoot(projectPath);

        var relativeToInstance = Path.GetRelativePath(
            instancePath,
            projectPath);

        if (relativeToInstance == ".." ||
            relativeToInstance.StartsWith(
                ".." + Path.DirectorySeparatorChar,
                GetPathComparison()) ||
            Path.IsPathRooted(relativeToInstance))
        {
            throw new InvalidDataException(
                "The project path escapes its Minecraft instance.");
        }

        return projectPath;
    }

    private void EnsureWithinInstancesRoot(string candidatePath)
    {
        var relative = Path.GetRelativePath(_instancesRoot, candidatePath);

        if (relative == ".." ||
            relative.StartsWith(
                ".." + Path.DirectorySeparatorChar,
                GetPathComparison()) ||
            Path.IsPathRooted(relative))
        {
            throw new InvalidDataException(
                "The resolved path escapes the instances directory.");
        }
    }

    private static StringComparison GetPathComparison() =>
        OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
}
