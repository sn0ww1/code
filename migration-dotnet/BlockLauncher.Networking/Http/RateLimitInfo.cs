namespace BlockLauncher.Networking.Http;
public sealed record RateLimitInfo(int Limit,int Remaining,DateTimeOffset? ResetAt,TimeSpan? RetryAfter);