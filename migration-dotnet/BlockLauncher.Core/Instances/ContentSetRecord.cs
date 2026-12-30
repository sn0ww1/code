namespace BlockLauncher.Core.Instances;

public enum ContentSourceKind
{
    Local,
    ModrinthModpack,
    ServerProject,
    ModrinthHosting,
    ImportedModpack,
    SharedInstance
}

public enum ContentSetStatus
{
    Available,
    Installing,
    Stale,
    MissingFiles
}

/// <summary>Content-set row matching the Theseus SQLite schema.</summary>
public sealed record ContentSetRecord(
    string Id,
    string InstanceId,
    string Name,
    ContentSourceKind SourceKind,
    ContentSetStatus Status,
    string GameVersion,
    uint? ProtocolVersion,
    MinecraftLoader Loader,
    string? LoaderVersion,
    long Created,
    long Modified);

public static class ContentSetStorageValues
{
    public static string ToStorage(this ContentSourceKind value) => value switch
    {
        ContentSourceKind.Local => "local",
        ContentSourceKind.ModrinthModpack => "modrinth_modpack",
        ContentSourceKind.ServerProject => "server_project",
        ContentSourceKind.ModrinthHosting => "modrinth_hosting",
        ContentSourceKind.ImportedModpack => "imported_modpack",
        ContentSourceKind.SharedInstance => "shared_instance",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static string ToStorage(this ContentSetStatus value) => value switch
    {
        ContentSetStatus.Available => "available",
        ContentSetStatus.Installing => "installing",
        ContentSetStatus.Stale => "stale",
        ContentSetStatus.MissingFiles => "missing_files",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };
}
