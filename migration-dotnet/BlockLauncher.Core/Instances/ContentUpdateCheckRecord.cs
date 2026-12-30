namespace BlockLauncher.Core.Instances;

/// <summary>Last update check for a content entry; timestamps are UTC Unix seconds.</summary>
public sealed record ContentUpdateCheckRecord(
    string ContentEntryId,
    string UpdateChannel,
    string? UpdateVersionId,
    long CheckedAt);
