namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetDownloadRequest(string IndexId,string AssetName,string Url,string Sha1,long Size);