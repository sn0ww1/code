namespace BlockLauncher.Networking.Modrinth;
public sealed record ProjectVersionDependency(string? VersionId,string? ProjectId,string? FileName,DependencyType DependencyType);