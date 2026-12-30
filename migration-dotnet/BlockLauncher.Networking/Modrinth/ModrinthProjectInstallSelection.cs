namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthProjectInstallSelection(string ProjectId,string VersionId,string FileName,Uri DownloadUri,string Sha512,long Size);