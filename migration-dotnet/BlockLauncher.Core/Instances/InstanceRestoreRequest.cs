namespace BlockLauncher.Core.Instances;
public sealed record InstanceRestoreRequest(string ArchivePath,string DestinationPath,bool Overwrite=false);