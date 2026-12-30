namespace BlockLauncher.Backend.Models;
public sealed record BackendServiceStatus(string Name,bool Available,string? Message,TimeSpan? Latency);