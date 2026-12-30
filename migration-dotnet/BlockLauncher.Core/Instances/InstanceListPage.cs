namespace BlockLauncher.Core.Instances;
public sealed record InstanceListPage(IReadOnlyList<InstanceRecord> Items,int Offset,int Limit,int Total);