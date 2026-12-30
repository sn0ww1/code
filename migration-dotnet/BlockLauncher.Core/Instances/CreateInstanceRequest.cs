namespace BlockLauncher.Core.Instances;

public sealed record CreateInstanceRequest(
    string Name,
    string GameVersion,
    MinecraftLoader Loader,
    string? Path = null,
    string? LoaderVersion = null,
    string? IconPath = null,
    InstanceLinkRecord? Link = null);
