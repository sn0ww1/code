namespace BlockLauncher.Backend.Models;
public sealed record ApiHealthStatus(string Status,string Version,DateTimeOffset CheckedAt,IReadOnlyDictionary<string,string> Components);