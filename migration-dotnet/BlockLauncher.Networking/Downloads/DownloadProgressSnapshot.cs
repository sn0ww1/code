namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadProgressSnapshot(int Completed,int Total,long BytesReceived,long? TotalBytes);