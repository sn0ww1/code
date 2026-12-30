namespace BlockLauncher.Backend.Models;
public sealed record LauncherUpdateCheck(bool UpdateAvailable,string CurrentVersion,string? LatestVersion,string Channel,string? ReleaseUrl);