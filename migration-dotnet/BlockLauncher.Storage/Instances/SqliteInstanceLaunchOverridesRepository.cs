using System.Text.Json;
using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Persistence for instance_launch_overrides JSON payloads.</summary>
public sealed class SqliteInstanceLaunchOverridesRepository
{
    private readonly string _connectionString;

    public SqliteInstanceLaunchOverridesRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<InstanceLaunchOverridesRecord?> GetAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT instance_id, overrides FROM instance_launch_overrides WHERE instance_id = $id LIMIT 1;";
        command.Parameters.AddWithValue("$id", instanceId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new InstanceLaunchOverridesRecord(reader.GetString(0), reader.GetString(1))
            : null;
    }

    public async Task UpsertAsync(InstanceLaunchOverridesRecord value, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentException.ThrowIfNullOrWhiteSpace(value.InstanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(value.OverridesJson);
        using var document = JsonDocument.Parse(value.OverridesJson);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new ArgumentException("Launch overrides must be a JSON object.", nameof(value));

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_launch_overrides (instance_id, overrides)
            VALUES ($id, json($json))
            ON CONFLICT(instance_id) DO UPDATE SET overrides = excluded.overrides;
            """;
        command.Parameters.AddWithValue("$id", value.InstanceId);
        command.Parameters.AddWithValue("$json", value.OverridesJson);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_launch_overrides WHERE instance_id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }
}
