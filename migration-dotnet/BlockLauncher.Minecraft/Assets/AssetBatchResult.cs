namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetBatchResult(int Downloaded,int Skipped,int Failed,long BytesDownloaded,IReadOnlyList<string> Failures);