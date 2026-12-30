namespace BlockLauncher.Core.Instances;
public sealed record InstanceOperationResult(string InstanceId,InstanceOperationKind Operation,bool Succeeded,string? Error);