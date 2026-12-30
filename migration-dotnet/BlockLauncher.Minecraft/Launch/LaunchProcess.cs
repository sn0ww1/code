using System.Diagnostics;

namespace BlockLauncher.Minecraft.Launch;

/// <summary>Owns a started Minecraft process and provides cancellation-aware lifecycle operations.</summary>
public sealed class LaunchProcess : IAsyncDisposable
{
    private bool _disposed;

    public Process Process { get; }
    public DateTimeOffset StartedAt { get; }
    public bool HasExited => Process.HasExited;

    private LaunchProcess(Process process)
    {
        Process = process;
        StartedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Starts Java without invoking a command shell.</summary>
    public static LaunchProcess Start(ProcessStartInfo startInfo)
    {
        ArgumentNullException.ThrowIfNull(startInfo);
        if (string.IsNullOrWhiteSpace(startInfo.FileName))
            throw new ArgumentException("Java executable path is required.", nameof(startInfo));
        if (string.IsNullOrWhiteSpace(startInfo.WorkingDirectory) ||
            !Directory.Exists(startInfo.WorkingDirectory))
            throw new DirectoryNotFoundException("The Minecraft working directory does not exist.");

        startInfo.UseShellExecute = false;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.CreateNoWindow = true;

        var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
        try
        {
            if (!process.Start())
                throw new LaunchException("Java process could not be started.");
            return new LaunchProcess(process);
        }
        catch
        {
            process.Dispose();
            throw;
        }
    }

    public async Task<LaunchExit> WaitForExitAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await Process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        return new LaunchExit(Process.ExitCode, StartedAt, DateTimeOffset.UtcNow, null);
    }

    /// <summary>Requests termination of the Java process and its child process tree.</summary>
    public void Kill(bool entireProcessTree = true)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (Process.HasExited)
            return;
        Process.Kill(entireProcessTree);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;
        _disposed = true;
        if (!Process.HasExited)
        {
            try
            {
                Process.Kill(entireProcessTree: true);
                await Process.WaitForExitAsync().ConfigureAwait(false);
            }
            catch (InvalidOperationException)
            {
                // The process may have exited between the state check and Kill.
            }
        }
        Process.Dispose();
    }
}
