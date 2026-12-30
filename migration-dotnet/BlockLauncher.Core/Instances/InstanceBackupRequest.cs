namespace BlockLauncher.Core.Instances;
public sealed record InstanceBackupRequest(string InstanceId,string Destination,bool IncludeScreenshots=false,bool IncludeLogs=false);