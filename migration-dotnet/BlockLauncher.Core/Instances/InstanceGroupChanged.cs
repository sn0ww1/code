namespace BlockLauncher.Core.Instances;
public sealed record InstanceGroupChanged(string InstanceId,string? PreviousGroupId,string? CurrentGroupId);