using System.Collections.Concurrent;
using System.Threading.Channels;

namespace BlockLauncher.Storage.Instances;

public enum InstanceFileChangeKind { Created, Changed, Deleted, Renamed, Error }

public sealed record InstanceFileChange(string InstanceId, string FullPath, InstanceFileChangeKind Kind);

/// <summary>
/// Debounced watcher for instance directories. Events are grouped by instance and
/// delivered after a quiet period, avoiding repeated content reconciliation while
/// a game or installer writes a file in several chunks.
/// </summary>
public sealed class InstanceFileWatcher : IAsyncDisposable
{
    private readonly TimeSpan _debounce;
    private readonly Channel<InstanceFileChange> _events = Channel.CreateUnbounded<InstanceFileChange>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });
    private readonly ConcurrentDictionary<string, FileSystemWatcher> _watchers = new(StringComparer.Ordinal);
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _pump;

    public InstanceFileWatcher(TimeSpan? debounce = null)
    {
        _debounce = debounce ?? TimeSpan.FromSeconds(1);
        if (_debounce < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(debounce));
        _pump = PumpAsync(_stop.Token);
    }

    public event EventHandler<IReadOnlyList<InstanceFileChange>>? ChangesReady;

    public void Watch(string instanceId, string instanceDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceDirectory);
        var fullPath = Path.GetFullPath(instanceDirectory);
        if (!Directory.Exists(fullPath)) throw new DirectoryNotFoundException(fullPath);

        var watcher = new FileSystemWatcher(fullPath)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName |
                           NotifyFilters.LastWrite | NotifyFilters.Size,
            EnableRaisingEvents = false
        };
        watcher.Created += (_, e) => Publish(instanceId, e.FullPath, InstanceFileChangeKind.Created);
        watcher.Changed += (_, e) => Publish(instanceId, e.FullPath, InstanceFileChangeKind.Changed);
        watcher.Deleted += (_, e) => Publish(instanceId, e.FullPath, InstanceFileChangeKind.Deleted);
        watcher.Renamed += (_, e) => Publish(instanceId, e.FullPath, InstanceFileChangeKind.Renamed);
        watcher.Error += (_, _) => Publish(instanceId, fullPath, InstanceFileChangeKind.Error);

        if (!_watchers.TryAdd(instanceId, watcher))
        {
            watcher.Dispose();
            throw new InvalidOperationException($"Instance '{instanceId}' is already watched.");
        }
        watcher.EnableRaisingEvents = true;
    }

    public bool Unwatch(string instanceId)
    {
        if (!_watchers.TryRemove(instanceId, out var watcher)) return false;
        watcher.EnableRaisingEvents = false;
        watcher.Dispose();
        return true;
    }

    private void Publish(string id, string path, InstanceFileChangeKind kind)
    {
        if (!_stop.IsCancellationRequested)
            _events.Writer.TryWrite(new(id, path, kind));
    }

    private async Task PumpAsync(CancellationToken cancellationToken)
    {
        var pending = new Dictionary<(string Id, string Path), InstanceFileChange>();
        try
        {
            while (await _events.Reader.WaitToReadAsync(cancellationToken))
            {
                while (_events.Reader.TryRead(out var item))
                    pending[(item.InstanceId, item.FullPath)] = item;

                await Task.Delay(_debounce, cancellationToken);
                while (_events.Reader.TryRead(out var item))
                    pending[(item.InstanceId, item.FullPath)] = item;

                var batch = pending.Values.ToArray();
                pending.Clear();
                if (batch.Length > 0) ChangesReady?.Invoke(this, batch);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var id in _watchers.Keys) Unwatch(id);
        _events.Writer.TryComplete();
        _stop.Cancel();
        try { await _pump.ConfigureAwait(false); } catch (OperationCanceledException) { }
        _stop.Dispose();
    }
}
