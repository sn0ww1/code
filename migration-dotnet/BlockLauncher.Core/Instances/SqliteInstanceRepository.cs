using Microsoft.Data.Sqlite;

namespace BlockLauncher.Core.Instances;

/// <summary>
/// SQLite adapter for the base instances table. It does not create or alter
/// the schema and expects a database containing the current Theseus table.
/// </summary>
public sealed class SqliteInstanceRepository : IInstanceRepository
{
    private readonly string _connectionString;

    public SqliteInstanceRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<string?> GetRelativePathAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT path FROM instances WHERE id = $id LIMIT 1;";
        command.Parameters.AddWithValue("$id", instanceId);
        var value = await command.ExecuteScalarAsync(cancellationToken);
        return value is string path ? path : null;
    }

    public async Task<IReadOnlyList<InstanceRecord>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " ORDER BY modified DESC;";
        var result = new List<InstanceRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(ReadInstance(reader));
        return result;
    }

    public async Task<InstanceRecord?> GetAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " WHERE id = $id LIMIT 1;";
        command.Parameters.AddWithValue("$id", instanceId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadInstance(reader) : null;
    }

    public async Task InsertAsync(InstanceRecord instance, CancellationToken cancellationToken = default)
    {
        Validate(instance);
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instances (
                id, path, applied_content_set_id, install_stage,
                launcher_feature_version, update_channel, name, icon_path,
                created, modified, last_played, submitted_time_played,
                recent_time_played
            ) VALUES (
                $id, $path, $contentSetId, $installStage,
                $featureVersion, $updateChannel, $name, $iconPath,
                $created, $modified, $lastPlayed, $submittedTimePlayed,
                $recentTimePlayed
            );
            """;
        AddParameters(command, instance);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(InstanceRecord instance, CancellationToken cancellationToken = default)
    {
        Validate(instance);
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE instances SET
                path = $path, applied_content_set_id = $contentSetId,
                install_stage = $installStage, launcher_feature_version = $featureVersion,
                update_channel = $updateChannel, name = $name, icon_path = $iconPath,
                created = $created, modified = $modified, last_played = $lastPlayed,
                submitted_time_played = $submittedTimePlayed,
                recent_time_played = $recentTimePlayed
            WHERE id = $id;
            """;
        AddParameters(command, instance);
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
            throw new KeyNotFoundException($"Unknown Minecraft instance: '{instance.Id}'.");
    }

    public async Task<bool> DeleteAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instances WHERE id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        await pragma.ExecuteNonQueryAsync(cancellationToken);
        return connection;
    }

    private const string SelectColumns = """
        SELECT id, path, applied_content_set_id, install_stage,
               launcher_feature_version, update_channel, name, icon_path,
               created, modified, last_played, submitted_time_played,
               recent_time_played
        FROM instances
        """;

    private static InstanceRecord ReadInstance(SqliteDataReader reader) => new(
        reader.GetString(0), reader.GetString(1),
        reader.IsDBNull(2) ? null : reader.GetString(2),
        reader.GetString(3), reader.GetString(4), reader.GetString(5),
        reader.GetString(6), reader.IsDBNull(7) ? null : reader.GetString(7),
        reader.GetInt64(8), reader.GetInt64(9),
        reader.IsDBNull(10) ? null : reader.GetInt64(10),
        reader.GetInt64(11), reader.GetInt64(12));

    private static void AddParameters(SqliteCommand command, InstanceRecord instance)
    {
        command.Parameters.AddWithValue("$id", instance.Id);
        command.Parameters.AddWithValue("$path", instance.Path);
        command.Parameters.AddWithValue("$contentSetId", (object?)instance.AppliedContentSetId ?? DBNull.Value);
        command.Parameters.AddWithValue("$installStage", instance.InstallStage);
        command.Parameters.AddWithValue("$featureVersion", instance.LauncherFeatureVersion);
        command.Parameters.AddWithValue("$updateChannel", instance.UpdateChannel);
        command.Parameters.AddWithValue("$name", instance.Name);
        command.Parameters.AddWithValue("$iconPath", (object?)instance.IconPath ?? DBNull.Value);
        command.Parameters.AddWithValue("$created", instance.Created);
        command.Parameters.AddWithValue("$modified", instance.Modified);
        command.Parameters.AddWithValue("$lastPlayed", (object?)instance.LastPlayed ?? DBNull.Value);
        command.Parameters.AddWithValue("$submittedTimePlayed", instance.SubmittedTimePlayed);
        command.Parameters.AddWithValue("$recentTimePlayed", instance.RecentTimePlayed);
    }

    private static void Validate(InstanceRecord instance)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance.Id);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance.Path);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance.InstallStage);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance.LauncherFeatureVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance.UpdateChannel);
        if (instance.SubmittedTimePlayed < 0 || instance.RecentTimePlayed < 0)
            throw new ArgumentOutOfRangeException(nameof(instance), "Playtime cannot be negative.");
    }
}
