namespace BlockLauncher.Core.Instances;

/// <summary>Database transaction boundary for metadata changes associated with a staged file mutation.</summary>
public interface IContentMutationRepository
{
    Task<ContentMutationResult> CommitMetadataAsync(PreparedContentMutation change, CancellationToken cancellationToken = default);
}
