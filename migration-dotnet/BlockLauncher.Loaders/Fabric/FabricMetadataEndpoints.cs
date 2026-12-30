namespace BlockLauncher.Loaders.Fabric;
public static class FabricMetadataEndpoints
{
 public static Uri Loader(string minecraftVersion,string loaderVersion) => new($"https://meta.fabricmc.net/v2/versions/loader/{Uri.EscapeDataString(minecraftVersion)}/{Uri.EscapeDataString(loaderVersion)}");
}