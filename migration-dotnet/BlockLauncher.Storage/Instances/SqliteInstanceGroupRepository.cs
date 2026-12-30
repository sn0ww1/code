using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Reads and replaces group memberships in instance_groups.</summary>
public sealed class SqliteInstanceGroupRepository
{
    private readonly string _connectionString;

    public SqliteInstanceGroupRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<string>> ListAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT group_name FROM instance_groups WHERE instance_id = $id ORDER BY group_name COLLATE NOCASE, group_name;";
        command.Parameters.AddWithValue("$id", instanceId);
        var groups = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) groups.Add(reader.GetString(0));
        return groups;
    }

    public async Task ReplaceAsync(string instanceId, IEnumerable<string> groupNames, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        ArgumentNullException.ThrowIfNull(groupNames);
        var names = groupNames.Select(x => x?.Trim() ?? "")
            .Where(x => x.Length > 0).Distinct(StringComparer.Ordinal).ToArray();
        if (names.Any(x => x.Contains('\0')))
            throw new ArgumentException("Group names cannot contain NUL characters.", nameof(groupNames));

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var delete = connection.CreateCommand())
        {
            delete.Transaction = (SqliteTransaction)transaction;
            delete.CommandText = "DELETE FROM instance_groups WHERE instance_id = $id;";
            delete.Parameters.AddWithValue("$id", instanceId);
            await delete.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var name in names)
        {
            await using var insert = connection.CreateCommand();
            insert.Transaction = (SqliteTransaction)transaction;
            insert.CommandText = "INSERT INTO instance_groups (instance_id, group_name) VALUES ($id, $name);";
            insert.Parameters.AddWithValue("$id", instanceId);
            insert.Parameters.AddWithValue("$name", name);
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }
}
