namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetDownloadBatchProgress(int Completed,int Total,long BytesCompleted,long BytesTotal,string? Current);