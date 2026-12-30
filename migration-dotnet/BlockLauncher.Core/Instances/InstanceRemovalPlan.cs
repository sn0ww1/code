namespace BlockLauncher.Core.Instances;

public sealed record InstanceRemovalPlan(
    string InstanceId,
    string RelativePath,
    bool DeleteDirectory,
    bool MustStopRunningProcess = true);
