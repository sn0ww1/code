namespace BlockLauncher.Networking.Modrinth;
public readonly record struct ModrinthProjectCacheKey(string ProjectId){public override string ToString()=>"project:"+ProjectId.ToLowerInvariant();}