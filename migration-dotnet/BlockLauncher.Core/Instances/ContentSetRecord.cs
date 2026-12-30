namespace BlockLauncher.Core.Instances;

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
