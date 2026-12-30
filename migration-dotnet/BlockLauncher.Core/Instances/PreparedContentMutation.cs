namespace BlockLauncher.Core.Instances;

/// <summary>Opaque staged file-store operation. It must be rollback-capable until Commit succeeds.</summary>
public sealed record PreparedContentMutation(
    string InstanceId,
    string TargetRelativePath,
    string? PreviousRelativePath,
    bool Enabled,
    string? StoredObjectId,
    string? Sha1,
    long? Size,
    string? ProjectType,
    ContentSourceKind SourceKind,
    string? ProjectId,
    string? VersionId,
    ContentMutationKind Kind);
