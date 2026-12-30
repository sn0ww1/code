namespace BlockLauncher.Core.Instances;

/// <summary>Filesystem/content-store boundary required for safe staged mutations.</summary>
public interface IContentFileChangeStore
{
    Task<PreparedContentMutation> PrepareAsync(ContentMutationRequest request, CancellationToken cancellationToken = default);
    Task ApplyAsync(PreparedContentMutation change, CancellationToken cancellationToken = default);
    Task CommitAsync(PreparedContentMutation change, string? instanceFileId, CancellationToken cancellationToken = default);
    Task RollbackAsync(PreparedContentMutation change, CancellationToken cancellationToken = default);
}
