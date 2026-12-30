namespace BlockLauncher.Storage.Instances;

/// <summary>Immutable summary of a single reconciliation pass.</summary>
public sealed record InstanceContentFileChangeSet(
    string InstanceId,
    DateTimeOffset CompletedAt,
    IReadOnlyList<InstanceContentFileChange> Changes);
