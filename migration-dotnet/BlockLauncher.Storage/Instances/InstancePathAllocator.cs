using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Allocates a unique, safe relative instance directory name.</summary>
public sealed class InstancePathAllocator
{
    private readonly string _instancesRoot;
    private readonly string _connectionString;

    public InstancePathAllocator(string instancesRoot, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instancesRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _instancesRoot = Path.GetFullPath(instancesRoot);
        _connectionString = connectionString;
    }

    public async Task<InstancePathCandidate> AllocateAsync(string name, string? requestedPath = null, CancellationToken cancellationToken = default)
    {
        var baseName = string.IsNullOrWhiteSpace(requestedPath) ? InstancePathName.Sanitize(name) : requestedPath;
        ValidateRelativePath(baseName);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        for (var suffix = 0; ; suffix++)
        {
            var relative = InstancePathName.WithSuffix(baseName, suffix);
            ValidateRelativePath(relative);
            var full = Path.GetFullPath(Path.Combine(_instancesRoot, relative));
            var relativeToRoot = Path.GetRelativePath(_instancesRoot, full);
            if (relativeToRoot == ".." || relativeToRoot.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException("Instance path escapes the instances root.");

            var directoryExists = Directory.Exists(full) || File.Exists(full);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT EXISTS(SELECT 1 FROM instances WHERE path = $path);";
            command.Parameters.AddWithValue("$path", relative);
            var databaseExists = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken)) != 0;
            if (!directoryExists && !databaseExists)
                return new InstancePathCandidate(relative, full, false, false);
        }
    }

    private static void ValidateRelativePath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (Path.IsPathRooted(path) || path.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Any(p => p == ".." || p.Length == 0))
            throw new InvalidDataException("Instance path must be a normalized relative path.");
    }
}
