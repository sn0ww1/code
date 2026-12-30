namespace BlockLauncher.Backend.Models;
public sealed record SharedInstanceSnapshot(string Id,string InstanceId,string OwnerId,string Name,string ManifestHash,DateTimeOffset UpdatedAt);