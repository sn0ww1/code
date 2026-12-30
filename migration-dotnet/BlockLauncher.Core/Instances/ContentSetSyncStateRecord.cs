namespace BlockLauncher.Core.Instances;

public enum ContentSetSyncProvider { SharedInstance }
public enum ContentSetSyncStatus { Unknown, UpToDate, UpdateAvailable, Applying, Stale, NotReady, Error }

public static class ContentSetSyncStorageValues
{
    public static string ToStorage(this ContentSetSyncProvider value) => value switch
    {
        ContentSetSyncProvider.SharedInstance => "shared_instance",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentSetSyncProvider ParseProvider(string value) => value switch
    {
        "shared_instance" => ContentSetSyncProvider.SharedInstance,
        _ => throw new InvalidDataException($"Unknown sync provider '{value}'.")
    };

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

    public static ContentSetSyncStatus ParseStatus(string value) => value switch
    {
        "unknown" => ContentSetSyncStatus.Unknown,
        "up_to_date" => ContentSetSyncStatus.UpToDate,
        "update_available" => ContentSetSyncStatus.UpdateAvailable,
        "applying" => ContentSetSyncStatus.Applying,
        "stale" => ContentSetSyncStatus.Stale,
        "not_ready" => ContentSetSyncStatus.NotReady,
        "error" => ContentSetSyncStatus.Error,
        _ => throw new InvalidDataException($"Unknown sync status '{value}'.")
    };
}

public sealed record ContentSetSyncStateRecord(
    string ContentSetId,
    ContentSetSyncProvider Provider,
    string? AppliedUpdateId,
    string? AppliedBacktrackVersion,
    string? LatestAvailableUpdateId,
    long? CheckedAt,
    ContentSetSyncStatus Status);
