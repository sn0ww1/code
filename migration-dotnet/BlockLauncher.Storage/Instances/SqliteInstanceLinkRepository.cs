using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Persistence for the core instance_links schema.</summary>
public sealed class SqliteInstanceLinkRepository
{
    private readonly string _connectionString;

    public SqliteInstanceLinkRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<InstanceLinkRecord?> GetAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = Select + " WHERE instance_id = $id LIMIT 1;";
        command.Parameters.AddWithValue("$id", instanceId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Read(reader) : null;
    }

    public async Task UpsertAsync(InstanceLinkRecord link, CancellationToken cancellationToken = default)
    {
        Validate(link);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_links (
                instance_id, link_kind, modrinth_project_id, modrinth_version_id,
                server_project_id, content_project_id, content_version_id,
                hosting_server_id, hosting_instance_ids, hosting_active_instance_id,
                shared_instance_id
            ) VALUES (
                $instanceId, $kind, $modrinthProjectId, $modrinthVersionId,
                $serverProjectId, $contentProjectId, $contentVersionId,
                $hostingServerId, $hostingInstanceIds, $hostingActiveInstanceId,
                $sharedInstanceId
            )
            ON CONFLICT(instance_id) DO UPDATE SET
                link_kind = excluded.link_kind,
                modrinth_project_id = excluded.modrinth_project_id,
                modrinth_version_id = excluded.modrinth_version_id,
                server_project_id = excluded.server_project_id,
                content_project_id = excluded.content_project_id,
                content_version_id = excluded.content_version_id,
                hosting_server_id = excluded.hosting_server_id,
                hosting_instance_ids = excluded.hosting_instance_ids,
                hosting_active_instance_id = excluded.hosting_active_instance_id,
                shared_instance_id = excluded.shared_instance_id;
            """;
        command.Parameters.AddWithValue("$instanceId", link.InstanceId);
        command.Parameters.AddWithValue("$kind", link.Kind);
        command.Parameters.AddWithValue("$modrinthProjectId", Db(link.ModrinthProjectId));
        command.Parameters.AddWithValue("$modrinthVersionId", Db(link.ModrinthVersionId));
        command.Parameters.AddWithValue("$serverProjectId", Db(link.ServerProjectId));
        command.Parameters.AddWithValue("$contentProjectId", Db(link.ContentProjectId));
        command.Parameters.AddWithValue("$contentVersionId", Db(link.ContentVersionId));
        command.Parameters.AddWithValue("$hostingServerId", Db(link.HostingServerId));
        command.Parameters.AddWithValue("$hostingInstanceIds", Db(link.HostingInstanceIdsJson));
        command.Parameters.AddWithValue("$hostingActiveInstanceId", Db(link.HostingActiveInstanceId));
        command.Parameters.AddWithValue("$sharedInstanceId", Db(link.SharedInstanceId));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instance_links WHERE instance_id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private const string Select = """
        SELECT instance_id, link_kind, modrinth_project_id, modrinth_version_id,
               server_project_id, content_project_id, content_version_id,
               hosting_server_id, hosting_instance_ids, hosting_active_instance_id,
               shared_instance_id
        FROM instance_links
        """;

    private static InstanceLinkRecord Read(SqliteDataReader r) => new(
        r.GetString(0), r.GetString(1),
        NullableString(r, 2), NullableString(r, 3), NullableString(r, 4),
        NullableString(r, 5), NullableString(r, 6), NullableString(r, 7),
        NullableString(r, 8), NullableString(r, 9), NullableString(r, 10));

    private static string? NullableString(SqliteDataReader r, int ordinal) =>
        r.IsDBNull(ordinal) ? null : r.GetString(ordinal);

    private static object Db(string? value) => (object?)value ?? DBNull.Value;

    private static void Validate(InstanceLinkRecord link)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentException.ThrowIfNullOrWhiteSpace(link.InstanceId);
        if (link.Kind is not ("unmanaged" or "modrinth_modpack" or "server_project"
            or "server_project_modpack" or "modrinth_hosting" or "imported_modpack"
            or "shared_instance"))
            throw new ArgumentException($"Unsupported instance link kind '{link.Kind}'.", nameof(link));
        if (link.Kind == "modrinth_modpack" &&
            (string.IsNullOrWhiteSpace(link.ModrinthProjectId) || string.IsNullOrWhiteSpace(link.ModrinthVersionId)))
            throw new ArgumentException("Modrinth modpack links require project and version IDs.", nameof(link));
        if (link.Kind == "server_project" && string.IsNullOrWhiteSpace(link.ServerProjectId))
            throw new ArgumentException("Server project links require a project ID.", nameof(link));
        if (link.Kind == "server_project_modpack" &&
            (string.IsNullOrWhiteSpace(link.ServerProjectId) || string.IsNullOrWhiteSpace(link.ContentProjectId) || string.IsNullOrWhiteSpace(link.ContentVersionId)))
            throw new ArgumentException("Server project modpack links require server, content project and content version IDs.", nameof(link));
        if (link.Kind == "modrinth_hosting" && string.IsNullOrWhiteSpace(link.HostingServerId))
            throw new ArgumentException("Hosting links require a server ID.", nameof(link));
    }
}
