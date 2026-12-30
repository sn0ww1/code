namespace BlockLauncher.Core.Instances;
public sealed record InstanceBackupResult(string ArchivePath,long Size,string Sha256,int FileCount);