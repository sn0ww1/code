namespace BlockLauncher.Storage.Instances;

/// <summary>Stable identity inputs used when matching a discovered file to persisted metadata.</summary>
public sealed record InstanceContentFileIdentity(string InstanceId, string RelativePath)
{
    public static InstanceContentFileIdentity Create(string instanceId, string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        return new(instanceId, InstanceContentPath.Normalize(relativePath));
    }
}
