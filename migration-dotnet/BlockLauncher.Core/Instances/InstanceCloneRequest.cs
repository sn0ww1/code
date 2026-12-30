namespace BlockLauncher.Core.Instances;
public sealed record InstanceCloneRequest(string SourceInstanceId,string NewName,string? NewPath,bool CopyContent=true);