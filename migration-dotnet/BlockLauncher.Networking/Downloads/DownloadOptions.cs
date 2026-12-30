namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadOptions(int BufferSize=81920,int MaximumConcurrency=4,bool VerifyHashes=true);