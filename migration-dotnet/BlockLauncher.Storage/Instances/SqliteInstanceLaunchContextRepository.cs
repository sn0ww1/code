using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>SQLite operations for launch overrides and launch-related instance state.</summary>
public sealed class SqliteInstanceLaunchContextRepository
{
    private readonly string _connectionString;

    public SqliteInstanceLaunchContextRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<InstanceLaunchOverridesRecord?> GetOverridesAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT instance_id, overrides FROM instance_launch_overrides WHERE instance_id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new(reader.GetString(0), reader.GetString(1))
            : null;
    }

    public async Task SetOverridesAsync(InstanceLaunchOverridesRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentException.ThrowIfNullOrWhiteSpace(record.InstanceId);
        ArgumentNullException.ThrowIfNull(record.OverridesJson);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_launch_overrides(instance_id, overrides)
            VALUES($id, jsonb($json))
            ON CONFLICT(instance_id) DO UPDATE SET overrides = excluded.overrides;
            """;
        command.Parameters.AddWithValue("$id", record.InstanceId);
        command.Parameters.AddWithValue("$json", record.OverridesJson);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> SetInstallStageAsync(string instanceId, InstanceInstallStage stage, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE instances SET install_stage = $stage, modified = $modified WHERE id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        command.Parameters.AddWithValue("$stage", stage.ToStorage());
        command.Parameters.AddWithValue("$modified", modifiedAt);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    public async Task<bool> SetLastPlayedAsync(string instanceId, long lastPlayed, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE instances SET last_played = $played, modified = $modified WHERE id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        command.Parameters.AddWithValue("$played", lastPlayed);
        command.Parameters.AddWithValue("$modified", modifiedAt);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    public async Task<bool> AddRecentPlaytimeAsync(string instanceId, ulong seconds, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        if (seconds == 0) return false;
        if (seconds > long.MaxValue) throw new ArgumentOutOfRangeException(nameof(seconds));
        var increment = (long)seconds;
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE instances SET
                recent_time_played = CASE
                    WHEN recent_time_played < 0 THEN $increment
                    WHEN recent_time_played > 9223372036854775807 - $increment THEN 9223372036854775807
                    ELSE recent_time_played + $increment
                END,
                modified = $modified
            WHERE id = $id;
            """;
        command.Parameters.AddWithValue("$id", instanceId);
        command.Parameters.AddWithValue("$increment", increment);
        command.Parameters.AddWithValue("$modified", modifiedAt);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    public async Task<bool> MarkPlaytimeSubmittedAsync(string instanceId, ulong submittedSeconds, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        if (submittedSeconds == 0) return false;
        if (submittedSeconds > long.MaxValue) throw new ArgumentOutOfRangeException(nameof(submittedSeconds));
        var increment = (long)submittedSeconds;
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE instances SET
                submitted_time_played = CASE
                    WHEN submitted_time_played < 0 THEN $increment
                    WHEN submitted_time_played > 9223372036854775807 - $increment THEN 9223372036854775807
                    ELSE submitted_time_played + $increment
                END,
                recent_time_played = 0,
                modified = $modified
            WHERE id = $id;
            """;
        command.Parameters.AddWithValue("$id", instanceId);
        command.Parameters.AddWithValue("$increment", increment);
        command.Parameters.AddWithValue("$modified", modifiedAt);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }
}
