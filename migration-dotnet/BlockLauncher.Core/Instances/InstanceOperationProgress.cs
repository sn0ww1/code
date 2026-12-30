namespace BlockLauncher.Core.Instances;
public sealed record InstanceOperationProgress(string InstanceId,InstanceOperationKind Operation,InstanceOperationState State,double Fraction,string? Message);