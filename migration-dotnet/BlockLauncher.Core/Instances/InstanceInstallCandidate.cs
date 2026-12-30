namespace BlockLauncher.Core.Instances;

public sealed record InstanceInstallTarget(string GameVersion, string Loader);

public sealed record InstanceInstallCandidate(
    string Id,
    string Name,
    string? IconPath,
    string GameVersion,
    MinecraftLoader Loader,
    string UpdateChannel,
    bool Installed,
    bool Compatible);
