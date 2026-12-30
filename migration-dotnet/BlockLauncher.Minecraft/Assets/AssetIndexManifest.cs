namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetIndexManifest(string Id,string Sha1,long Size,DateTimeOffset InstalledAt,int ObjectCount);