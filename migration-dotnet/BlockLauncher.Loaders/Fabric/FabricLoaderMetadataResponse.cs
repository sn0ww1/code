namespace BlockLauncher.Loaders.Fabric;
public sealed record FabricLoaderMetadataResponse(FabricLoaderMetadata Loader, FabricLauncherMeta LauncherMeta);
public sealed record FabricLoaderMetadata(string Version, bool Stable);
public sealed record FabricLauncherMeta(int Version, FabricLauncherMetadata Libraries, FabricMainClass MainClass);