namespace BlockLauncher.Core.Instances;

/// <summary>Applies the latest launcher feature marker to every stored instance.</summary>
public sealed class InstanceRefreshService
{
    private readonly IInstanceRepository _instances;
    private readonly string _latestFeatureVersion;

    public InstanceRefreshService(IInstanceRepository instances, string latestFeatureVersion = "migrated_launch_hooks")
    {
        ArgumentNullException.ThrowIfNull(instances);
        ArgumentException.ThrowIfNullOrWhiteSpace(latestFeatureVersion);
        _instances = instances;
        _latestFeatureVersion = latestFeatureVersion;
    }

    public async Task<int> RefreshAllAsync(CancellationToken cancellationToken = default)
    {
        var instances = await _instances.ListAsync(cancellationToken);
        var changed = 0;
        foreach (var instance in instances)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.Equals(instance.LauncherFeatureVersion, _latestFeatureVersion, StringComparison.Ordinal))
                continue;
            await _instances.UpdateAsync(
                instance with { LauncherFeatureVersion = _latestFeatureVersion, Modified = DateTimeOffset.UtcNow.ToUnixTimeSeconds() },
                cancellationToken);
            changed++;
        }
        return changed;
    }
}
