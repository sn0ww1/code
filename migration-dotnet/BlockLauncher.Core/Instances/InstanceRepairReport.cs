namespace BlockLauncher.Core.Instances;
public sealed record InstanceRepairReport(string InstanceId,int CheckedFiles,int RepairedFiles,int MissingFiles,IReadOnlyList<string> Errors);