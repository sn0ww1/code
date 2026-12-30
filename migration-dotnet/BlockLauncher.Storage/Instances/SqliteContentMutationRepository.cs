using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Transactional SQLite metadata commit for staged install, toggle and remove operations.</summary>
public sealed class SqliteContentMutationRepository : IContentMutationRepository
{
    private readonly string _connectionString;
    public SqliteContentMutationRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<ContentMutationResult> CommitMetadataAsync(PreparedContentMutation change, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(change);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            var contentSetId = await GetAppliedContentSetIdAsync(connection, (SqliteTransaction)transaction, change.InstanceId, cancellationToken);
            if (change.Kind != ContentMutationKind.Remove && contentSetId is null)
                throw new InvalidOperationException("Instance has no applied content set.");

            if (change.Kind == ContentMutationKind.Remove)
            {
                var old = await GetFileAsync(connection, (SqliteTransaction)transaction, change.InstanceId, change.TargetRelativePath, cancellationToken);
                if (old is not null)
                {
                    await ExecuteAsync(connection, (SqliteTransaction)transaction,
                        "DELETE FROM instance_content_entries WHERE content_set_id=$set AND file_id=$file;",
                        cancellationToken, ("$set", contentSetId ?? string.Empty), ("$file", old.Id));
                    await ExecuteAsync(connection, (SqliteTransaction)transaction,
                        "DELETE FROM instance_files WHERE id=$id AND instance_id=$instance;",
                        cancellationToken, ("$id", old.Id), ("$instance", change.InstanceId));
                }
                await transaction.CommitAsync(cancellationToken);
                return ContentMutationResult.Remove();
            }

            var existing = await GetFileAsync(connection, (SqliteTransaction)transaction, change.InstanceId,
                change.PreviousRelativePath ?? change.TargetRelativePath, cancellationToken);
            var id = existing?.Id ?? Guid.NewGuid().ToString("N");
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var fileName = ContentMutationPath.GetFileName(change.TargetRelativePath);

            if (change.Kind == ContentMutationKind.Install)
            {
                if (change.Sha1 is null || change.Size is null || change.ProjectType is null)
                    throw new InvalidDataException("Install metadata is incomplete.");
                await ExecuteAsync(connection, (SqliteTransaction)transaction, """
                    INSERT INTO instance_files(id,instance_id,relative_path,file_name,enabled,sha1,size,missing,added_at,modified_at)
                    VALUES($id,$instance,$path,$name,$enabled,$sha1,$size,0,$added,$modified)
                    ON CONFLICT(id) DO UPDATE SET relative_path=excluded.relative_path,file_name=excluded.file_name,
                        enabled=excluded.enabled,sha1=excluded.sha1,size=excluded.size,missing=0,modified_at=excluded.modified_at;
                    """, cancellationToken,
                    ("$id", id), ("$instance", change.InstanceId), ("$path", change.TargetRelativePath),
                    ("$name", fileName), ("$enabled", change.Enabled ? 1 : 0), ("$sha1", change.Sha1),
                    ("$size", change.Size.Value), ("$added", existing?.AddedAt ?? now), ("$modified", now));

                await ExecuteAsync(connection, (SqliteTransaction)transaction, """
                    INSERT INTO instance_content_entries(id,instance_id,content_set_id,file_id,project_type,project_id,version_id,
                        source_kind,server_requirement,client_requirement,enabled,added_at,modified_at)
                    VALUES($entry,$instance,$set,$file,$type,$project,$version,$source,'unknown','unknown',$enabled,$added,$modified)
                    ON CONFLICT(content_set_id,file_id) WHERE file_id IS NOT NULL DO UPDATE SET project_type=excluded.project_type,
                        project_id=excluded.project_id,version_id=excluded.version_id,source_kind=excluded.source_kind,
                        enabled=excluded.enabled,modified_at=excluded.modified_at;
                    """, cancellationToken,
                    ("$entry", Guid.NewGuid().ToString("N")), ("$instance", change.InstanceId), ("$set", contentSetId!),
                    ("$file", id), ("$type", change.ProjectType), ("$project", (object?)change.ProjectId ?? DBNull.Value),
                    ("$version", (object?)change.VersionId ?? DBNull.Value), ("$source", change.SourceKind.ToStorage()),
                    ("$enabled", change.Enabled ? 1 : 0), ("$added", now), ("$modified", now));
            }
            else
            {
                if (existing is null) throw new ContentMutationException("Content file is not registered.");
                await ExecuteAsync(connection, (SqliteTransaction)transaction,
                    "UPDATE instance_files SET enabled=$enabled,missing=0,modified_at=$modified WHERE id=$id;",
                    cancellationToken, ("$enabled", change.Enabled ? 1 : 0), ("$modified", now), ("$id", id));
                await ExecuteAsync(connection, (SqliteTransaction)transaction,
                    "UPDATE instance_content_entries SET enabled=$enabled,modified_at=$modified WHERE content_set_id=$set AND file_id=$id;",
                    cancellationToken, ("$enabled", change.Enabled ? 1 : 0), ("$modified", now), ("$set", contentSetId!), ("$id", id));
            }

            var saved = await GetFileByIdAsync(connection, (SqliteTransaction)transaction, id, cancellationToken)
                ?? throw new InvalidOperationException("Saved instance file could not be read back.");
            await transaction.CommitAsync(cancellationToken);
            return ContentMutationResult.FromFile(saved);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static async Task<string?> GetAppliedContentSetIdAsync(SqliteConnection connection, SqliteTransaction tx, string instanceId, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = "SELECT applied_content_set_id FROM instances WHERE id=$id;";
        command.Parameters.AddWithValue("$id", instanceId);
        var value = await command.ExecuteScalarAsync(ct);
        return value is null or DBNull ? null : Convert.ToString(value);
    }

    private static async Task<InstanceFileRecord?> GetFileAsync(SqliteConnection connection, SqliteTransaction tx, string instanceId, string path, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = SelectFile + " WHERE instance_id=$instance AND relative_path=$path LIMIT 1;";
        command.Parameters.AddWithValue("$instance", instanceId);
        command.Parameters.AddWithValue("$path", path);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadFile(reader) : null;
    }

    private static async Task<InstanceFileRecord?> GetFileByIdAsync(SqliteConnection connection, SqliteTransaction tx, string id, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = SelectFile + " WHERE id=$id;";
        command.Parameters.AddWithValue("$id", id);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadFile(reader) : null;
    }

    private static InstanceFileRecord ReadFile(SqliteDataReader r) => new(
        r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetBoolean(4),
        r.GetString(5), r.GetInt64(6), r.GetBoolean(7), r.GetInt64(8), r.GetInt64(9));

    private const string SelectFile = """
        SELECT id,instance_id,relative_path,file_name,enabled,sha1,size,missing,added_at,modified_at FROM instance_files
        """;

    private static async Task ExecuteAsync(SqliteConnection connection, SqliteTransaction tx, string sql,
        CancellationToken ct, params (string Name, object Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = sql;
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        await command.ExecuteNonQueryAsync(ct);
    }
}
