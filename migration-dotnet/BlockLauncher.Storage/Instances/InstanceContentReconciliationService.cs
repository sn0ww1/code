using BlockLauncher.Core.Instances;

namespace BlockLauncher.Storage.Instances;

/// <summary>
/// Reconciles the top-level managed content folders with instance_files metadata.
/// Callers should serialize reconciliation against install/toggle/remove operations.
/// </summary>
public sealed class InstanceContentReconciliationService
{
    private readonly InstanceContentFileScanner _scanner;
    private readonly SqliteInstanceFileRepository _files;

    public InstanceContentReconciliationService(
        InstanceContentFileScanner scanner,
        SqliteInstanceFileRepository files)
    {
        _scanner = scanner ?? throw new ArgumentNullException(nameof(scanner));
        _files = files ?? throw new ArgumentNullException(nameof(files));
    }

    public async Task<InstanceContentReconciliationResult> ReconcileAsync(
        string instancesDirectory, string instanceId, string instanceRelativePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        var scanned = _scanner.Scan(instancesDirectory, instanceRelativePath);
        var persisted = await _files.ListAsync(instanceId, cancellationToken);
        var byPath = persisted.ToDictionary(x => x.RelativePath, StringComparer.Ordinal);
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var output = new List<InstanceFileRecord>(scanned.Count);
        var added = 0;
        var updated = 0;

        foreach (var item in scanned)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var relative = InstanceContentPath.Normalize(item.RelativePath);
            var fullPath = Path.GetFullPath(Path.Combine(instancesDirectory, instanceRelativePath, relative));
            var sha1 = await InstanceContentFileHash.ComputeSha1Async(fullPath, cancellationToken);
            if (byPath.TryGetValue(relative, out var previous))
            {
                var changed = previous.Sha1 != sha1 || previous.Size != checked((long)item.Size) ||
                              previous.Enabled != item.Enabled || previous.Missing;
                var current = previous with
                {
                    FileName = item.FileName,
                    Enabled = item.Enabled,
                    Sha1 = sha1,
                    Size = checked((long)item.Size),
                    Missing = false,
                    ModifiedAt = changed ? now : previous.ModifiedAt
                };
                await _files.UpsertAsync(current, cancellationToken);
                output.Add(current);
                if (changed) updated++;
            }
            else
            {
                var current = new InstanceFileRecord(
                    Guid.NewGuid().ToString("N"), instanceId, relative, item.FileName,
                    item.Enabled, sha1, checked((long)item.Size), false, now, now);
                await _files.UpsertAsync(current, cancellationToken);
                output.Add(current);
                added++;
            }
        }

        var present = scanned.Select(x => InstanceContentPath.Normalize(x.RelativePath))
            .ToHashSet(StringComparer.Ordinal);
        var markedMissing = 0;
        foreach (var previous in persisted)
        {
            if (present.Contains(previous.RelativePath) || previous.Missing) continue;
            if (await _files.SetMissingAsync(previous.Id, true, now, cancellationToken))
                markedMissing++;
            output.Add(previous with { Missing = true, ModifiedAt = now });
        }

        return new(output.OrderBy(x => x.RelativePath, StringComparer.Ordinal).ToArray(),
            added, updated, markedMissing);
    }
}
