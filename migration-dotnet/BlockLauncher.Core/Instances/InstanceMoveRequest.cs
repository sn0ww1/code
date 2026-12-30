namespace BlockLauncher.Core.Instances;
public sealed record InstanceMoveRequest(string InstanceId,string DestinationPath,bool PreserveLinks=true);