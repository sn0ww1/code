using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Persistence for instance_files, matching the existing Theseus database.</summary>
public sealed class SqliteInstanceFileRepository
{
    private readonly string _connectionString;

    public SqliteInstanceFileRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<InstanceFileRecord>> ListAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, instance_id, relative_path, file_name, enabled, sha1, size, missing, added_at, modified_at
            FROM instance_files WHERE instance_id = $instanceId ORDER BY relative_path;
            """;
        command.Parameters.AddWithValue("$instanceId", instanceId);
        var result = new List<InstanceFileRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                reader.GetBoolean(4), reader.GetString(5), reader.GetInt64(6), reader.GetBoolean(7),
                reader.GetInt64(8), reader.GetInt64(9)));
        return result;
    }

    public async Task UpsertAsync(InstanceFileRecord file, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentException.ThrowIfNullOrWhiteSpace(file.Id);
        ArgumentException.ThrowIfNullOrWhiteSpace(file.InstanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(file.RelativePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(file.FileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(file.Sha1);
        if (file.Size < 0) throw new ArgumentOutOfRangeException(nameof(file.Size));

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_files (id, instance_id, relative_path, file_name, enabled, sha1, size, missing, added_at, modified_at)
            VALUES ($id, $instanceId, $path, $name, $enabled, $sha1, $size, $missing, $added, $modified)
            ON CONFLICT(id) DO UPDATE SET
                relative_path = excluded.relative_path, file_name = excluded.file_name,
                enabled = excluded.enabled, sha1 = excluded.sha1, size = excluded.size,
                missing = excluded.missing, modified_at = excluded.modified_at
            WHERE instance_files.instance_id = excluded.instance_id;
            """;
        command.Parameters.AddWithValue("$id", file.Id);
        command.Parameters.AddWithValue("$instanceId", file.InstanceId);
        command.Parameters.AddWithValue("$path", file.RelativePath);
        command.Parameters.AddWithValue("$name", file.FileName);
        command.Parameters.AddWithValue("$enabled", file.Enabled ? 1 : 0);
        command.Parameters.AddWithValue("$sha1", file.Sha1);
        command.Parameters.AddWithValue("$size", file.Size);
        command.Parameters.AddWithValue("$missing", file.Missing ? 1 : 0);
        command.Parameters.AddWithValue("$added", file.AddedAt);
        command.Parameters.AddWithValue("$modified", file.ModifiedAt);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<InstanceFileRecord?> GetByRelativePathAsync(string instanceId, string relativePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, instance_id, relative_path, file_name, enabled, sha1, size, missing, added_at, modified_at
            FROM instance_files WHERE instance_id = $instanceId AND relative_path = $path LIMIT 1;
            """;
        command.Parameters.AddWithValue("$instanceId", instanceId);
        command.Parameters.AddWithValue("$path", relativePath);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                reader.GetBoolean(4), reader.GetString(5), reader.GetInt64(6), reader.GetBoolean(7),
                reader.GetInt64(8), reader.GetInt64(9))
            : null;
    }

    public async Task<bool> SetMissingAsync(string id, bool missing, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE instance_files SET missing = $missing, modified_at = $modified WHERE id = $id AND missing <> $missing;";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$missing", missing ? 1 : 0);
        command.Parameters.AddWithValue("$modified", modifiedAt);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    public async Task<bool> RenameAsync(string id, string relativePath, string fileName, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE instance_files SET relative_path = $path, file_name = $name, modified_at = $modified WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$path", relativePath);
        command.Parameters.AddWithValue("$name", fileName);
        command.Parameters.AddWithValue("$modified", modifiedAt);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    public async Task<bool> DeleteByRelativePathAsync(string instanceId, string relativePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_files WHERE instance_id = $instanceId AND relative_path = $path;";
        command.Parameters.AddWithValue("$instanceId", instanceId);
        command.Parameters.AddWithValue("$path", relativePath);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_files WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }
}
