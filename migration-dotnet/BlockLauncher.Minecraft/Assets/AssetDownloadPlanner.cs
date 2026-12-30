namespace BlockLauncher.Minecraft.Assets;
public static class AssetDownloadPlanner
{
 public static IReadOnlyList<AssetObjectDownload> Build(AssetIndexDocument index){AssetIndexValidator.Validate(index);return index.Objects.Select(pair=>new AssetObjectDownload(pair.Key,pair.Value.Hash,pair.Value.Size,new Uri("https://resources.download.minecraft.net/"+pair.Value.Hash[..2]+"/"+pair.Value.Hash))).ToArray();}
}