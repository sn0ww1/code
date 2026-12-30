namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthApiLimits(int RequestsPerMinute,int? Remaining,DateTimeOffset? ResetAt);