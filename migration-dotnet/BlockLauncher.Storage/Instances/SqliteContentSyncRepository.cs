using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Persistence for content-set remote references and synchronization state.</summary>
public sealed class SqliteContentSyncRepository
{
    private readonly string _connectionString;

    public SqliteContentSyncRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<ContentSetRemoteRefRecord>> ListRemoteRefsAsync(string contentSetId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentSetId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT content_set_id, ref_type, ref_id FROM instance_content_set_remote_refs WHERE content_set_id = $id ORDER BY ref_type;";
        command.Parameters.AddWithValue("$id", contentSetId);
        var result = new List<ContentSetRemoteRefRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(new(reader.GetString(0), ContentSetRemoteRefStorageValues.Parse(reader.GetString(1)), reader.GetString(2)));
        return result;
    }

    public async Task UpsertRemoteRefAsync(ContentSetRemoteRefRecord reference, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentException.ThrowIfNullOrWhiteSpace(reference.ContentSetId);
        ArgumentException.ThrowIfNullOrWhiteSpace(reference.RefId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_content_set_remote_refs (content_set_id, ref_type, ref_id)
            VALUES ($id, $type, $ref)
            ON CONFLICT(content_set_id, ref_type) DO UPDATE SET ref_id = excluded.ref_id;
            """;
        command.Parameters.AddWithValue("$id", reference.ContentSetId);
        command.Parameters.AddWithValue("$type", reference.RefType.ToStorage());
        command.Parameters.AddWithValue("$ref", reference.RefId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<ContentSetSyncStateRecord?> GetSyncStateAsync(string contentSetId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentSetId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT content_set_id, provider, applied_update_id, latest_available_update_id, checked_at, status, applied_backtrack_version
            FROM instance_content_set_sync_state WHERE content_set_id = $id LIMIT 1;
            """;
        command.Parameters.AddWithValue("$id", contentSetId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        return new(
            reader.GetString(0),
            ContentSetSyncStorageValues.ParseProvider(reader.GetString(1)),
            reader.IsDBNull(2) ? null : reader.GetString(2),
            reader.IsDBNull(6) ? null : reader.GetString(6),
            reader.IsDBNull(3) ? null : reader.GetString(3),
            reader.IsDBNull(4) ? null : reader.GetInt64(4),
            ContentSetSyncStorageValues.ParseStatus(reader.GetString(5)));
    }

    public async Task UpsertSyncStateAsync(ContentSetSyncStateRecord state, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentException.ThrowIfNullOrWhiteSpace(state.ContentSetId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_content_set_sync_state
                (content_set_id, provider, applied_update_id, latest_available_update_id, checked_at, status, applied_backtrack_version)
            VALUES ($id, $provider, $applied, $latest, $checked, $status, $backtrack)
            ON CONFLICT(content_set_id) DO UPDATE SET
                provider = excluded.provider, applied_update_id = excluded.applied_update_id,
                latest_available_update_id = excluded.latest_available_update_id,
                checked_at = excluded.checked_at, status = excluded.status,
                applied_backtrack_version = excluded.applied_backtrack_version;
            """;
        command.Parameters.AddWithValue("$id", state.ContentSetId);
        command.Parameters.AddWithValue("$provider", state.Provider.ToStorage());
        command.Parameters.AddWithValue("$applied", (object?)state.AppliedUpdateId ?? DBNull.Value);
        command.Parameters.AddWithValue("$latest", (object?)state.LatestAvailableUpdateId ?? DBNull.Value);
        command.Parameters.AddWithValue("$checked", state.CheckedAt is null ? DBNull.Value : state.CheckedAt.Value);
        command.Parameters.AddWithValue("$status", state.Status.ToStorage());
        command.Parameters.AddWithValue("$backtrack", (object?)state.AppliedBacktrackVersion ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteRemoteRefAsync(string contentSetId, ContentSetRemoteRefType refType, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentSetId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_content_set_remote_refs WHERE content_set_id = $id AND ref_type = $type;";
        command.Parameters.AddWithValue("$id", contentSetId);
        command.Parameters.AddWithValue("$type", refType.ToStorage());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteSyncStateAsync(string contentSetId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentSetId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_content_set_sync_state WHERE content_set_id = $id;";
        command.Parameters.AddWithValue("$id", contentSetId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<ContentUpdateCheckRecord?> GetUpdateCheckAsync(string contentEntryId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentEntryId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT content_entry_id, update_channel, update_version_id, checked_at FROM instance_content_update_checks WHERE content_entry_id = $id;";
        command.Parameters.AddWithValue("$id", contentEntryId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new(reader.GetString(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2), reader.GetInt64(3))
            : null;
    }

    public async Task DeleteUpdateCheckAsync(string contentEntryId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentEntryId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_content_update_checks WHERE content_entry_id = $id;";
        command.Parameters.AddWithValue("$id", contentEntryId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpsertUpdateCheckAsync(ContentUpdateCheckRecord check, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(check);
        ArgumentException.ThrowIfNullOrWhiteSpace(check.ContentEntryId);
        ArgumentException.ThrowIfNullOrWhiteSpace(check.UpdateChannel);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_content_update_checks (content_entry_id, update_channel, update_version_id, checked_at)
            VALUES ($id, $channel, $version, $checked)
            ON CONFLICT(content_entry_id) DO UPDATE SET
                update_channel = excluded.update_channel, update_version_id = excluded.update_version_id,
                checked_at = excluded.checked_at;
            """;
        command.Parameters.AddWithValue("$id", check.ContentEntryId);
        command.Parameters.AddWithValue("$channel", check.UpdateChannel);
        command.Parameters.AddWithValue("$version", (object?)check.UpdateVersionId ?? DBNull.Value);
        command.Parameters.AddWithValue("$checked", check.CheckedAt);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
