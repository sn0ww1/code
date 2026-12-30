using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Applies instance edits atomically, including optional nullable fields and group replacement.</summary>
public sealed class SqliteInstanceEditRepository
{
    private readonly string _connectionString;

    public SqliteInstanceEditRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<bool> ApplyAsync(string instanceId, EditInstancePatch patch, long modifiedAt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        ArgumentNullException.ThrowIfNull(patch);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var command = connection.CreateCommand())
            {
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = """
                    UPDATE instances SET
                        name = COALESCE($name, name),
                        install_stage = COALESCE($stage, install_stage),
                        launcher_feature_version = COALESCE($feature, launcher_feature_version),
                        update_channel = COALESCE($channel, update_channel),
                        icon_path = CASE WHEN $setIcon = 1 THEN $icon ELSE icon_path END,
                        last_played = CASE WHEN $setPlayed = 1 THEN $played ELSE last_played END,
                        submitted_time_played = COALESCE($submitted, submitted_time_played),
                        recent_time_played = COALESCE($recent, recent_time_played),
                        modified = $modified
                    WHERE id = $id;
                    """;
                command.Parameters.AddWithValue("$id", instanceId);
                command.Parameters.AddWithValue("$name", (object?)patch.Name ?? DBNull.Value);
                command.Parameters.AddWithValue("$stage", (object?)patch.InstallStage ?? DBNull.Value);
                command.Parameters.AddWithValue("$feature", (object?)patch.LauncherFeatureVersion ?? DBNull.Value);
                command.Parameters.AddWithValue("$channel", (object?)patch.UpdateChannel ?? DBNull.Value);
                command.Parameters.AddWithValue("$setIcon", patch.IconPath.IsSet ? 1 : 0);
                command.Parameters.AddWithValue("$icon", patch.IconPath.IsSet ? (object?)patch.IconPath.Value ?? DBNull.Value : DBNull.Value);
                command.Parameters.AddWithValue("$setPlayed", patch.LastPlayed.IsSet ? 1 : 0);
                command.Parameters.AddWithValue("$played", patch.LastPlayed.IsSet ? (object?)patch.LastPlayed.Value ?? DBNull.Value : DBNull.Value);
                command.Parameters.AddWithValue("$submitted", (object?)patch.SubmittedTimePlayed ?? DBNull.Value);
                command.Parameters.AddWithValue("$recent", (object?)patch.RecentTimePlayed ?? DBNull.Value);
                command.Parameters.AddWithValue("$modified", modifiedAt);
                if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return false;
                }
            }

            if (patch.GroupIds is not null)
            {
                await using (var delete = connection.CreateCommand())
                {
                    delete.Transaction = (SqliteTransaction)transaction;
                    delete.CommandText = "DELETE FROM instance_groups WHERE instance_id = $id;";
                    delete.Parameters.AddWithValue("$id", instanceId);
                    await delete.ExecuteNonQueryAsync(cancellationToken);
                }
                foreach (var group in patch.GroupIds.Distinct(StringComparer.Ordinal))
                {
                    await using var insert = connection.CreateCommand();
                    insert.Transaction = (SqliteTransaction)transaction;
                    insert.CommandText = "INSERT INTO instance_groups(instance_id,group_name) VALUES($id,$group);";
                    insert.Parameters.AddWithValue("$id", instanceId);
                    insert.Parameters.AddWithValue("$group", group);
                    await insert.ExecuteNonQueryAsync(cancellationToken);
                }
            }

            if (patch.Link is not null)
            {
                if (patch.Link.InstanceId != instanceId)
                    throw new ArgumentException("Link belongs to a different instance.", nameof(patch));
                await using var link = connection.CreateCommand();
                link.Transaction = (SqliteTransaction)transaction;
                link.CommandText = """
                    INSERT INTO instance_links(instance_id,link_kind,modrinth_project_id,modrinth_version_id,
                        server_project_id,content_project_id,content_version_id,hosting_server_id,
                        hosting_instance_ids,hosting_active_instance_id,shared_instance_id)
                    VALUES($id,$kind,$project,$version,$server,$cp,$cv,$hosting,$instances,$active,$shared)
                    ON CONFLICT(instance_id) DO UPDATE SET link_kind=excluded.link_kind,
                        modrinth_project_id=excluded.modrinth_project_id,modrinth_version_id=excluded.modrinth_version_id,
                        server_project_id=excluded.server_project_id,content_project_id=excluded.content_project_id,
                        content_version_id=excluded.content_version_id,hosting_server_id=excluded.hosting_server_id,
                        hosting_instance_ids=excluded.hosting_instance_ids,hosting_active_instance_id=excluded.hosting_active_instance_id,
                        shared_instance_id=excluded.shared_instance_id;
                    """;
                link.Parameters.AddWithValue("$id", instanceId);
                link.Parameters.AddWithValue("$kind", patch.Link.Kind);
                link.Parameters.AddWithValue("$project", (object?)patch.Link.ModrinthProjectId ?? DBNull.Value);
                link.Parameters.AddWithValue("$version", (object?)patch.Link.ModrinthVersionId ?? DBNull.Value);
                link.Parameters.AddWithValue("$server", (object?)patch.Link.ServerProjectId ?? DBNull.Value);
                link.Parameters.AddWithValue("$cp", (object?)patch.Link.ContentProjectId ?? DBNull.Value);
                link.Parameters.AddWithValue("$cv", (object?)patch.Link.ContentVersionId ?? DBNull.Value);
                link.Parameters.AddWithValue("$hosting", (object?)patch.Link.HostingServerId ?? DBNull.Value);
                link.Parameters.AddWithValue("$instances", (object?)patch.Link.HostingInstanceIdsJson ?? DBNull.Value);
                link.Parameters.AddWithValue("$active", (object?)patch.Link.HostingActiveInstanceId ?? DBNull.Value);
                link.Parameters.AddWithValue("$shared", (object?)patch.Link.SharedInstanceId ?? DBNull.Value);
                await link.ExecuteNonQueryAsync(cancellationToken);
            }

            if (patch.LaunchOverridesJson is not null)
            {
                await using var overrides = connection.CreateCommand();
                overrides.Transaction = (SqliteTransaction)transaction;
                overrides.CommandText = """
                    INSERT INTO instance_launch_overrides(instance_id,overrides) VALUES($id,$json)
                    ON CONFLICT(instance_id) DO UPDATE SET overrides=excluded.overrides;
                    """;
                overrides.Parameters.AddWithValue("$id", instanceId);
                overrides.Parameters.AddWithValue("$json", patch.LaunchOverridesJson);
                await overrides.ExecuteNonQueryAsync(cancellationToken);
            }

            if (patch.ContentSet is not null)
            {
                var set = patch.ContentSet;
                await using var content = connection.CreateCommand();
                content.Transaction = (SqliteTransaction)transaction;
                content.CommandText = """
                    UPDATE instance_content_sets SET
                        game_version=COALESCE($game,game_version),
                        protocol_version=CASE WHEN $clearProtocol=1 THEN NULL ELSE COALESCE($protocol,protocol_version) END,
                        loader=COALESCE($loader,loader),
                        loader_version=CASE WHEN $setLoaderVersion=1 THEN $loaderVersion ELSE loader_version END,
                        source_kind=COALESCE($source,source_kind),
                        modified=$modified
                    WHERE id=(SELECT applied_content_set_id FROM instances WHERE id=$id);
                    """;
                content.Parameters.AddWithValue("$id", instanceId);
                content.Parameters.AddWithValue("$game", (object?)set.GameVersion ?? DBNull.Value);
                content.Parameters.AddWithValue("$clearProtocol", set.ClearProtocolVersion ? 1 : 0);
                content.Parameters.AddWithValue("$protocol", (object?)set.ProtocolVersion ?? DBNull.Value);
                content.Parameters.AddWithValue("$loader", set.Loader.HasValue ? set.Loader.Value.ToString().ToLowerInvariant() : DBNull.Value);
                content.Parameters.AddWithValue("$setLoaderVersion", set.LoaderVersion.IsSet ? 1 : 0);
                content.Parameters.AddWithValue("$loaderVersion", set.LoaderVersion.IsSet ? (object?)set.LoaderVersion.Value ?? DBNull.Value : DBNull.Value);
                content.Parameters.AddWithValue("$source", set.SourceKind.HasValue ? ContentSourceKindStorage.ToStorage(set.SourceKind.Value) : DBNull.Value);
                content.Parameters.AddWithValue("$modified", modifiedAt);
                await content.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
