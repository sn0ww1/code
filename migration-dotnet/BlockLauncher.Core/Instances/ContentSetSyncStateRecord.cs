namespace BlockLauncher.Core.Instances;

public static class ContentSetSyncStorageValues
{
    public static ContentSetSyncProvider ParseProvider(string value) => value switch
    {
        "shared_instance" => ContentSetSyncProvider.SharedInstance,
        _ => throw new InvalidDataException($"Unknown sync provider '{value}'.")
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
