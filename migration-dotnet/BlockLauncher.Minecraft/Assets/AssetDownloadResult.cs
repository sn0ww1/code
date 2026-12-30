namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetDownloadResult(string AssetName,string Path,long Size,string Sha1,bool AlreadyPresent);