namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetIndexPolicy(long MaximumTotalBytes=8L*1024*1024*1024,int MaximumObjects=2_000_000,bool AllowVirtualAssets=true);