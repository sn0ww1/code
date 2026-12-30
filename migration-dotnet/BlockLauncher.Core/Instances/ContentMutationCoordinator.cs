namespace BlockLauncher.Core.Instances;

/// <summary>
/// Coordinates staged content changes: apply files, commit metadata, then finalize the store.
/// If metadata fails, the file operation is rolled back.
/// </summary>
public sealed class ContentMutationCoordinator
{
    private readonly IContentFileChangeStore _store;
    private readonly IContentMutationRepository _repository;

    public ContentMutationCoordinator(IContentFileChangeStore store, IContentMutationRepository repository)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(repository);
        _store = store;
        _repository = repository;
    }

    public async Task<ContentMutationResult> ExecuteAsync(ContentMutationRequest request, CancellationToken cancellationToken = default)
    {
        ContentMutationValidation.Validate(request);
        var prepared = await _store.PrepareAsync(request, cancellationToken);
        await _store.ApplyAsync(prepared, cancellationToken);
        ContentMutationResult result;
        try
        {
            result = await _repository.CommitMetadataAsync(prepared, cancellationToken);
        }
        catch (Exception commitError)
        {
            try
            {
                await _store.RollbackAsync(prepared, CancellationToken.None);
            }
            catch (Exception rollbackError)
            {
                throw new AggregateException("Content metadata commit failed and filesystem rollback also failed.", commitError, rollbackError);
            }
            throw new ContentMutationException("Content metadata commit failed; staged filesystem changes were rolled back.", commitError);
        }

        try
        {
            await _store.CommitAsync(prepared, result.File?.Id, cancellationToken);
        }
        catch (Exception finalizeError)
        {
            throw new ContentMutationException("Metadata was committed, but content-store finalization failed; recovery is required.", finalizeError);
        }
        return result;
    }
}
