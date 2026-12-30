namespace BlockLauncher.Networking.Downloads;
public sealed record DownloadQueueItem(Guid Id,DownloadRequest Request,int Priority,DateTimeOffset QueuedAt);