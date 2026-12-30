namespace BlockLauncher.Desktop.Settings;
public sealed record DownloadSettings(int ParallelDownloads,string? DownloadDirectory,bool VerifyChecksums,bool PauseOnMeteredNetwork);