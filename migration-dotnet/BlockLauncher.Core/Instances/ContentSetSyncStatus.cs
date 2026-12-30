namespace BlockLauncher.Core.Instances;

public enum ContentSetSyncStatus
{
    Unknown, UpToDate, UpdateAvailable, Applying, Stale, NotReady, Error
}

public static class ContentSetSyncStatusStorage
{
    public static string ToStorage(this ContentSetSyncStatus value) => value switch
    {
        ContentSetSyncStatus.Unknown => "unknown",
        ContentSetSyncStatus.UpToDate => "up_to_date",
        ContentSetSyncStatus.UpdateAvailable => "update_available",
        ContentSetSyncStatus.Applying => "applying",
        ContentSetSyncStatus.Stale => "stale",
        ContentSetSyncStatus.NotReady => "not_ready",
        ContentSetSyncStatus.Error => "error",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentSetSyncStatus ParseContentSetSyncStatus(string value) => value switch
    {
        "unknown" => ContentSetSyncStatus.Unknown,
        "up_to_date" => ContentSetSyncStatus.UpToDate,
        "update_available" => ContentSetSyncStatus.UpdateAvailable,
        "applying" => ContentSetSyncStatus.Applying,
        "stale" => ContentSetSyncStatus.Stale,
        "not_ready" => ContentSetSyncStatus.NotReady,
        "error" => ContentSetSyncStatus.Error,
        _ => throw new FormatException($"Unknown content set sync status: {value}")
    };
}
