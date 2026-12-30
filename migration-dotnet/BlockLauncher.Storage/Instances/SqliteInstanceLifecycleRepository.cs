using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>Atomic creation and deletion of the instance's base relational records.</summary>
public sealed class SqliteInstanceLifecycleRepository
{
    private readonly string _connectionString;

    public SqliteInstanceLifecycleRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task CreateAsync(InstanceCreationPlan plan, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (plan.Instance.Id != plan.ContentSet.InstanceId || plan.Instance.Id != plan.Link.InstanceId ||
            plan.Instance.Id != plan.LaunchOverrides.InstanceId)
            throw new ArgumentException("All creation records must belong to the same instance.", nameof(plan));

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var command = connection.CreateCommand())
            {
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = """
                    INSERT INTO instances(id,path,applied_content_set_id,install_stage,launcher_feature_version,
                        update_channel,name,icon_path,created,modified,last_played,submitted_time_played,recent_time_played)
                    VALUES($id,$path,$set,$stage,$feature,$channel,$name,$icon,$created,$modified,$played,$submitted,$recent);
                    """;
                var i = plan.Instance;
                command.Parameters.AddWithValue("$id", i.Id);
                command.Parameters.AddWithValue("$path", i.Path);
                command.Parameters.AddWithValue("$set", (object?)i.AppliedContentSetId ?? DBNull.Value);
                command.Parameters.AddWithValue("$stage", i.InstallStage);
                command.Parameters.AddWithValue("$feature", i.LauncherFeatureVersion);
                command.Parameters.AddWithValue("$channel", i.UpdateChannel);
                command.Parameters.AddWithValue("$name", i.Name);
                command.Parameters.AddWithValue("$icon", (object?)i.IconPath ?? DBNull.Value);
                command.Parameters.AddWithValue("$created", i.Created);
                command.Parameters.AddWithValue("$modified", i.Modified);
                command.Parameters.AddWithValue("$played", (object?)i.LastPlayed ?? DBNull.Value);
                command.Parameters.AddWithValue("$submitted", i.SubmittedTimePlayed);
                command.Parameters.AddWithValue("$recent", i.RecentTimePlayed);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (var command = connection.CreateCommand())
            {
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = """
                    INSERT INTO instance_content_sets(id,instance_id,name,source_kind,status,game_version,
                        protocol_version,loader,loader_version,created,modified)
                    VALUES($id,$instance,$name,$source,$status,$game,$protocol,$loader,$loaderVersion,$created,$modified);
                    """;
                var s = plan.ContentSet;
                command.Parameters.AddWithValue("$id", s.Id);
                command.Parameters.AddWithValue("$instance", s.InstanceId);
                command.Parameters.AddWithValue("$name", s.Name);
                command.Parameters.AddWithValue("$source", ContentSourceKindStorage.ToStorage(s.SourceKind));
                command.Parameters.AddWithValue("$status", ContentSetStatusStorage.ToStorage(s.Status));
                command.Parameters.AddWithValue("$game", s.GameVersion);
                command.Parameters.AddWithValue("$protocol", (object?)s.ProtocolVersion ?? DBNull.Value);
                command.Parameters.AddWithValue("$loader", s.Loader.ToString().ToLowerInvariant());
                command.Parameters.AddWithValue("$loaderVersion", (object?)s.LoaderVersion ?? DBNull.Value);
                command.Parameters.AddWithValue("$created", s.Created);
                command.Parameters.AddWithValue("$modified", s.Modified);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (var command = connection.CreateCommand())
            {
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = """
                    INSERT INTO instance_links(instance_id,link_kind,modrinth_project_id,modrinth_version_id,
                        server_project_id,content_project_id,content_version_id,hosting_server_id,
                        hosting_instance_ids,hosting_active_instance_id,shared_instance_id)
                    VALUES($instance,$kind,$project,$version,$server,$contentProject,$contentVersion,
                        $hosting,$hostingInstances,$active,$shared);
                    """;
                var l = plan.Link;
                command.Parameters.AddWithValue("$instance", l.InstanceId);
                command.Parameters.AddWithValue("$kind", l.Kind);
                command.Parameters.AddWithValue("$project", (object?)l.ModrinthProjectId ?? DBNull.Value);
                command.Parameters.AddWithValue("$version", (object?)l.ModrinthVersionId ?? DBNull.Value);
                command.Parameters.AddWithValue("$server", (object?)l.ServerProjectId ?? DBNull.Value);
                command.Parameters.AddWithValue("$contentProject", (object?)l.ContentProjectId ?? DBNull.Value);
                command.Parameters.AddWithValue("$contentVersion", (object?)l.ContentVersionId ?? DBNull.Value);
                command.Parameters.AddWithValue("$hosting", (object?)l.HostingServerId ?? DBNull.Value);
                command.Parameters.AddWithValue("$hostingInstances", (object?)l.HostingInstanceIdsJson ?? DBNull.Value);
                command.Parameters.AddWithValue("$active", (object?)l.HostingActiveInstanceId ?? DBNull.Value);
                command.Parameters.AddWithValue("$shared", (object?)l.SharedInstanceId ?? DBNull.Value);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (var command = connection.CreateCommand())
            {
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = "INSERT INTO instance_launch_overrides(instance_id,overrides) VALUES($id,$json);";
                command.Parameters.AddWithValue("$id", plan.LaunchOverrides.InstanceId);
                command.Parameters.AddWithValue("$json", plan.LaunchOverrides.OverridesJson);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (var group in plan.InitialGroups.Distinct(StringComparer.Ordinal))
            {
                await using var command = connection.CreateCommand();
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = "INSERT INTO instance_groups(instance_id,group_name) VALUES($id,$group);";
                command.Parameters.AddWithValue("$id", plan.Instance.Id);
                command.Parameters.AddWithValue("$group", group);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM instances WHERE id = $id;";
        command.Parameters.AddWithValue("$id", instanceId);
        return await command.ExecuteNonQueryAsync(cancellationToken) != 0;
    }
}
