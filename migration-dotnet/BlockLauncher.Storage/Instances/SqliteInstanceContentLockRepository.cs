using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Content-file locks used to protect launcher-managed files from reconciliation.</summary>
public sealed class SqliteInstanceContentLockRepository
{
    private readonly string _connectionString;

    public SqliteInstanceContentLockRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlySet<string>> ListLockedFileIdsAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT content_lock.file_id
            FROM instance_content_locks AS content_lock
            INNER JOIN instance_files AS file ON file.id = content_lock.file_id
            WHERE file.instance_id = $instanceId;
            """;
        command.Parameters.AddWithValue("$instanceId", instanceId);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) ids.Add(reader.GetString(0));
        return ids;
    }

    public async Task<bool> IsLockedAsync(string fileId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM instance_content_locks WHERE file_id = $id);";
        command.Parameters.AddWithValue("$id", fileId);
        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken)) != 0;
    }

    public async Task SetLockedAsync(string fileId, bool locked, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = locked
            ? "INSERT OR IGNORE INTO instance_content_locks (file_id) VALUES ($id);"
            : "DELETE FROM instance_content_locks WHERE file_id = $id;";
        command.Parameters.AddWithValue("$id", fileId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
