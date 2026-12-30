namespace BlockLauncher.Core.Instances;
public sealed record InstanceRepairRequest(string InstanceId,bool VerifyLibraries=true,bool VerifyAssets=true,bool ReinstallLoader=false);