using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Persistence for instance_content_entries.</summary>
public sealed class SqliteContentEntryRepository
{
    private readonly string _connectionString;

    public SqliteContentEntryRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<ContentEntryRecord>> ListForInstanceAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = Select + " WHERE instance_id = $instanceId ORDER BY added_at, id;";
        command.Parameters.AddWithValue("$instanceId", instanceId);
        var items = new List<ContentEntryRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) items.Add(Read(reader));
        return items;
    }

    public async Task UpsertAsync(ContentEntryRecord entry, CancellationToken cancellationToken = default)
    {
        Validate(entry);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_content_entries (
                id, instance_id, content_set_id, file_id, project_type, project_id, version_id,
                source_kind, server_requirement, client_requirement, enabled, added_at, modified_at
            ) VALUES (
                $id, $instanceId, $contentSetId, $fileId, $projectType, $projectId, $versionId,
                $sourceKind, $serverRequirement, $clientRequirement, $enabled, $addedAt, $modifiedAt
            )
            ON CONFLICT(id) DO UPDATE SET
                file_id = excluded.file_id, project_type = excluded.project_type,
                project_id = excluded.project_id, version_id = excluded.version_id,
                source_kind = excluded.source_kind, server_requirement = excluded.server_requirement,
                client_requirement = excluded.client_requirement, enabled = excluded.enabled,
                modified_at = excluded.modified_at
            WHERE instance_content_entries.instance_id = excluded.instance_id
              AND instance_content_entries.content_set_id = excluded.content_set_id;
            """;
        command.Parameters.AddWithValue("$id", entry.Id);
        command.Parameters.AddWithValue("$instanceId", entry.InstanceId);
        command.Parameters.AddWithValue("$contentSetId", entry.ContentSetId);
        command.Parameters.AddWithValue("$fileId", (object?)entry.FileId ?? DBNull.Value);
        command.Parameters.AddWithValue("$projectType", entry.ProjectType);
        command.Parameters.AddWithValue("$projectId", (object?)entry.ProjectId ?? DBNull.Value);
        command.Parameters.AddWithValue("$versionId", (object?)entry.VersionId ?? DBNull.Value);
        command.Parameters.AddWithValue("$sourceKind", entry.SourceKind.ToStorage());
        command.Parameters.AddWithValue("$serverRequirement", entry.ServerRequirement.ToStorage());
        command.Parameters.AddWithValue("$clientRequirement", entry.ClientRequirement.ToStorage());
        command.Parameters.AddWithValue("$enabled", entry.Enabled ? 1 : 0);
        command.Parameters.AddWithValue("$addedAt", entry.AddedAt);
        command.Parameters.AddWithValue("$modifiedAt", entry.ModifiedAt);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_content_entries WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }

    private const string Select = """
        SELECT id, instance_id, content_set_id, file_id, project_type, project_id, version_id,
               source_kind, server_requirement, client_requirement, enabled, added_at, modified_at
        FROM instance_content_entries
        """;

    private static ContentEntryRecord Read(SqliteDataReader r) => new(
        r.GetString(0), r.GetString(1), r.GetString(2), r.IsDBNull(3) ? null : r.GetString(3),
        r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.IsDBNull(6) ? null : r.GetString(6),
        ContentSetStorageValues.ParseSourceKind(r.GetString(7)),
        ContentRequirementStorageValues.Parse(r.GetString(8)),
        ContentRequirementStorageValues.Parse(r.GetString(9)),
        r.GetBoolean(10), r.GetInt64(11), r.GetInt64(12));

    private static void Validate(ContentEntryRecord e)
    {
        ArgumentNullException.ThrowIfNull(e);
        foreach (var (value, name) in new[] {
            (e.Id, nameof(e.Id)), (e.InstanceId, nameof(e.InstanceId)),
            (e.ContentSetId, nameof(e.ContentSetId)), (e.ProjectType, nameof(e.ProjectType)) })
            ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
    }
}
