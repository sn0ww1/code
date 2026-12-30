namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthVersionFilters(string? GameVersion,string? Loader,ProjectVersionType? VersionType,bool IncludeArchived=false);