namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadFailure(DownloadRequest Request,string Reason);