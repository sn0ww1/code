namespace BlockLauncher.Backend.Models;
public sealed record BackendAnnouncement(string Id,string Title,string Body,DateTimeOffset PublishedAt,DateTimeOffset? ExpiresAt,string Severity);