using System.Diagnostics;

namespace BlockLauncher.Minecraft.Launch;

/// <summary>Owns a started Minecraft process and continuously drains both output streams.</summary>
public sealed class LaunchProcess : IAsyncDisposable
{
    private bool _disposed;
    private readonly Task _stdoutTask;
    private readonly Task _stderrTask;

    public Process Process { get; }
    public DateTimeOffset StartedAt { get; }
    public bool HasExited => Process.HasExited;

    /// <summary>Raised for each complete line written by Java to stdout or stderr.</summary>
    public event Action<LaunchOutputLine>? OutputReceived;

    private LaunchProcess(Process process)
    {
        Process = process;
        StartedAt = DateTimeOffset.UtcNow;
        _stdoutTask = PumpAsync(process.StandardOutput, isError: false);
        _stderrTask = PumpAsync(process.StandardError, isError: true);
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

    private async Task PumpAsync(StreamReader reader, bool isError)
    {
        try
        {
            await foreach (var line in LaunchOutputReader.ReadAsync(reader, isError).ConfigureAwait(false))
            {
                var handlers = OutputReceived;
                if (handlers is null)
                    continue;

                var output = handlers.GetInvocationList();
                foreach (var handler in output)
                {
                    try
                    {
                        ((Action<LaunchOutputLine>)handler)(line);
                    }
                    catch
                    {
                        // A UI/logging subscriber must never stop draining Java's pipes.
                    }
                }
            }
        }
        catch (ObjectDisposedException)
        {
            // Disposal may close the stream after the process has exited.
        }
        catch (IOException)
        {
            // The process may close its output pipe while shutting down.
        }
    }

    public async Task<LaunchExit> WaitForExitAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await Process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        await Task.WhenAll(_stdoutTask, _stderrTask).ConfigureAwait(false);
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

        try
        {
            if (!Process.HasExited)
            {
                Process.Kill(entireProcessTree: true);
                await Process.WaitForExitAsync().ConfigureAwait(false);
            }
        }
        catch (InvalidOperationException)
        {
            // The process may have exited between the state check and Kill.
        }
        finally
        {
            try
            {
                await Task.WhenAll(_stdoutTask, _stderrTask).ConfigureAwait(false);
            }
            finally
            {
                Process.Dispose();
            }
        }
    }
}
