namespace BlockLauncher.Core.Instances;

public sealed record InstancePlaytimeRecord(
    string InstanceId,
    long SubmittedSeconds,
    long RecentSeconds,
    long? LastPlayed);
