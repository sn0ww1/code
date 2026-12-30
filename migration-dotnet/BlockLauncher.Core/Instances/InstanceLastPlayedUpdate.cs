namespace BlockLauncher.Core.Instances;

public sealed record InstanceLastPlayedUpdate(string InstanceId, long LastPlayedUnixSeconds);
