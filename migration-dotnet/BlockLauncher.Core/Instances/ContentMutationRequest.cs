namespace BlockLauncher.Core.Instances;

public sealed record ContentMutationRequest(
    ContentMutationKind Kind,
    string InstanceId,
    string RelativePath,
    bool? Enabled = null,
    string? StoredObjectId = null,
    string? Sha1 = null,
    long? Size = null,
    string? PreviousRelativePath = null,
    string? ProjectType = null,
    ContentSourceKind SourceKind = ContentSourceKind.Local,
    string? ProjectId = null,
    string? VersionId = null);
