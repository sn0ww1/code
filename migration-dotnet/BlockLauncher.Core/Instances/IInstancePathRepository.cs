namespace BlockLauncher.Core.Instances;

/// <summary>
/// Resolves an instance identifier to a path relative to the configured
/// instances directory. The persistence implementation will be added when
/// the SQLite schema and migration are ported.
/// </summary>
public interface IInstancePathRepository
{
    Task<string?> GetRelativePathAsync(
        string instanceId,
        CancellationToken cancellationToken = default);
}
