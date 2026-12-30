namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadBatchResult(IReadOnlyList<DownloadResult> Completed,IReadOnlyList<DownloadFailure> Failed);