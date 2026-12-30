namespace BlockLauncher.Backend.Models;
public sealed record LauncherRelease(string Version,string Channel,DateTimeOffset PublishedAt,string Notes,IReadOnlyList<LauncherReleaseAsset> Assets);