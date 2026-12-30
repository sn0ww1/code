namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadPlan(IReadOnlyList<DownloadRequest> Items,long TotalExpectedBytes);