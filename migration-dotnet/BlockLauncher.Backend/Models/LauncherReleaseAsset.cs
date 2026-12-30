namespace BlockLauncher.Backend.Models;
public sealed record LauncherReleaseAsset(string Name,string Url,long Size,string Sha256,string Platform,string Architecture);