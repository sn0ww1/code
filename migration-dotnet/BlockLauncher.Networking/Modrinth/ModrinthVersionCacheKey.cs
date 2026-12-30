namespace BlockLauncher.Networking.Modrinth;
public readonly record struct ModrinthVersionCacheKey(string VersionId){public override string ToString()=>"version:"+VersionId.ToLowerInvariant();}