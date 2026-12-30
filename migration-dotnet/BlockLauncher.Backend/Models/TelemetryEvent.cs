namespace BlockLauncher.Backend.Models;
public sealed record TelemetryEvent(string EventName,DateTimeOffset OccurredAt,IReadOnlyDictionary<string,string> Properties);