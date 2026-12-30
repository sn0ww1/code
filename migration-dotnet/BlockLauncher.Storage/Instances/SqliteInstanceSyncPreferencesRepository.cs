using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Reads and writes per-instance feature switches in the existing Theseus schema.</summary>
public sealed class SqliteInstanceSyncPreferencesRepository
{
    private readonly string _connectionString;

    public SqliteInstanceSyncPreferencesRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyDictionary<string, bool>> ListAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT feature, enabled FROM instance_sync_preferences WHERE instance_id = $id ORDER BY feature;";
        command.Parameters.AddWithValue("$id", instanceId);
        var values = new Dictionary<string, bool>(StringComparer.Ordinal);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            values.Add(reader.GetString(0), reader.GetInt64(1) != 0);
        return values;
    }

    public async Task SetAsync(string instanceId, string feature, bool enabled, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(feature);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_sync_preferences (instance_id, feature, enabled)
            VALUES ($id, $feature, $enabled)
            ON CONFLICT (instance_id, feature) DO UPDATE SET enabled = excluded.enabled;
            """;
        command.Parameters.AddWithValue("$id", instanceId);
        command.Parameters.AddWithValue("$feature", feature);
        command.Parameters.AddWithValue("$enabled", enabled ? 1 : 0);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>Copies configured defaults from sync_feature_settings, as the Rust implementation does.</summary>
    public async Task InsertDefaultsAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_sync_preferences (instance_id, feature, enabled)
            SELECT $id, feature, new_instance_default
            FROM sync_feature_settings;
            """;
        command.Parameters.AddWithValue("$id", instanceId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
