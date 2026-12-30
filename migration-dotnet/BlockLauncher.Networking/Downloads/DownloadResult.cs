namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadResult(string Path,long Size,string Sha1,string Sha512,TimeSpan Elapsed);