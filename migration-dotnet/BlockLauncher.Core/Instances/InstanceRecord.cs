namespace BlockLauncher.Core.Instances;

/// <summary>
/// Core instance columns from the current Theseus SQLite instances table.
/// Timestamps are UTC Unix seconds, matching the Rust storage adapter.
/// </summary>
public sealed record InstanceRecord(
    string Id,
    string Path,
    string? AppliedContentSetId,
    string InstallStage,
    string LauncherFeatureVersion,
    string UpdateChannel,
    string Name,
    string? IconPath,
    long Created,
    long Modified,
    long? LastPlayed,
    long SubmittedTimePlayed,
    long RecentTimePlayed);
