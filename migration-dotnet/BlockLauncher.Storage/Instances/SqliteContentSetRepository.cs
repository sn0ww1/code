using BlockLauncher.Core.Instances;
using Microsoft.Data.Sqlite;

namespace BlockLauncher.Storage.Instances;

/// <summary>SQLite persistence for the instance_content_sets table.</summary>
public sealed class SqliteContentSetRepository
{
    private readonly string _connectionString;

    public SqliteContentSetRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task InsertAsync(ContentSetRecord item, CancellationToken cancellationToken = default)
    {
        Validate(item);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO instance_content_sets (
                id, instance_id, name, source_kind, status, game_version,
                protocol_version, loader, loader_version, created, modified
            ) VALUES (
                $id, $instanceId, $name, $sourceKind, $status, $gameVersion,
                $protocolVersion, $loader, $loaderVersion, $created, $modified
            );
            """;
        Bind(command, item);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<ContentSetRecord?> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = Select + " WHERE id = $id LIMIT 1;";
        command.Parameters.AddWithValue("$id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Read(reader) : null;
    }

    public async Task<IReadOnlyList<ContentSetRecord>> ListForInstanceAsync(
        string instanceId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = Select + " WHERE instance_id = $instanceId ORDER BY created, id;";
        command.Parameters.AddWithValue("$instanceId", instanceId);
        var items = new List<ContentSetRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) items.Add(Read(reader));
        return items;
    }

    private const string Select = """
        SELECT id, instance_id, name, source_kind, status, game_version,
               protocol_version, loader, loader_version, created, modified
        FROM instance_content_sets
        """;

    private static ContentSetRecord Read(SqliteDataReader r) => new(
        r.GetString(0), r.GetString(1), r.GetString(2),
        ContentSetStorageValues.ParseSourceKind(r.GetString(3)),
        ContentSetStorageValues.ParseStatus(r.GetString(4)),
        r.GetString(5), r.IsDBNull(6) ? null : checked((uint)r.GetInt64(6)),
        ParseLoader(r.GetString(7)), r.IsDBNull(8) ? null : r.GetString(8),
        r.GetInt64(9), r.GetInt64(10));

    private static MinecraftLoader ParseLoader(string value) => value switch
    {
        "vanilla" => MinecraftLoader.Vanilla,
        "forge" => MinecraftLoader.Forge,
        "fabric" => MinecraftLoader.Fabric,
        "quilt" => MinecraftLoader.Quilt,
        "neoforge" => MinecraftLoader.NeoForge,
        _ => throw new InvalidDataException($"Unknown Minecraft loader '{value}'.")
    };

    private static void Bind(SqliteCommand c, ContentSetRecord x)
    {
        c.Parameters.AddWithValue("$id", x.Id);
        c.Parameters.AddWithValue("$instanceId", x.InstanceId);
        c.Parameters.AddWithValue("$name", x.Name);
        c.Parameters.AddWithValue("$sourceKind", x.SourceKind.ToStorage());
        c.Parameters.AddWithValue("$status", x.Status.ToStorage());
        c.Parameters.AddWithValue("$gameVersion", x.GameVersion);
        c.Parameters.AddWithValue("$protocolVersion", x.ProtocolVersion is null ? DBNull.Value : (long)x.ProtocolVersion.Value);
        c.Parameters.AddWithValue("$loader", x.Loader.ToStorage());
        c.Parameters.AddWithValue("$loaderVersion", (object?)x.LoaderVersion ?? DBNull.Value);
        c.Parameters.AddWithValue("$created", x.Created);
        c.Parameters.AddWithValue("$modified", x.Modified);
    }

    private static void Validate(ContentSetRecord x)
    {
        ArgumentNullException.ThrowIfNull(x);
        foreach (var (value, name) in new[] {
            (x.Id, nameof(x.Id)), (x.InstanceId, nameof(x.InstanceId)),
            (x.Name, nameof(x.Name)), (x.GameVersion, nameof(x.GameVersion)) })
            ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        if (x.ProtocolVersion is > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(x.ProtocolVersion));
    }
}
