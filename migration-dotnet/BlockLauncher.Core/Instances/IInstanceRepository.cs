namespace BlockLauncher.Core.Instances;

/// <summary>
/// Persistence contract for the base instance row. Content-set, link,
/// group, and launch-override tables are handled by later migration steps.
/// </summary>
public interface IInstanceRepository : IInstancePathRepository
{
    Task<IReadOnlyList<InstanceRecord>> ListAsync(CancellationToken cancellationToken = default);
    Task<InstanceRecord?> GetAsync(string instanceId, CancellationToken cancellationToken = default);
    Task InsertAsync(InstanceRecord instance, CancellationToken cancellationToken = default);
    Task UpdateAsync(InstanceRecord instance, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string instanceId, CancellationToken cancellationToken = default);
}
